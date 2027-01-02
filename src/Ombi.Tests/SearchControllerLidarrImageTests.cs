using System;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Logging;
using Moq;
using NUnit.Framework;
using Ombi.Api.External.ExternalApis.Lidarr;
using Ombi.Api.External.ExternalApis.RottenTomatoes;
using Ombi.Controllers.V2;
using Ombi.Core;
using Ombi.Core.Engine.Interfaces;
using Ombi.Core.Engine.V2;
using Ombi.Core.Settings;
using Ombi.Helpers;
using Ombi.Settings.Settings.Models.External;

namespace Ombi.Tests
{
    [TestFixture]
    public class SearchControllerLidarrImageTests
    {
        private Mock<ISettingsService<LidarrSettings>> _lidarrSettings;
        private Mock<ILidarrApi> _lidarrApi;
        private CacheService _cacheService;
        private SearchController _controller;

        [SetUp]
        public void Setup()
        {
            _lidarrSettings = new Mock<ISettingsService<LidarrSettings>>();
            _lidarrSettings.Setup(x => x.GetSettingsAsync()).ReturnsAsync(new LidarrSettings
            {
                Enabled = true,
                ApiKey = "secret-key",
                Ip = "192.168.1.50",
                Port = 8686
            });

            _lidarrApi = new Mock<ILidarrApi>();
            _cacheService = new CacheService(new MemoryCache(new MemoryCacheOptions()));

            var movieEngine = new Mock<IMovieEngineV2>();
            _controller = new SearchController(
                new Mock<IMultiSearchEngine>().Object,
                movieEngine.Object,
                new Mock<ITVSearchEngineV2>().Object,
                new Mock<IMusicSearchEngineV2>().Object,
                new Mock<IRottenTomatoesApi>().Object,
                new Mock<IMediaCacheService>().Object,
                _lidarrSettings.Object,
                _lidarrApi.Object,
                _cacheService,
                new Mock<ILogger<SearchController>>().Object);
            _controller.ControllerContext = new ControllerContext
            {
                HttpContext = new DefaultHttpContext()
            };
        }

        private static HttpResponseMessage BuildResponse(HttpStatusCode statusCode, string contentType, params byte[] bytes)
        {
            var content = new ByteArrayContent(bytes.Length > 0 ? bytes : new byte[] { 1, 2, 3, 4 });
            if (contentType != null)
            {
                content.Headers.ContentType = new MediaTypeHeaderValue(contentType);
            }
            return new HttpResponseMessage(statusCode) { Content = content };
        }

        [Test]
        public async Task GetLidarrImage_ValidLocalCover_ReturnsImageAndCachesSuccess()
        {
            _lidarrApi.Setup(x => x.GetMediaCover("artist", 483, "poster.jpg", "secret-key", It.IsAny<string>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(() => BuildResponse(HttpStatusCode.OK, "image/jpeg", 9, 8, 7, 6));

            var first = await _controller.GetLidarrImage("artist", 483, "poster.jpg") as FileContentResult;
            var second = await _controller.GetLidarrImage("artist", 483, "poster.jpg") as FileContentResult;

            Assert.That(first, Is.Not.Null);
            Assert.That(first.ContentType, Is.EqualTo("image/jpeg"));
            Assert.That(first.FileContents, Is.EqualTo(new byte[] { 9, 8, 7, 6 }));
            Assert.That(second, Is.Not.Null);
            Assert.That(second.FileContents, Is.EqualTo(new byte[] { 9, 8, 7, 6 }));

            _lidarrApi.Verify(x => x.GetMediaCover("artist", 483, "poster.jpg", "secret-key", It.IsAny<string>(), It.IsAny<CancellationToken>()), Times.Once);
        }

        [Test]
        public async Task GetLidarrImage_AlbumCover_PassesLowercaseEntityTypeToLidarr()
        {
            _lidarrApi.Setup(x => x.GetMediaCover("album", 4674, "cover.jpg", "secret-key", It.IsAny<string>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(() => BuildResponse(HttpStatusCode.OK, "image/png", 1, 2));

            var result = await _controller.GetLidarrImage("ALBUM", 4674, "cover.jpg") as FileContentResult;

            Assert.That(result, Is.Not.Null);
            Assert.That(result.ContentType, Is.EqualTo("image/png"));
        }

        [TestCase("user", 1, "poster.jpg")]
        [TestCase("../artist", 1, "poster.jpg")]
        [TestCase("artist", 0, "poster.jpg")]
        [TestCase("artist", -5, "poster.jpg")]
        [TestCase("artist", 483, "../config.xml")]
        [TestCase("artist", 483, "..%2fconfig.xml")]
        [TestCase("artist", 483, "cover.jpeg")]
        [TestCase("artist", 483, "cover.webp")]
        [TestCase("artist", 483, "evil.sh")]
        [TestCase("artist", 483, "cover.jpg?x=1")]
        [TestCase("artist", 483, "cover.jpg/extra")]
        public async Task GetLidarrImage_InvalidInput_Returns404WithoutCallingLidarr(string entityType, int id, string filename)
        {
            var result = await _controller.GetLidarrImage(entityType, id, filename);

            Assert.That(result, Is.InstanceOf<NotFoundResult>());
            _lidarrApi.Verify(x => x.GetMediaCover(It.IsAny<string>(), It.IsAny<int>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<CancellationToken>()), Times.Never);
        }

        [Test]
        public async Task GetLidarrImage_LidarrReturns404_Returns404AndDoesNotCacheMiss()
        {
            _lidarrApi.Setup(x => x.GetMediaCover("album", 10, "disc.jpg", "secret-key", It.IsAny<string>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(() => BuildResponse(HttpStatusCode.NotFound, "application/json"));

            var first = await _controller.GetLidarrImage("album", 10, "disc.jpg");
            var second = await _controller.GetLidarrImage("album", 10, "disc.jpg");

            Assert.That(first, Is.InstanceOf<NotFoundResult>());
            Assert.That(second, Is.InstanceOf<NotFoundResult>());
            _lidarrApi.Verify(x => x.GetMediaCover("album", 10, "disc.jpg", "secret-key", It.IsAny<string>(), It.IsAny<CancellationToken>()), Times.Exactly(2));
        }

        [Test]
        public async Task GetLidarrImage_NonImageContentType_Returns404()
        {
            _lidarrApi.Setup(x => x.GetMediaCover("artist", 483, "poster.jpg", "secret-key", It.IsAny<string>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(() => BuildResponse(HttpStatusCode.OK, "text/html"));

            var result = await _controller.GetLidarrImage("artist", 483, "poster.jpg");

            Assert.That(result, Is.InstanceOf<NotFoundResult>());
        }

        [Test]
        public async Task GetLidarrImage_LidarrDisabled_Returns404()
        {
            _lidarrSettings.Setup(x => x.GetSettingsAsync()).ReturnsAsync(new LidarrSettings { Enabled = false });

            var result = await _controller.GetLidarrImage("artist", 483, "poster.jpg");

            Assert.That(result, Is.InstanceOf<NotFoundResult>());
            _lidarrApi.Verify(x => x.GetMediaCover(It.IsAny<string>(), It.IsAny<int>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<CancellationToken>()), Times.Never);
        }
    }
}
