using System;
using AutoMapper;
using Microsoft.Extensions.Logging;
using Ombi.Api.External.ExternalApis.TheMovieDb;
using Ombi.Api.External.ExternalApis.TheMovieDb.Models;
using Ombi.Core.Models.Requests;
using Ombi.Core.Models.Search;
using System.Collections.Generic;
using System.Linq;
using System.Security.Principal;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Ombi.Core.Rule.Interfaces;
using Microsoft.Extensions.Caching.Memory;
using Ombi.Api.External.ExternalApis.Lidarr;
using Ombi.Api.External.ExternalApis.Lidarr.Models;
using Ombi.Core.Authentication;
using Ombi.Core.Settings;
using Ombi.Helpers;
using Ombi.Core.Helpers;
using Ombi.Settings.Settings.Models;
using Ombi.Settings.Settings.Models.External;
using Ombi.Store.Entities;
using Ombi.Store.Repository;

namespace Ombi.Core.Engine
{
    public class MusicSearchEngine : BaseMediaEngine, IMusicSearchEngine
    {
        public MusicSearchEngine(ICurrentUser identity, IRequestServiceMain service, ILidarrApi lidarrApi, IMapper mapper,
            ILogger<MusicSearchEngine> logger, IRuleEvaluator r, OmbiUserManager um, ICacheService mem, ISettingsService<OmbiSettings> s, IRepository<RequestSubscription> sub,
            ISettingsService<LidarrSettings> lidarrSettings)
            : base(identity, service, r, um, mem, s, sub)
        {
            _lidarrApi = lidarrApi;
            _lidarrSettings = lidarrSettings;
            Mapper = mapper;
            Logger = logger;
        }

        private readonly ILidarrApi _lidarrApi;
        private IMapper Mapper { get; }
        private ILogger Logger { get; }
        private readonly ISettingsService<LidarrSettings> _lidarrSettings;

        /// <summary>
        /// Searches the specified album.
        /// </summary>
        /// <param name="search">The search.</param>
        /// <returns></returns>
        public async Task<IEnumerable<SearchAlbumViewModel>> SearchAlbum(string search)
        {
            var settings = await GetSettings();
            var result = await _lidarrApi.AlbumLookup(search, settings.ApiKey, settings.FullUri);
            var vm = new List<SearchAlbumViewModel>();
            foreach (var r in result)
            {
                vm.Add(await MapIntoAlbumVm(r, settings));
            }

            return vm;
        }

        public async Task<SearchAlbumViewModel> GetAlbumInformation(string foreignAlbumId)
        {
            var settings = await GetSettings();
            if (IsLidarrOnly(settings))
            {
                // album/lookup?term=lidarr:{mbid} returns both library and non-library albums (AlbumInformation only returns library albums).
                var lookup = await _lidarrApi.GetAlbumByForeignId(foreignAlbumId, settings.ApiKey, settings.FullUri);
                if (lookup == null)
                {
                    return null;
                }

                return await MapIntoAlbumVm(lookup, settings);
            }

            var result = await _lidarrApi.AlbumInformation(foreignAlbumId, settings.ApiKey, settings.FullUri);
            if (result == null)
            {
                return null;
            }

            var vm = await MapIntoAlbumVm(result, settings);


            return vm;
        }

        /// <summary>
        /// Searches the specified artist
        /// </summary>
        /// <param name="search">The search.</param>
        /// <returns></returns>
        public async Task<IEnumerable<SearchArtistViewModel>> SearchArtist(string search)
        {
            var settings = await GetSettings();
            var result = await _lidarrApi.ArtistLookup(search, settings.ApiKey, settings.FullUri);

            var vm = new List<SearchArtistViewModel>();
            foreach (var r in result)
            {
                vm.Add(await MapIntoArtistVm(r, settings));
            }

            return vm;
        }

        /// <summary>
        /// Returns all albums by the specified artist
        /// </summary>
        /// <param name="foreignArtistId"></param>
        /// <returns></returns>
        public async Task<IEnumerable<SearchAlbumViewModel>> GetArtistAlbums(string foreignArtistId)
        {
            var settings = await GetSettings();
            if (IsLidarrOnly(settings))
            {
                return await GetLidarrOnlyArtistAlbums(foreignArtistId, settings);
            }

            return await GetLegacyArtistAlbums(foreignArtistId, settings);
        }

        private async Task<IEnumerable<SearchAlbumViewModel>> GetLidarrOnlyArtistAlbums(string foreignArtistId, LidarrSettings settings)
        {
            // Lidarr-only mode: never call api.lidarr.audio (GetAlbumsByArtist). Use the configured Lidarr instance only.
            var artist = await _lidarrApi.GetArtistByForeignId(foreignArtistId, settings.ApiKey, settings.FullUri);
            if (artist == null)
            {
                return new List<SearchAlbumViewModel>();
            }

            var albums = await GetLidarrArtistAlbums(artist, foreignArtistId, settings);
            var lidarrVm = new List<SearchAlbumViewModel>();
            foreach (var album in albums.Where(IsAlbumType))
            {
                lidarrVm.Add(await MapLidarrAlbum(album, artist, settings));
            }
            return lidarrVm;
        }

        private async Task<List<AlbumLookup>> GetLidarrArtistAlbums(ArtistResult artist, string foreignArtistId, LidarrSettings settings)
        {
            if (artist.id > 0)
            {
                var libraryAlbums = await _lidarrApi.GetAllAlbumsByArtistId(artist.id, settings.ApiKey, settings.FullUri);
                return (libraryAlbums ?? new List<AlbumResponse>())
                    .Where(x => x != null)
                    .Select(MapLibraryAlbumToLookup)
                    .ToList();
            }

            var lookedUp = await _lidarrApi.AlbumLookup(artist.artistName, settings.ApiKey, settings.FullUri);
            return (lookedUp ?? new List<AlbumLookup>())
                .Where(x => x?.artist != null && string.Equals(x.artist.foreignArtistId, foreignArtistId, StringComparison.OrdinalIgnoreCase))
                .ToList();
        }

        private static AlbumLookup MapLibraryAlbumToLookup(AlbumResponse album)
        {
            return new AlbumLookup
            {
                id = album.id,
                title = album.title,
                foreignAlbumId = album.foreignAlbumId,
                albumType = album.albumType,
                releaseDate = album.releaseDate,
                artistId = album.artistId,
                monitored = album.monitored,
                ratings = album.ratings,
                genres = album.genres,
                images = album.images
            };
        }

        private static bool IsAlbumType(AlbumLookup album)
        {
            return !string.IsNullOrEmpty(album?.albumType)
                && !album.albumType.Equals("Single", StringComparison.InvariantCultureIgnoreCase);
        }

        private async Task<SearchAlbumViewModel> MapLidarrAlbum(AlbumLookup album, ArtistResult artist, LidarrSettings settings)
        {
            var item = await MapIntoAlbumVm(album, settings);
            if (string.IsNullOrEmpty(item.ArtistName))
            {
                item.ArtistName = artist.artistName;
            }
            if (string.IsNullOrEmpty(item.ForeignArtistId))
            {
                item.ForeignArtistId = artist.foreignArtistId;
            }
            return item;
        }

        private async Task<IEnumerable<SearchAlbumViewModel>> GetLegacyArtistAlbums(string foreignArtistId, LidarrSettings settings)
        {
            var result = await _lidarrApi.GetAlbumsByArtist(foreignArtistId);
            // We do not want any Singles (This will include EP's)
            var albumsOnly = result.Albums.Where(x => !x.Type.Equals("Single", StringComparison.InvariantCultureIgnoreCase));
            var vm = new List<SearchAlbumViewModel>();
            foreach (var album in albumsOnly)
            {
                vm.Add(await MapIntoAlbumVm(album, result.Id, result.ArtistName, settings));
            }
            return vm;
        }

        /// <summary>
        /// Returns the artist that produced the album
        /// </summary>
        /// <param name="foreignArtistId"></param>
        /// <returns></returns>
        public async Task<ArtistResult> GetAlbumArtist(string foreignArtistId)
        {
            var settings = await GetSettings();
            return await _lidarrApi.GetArtistByForeignId(foreignArtistId, settings.ApiKey, settings.FullUri);
        }

        public async Task<ArtistResult> GetArtist(int artistId)
        {
            var settings = await GetSettings();
            return await _lidarrApi.GetArtist(artistId, settings.ApiKey, settings.FullUri);
        }

        private async Task<SearchArtistViewModel> MapIntoArtistVm(ArtistLookup a, LidarrSettings settings)
        {
            var vm = new SearchArtistViewModel
            {
                ArtistName = a.artistName,
                ArtistType = a.artistType,
                Banner = a.images?.FirstOrDefault(x => string.Equals(x.coverType, "banner", StringComparison.OrdinalIgnoreCase))?.url,
                Logo = a.images?.FirstOrDefault(x => string.Equals(x.coverType, "logo", StringComparison.OrdinalIgnoreCase))?.url,
                CleanName = a.cleanName,
                Disambiguation = a.disambiguation,
                ForignArtistId = a.foreignArtistId,
                Links = a.links,
                Overview = a.overview,
            };

            var poster = a.images?.FirstOrDefault(x => string.Equals(x.coverType, "poster", StringComparison.OrdinalIgnoreCase));
            if (IsLidarrOnly(settings))
            {
                vm.Poster = LidarrImageHelper.GetImageUrl("artist", a.id, a.images, "poster")
                    ?? (LidarrImageHelper.TryGetRemoteImageUrl(a.remotePoster, out var remotePoster) ? remotePoster : null);
                vm.Banner = LidarrImageHelper.GetImageUrl("artist", a.id, a.images, "banner");
                vm.Logo = LidarrImageHelper.GetImageUrl("artist", a.id, a.images, "clearlogo", "logo");
            }
            else if (poster == null)
            {
                vm.Poster = a.remotePoster;
            }


            await Rules.StartSpecificRules(vm, SpecificRules.LidarrArtist, string.Empty);

            return vm;
        }


        // TODO
        private async Task<SearchAlbumViewModel> MapIntoAlbumVm(AlbumByForeignId a, LidarrSettings settings)
        {
            var vm = new SearchAlbumViewModel
            {
                ForeignAlbumId = a.foreignAlbumId,
                Monitored = a.monitored,
                Rating = a.ratings?.value ?? 0m,
                ReleaseDate = a.releaseDate,
                Title = a.title,
                Disk = a.images?.FirstOrDefault(x => string.Equals(x.coverType, "disc", StringComparison.OrdinalIgnoreCase))?.url?.ToHttpsUrl(),
                Genres = a.genres,
                AlbumType = a.albumType,
                ArtistName = a.artist?.artistName,
                ForeignArtistId = a.artist?.foreignArtistId,
            };
            if (IsLidarrOnly(settings))
            {
                var cover = LidarrImageHelper.GetAlbumCoverUrl(a.id, a.images);
                vm.Cover = cover;
                vm.Disk = cover;
            }
            else if (a.artistId > 0)
            {
                //TODO THEY HAVE FIXED THIS IN DEV
                // The JSON is different for some stupid reason
                // Need to lookup the artist now and all the images -.-"
                var artist = await _lidarrApi.GetArtist(a.artistId, settings.ApiKey, settings.FullUri);
                vm.ArtistName = artist.artistName;
                vm.ForeignArtistId = artist.foreignArtistId;
            }
            else
            {
                //vm.ForeignArtistId = a.artistId?.foreignArtistId;
                //vm.ArtistName = a.artist?.artistName;
            }

            if (!IsLidarrOnly(settings))
            {
                vm.Cover = a.images?.FirstOrDefault(x => string.Equals(x.coverType, "cover", StringComparison.OrdinalIgnoreCase))?.url?.ToHttpsUrl();
            }

            await Rules.StartSpecificRules(vm, SpecificRules.LidarrAlbum, string.Empty);

            await RunSearchRules(vm);

            return vm;
        }

        private async Task<SearchAlbumViewModel> MapIntoAlbumVm(AlbumLookup a, LidarrSettings settings)
        {
            var vm = new SearchAlbumViewModel
            {
                ForeignAlbumId = a.foreignAlbumId,
                Monitored = a.monitored,
                Rating = a.ratings?.value ?? 0m,
                ReleaseDate = a.releaseDate,
                Title = a.title,
                Disk = a.images?.FirstOrDefault(x => string.Equals(x.coverType, "disc", StringComparison.OrdinalIgnoreCase))?.url?.ToHttpsUrl(),
                AlbumType = a.albumType,
                Genres = a.genres
            };
            if (!IsLidarrOnly(settings) && a.artistId > 0)
            {
                //TODO THEY HAVE FIXED THIS IN DEV
                // The JSON is different for some stupid reason
                // Need to lookup the artist now and all the images -.-"
                var artist = await _lidarrApi.GetArtist(a.artistId, settings.ApiKey, settings.FullUri);
                vm.ArtistName = artist.artistName;
                vm.ForeignArtistId = artist.foreignArtistId;
            }
            else
            {
                vm.ForeignArtistId = a.artist?.foreignArtistId;
                vm.ArtistName = a.artist?.artistName;
            }

            if (IsLidarrOnly(settings))
            {
                var cover = LidarrImageHelper.GetAlbumCoverUrl(a.id ?? 0, a.images, a.remoteCover);
                vm.Cover = cover;
                vm.Disk = cover;
            }
            else
            {
                vm.Cover = a.images?.FirstOrDefault(x => string.Equals(x.coverType, "cover", StringComparison.OrdinalIgnoreCase))?.url?.ToHttpsUrl();
                if (vm.Cover.IsNullOrEmpty())
                {
                    vm.Cover = a.remoteCover;
                }
            }

            await Rules.StartSpecificRules(vm, SpecificRules.LidarrAlbum, string.Empty);

            await RunSearchRules(vm);

            return vm;
        }

        private async Task<SearchAlbumViewModel> MapIntoAlbumVm(Album a, string artistId, string artistName, LidarrSettings settings)
        {
            var fullAlbum = await _lidarrApi.GetAlbumByForeignId(a.Id, settings.ApiKey, settings.FullUri);
            var vm = new SearchAlbumViewModel
            {
                ForeignAlbumId = a.Id,
                Monitored = fullAlbum.monitored,
                Rating = fullAlbum.ratings?.value ?? 0m,
                ReleaseDate = fullAlbum.releaseDate,
                Title = a.Title,
                AlbumType = fullAlbum.albumType,
                Disk = fullAlbum.images?.FirstOrDefault(x => x.coverType.Equals("disc"))?.url,
                ForeignArtistId = artistId,
                ArtistName = artistName,
                Cover = fullAlbum.images?.FirstOrDefault(x => x.coverType.Equals("cover"))?.url
            };

            if (vm.Cover.IsNullOrEmpty())
            {
                vm.Cover = fullAlbum.remoteCover;
            }

            await Rules.StartSpecificRules(vm, SpecificRules.LidarrAlbum, string.Empty);

            await RunSearchRules(vm);

            return vm;
        }

        private static bool IsLidarrOnly(LidarrSettings settings)
        {
            return settings != null && settings.Enabled && settings.SearchForMusicUsingLidarr;
        }

        private LidarrSettings _settings;
        private async Task<LidarrSettings> GetSettings()
        {
            return _settings ?? (_settings = await _lidarrSettings.GetSettingsAsync());
        }
    }
}