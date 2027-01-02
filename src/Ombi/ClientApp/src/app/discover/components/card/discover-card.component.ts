import { Component, Input, OnInit } from "@angular/core";
import { CommonModule } from "@angular/common";
import { RouterModule } from "@angular/router";
import { MatButtonModule } from "@angular/material/button";
import { MatMenuModule } from "@angular/material/menu";
import { MatProgressSpinnerModule } from "@angular/material/progress-spinner";
import { TranslateModule } from "@ngx-translate/core";

import { MessageService, RequestService, SearchV2Service } from "../../../services";
import { AdminRequestDialogComponent } from "../../../shared/admin-request-dialog/admin-request-dialog.component";
import { DiscoverType } from "../carousel-list/carousel-list.component";
import { EpisodeRequestComponent } from "../../../shared/episode-request/episode-request.component";
import { IDiscoverCardResult } from "../../interfaces";
import { ISearchMovieResultV2 } from "../../../interfaces/ISearchMovieResultV2";
import { ISearchTvResultV2 } from "../../../interfaces/ISearchTvResultV2";
import { MatDialog } from "@angular/material/dialog";
import { IMovieRequestModel, RequestType } from "../../../interfaces";
import { TranslateService } from "@ngx-translate/core";
import { ImageComponent } from "../../../components";

@Component({
    standalone: true,
    selector: "discover-card",
    templateUrl: "./discover-card.component.html",
    styleUrls: ["./discover-card.component.scss"],
    imports: [
        CommonModule,
        RouterModule,
        MatButtonModule,
        MatMenuModule,
        MatProgressSpinnerModule,
        TranslateModule,
        ImageComponent
    ]
})
export class DiscoverCardComponent implements OnInit {

    @Input() public discoverType: DiscoverType;
    @Input() public result: IDiscoverCardResult;
    @Input() public isAdmin: boolean;
    @Input() public is4kEnabled: boolean = false;
    public RequestType = RequestType;
    public hide: boolean;
    public fullyLoaded = false;
    public loading: boolean;
    public allow4KButton: boolean = false;

    public requestable: boolean;

    // This data is needed to open the dialog
    private tvSearchResult: ISearchTvResultV2;

    constructor(private searchService: SearchV2Service, private dialog: MatDialog, private requestService: RequestService,
        public messageService: MessageService, private translate: TranslateService) { }

    public ngOnInit() {
        if (this.result.type == RequestType.tvShow) {
            this.fullyLoaded = true;
            this.getExtraTvInfo();
        }
        if (this.result.type == RequestType.movie) {
            this.allow4KButton = true;
            this.getExtraMovieInfo();
        }
        if (this.result.type == RequestType.album) {
            this.getAlbumInformation();
        }
    }

    public async getExtraTvInfo() {
        this.tvSearchResult = await this.searchService.getTvInfoWithMovieDbId(+this.result.id);
        this.requestable = true;
        this.setTvDefaults(this.tvSearchResult);
        this.updateTvItem(this.tvSearchResult);
    }

    public async getAlbumInformation() {
        if (!this.result.isArtistResult) {
            this.searchService.getAlbum(this.result.id.toString()).subscribe({
                next: x => {
                    if (x) {
                        this.result.requested = x.requested;
                        this.result.approved = x.approved;
                        this.result.available = x.available || x.fullyAvailable;
                        if (x.title) {
                            this.result.title = x.title;
                        }
                        if (x.image) {
                            this.result.posterPath = x.image;
                        }
                    }
                    this.requestable = !this.result.available && !this.result.approved && !this.result.requested;
                    this.fullyLoaded = true;
                },
                error: () => {
                    this.requestable = !this.result.isArtistResult;
                    this.fullyLoaded = true;
                }
            });
            return;
        }

        // Artist card: refresh details via Ombi, never querying release-group art with an artist MBID.
        this.requestable = false;
        this.searchService.getArtistInformation(this.result.id.toString()).subscribe({
            next: x => {
                if (x) {
                    if (x.poster) {
                        this.result.posterPath = x.poster;
                    }
                    if (x.name) {
                        this.result.title = x.startYear ? `${x.name} (${x.startYear})` : x.name;
                    }
                    if (x.overview) {
                        this.result.overview = x.overview;
                    }
                }
                this.fullyLoaded = true;
            },
            error: () => {
                this.fullyLoaded = true;
            }
        });
    }

    public getTypeTranslationKey(): string {
        if (this.result.type === RequestType.album && this.result.isArtistResult) {
            return "Common.artist";
        }
        return "Common." + RequestType[this.result.type];
    }

    public generateDetailsLink(): string {
        switch (this.result.type) {
            case RequestType.movie:
                return `/details/movie/${this.result.id}`;
            case RequestType.tvShow:
                return `/details/tv/${this.result.id}`;
            case RequestType.album:
                return `/details/artist/${this.result.artistId || this.result.id}`;
        }
    }

    public getStatusClass(): string {
        if (this.result.available) {
            return "available";
        }
        if (this.tvSearchResult?.partlyAvailable) {
            return "partly-available";
        }
        if (this.result.approved) {
            return "approved";
        }
        if (this.result.denied) {
            return "denied";
        }
        if (this.result.requested) {
            return "requested";
        }
        return "";
    }

    public getAvailabilityStatus(): string {
        if (this.result.available) {
            return this.translate.instant("Common.Available");
        }
        if (this.tvSearchResult?.partlyAvailable) {
            return this.translate.instant("Common.PartlyAvailable");
        }
        if (this.result.approved) {
            return this.translate.instant("Common.Approved");
        }
        if (this.result.denied) {
            return this.translate.instant("Common.Denied");
        }
        if (this.result.requested) {
            return this.translate.instant("Common.Pending");
        }
        return "";
    }

    public request(event: any, is4k: boolean) {
        event.preventDefault();
        this.loading = true;
        switch (this.result.type) {
          case RequestType.tvShow:
            const dialog = this.dialog.open(EpisodeRequestComponent, {
              width: "700px",
              data: { series: this.tvSearchResult, isAdmin: this.isAdmin },
              panelClass: "modal-panel",
            });
            dialog.afterClosed().subscribe(() => (this.loading = false));
            break;
          case RequestType.movie:
            const movieRequest: IMovieRequestModel = {
              theMovieDbId: +this.result.id,
              languageCode: this.translate.currentLang,
              requestOnBehalf: null,
              qualityPathOverride: null,
              rootFolderOverride: null,
              is4KRequest: is4k,
            };

            if (!this.isAdmin) {
              this.requestMovie(movieRequest);
              break;
            }

            const adminRequestDialog = this.dialog.open(
              AdminRequestDialogComponent,
              {
                width: "700px",
                data: { type: RequestType.movie, id: this.result.id, is4k: is4k },
                panelClass: "modal-panel",
              }
            );
            adminRequestDialog.afterClosed().subscribe((result) => {
              if (!result) {
                this.loading = false;
                return;
              }

              movieRequest.requestOnBehalf = result.username?.id;
              movieRequest.qualityPathOverride = result.radarrPathId;
              movieRequest.rootFolderOverride = result.radarrFolderId;
              this.requestMovie(movieRequest);
            });
            break;
          case RequestType.album:
            if (this.result.isArtistResult) {
              this.loading = false;
              break;
            }
            this.requestAlbum();
            break;
        }
    }

    private requestAlbum() {
        this.requestService.requestAlbum({ foreignAlbumId: this.result.id.toString() }).subscribe({
          next: (response) => {
            if (response.result) {
              this.result.requested = true;
              const message = this.translate.instant(
                "Requests.RequestAddedSuccessfully",
                { title: this.result.title }
              );
              this.messageService.send(message, "Ok");
            } else {
              this.messageService.sendRequestEngineResultError(response);
            }

            this.loading = false;
          },
          error: (error) => {
            this.messageService.sendRequestEngineResultError(error);
            this.loading = false;
          },
        });
    }

    private requestMovie(movieRequest: IMovieRequestModel) {
        this.requestService.requestMovie(movieRequest).subscribe({
          next: (response) => {
            if (response.result) {
              this.result.requested = true;
              const message = this.translate.instant(
                "Requests.RequestAddedSuccessfully",
                { title: this.result.title }
              );
              this.messageService.send(message, "Ok");
            } else {
              this.messageService.sendRequestEngineResultError(response);
            }

            this.loading = false;
          },
          error: (error) => {
            this.messageService.sendRequestEngineResultError(error);
            this.loading = false;
          },
        });
    }

    public onImageError(event: any) {
        const originalSrc = event.target.src;

        // set to a placeholder
        event.target.src = "../../../images/default_movie_poster.png";

        // Retry the original image
        const timeout = setTimeout(() => {
            event.target.src = originalSrc;
            clearTimeout(timeout);
        }, Math.floor(Math.random() * (7000 - 1000 + 1)) + 1000);
    }

    private getExtraMovieInfo() {
        if (!this.result.imdbid) {
            this.searchService.getFullMovieDetails(+this.result.id)
                .subscribe(m => {
                    this.updateMovieItem(m);
                });
        } else {
            this.fullyLoaded = true;
        }
        this.requestable = true;
    }

    private updateMovieItem(updated: ISearchMovieResultV2) {
        this.result.url = "http://www.imdb.com/title/" + updated.imdbId + "/";
        this.result.available = updated.available || updated.available4K;
        this.result.requested = updated.requested || updated.has4KRequest;
        this.result.approved = updated.approved || updated.available4K;
        this.result.denied = updated.denied || updated.denied4K;
        this.result.rating = updated.voteAverage;
        this.result.overview = updated.overview;
        this.result.imdbid = updated.imdbId;

        this.fullyLoaded = true;
    }


    private setTvDefaults(x: ISearchTvResultV2) {
        if (x.imdbId) {
            x.imdbId = "http://www.imdb.com/title/" + x.imdbId + "/";
        } else {
            x.imdbId = "https://www.tvmaze.com/shows/" + x.seriesId;
        }
    }

    private updateTvItem(updated: ISearchTvResultV2) {
        this.result.title = updated.title;
        this.result.id = updated.id;
        // this.result.available = updated.fullyAvailable || updated.partlyAvailable;
        // this.result.posterPath = updated.banner;
        this.result.requested = updated.requested;
        this.result.url = updated.imdbId;
        this.result.overview = updated.overview;
        this.result.approved = updated.approved;
        this.result.available = updated.fullyAvailable || updated.partlyAvailable;
        this.result.denied = updated.denied;

        this.fullyLoaded = true;
    }

}
