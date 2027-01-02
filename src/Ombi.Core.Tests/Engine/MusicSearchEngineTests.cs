using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AutoMapper;
using Microsoft.Extensions.Logging;
using Moq;
using NUnit.Framework;
using Ombi.Api.External.ExternalApis.Lidarr;
using Ombi.Api.External.ExternalApis.Lidarr.Models;
using Ombi.Core.Authentication;
using Ombi.Core.Engine;
using Ombi.Core.Helpers;
using Ombi.Core.Models.Requests;
using Ombi.Helpers;
using Ombi.Core.Rule.Interfaces;
using Ombi.Core.Rule;
using Ombi.Core.Settings;
using Ombi.Settings.Settings.Models;
using Ombi.Settings.Settings.Models.External;
using Ombi.Store.Entities;
using Ombi.Store.Repository;
using Ombi.Test.Common;

namespace Ombi.Core.Tests.Engine
{
    [TestFixture]
    public class MusicSearchEngineTests
    {
        private Mock<ILidarrApi> _lidarrApi;
        private MusicSearchEngine _engine;

        [SetUp]
        public void Setup()
        {
            _lidarrApi = new Mock<ILidarrApi>();
            var lidarrSettings = new Mock<ISettingsService<LidarrSettings>>();
            lidarrSettings.Setup(x => x.GetSettingsAsync()).ReturnsAsync(new LidarrSettings
            {
                Enabled = true,
                SearchForMusicUsingLidarr = true,
                ApiKey = "key",
                Ip = "lidarr.local",
                Port = 8686
            });

            var ruleEval = new Mock<IRuleEvaluator>();
            ruleEval.Setup(x => x.StartSpecificRules(It.IsAny<object>(), It.IsAny<SpecificRules>(), It.IsAny<string>()))
                .ReturnsAsync(new RuleResult { Success = true });
            ruleEval.Setup(x => x.StartSearchRules(It.IsAny<Ombi.Core.Models.Search.SearchViewModel>()))
                .ReturnsAsync(new List<RuleResult>());

            var ombiSettings = new Mock<ISettingsService<OmbiSettings>>();
            ombiSettings.Setup(x => x.GetSettingsAsync()).ReturnsAsync(new OmbiSettings());

            _engine = new MusicSearchEngine(
                new Mock<ICurrentUser>().Object,
                new Mock<IRequestServiceMain>().Object,
                _lidarrApi.Object,
                new Mock<IMapper>().Object,
                new Mock<ILogger<MusicSearchEngine>>().Object,
                ruleEval.Object,
                MockHelper.MockUserManager(new List<OmbiUser>()).Object,
                new Mock<ICacheService>().Object,
                ombiSettings.Object,
                new Mock<IRepository<RequestSubscription>>().Object,
                lidarrSettings.Object);
        }

        [Test]
        public async Task GetArtistAlbums_LidarrOnly_LibraryArtist_NeverCallsApiLidarrAudio()
        {
            const string mbid = "83b9cbe7-9857-49e2-ab8e-b57b01038103";
            _lidarrApi.Setup(x => x.GetArtistByForeignId(mbid, It.IsAny<string>(), It.IsAny<string>(), default))
                .ReturnsAsync(new ArtistResult { id = 483, foreignArtistId = mbid, artistName = "Pearl Jam" });

            _lidarrApi.Setup(x => x.GetAllAlbumsByArtistId(483, It.IsAny<string>(), It.IsAny<string>()))
                .ReturnsAsync(new List<AlbumResponse>
                {
                    new AlbumResponse
                    {
                        id = 4674, title = "Ten", foreignAlbumId = "ten-mbid", albumType = "Album",
                        images = new[] { new Image { coverType = "cover", url = "/MediaCover/Albums/4674/cover.jpg" } }
                    },
                    new AlbumResponse
                    {
                        id = 0, title = "Non-library Album", foreignAlbumId = "other-mbid", albumType = "Album",
                        images = new[] { new Image { coverType = "cover", url = "/MediaCoverProxy/abc/cover.jpg" } }
                    },
                    new AlbumResponse
                    {
                        id = 5000, title = "A Single", foreignAlbumId = "single-mbid", albumType = "Single"
                    }
                });

            var albums = (await _engine.GetArtistAlbums(mbid)).ToList();

            Assert.That(albums.Count, Is.EqualTo(2));
            Assert.That(albums.First(x => x.ForeignAlbumId == "ten-mbid").Cover, Is.EqualTo("api/v2/search/lidarr/image/album/4674/cover.jpg"));
            Assert.That(albums.First(x => x.ForeignAlbumId == "other-mbid").Cover, Is.Null);
            Assert.That(albums.All(x => x.Cover == null || x.Cover.StartsWith("api/v2/search/lidarr/image/")), Is.True);

            _lidarrApi.Verify(x => x.GetAlbumsByArtist(It.IsAny<string>()), Times.Never);
            _lidarrApi.Verify(x => x.AlbumLookup(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>()), Times.Never);
        }

        [Test]
        public async Task GetArtistAlbums_LidarrOnly_NonLibraryArtist_FiltersByForeignArtistIdAndNeverCallsApiLidarrAudio()
        {
            const string tsMbid = "20244d07-534f-4eff-b4d4-930878889970";
            _lidarrApi.Setup(x => x.GetArtistByForeignId(tsMbid, It.IsAny<string>(), It.IsAny<string>(), default))
                .ReturnsAsync(new ArtistResult { id = 0, foreignArtistId = tsMbid, artistName = "Taylor Swift" });

            _lidarrApi.Setup(x => x.AlbumLookup("Taylor Swift", It.IsAny<string>(), It.IsAny<string>()))
                .ReturnsAsync(new List<AlbumLookup>
                {
                    new AlbumLookup
                    {
                        id = 0, title = "1989", foreignAlbumId = "ts-1989", albumType = "Album",
                        remoteCover = "https://coverartarchive.org/release/123/front.jpg",
                        artist = new Artist { foreignArtistId = tsMbid, artistName = "Taylor Swift" },
                        images = new[] { new Image { coverType = "cover", url = "/MediaCoverProxy/xyz/cover.jpg" } }
                    },
                    new AlbumLookup
                    {
                        id = 0, title = "Some Other Artist Album", foreignAlbumId = "other-1", albumType = "Album",
                        artist = new Artist { foreignArtistId = "different-artist", artistName = "Taylor Swift Tribute" }
                    }
                });

            var albums = (await _engine.GetArtistAlbums(tsMbid)).ToList();

            Assert.That(albums.Count, Is.EqualTo(1));
            Assert.That(albums[0].ForeignAlbumId, Is.EqualTo("ts-1989"));
            Assert.That(albums[0].Cover, Is.Null);
            Assert.That(albums[0].ArtistName, Is.EqualTo("Taylor Swift"));
            Assert.That(albums[0].ForeignArtistId, Is.EqualTo(tsMbid));

            _lidarrApi.Verify(x => x.GetAlbumsByArtist(It.IsAny<string>()), Times.Never);
            _lidarrApi.Verify(x => x.GetAllAlbumsByArtistId(It.IsAny<int>(), It.IsAny<string>(), It.IsAny<string>()), Times.Never);
        }

        [Test]
        public async Task GetArtistAlbums_LidarrOnly_UnknownArtist_ReturnsEmptyWithoutAlbumLookup()
        {
            const string mbid = "00000000-0000-0000-0000-000000000000";
            _lidarrApi.Setup(x => x.GetArtistByForeignId(mbid, It.IsAny<string>(), It.IsAny<string>(), default))
                .ReturnsAsync((ArtistResult)null);

            var albums = (await _engine.GetArtistAlbums(mbid)).ToList();

            Assert.That(albums, Is.Empty);
            _lidarrApi.Verify(x => x.GetAlbumsByArtist(It.IsAny<string>()), Times.Never);
            _lidarrApi.Verify(x => x.AlbumLookup(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>()), Times.Never);
        }

        [Test]
        public async Task GetAlbumInformation_LidarrOnly_NonLibraryAlbum_UsesLookupAndDoesNotReturnRemoteCover()
        {
            const string albumMbid = "ba1d0c2a-bb07-38bc-835c-a880f76f1309";
            _lidarrApi.Setup(x => x.GetAlbumByForeignId(albumMbid, It.IsAny<string>(), It.IsAny<string>()))
                .ReturnsAsync(new AlbumLookup
                {
                    id = 0,
                    title = "Taylor Swift",
                    foreignAlbumId = albumMbid,
                    albumType = "Album",
                    artistId = 12345,
                    artist = new Artist { artistName = "Taylor Swift", foreignArtistId = "20244d07-534f-4eff-b4d4-930878889970" },
                    remoteCover = "https://coverartarchive.org/release/xyz/front.jpg",
                    images = new[] { new Image { coverType = "cover", url = "/MediaCoverProxy/xyz/cover.jpg" } }
                });

            var vm = await _engine.GetAlbumInformation(albumMbid);

            Assert.That(vm, Is.Not.Null);
            Assert.That(vm.Cover, Is.Null);
            Assert.That(vm.Disk, Is.Null);
            Assert.That(vm.ArtistName, Is.EqualTo("Taylor Swift"));
            Assert.That(vm.ForeignArtistId, Is.EqualTo("20244d07-534f-4eff-b4d4-930878889970"));
            _lidarrApi.Verify(x => x.AlbumInformation(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>()), Times.Never);
            _lidarrApi.Verify(x => x.GetArtist(It.IsAny<int>(), It.IsAny<string>(), It.IsAny<string>()), Times.Never);
        }

        [Test]
        public async Task GetAlbumInformation_LidarrOnly_LibraryAlbum_UsesProxyCover()
        {
            const string albumMbid = "cea5d18a-1924-3cda-bebc-38933834b25d";
            _lidarrApi.Setup(x => x.GetAlbumByForeignId(albumMbid, It.IsAny<string>(), It.IsAny<string>()))
                .ReturnsAsync(new AlbumLookup
                {
                    id = 4674,
                    title = "Ten",
                    foreignAlbumId = albumMbid,
                    albumType = "Album",
                    artistId = 483,
                    artist = new Artist { artistName = "Pearl Jam", foreignArtistId = "83b9cbe7-9857-49e2-ab8e-b57b01038103", id = 483 },
                    remoteCover = "https://coverartarchive.org/release/abc/front.jpg",
                    images = new[] { new Image { coverType = "cover", url = "/MediaCover/Albums/4674/cover.jpg" } }
                });

            var vm = await _engine.GetAlbumInformation(albumMbid);

            Assert.That(vm, Is.Not.Null);
            Assert.That(vm.Cover, Is.EqualTo("api/v2/search/lidarr/image/album/4674/cover.jpg"));
            Assert.That(vm.Disk, Is.EqualTo(vm.Cover));
            Assert.That(vm.ArtistName, Is.EqualTo("Pearl Jam"));
            _lidarrApi.Verify(x => x.AlbumInformation(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>()), Times.Never);
        }
    }
}
