using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Moq;
using NUnit.Framework;
using Ombi.Api.External.ExternalApis.Lidarr;
using Ombi.Api.External.ExternalApis.Lidarr.Models;
using Ombi.Api.External.ExternalApis.MusicBrainz;
using Ombi.Api.External.ExternalApis.TheMovieDb;
using Ombi.Api.External.ExternalApis.TheMovieDb.Models;
using Ombi.Core.Authentication;
using Ombi.Core.Engine.V2;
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
using Ombi.Test.Common;
using Ombi.TheMovieDbApi.Models;
using TheMovieDbMultiSearch = Ombi.Api.External.ExternalApis.TheMovieDb.Models.MultiSearch;

namespace Ombi.Core.Tests.Engine.V2
{
    [TestFixture]
    public class MultiSearchEngineTests
    {
        private Mock<IMovieDbApi> _movieDbApi;
        private Mock<ISettingsService<LidarrSettings>> _lidarrSettings;
        private Mock<IMusicBrainzApi> _musicApi;
        private Mock<ILidarrApi> _lidarrApi;
        private MultiSearchEngine _engine;

        [SetUp]
        public void Setup()
        {
            var user = new Mock<ICurrentUser>();
            user.Setup(x => x.GetUser()).ReturnsAsync((OmbiUser)null);
            var requestService = new Mock<IRequestServiceMain>();
            var ruleEval = new Mock<IRuleEvaluator>();
            var um = MockHelper.MockUserManager(new List<OmbiUser>());
            var cache = new Mock<ICacheService>();
            var ombiSettings = new Mock<ISettingsService<OmbiSettings>>();
            var sub = new Mock<IRepository<RequestSubscription>>();

            _movieDbApi = new Mock<IMovieDbApi>();
            _movieDbApi.Setup(x => x.MultiSearch(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(new TheMovieDbContainer<TheMovieDbMultiSearch> { results = new List<TheMovieDbMultiSearch>() });
            _lidarrSettings = new Mock<ISettingsService<LidarrSettings>>();
            _musicApi = new Mock<IMusicBrainzApi>();
            _lidarrApi = new Mock<ILidarrApi>();

            _engine = new MultiSearchEngine(user.Object, requestService.Object, ruleEval.Object, um.Object, cache.Object,
                ombiSettings.Object, sub.Object, _movieDbApi.Object, _lidarrSettings.Object, _musicApi.Object, _lidarrApi.Object);
        }

        private static MultiSearchFilter MusicOnlyFilter => new MultiSearchFilter { Music = true };

        [Test]
        public async Task MultiSearch_WhenSearchForMusicUsingLidarr_UsesUnifiedLidarrSearchOnly()
        {
            _lidarrSettings.Setup(x => x.GetSettingsAsync()).ReturnsAsync(new LidarrSettings
            {
                Enabled = true,
                SearchForMusicUsingLidarr = true,
                ApiKey = "key",
                Ip = "192.168.1.50",
                Port = 8686
            });

            _lidarrApi.Setup(x => x.Search("pearl jam", "key", It.IsAny<string>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(new List<LidarrSearchResult>
                {
                    new LidarrSearchResult
                    {
                        id = 1,
                        artist = new ArtistResult
                        {
                            id = 483,
                            foreignArtistId = "pj-mbid",
                            artistName = "Pearl Jam",
                            overview = "Band bio",
                            images = new[] { new Image { coverType = "poster", url = "/MediaCover/483/poster.jpg?lastWrite=99" } }
                        }
                    },
                    new LidarrSearchResult
                    {
                        id = 2,
                        album = new AlbumLookup
                        {
                            id = 4674,
                            foreignAlbumId = "ten-mbid",
                            title = "Ten",
                            overview = "Album overview",
                            artist = new Ombi.Api.External.ExternalApis.Lidarr.Models.Artist { foreignArtistId = "pj-mbid", artistName = "Pearl Jam" },
                            images = new[]
                            {
                                new Image { coverType = "cover", url = "/MediaCover/Albums/4674/cover.jpg?lastWrite=1" }
                            }
                        }
                    },
                    new LidarrSearchResult
                    {
                        id = 3,
                        album = new AlbumLookup
                        {
                            id = null,
                            foreignAlbumId = "non-lib-album",
                            title = "Non Library Album",
                            remoteCover = "https://images.lidarr.audio/cache/abc.jpg",
                            artist = new Ombi.Api.External.ExternalApis.Lidarr.Models.Artist { foreignArtistId = "other-artist-mbid" },
                            images = new[] { new Image { coverType = "cover", url = "/MediaCoverProxy/hash/front-500" } }
                        }
                    },
                    // Duplicate artist MBID should be de-duplicated
                    new LidarrSearchResult
                    {
                        id = 4,
                        artist = new ArtistResult { foreignArtistId = "pj-mbid", artistName = "Pearl Jam" }
                    }
                });

            var result = await _engine.MultiSearch("pearl jam", MusicOnlyFilter, CancellationToken.None);

            Assert.That(result, Has.Count.EqualTo(3));

            var artist = result.Single(x => x.MediaType == "Artist");
            Assert.That(artist.Id, Is.EqualTo("pj-mbid"));
            Assert.That(artist.Title, Is.EqualTo("Pearl Jam"));
            Assert.That(artist.Poster, Is.EqualTo("api/v2/search/lidarr/image/artist/483/poster.jpg"));
            Assert.That(artist.Overview, Is.EqualTo("Band bio"));

            var libAlbum = result.Single(x => x.Id == "ten-mbid");
            Assert.That(libAlbum.MediaType, Is.EqualTo("Album"));
            Assert.That(libAlbum.Poster, Is.EqualTo("api/v2/search/lidarr/image/album/4674/cover.jpg"));
            Assert.That(libAlbum.ArtistId, Is.EqualTo("pj-mbid"));

            var nonLibAlbum = result.Single(x => x.Id == "non-lib-album");
            Assert.That(nonLibAlbum.MediaType, Is.EqualTo("Album"));
            Assert.That(nonLibAlbum.Poster, Is.EqualTo("https://images.lidarr.audio/cache/abc.jpg"), "Should fall back to images.lidarr.audio when no local cover exists");
            Assert.That(nonLibAlbum.ArtistId, Is.EqualTo("other-artist-mbid"));

            _musicApi.Verify(x => x.SearchArtist(It.IsAny<string>()), Times.Never);
            _lidarrApi.Verify(x => x.ArtistLookup(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>()), Times.Never);
        }

        [Test]
        public async Task MultiSearch_WhenLidarrToggleDisabled_DoesNotCallLidarrSearch()
        {
            _lidarrSettings.Setup(x => x.GetSettingsAsync()).ReturnsAsync(new LidarrSettings
            {
                Enabled = true,
                SearchForMusicUsingLidarr = false
            });
            _musicApi.Setup(x => x.SearchArtist("radiohead"))
                .ReturnsAsync(new List<Hqub.MusicBrainz.API.Entities.Artist> { new Hqub.MusicBrainz.API.Entities.Artist { Id = "rh-mbid", Name = "Radiohead" } });

            var result = await _engine.MultiSearch("radiohead", MusicOnlyFilter, CancellationToken.None);

            Assert.That(result.Any(x => x.Id == "rh-mbid" && x.MediaType == "Artist"), Is.True);
            _lidarrApi.Verify(x => x.Search(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<CancellationToken>()), Times.Never);
        }

        [Test]
        public async Task MultiSearch_WhenLidarrDisabled_NeverCallsLidarrSearch()
        {
            _lidarrSettings.Setup(x => x.GetSettingsAsync()).ReturnsAsync(new LidarrSettings
            {
                Enabled = false,
                SearchForMusicUsingLidarr = true
            });
            _musicApi.Setup(x => x.SearchArtist(It.IsAny<string>()))
                .ReturnsAsync(new List<Hqub.MusicBrainz.API.Entities.Artist>());

            var result = await _engine.MultiSearch("radiohead", MusicOnlyFilter, CancellationToken.None);

            Assert.That(result, Is.Empty);
            _lidarrApi.Verify(x => x.Search(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<CancellationToken>()), Times.Never);
        }
    }
}
