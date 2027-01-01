using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using Moq;
using NUnit.Framework;
using Ombi.Api.External.ExternalApis.Lidarr;
using Ombi.Api.External.ExternalApis.Lidarr.Models;
using Ombi.Core.Authentication;
using Ombi.Core.Engine;
using Ombi.Core.Helpers;
using Ombi.Core.Models.Requests;
using Ombi.Core.Rule;
using Ombi.Core.Rule.Interfaces;
using Ombi.Core.Senders;
using Ombi.Core.Settings;
using Ombi.Helpers;
using Ombi.Notifications.Models;
using Ombi.Settings.Settings.Models;
using Ombi.Settings.Settings.Models.External;
using Ombi.Store.Entities;
using Ombi.Store.Entities.Requests;
using Ombi.Store.Repository;
using Ombi.Store.Repository.Requests;
using Ombi.Test.Common;

namespace Ombi.Core.Tests.Engine
{
    [TestFixture]
    public class MusicRequestEngineTests
    {
        private Mock<ILidarrApi> _lidarrApi;
        private Mock<IMusicRequestRepository> _musicRepo;
        private MusicRequestEngine _engine;

        private const string ApiKey = "test-lidarr-key";
        private const string BaseUrl = "http://lidarr.local:8686";

        [SetUp]
        public void Setup()
        {
            var user = new OmbiUser { Id = "user-1", UserName = "admin" };
            var currentUser = new Mock<ICurrentUser>();
            currentUser.Setup(x => x.GetUser()).ReturnsAsync(user);
            currentUser.Setup(x => x.Username).Returns("admin");

            _musicRepo = new Mock<IMusicRequestRepository>();
            var requestService = new Mock<IRequestServiceMain>();
            requestService.Setup(x => x.MusicRequestRepository).Returns(_musicRepo.Object);

            _lidarrApi = new Mock<ILidarrApi>();
            var lidarrSettings = new Mock<ISettingsService<LidarrSettings>>();
            lidarrSettings.Setup(x => x.GetSettingsAsync()).ReturnsAsync(new LidarrSettings
            {
                Enabled = true,
                SearchForMusicUsingLidarr = true,
                ApiKey = ApiKey,
                Ip = "lidarr.local",
                Port = 8686,
            });

            var ruleEval = new Mock<IRuleEvaluator>();
            ruleEval.Setup(x => x.StartRequestRules(It.IsAny<BaseRequest>()))
                .ReturnsAsync(new List<RuleResult>());
            ruleEval.Setup(x => x.StartSpecificRules(It.IsAny<object>(), It.IsAny<SpecificRules>(), It.IsAny<string>()))
                .ReturnsAsync(new RuleResult { Success = false });

            var requestLog = new Mock<IRepository<RequestLog>>();
            var ombiSettings = new Mock<ISettingsService<OmbiSettings>>();
            ombiSettings.Setup(x => x.GetSettingsAsync()).ReturnsAsync(new OmbiSettings());
            var userManager = MockHelper.MockUserManager(new List<OmbiUser> { user });

            _engine = new MusicRequestEngine(
                requestService.Object,
                currentUser.Object,
                new Mock<INotificationHelper>().Object,
                ruleEval.Object,
                new Mock<ILogger<MusicRequestEngine>>().Object,
                userManager.Object,
                requestLog.Object,
                new Mock<ICacheService>().Object,
                ombiSettings.Object,
                new Mock<IRepository<RequestSubscription>>().Object,
                _lidarrApi.Object,
                lidarrSettings.Object,
                new Mock<IMusicSender>().Object);
        }

        [Test]
        public async Task RequestAlbum_LidarrOnly_LibraryAlbum_UsesOmbiProxyCoverForCoverAndDisk()
        {
            var album = new AlbumLookup
            {
                id = 4674,
                title = "Ten",
                foreignAlbumId = "cea5d18a-1924-3cda-bebc-38933834b25d",
                remoteCover = "https://coverartarchive.org/release/abc/front.jpg",
                artist = new Artist { artistName = "Pearl Jam", foreignArtistId = "83b9cbe7-9857-49e2-ab8e-b57b01038103", id = 483 },
                images = new[] { new Image { coverType = "cover", url = "/MediaCover/Albums/4674/cover.jpg?lastWrite=123" } }
            };
            _lidarrApi.Setup(x => x.GetAlbumByForeignId(album.foreignAlbumId, It.IsAny<string>(), It.IsAny<string>()))
                .ReturnsAsync(album);

            AlbumRequest saved = null;
            _musicRepo.Setup(x => x.Add(It.IsAny<AlbumRequest>())).Callback<AlbumRequest>(r => saved = r).ReturnsAsync((AlbumRequest r) => r);

            var result = await _engine.RequestAlbum(new MusicAlbumRequestViewModel
            {
                ForeignAlbumId = album.foreignAlbumId
            });

            Assert.That(result.Result, Is.True);
            Assert.That(saved, Is.Not.Null);
            Assert.That(saved.Cover, Is.EqualTo("api/v2/search/lidarr/image/album/4674/cover.jpg"));
            Assert.That(saved.Disk, Is.EqualTo(saved.Cover));
            Assert.That(saved.Cover, Does.Not.Contain("coverartarchive"));
        }

        [Test]
        public async Task RequestAlbum_LidarrOnly_NonLibraryAlbum_DoesNotStoreRemoteCoverOrMediaCoverProxy()
        {
            var album = new AlbumLookup
            {
                id = 0,
                title = "Taylor Swift",
                foreignAlbumId = "ba1d0c2a-bb07-38bc-835c-a880f76f1309",
                remoteCover = "https://coverartarchive.org/release/def/front.jpg",
                artist = new Artist { artistName = "Taylor Swift", foreignArtistId = "20244d07-534f-4eff-b4d4-930878889970" },
                images = new[] { new Image { coverType = "cover", url = "/MediaCoverProxy/abc123/cover.jpg" } }
            };
            _lidarrApi.Setup(x => x.GetAlbumByForeignId(album.foreignAlbumId, It.IsAny<string>(), It.IsAny<string>()))
                .ReturnsAsync(album);

            AlbumRequest saved = null;
            _musicRepo.Setup(x => x.Add(It.IsAny<AlbumRequest>())).Callback<AlbumRequest>(r => saved = r).ReturnsAsync((AlbumRequest r) => r);

            var result = await _engine.RequestAlbum(new MusicAlbumRequestViewModel
            {
                ForeignAlbumId = album.foreignAlbumId
            });

            Assert.That(result.Result, Is.True);
            Assert.That(saved, Is.Not.Null);
            Assert.That(saved.Cover, Is.Null);
            Assert.That(saved.Disk, Is.Null);
            Assert.That(saved.ForeignArtistId, Is.EqualTo("20244d07-534f-4eff-b4d4-930878889970"));

            // Only Lidarr lookup endpoint is used (configured instance), never AlbumInformation or external sources
            _lidarrApi.Verify(x => x.GetAlbumByForeignId(album.foreignAlbumId, It.IsAny<string>(), It.IsAny<string>()), Times.Once);
            _lidarrApi.Verify(x => x.AlbumInformation(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>()), Times.Never);
        }
    }
}
