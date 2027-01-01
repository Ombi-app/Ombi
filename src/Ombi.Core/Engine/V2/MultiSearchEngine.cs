using System;
using System.Collections.Generic;
using System.Security.Principal;
using System.Threading;
using System.Threading.Tasks;
using Ombi.Api.External.ExternalApis.Lidarr;
using Ombi.Api.External.ExternalApis.MusicBrainz;
using Ombi.Api.External.ExternalApis.TheMovieDb;
using Ombi.Api.External.ExternalApis.TheMovieDb.Models;
using Ombi.Core.Authentication;
using Ombi.Core.Helpers;
using Ombi.Core.Models.Requests;
using Ombi.Core.Models.Search.V2;
using Ombi.Core.Rule.Interfaces;
using Ombi.Core.Settings;
using Ombi.Helpers;
using Ombi.Settings.Settings.Models;
using Ombi.Settings.Settings.Models.External;
using Ombi.Store.Entities;
using Ombi.Store.Repository;
using Ombi.TheMovieDbApi.Models;

// Due to conflicting Genre models in
// Ombi.TheMovieDbApi.Models and Ombi.Api.External.ExternalApis.TheMovieDb.Models   
using Genre = Ombi.TheMovieDbApi.Models.Genre;

namespace Ombi.Core.Engine.V2
{
    public class MultiSearchEngine : BaseMediaEngine, IMultiSearchEngine
    {
        public MultiSearchEngine(ICurrentUser identity, IRequestServiceMain requestService, IRuleEvaluator rules,
            OmbiUserManager um, ICacheService cache, ISettingsService<OmbiSettings> ombiSettings, IRepository<RequestSubscription> sub,
            IMovieDbApi movieDbApi, ISettingsService<LidarrSettings> lidarrSettings, IMusicBrainzApi musicApi,
            ILidarrApi lidarrApi)
            : base(identity, requestService, rules, um, cache, ombiSettings, sub)
        {
            _movieDbApi = movieDbApi;
            _lidarrSettings = lidarrSettings;
            _musicApi = musicApi;
            _lidarrApi = lidarrApi;
        }

        private readonly IMovieDbApi _movieDbApi;
        private readonly ISettingsService<LidarrSettings> _lidarrSettings;
        private readonly IMusicBrainzApi _musicApi;
        private readonly ILidarrApi _lidarrApi;

        private bool _demo = DemoSingleton.Instance.Demo;


        public async Task<List<MultiSearchResult>> MultiSearch(string searchTerm, MultiSearchFilter filter, CancellationToken cancellationToken)
        {
            var lang = await DefaultLanguageCode(null);
            var model = new List<MultiSearchResult>();

            var movieDbData = (await _movieDbApi.MultiSearch(searchTerm, lang, cancellationToken)).results;

            var lidarrSettings = await _lidarrSettings.GetSettingsAsync();
            if (lidarrSettings.Enabled && filter.Music)
            {
                if (lidarrSettings.SearchForMusicUsingLidarr)
                {
                    var searchResults = await _lidarrApi.Search(searchTerm, lidarrSettings.ApiKey, lidarrSettings.FullUri, cancellationToken);
                    if (searchResults != null)
                    {
                        var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
                        foreach (var item in searchResults)
                        {
                            if (item?.artist != null && !string.IsNullOrEmpty(item.artist.foreignArtistId))
                            {
                                if (seen.Add("artist:" + item.artist.foreignArtistId))
                                {
                                    model.Add(new MultiSearchResult
                                    {
                                        MediaType = "Artist",
                                        Title = item.artist.artistName,
                                        Id = item.artist.foreignArtistId,
                                        Poster = LidarrImageHelper.GetImageUrl("artist", item.artist.id, item.artist.images, "poster"),
                                        Overview = item.artist.overview
                                    });
                                }
                            }

                            if (item?.album != null && !string.IsNullOrEmpty(item.album.foreignAlbumId))
                            {
                                if (seen.Add("album:" + item.album.foreignAlbumId))
                                {
                                    var albumId = item.album.id ?? 0;
                                    var artistName = item.album.artist?.artistName;
                                    model.Add(new MultiSearchResult
                                    {
                                        MediaType = "Album",
                                        Title = item.album.title,
                                        Id = item.album.foreignAlbumId,
                                        Poster = LidarrImageHelper.GetAlbumCoverUrl(albumId, item.album.images, item.album.remoteCover),
                                        Overview = !string.IsNullOrEmpty(item.album.overview) ? item.album.overview : artistName,
                                        ArtistId = item.album.artist?.foreignArtistId,
                                        ArtistName = artistName
                                    });
                                }
                            }
                        }
                    }
                }
                else
                {
                    var artistResult = await _musicApi.SearchArtist(searchTerm);
                    foreach (var artist in artistResult)
                    {
                        model.Add(new MultiSearchResult
                        {
                            MediaType = "Artist",
                            Title = artist.Name,
                            Id = artist.Id
                        });
                    }
                }
            }

            foreach (var multiSearch in movieDbData)
            {

                if (DemoCheck(multiSearch.title) || DemoCheck(multiSearch.name))
                {
                    continue;
                }

                var result = new MultiSearchResult
                {
                    MediaType = multiSearch.media_type,
                    Poster = multiSearch.poster_path,
                    Overview = multiSearch.overview
                };

                if (multiSearch.media_type.Equals("movie", StringComparison.InvariantCultureIgnoreCase) && filter.Movies)
                {
                    if (multiSearch.release_date.HasValue() && DateTime.TryParse(multiSearch.release_date, out var releaseDate))
                    {
                        result.Title = $"{multiSearch.title} ({releaseDate.Year})";
                    }
                    else
                    {
                        result.Title = multiSearch.title;
                    }
                }

                else if (multiSearch.media_type.Equals("tv", StringComparison.InvariantCultureIgnoreCase) && filter.TvShows)
                {
                    if (multiSearch.release_date.HasValue() && DateTime.TryParse(multiSearch.release_date, out var releaseDate))
                    {
                        result.Title = $"{multiSearch.name} ({releaseDate.Year})";
                    }
                    else
                    {
                        result.Title = multiSearch.name;
                    }
                }
                else if (multiSearch.media_type.Equals("person", StringComparison.InvariantCultureIgnoreCase) && filter.People)
                {
                    result.Title = multiSearch.name;
                }
                else
                {
                    continue;
                }

                result.Id = multiSearch.id.ToString();
                model.Add(result);
            }

            return model;
        }

        public async Task<IEnumerable<Genre>> GetGenres(string media, CancellationToken cancellationToken)
        {
            var lang = await DefaultLanguageCode(null);
            return await _movieDbApi.GetGenres(media, cancellationToken, lang);
        }
        public async Task<IEnumerable<Language>> GetLanguages(CancellationToken cancellationToken)
        {
            return await _movieDbApi.GetLanguages(cancellationToken);
        }
    }
}
