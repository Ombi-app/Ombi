import { Component, Input, Output, EventEmitter, OnChanges, SimpleChanges } from "@angular/core";
import { ViewEncapsulation } from "@angular/core";
import { CommonModule } from "@angular/common";
import { IReleaseGroups } from "../../../../../interfaces/IMusicSearchResultV2";
import { SearchV2Service } from "../../../../../services/searchV2.service";
import { MatCardModule } from "@angular/material/card";
import { TranslateModule } from "@ngx-translate/core";
import { MatTooltipModule } from "@angular/material/tooltip";

@Component({
        standalone: true,
    templateUrl: "./artist-release-panel.component.html",
    styleUrls: ["../../../../media-details.component.scss", "./artist-release-panel.component.scss"],
    selector: "artist-release-panel",
    encapsulation: ViewEncapsulation.None,
    imports: [
        CommonModule,
        MatCardModule,
        TranslateModule,
        MatTooltipModule,
    ]
})
export class ArtistReleasePanel implements OnChanges {
    @Input() public releases: IReleaseGroups[];
    @Output() public onAlbumSelect = new EventEmitter<IReleaseGroups>();
    @Output() public albumLoad = new EventEmitter<IReleaseGroups[]>();

    public albums: IReleaseGroups[];

    constructor(private searchService: SearchV2Service) {
    }

    ngOnChanges(changes: SimpleChanges): void {
        if (changes["releases"]) {
            this.loadAlbums();
        }
    }

    public selectAlbum(album: IReleaseGroups) {
        if(album.monitored) {
            return;
        }
        album.selected = !album.selected;
        this.onAlbumSelect.emit(album);
    }

    public onImageError(album: IReleaseGroups): void {
        album.image = null;
    }

    private loadAlbums(): void {
        if (this.releases) {
            this.albums = this.releases.filter(x => x.releaseType === "Album");
            this.albums = this.albums.sort((a: IReleaseGroups, b: IReleaseGroups) =>  {
                return this.getTime(new Date(b.releaseDate)) - this.getTime(new Date(a.releaseDate));
            });

            this.albums.forEach(a => {
                if (!a.image) {
                    this.searchService.getReleaseGroupArt(a.id).subscribe({
                        next: x => {
                            if (x && x.image) {
                                a.image = x.image;
                            }
                        },
                        error: () => {
                            // Keep placeholder when art is unavailable
                        }
                    });
                }
            });
            this.albumLoad.emit(this.albums);
        }
    }

    private getTime(date?: Date) {
        return date != null ? date.getTime() : 0;
    }
}
