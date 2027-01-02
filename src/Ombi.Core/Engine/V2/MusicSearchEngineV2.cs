using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Security.Principal;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using Ombi.Api.External.ExternalApis.Lidarr;
using Ombi.Api.External.ExternalApis.Lidarr.Models;
using Ombi.Api.External.ExternalApis.MusicBrainz;
using Ombi.Core.Authentication;
using Ombi.Core.Engine.Interfaces;
using Ombi.Core.Helpers;
using Ombi.Core.Models.Requests;
using Ombi.Core.Models.Search.V2.Music;
using Ombi.Core.Rule.Interfaces;
using Ombi.Core.Settings;
using Ombi.Helpers;
using Ombi.Settings.Settings.Models;
using Ombi.Settings.Settings.Models.External;
using Ombi.Store.Entities;
using Ombi.Store.Repository;
using Artist = Hqub.MusicBrainz.API.Entities.Artist;
using ReleaseGroup = Ombi.Core.Models.Search.V2.Music.ReleaseGroup;

namespace Ombi.Core.Engine.V2
{
    public class MusicSearchEngineV2 : BaseMediaEngine, IMusicSearchEngineV2
    {
        private const string ArtistEntityType = "artist";
        private readonly IMusicBrainzApi _musicBrainzApi;
        private readonly ISettingsService<LidarrSettings> _lidarrSettings;
        private readonly ILidarrApi _lidarrApi;
        private readonly ILogger<MusicSearchEngineV2> _logger;

        public MusicSearchEngineV2(ICurrentUser identity, IRequestServiceMain requestService, IRuleEvaluator rules,
            OmbiUserManager um, ICacheService cache, ISettingsService<OmbiSettings> ombiSettings,
            IRepository<RequestSubscription> sub, IMusicBrainzApi musicBrainzApi, ISettingsService<LidarrSettings> lidarrSettings,
            ILidarrApi lidarrApi, ILogger<MusicSearchEngineV2> logger = null)
            : base(identity, requestService, rules, um, cache, ombiSettings, sub)
        {
            _musicBrainzApi = musicBrainzApi;
            _lidarrSettings = lidarrSettings;
            _lidarrApi = lidarrApi;
            _logger = logger;
        }

        public async Task<ReleaseGroup> GetAlbum(string albumId)
        {
            var lidarrSettings = await GetLidarrSettings();
            if (IsLidarrOnlySearch(lidarrSettings))
            {
                var lidarrAlbum = await _lidarrApi.GetAlbumByForeignId(albumId, lidarrSettings.ApiKey, lidarrSettings.FullUri);
                if (lidarrAlbum == null)
                {
                    return null;
                }

                var lidarrRelease = new ReleaseGroup
                {
                    ReleaseType = lidarrAlbum.albumType,
                    Id = lidarrAlbum.foreignAlbumId,
                    Title = lidarrAlbum.title,
                    ReleaseDate = FormatReleaseDate(lidarrAlbum.releaseDate),
                    Image = LidarrImageHelper.GetAlbumCoverUrl(lidarrAlbum.id ?? 0, lidarrAlbum.images, lidarrAlbum.remoteCover),
                    Monitored = lidarrAlbum.monitored
                };

                if (string.IsNullOrEmpty(lidarrRelease.Image))
                {
                    try
                    {
                        var caaArt = await GetCoverArtArchiveReleaseGroupArt(albumId, CancellationToken.None);
                        lidarrRelease.Image = caaArt?.Image;
                    }
                    catch (Exception ex)
                    {
                        _logger?.LogWarning(ex, "Unable to retrieve Cover Art Archive image for album");
                    }
                }

                await RunSearchRules(lidarrRelease);
                return lidarrRelease;
            }

            var g = await _musicBrainzApi.GetAlbumInformation(albumId);
            var release = new ReleaseGroup
            {
                ReleaseType = g.ReleaseGroup.PrimaryType,
                Id = g.Id,
                Title = g.Title,
                ReleaseDate = g.ReleaseGroup.FirstReleaseDate,
            };

            await RunSearchRules(release);
            return release;
        }

        public async Task<ArtistInformation> GetArtistInformation(string artistId)
        {
            var lidarrSettings = await GetLidarrSettings();
            if (IsLidarrOnlySearch(lidarrSettings))
            {
                return await GetLidarrOnlyArtistInformation(artistId, lidarrSettings);
            }

            var artist = await _musicBrainzApi.GetArtistInformation(artistId);
            Task<ArtistResult> lidarrArtistTask = null;
            if (lidarrSettings.Enabled)
            {
                lidarrArtistTask = _lidarrApi.GetArtistByForeignId(artistId, lidarrSettings.ApiKey, lidarrSettings.FullUri);
            }

            var info = new ArtistInformation
            {
                Id = artistId,
                Name = artist.Name,
                Country = artist.Country,
                Region = artist.Area?.Name,
                Type = artist.Type,
                StartYear = artist.LifeSpan?.Begin ?? "",
                EndYear = artist.LifeSpan?.End ?? "",
                Disambiguation = artist.Disambiguation,
                ReleaseGroups = new List<ReleaseGroup>(),
                Members = new List<BandMember>()
            };

            foreach (var g in artist.ReleaseGroups)
            {
                var release = new ReleaseGroup
                {
                    ReleaseType = g.PrimaryType,
                    Id = g.Id,
                    Title = g.Title,
                    ReleaseDate = g.FirstReleaseDate,
                };

                await RunSearchRules(release);
                info.ReleaseGroups.Add(release);
            }

            info.Links = GetLinksForArtist(artist);
            info.Members = GetBandMembers(artist);

            if (lidarrArtistTask != null)
            {
                try
                {
                    var artistResult = await lidarrArtistTask;
                    if (artistResult != null)
                    {
                        info.Banner = artistResult.images?.FirstOrDefault(x => string.Equals(x.coverType, "banner", StringComparison.InvariantCultureIgnoreCase))?.url.ToHttpsUrl();
                        info.Logo = artistResult.images?.FirstOrDefault(x => string.Equals(x.coverType, "logo", StringComparison.InvariantCultureIgnoreCase))?.url.ToHttpsUrl();
                        info.Poster = artistResult.images?.FirstOrDefault(x => string.Equals(x.coverType, "poster", StringComparison.InvariantCultureIgnoreCase))?.url.ToHttpsUrl();
                        info.FanArt = artistResult.images?.FirstOrDefault(x => string.Equals(x.coverType, "fanart", StringComparison.InvariantCultureIgnoreCase))?.url.ToHttpsUrl();
                        info.Overview = artistResult.overview;
                    }
                }
                catch (JsonSerializationException)
                {
                    // swallow, Lidarr probably doesn't have this artist
                }
            }

            return info;
        }

        public async Task<AlbumArt> GetReleaseGroupArt(string musicBrainzId, CancellationToken token)
        {
            var lidarrSettings = await GetLidarrSettings();
            if (IsLidarrOnlySearch(lidarrSettings))
            {
                var lidarrArt = await GetLidarrReleaseGroupArt(musicBrainzId, lidarrSettings);
                if (!string.IsNullOrEmpty(lidarrArt?.Image))
                {
                    return lidarrArt;
                }
                // Fall back to Cover Art Archive when Lidarr has no local/remote cover.
            }

            return await GetCoverArtArchiveReleaseGroupArt(musicBrainzId, token);
        }

        private async Task<AlbumArt> GetCoverArtArchiveReleaseGroupArt(string musicBrainzId, CancellationToken token)
        {
            var art = await _musicBrainzApi.GetCoverArtForReleaseGroup(musicBrainzId, token);
            if (art?.images == null)
            {
                return new AlbumArt();
            }

            foreach (var cover in art.images)
            {
                var small = cover?.thumbnails?.small;
                if (small.HasValue())
                {
                    return new AlbumArt(small.ToHttpsUrl());
                }

                var large = cover?.thumbnails?.large;
                if (large.HasValue())
                {
                    return new AlbumArt(large.ToHttpsUrl());
                }
            }

            return new AlbumArt();
        }

        private async Task<AlbumArt> GetLidarrReleaseGroupArt(string musicBrainzId, LidarrSettings lidarrSettings)
        {
            try
            {
                var albumInfo = await _lidarrApi.AlbumInformation(musicBrainzId, lidarrSettings.ApiKey, lidarrSettings.FullUri);
                var coverUrl = albumInfo?.id > 0
                    ? LidarrImageHelper.GetAlbumCoverUrl(albumInfo.id, albumInfo.images)
                    : null;
                if (!string.IsNullOrEmpty(coverUrl))
                {
                    return new AlbumArt(coverUrl);
                }
            }
            catch (Exception ex)
            {
                _logger?.LogWarning(ex, "Unable to retrieve Lidarr cover for album");
            }

            return new AlbumArt();
        }

        public async Task<ArtistInformation> GetArtistInformationByRequestId(int requestId)
        {
            var request = await RequestService.MusicRequestRepository.Find(requestId);
            return await GetArtistInformation(request.ForeignArtistId);
        }

        private static bool IsLidarrOnlySearch(LidarrSettings settings)
        {
            return settings != null && settings.Enabled && settings.SearchForMusicUsingLidarr;
        }

        private async Task<ArtistInformation> GetLidarrOnlyArtistInformation(string artistId, LidarrSettings lidarrSettings)
        {
            var info = new ArtistInformation
            {
                Id = artistId,
                StartYear = "",
                EndYear = null,
                ReleaseGroups = new List<ReleaseGroup>(),
                Members = new List<BandMember>(),
                Links = new ArtistLinks()
            };

            ArtistResult artistResult = null;
            try
            {
                artistResult = await _lidarrApi.GetArtistByForeignId(artistId, lidarrSettings.ApiKey, lidarrSettings.FullUri);
            }
            catch (Exception ex)
            {
                _logger?.LogWarning(ex, "Unable to retrieve artist from Lidarr");
            }

            if (artistResult == null)
            {
                return info;
            }

            info.Name = artistResult.artistName;
            info.Type = artistResult.artistType;
            info.Disambiguation = artistResult.disambiguation;
            info.Overview = artistResult.overview;
            info.Banner = LidarrImageHelper.GetImageUrl(ArtistEntityType, artistResult.id, artistResult.images, "banner");
            info.Logo = LidarrImageHelper.GetImageUrl(ArtistEntityType, artistResult.id, artistResult.images, "clearlogo", "logo");
            info.Poster = LidarrImageHelper.GetImageUrl(ArtistEntityType, artistResult.id, artistResult.images, "poster");
            info.FanArt = LidarrImageHelper.GetImageUrl(ArtistEntityType, artistResult.id, artistResult.images, "fanart");
            info.Links = GetLidarrLinks(artistResult.links);
            info.ReleaseGroups = await GetLidarrDiscography(artistId, artistResult, lidarrSettings);

            return info;
        }

        private async Task<List<ReleaseGroup>> GetLidarrDiscography(string artistId, ArtistResult lidarrArtist, LidarrSettings lidarrSettings)
        {
            var releases = new List<ReleaseGroup>();
            var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

            try
            {
                if (lidarrArtist.id > 0)
                {
                    await AddLibraryDiscography(releases, seen, lidarrArtist.id, lidarrSettings);
                }
                else
                {
                    await AddNonLibraryDiscography(releases, seen, artistId, lidarrArtist.artistName, lidarrSettings);
                }
            }
            catch (Exception ex)
            {
                _logger?.LogWarning(ex, "Unable to retrieve discography for artist from Lidarr");
            }

            foreach (var release in releases)
            {
                await RunSearchRules(release);
            }

            return releases;
        }

        private async Task AddLibraryDiscography(List<ReleaseGroup> releases, HashSet<string> seen, int artistId, LidarrSettings lidarrSettings)
        {
            var albums = await _lidarrApi.GetAllAlbumsByArtistId(artistId, lidarrSettings.ApiKey, lidarrSettings.FullUri);
            foreach (var album in albums ?? new List<AlbumResponse>())
            {
                if (album == null || string.IsNullOrEmpty(album.foreignAlbumId) || !seen.Add(album.foreignAlbumId))
                {
                    continue;
                }

                releases.Add(MapLibraryAlbum(album));
            }
        }

        private static ReleaseGroup MapLibraryAlbum(AlbumResponse album)
        {
            return new ReleaseGroup
            {
                Id = album.foreignAlbumId,
                Title = album.title,
                ReleaseType = album.albumType,
                ReleaseDate = FormatReleaseDate(album.releaseDate),
                Image = LidarrImageHelper.GetAlbumCoverUrl(album.id, album.images),
                Monitored = album.monitored,
                PercentOfTracks = album.statistics?.percentOfTracks ?? 0m
            };
        }

        private async Task AddNonLibraryDiscography(List<ReleaseGroup> releases, HashSet<string> seen, string artistId, string artistName, LidarrSettings lidarrSettings)
        {
            // Artist is not in Lidarr's library. Lidarr does not expose a full non-library
            // discography endpoint, so do a best-effort lookup by artist name via Lidarr only.
            var candidates = await GetNonLibraryAlbumCandidates(artistName, lidarrSettings);
            foreach (var album in candidates
                .Where(x => !string.IsNullOrEmpty(x.foreignAlbumId)
                            && x.artist != null
                            && string.Equals(x.artist.foreignArtistId, artistId, StringComparison.OrdinalIgnoreCase))
                .OrderByDescending(x => x.releaseDate))
            {
                if (!seen.Add(album.foreignAlbumId))
                {
                    continue;
                }

                releases.Add(MapLookupAlbum(album));
            }
        }

        private async Task<List<AlbumLookup>> GetNonLibraryAlbumCandidates(string artistName, LidarrSettings lidarrSettings)
        {
            var candidates = new List<AlbumLookup>();
            await AddAlbumLookupCandidates(candidates, artistName, lidarrSettings);
            await AddSearchAlbumCandidates(candidates, artistName, lidarrSettings);
            return candidates;
        }

        private async Task AddAlbumLookupCandidates(List<AlbumLookup> candidates, string artistName, LidarrSettings lidarrSettings)
        {
            try
            {
                var lookedUp = await _lidarrApi.AlbumLookup(artistName, lidarrSettings.ApiKey, lidarrSettings.FullUri);
                if (lookedUp != null)
                {
                    candidates.AddRange(lookedUp.Where(x => x != null));
                }
            }
            catch (Exception ex)
            {
                _logger?.LogDebug(ex, "Lidarr album lookup failed for artist");
            }
        }

        private async Task AddSearchAlbumCandidates(List<AlbumLookup> candidates, string artistName, LidarrSettings lidarrSettings)
        {
            try
            {
                var searchResults = await _lidarrApi.Search(artistName, lidarrSettings.ApiKey, lidarrSettings.FullUri);
                if (searchResults != null)
                {
                    candidates.AddRange(searchResults.Where(x => x?.album != null).Select(x => x.album));
                }
            }
            catch (Exception ex)
            {
                _logger?.LogDebug(ex, "Lidarr unified search failed for artist");
            }
        }

        private static ReleaseGroup MapLookupAlbum(AlbumLookup album)
        {
            return new ReleaseGroup
            {
                Id = album.foreignAlbumId,
                Title = album.title,
                ReleaseType = album.albumType,
                ReleaseDate = FormatReleaseDate(album.releaseDate),
                Image = LidarrImageHelper.GetAlbumCoverUrl(album.id ?? 0, album.images, album.remoteCover),
                Monitored = album.monitored
            };
        }

        private static string FormatReleaseDate(DateTime releaseDate)
        {
            return releaseDate != default
                ? releaseDate.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture)
                : null;
        }

        private static ArtistLinks GetLidarrLinks(Link[] links)
        {
            var artistLinks = new ArtistLinks();
            if (links == null)
            {
                return artistLinks;
            }

            foreach (var link in links)
            {
                if (link == null || string.IsNullOrEmpty(link.url))
                {
                    continue;
                }

                switch (link.name?.ToLowerInvariant())
                {
                    case "allmusic":
                        artistLinks.AllMusic = link.url.ToHttpsUrl();
                        break;
                    case "bbc":
                    case "bbcmusic":
                        artistLinks.BbcMusic = link.url.ToHttpsUrl();
                        break;
                    case "discogs":
                        artistLinks.Discogs = link.url.ToHttpsUrl();
                        break;
                    case "facebook":
                        artistLinks.Facebook = link.url.ToHttpsUrl();
                        break;
                    case "google":
                        artistLinks.Google = link.url.ToHttpsUrl();
                        break;
                    case "homepage":
                        artistLinks.HomePage = link.url.ToHttpsUrl();
                        break;
                    case "imdb":
                        artistLinks.Imdb = link.url.ToHttpsUrl();
                        break;
                    case "instagram":
                        artistLinks.Instagram = link.url.ToHttpsUrl();
                        break;
                    case "last":
                    case "lastfm":
                        artistLinks.LastFm = link.url.ToHttpsUrl();
                        break;
                    case "myspace":
                        artistLinks.MySpace = link.url.ToHttpsUrl();
                        break;
                    case "deezer":
                        artistLinks.Deezer = link.url.ToHttpsUrl();
                        break;
                    case "apple":
                        artistLinks.Apple = link.url.ToHttpsUrl();
                        break;
                    case "spotify":
                        artistLinks.Spotify = link.url.ToHttpsUrl();
                        break;
                    case "twitter":
                        artistLinks.Twitter = link.url.ToHttpsUrl();
                        break;
                    case "vk":
                        artistLinks.Vk = link.url.ToHttpsUrl();
                        break;
                    case "youtube":
                        artistLinks.YouTube = link.url.ToHttpsUrl();
                        break;
                }
            }

            return artistLinks;
        }

        private List<BandMember> GetBandMembers(Artist artist)
        {
            var members = new List<BandMember>();
            var membersOfBand = artist.Relations.Where(x => x.TypeId == RelationLinks.BandMember);
            foreach (var member in membersOfBand)
            {
                members.Add(new BandMember
                {
                    Name = member.Artist?.Name,
                    Attributes = member.Attributes,
                    IsCurrentMember = member.Ended == null,
                    End = member.End,
                    Start = member.Begin
                });
            }

            return members;
        }

        private ArtistLinks GetLinksForArtist(Artist artist)
        {
            var links = new ArtistLinks();
            foreach (var relation in artist.Relations)
            {
                switch (relation.TypeId)
                {
                    case RelationLinks.AllMusic:
                        links.AllMusic = relation.Url?.Resource.ToHttpsUrl();
                        break;
                    case RelationLinks.BbcMusic:
                        links.BbcMusic = relation.Url?.Resource.ToHttpsUrl();
                        break;
                    case RelationLinks.Discogs:
                        links.Discogs = relation.Url?.Resource.ToHttpsUrl();
                        break;
                    case RelationLinks.Homepage:
                        links.HomePage = relation.Url?.Resource.ToHttpsUrl();
                        break;
                    case RelationLinks.Imdb:
                        links.Imdb = relation.Url?.Resource.ToHttpsUrl();
                        break;
                    case RelationLinks.LastFm:
                        links.LastFm = relation.Url?.Resource.ToHttpsUrl();
                        break;
                    case RelationLinks.MySpace:
                        links.MySpace = relation.Url?.Resource.ToHttpsUrl();
                        break;
                    case RelationLinks.OnlineCommunity:
                        links.OnlineCommunity = relation.Url?.Resource.ToHttpsUrl();
                        break;
                    case RelationLinks.SocialNetwork:
                        if ((relation.Url?.Resource ?? string.Empty).Contains("twitter", CompareOptions.IgnoreCase))
                        {
                            links.Twitter = relation.Url?.Resource.ToHttpsUrl();
                        }
                        if ((relation.Url?.Resource ?? string.Empty).Contains("facebook", CompareOptions.IgnoreCase))
                        {
                            links.Facebook = relation.Url?.Resource.ToHttpsUrl();
                        }
                        if ((relation.Url?.Resource ?? string.Empty).Contains("instagram", CompareOptions.IgnoreCase))
                        {
                            links.Instagram = relation.Url?.Resource.ToHttpsUrl();
                        }
                        if ((relation.Url?.Resource ?? string.Empty).Contains("vk", CompareOptions.IgnoreCase))
                        {
                            links.Vk = relation.Url?.Resource.ToHttpsUrl();
                        }
                        break;
                    case RelationLinks.Streams:
                        if ((relation.Url?.Resource ?? string.Empty).Contains("spotify", CompareOptions.IgnoreCase))
                        {
                            links.Spotify = relation.Url?.Resource.ToHttpsUrl();
                        }
                        if ((relation.Url?.Resource ?? string.Empty).Contains("deezer", CompareOptions.IgnoreCase))
                        {
                            links.Deezer = relation.Url?.Resource.ToHttpsUrl();
                        }

                        break;
                    case RelationLinks.YouTube:
                        links.YouTube = relation.Url?.Resource.ToHttpsUrl();
                        break;
                    case RelationLinks.Download:
                        if ((relation.Url?.Resource ?? string.Empty).Contains("google", CompareOptions.IgnoreCase))
                        {
                            links.Google = relation.Url?.Resource.ToHttpsUrl();
                        }
                        if ((relation.Url?.Resource ?? string.Empty).Contains("apple", CompareOptions.IgnoreCase))
                        {
                            links.Apple = relation.Url?.Resource.ToHttpsUrl();
                        }

                        break;
                }
            }

            return links;
        }

        private LidarrSettings __lidarrSettings;
        private async Task<LidarrSettings> GetLidarrSettings()
        {
            return __lidarrSettings ?? (__lidarrSettings = await _lidarrSettings.GetSettingsAsync());
        }
    }
}
