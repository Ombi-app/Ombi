using NUnit.Framework;
using Ombi.Api.External.ExternalApis.Lidarr.Models;
using Ombi.Core.Helpers;

namespace Ombi.Core.Tests.Helpers
{
    [TestFixture]
    public class LidarrImageHelperTests
    {
        [TestCase("/MediaCover/483/poster.jpg?lastWrite=123", "poster.jpg", true)]
        [TestCase("/MediaCover/Albums/4674/cover-500.png", "cover-500.png", true)]
        [TestCase("/lidarr/MediaCover/Albums/4674/cover.jpg?lastWrite=123", "cover.jpg", true)]
        [TestCase("/lidarr/MediaCover/483/poster.jpg", "poster.jpg", true)]
        [TestCase("/MediaCoverProxy/hash/front-500", null, false)]
        [TestCase("https://coverartarchive.org/release-group/abc/front-500.jpg", null, false)]
        [TestCase("https://images.lidarr.audio/cache/abc.jpg", null, false)]
        [TestCase("/MediaCover/483/../../config.xml", null, false)]
        [TestCase("/MediaCover/483/evil.sh", null, false)]
        [TestCase(null, null, false)]
        [TestCase("", null, false)]
        public void TryGetLocalFileName_OnlyAcceptsSafeLocalMediaCoverFiles(string url, string expectedName, bool expected)
        {
            var ok = LidarrImageHelper.TryGetLocalFileName(url, out var fileName);
            Assert.That(ok, Is.EqualTo(expected));
            Assert.That(fileName, Is.EqualTo(expectedName));
        }

        [TestCase("../secret.jpg", false)]
        [TestCase("cover.jpg/..", false)]
        [TestCase("cover.jpg?x=1", false)]
        [TestCase("cover.jpeg", false)]
        [TestCase("cover.jpg", true)]
        [TestCase("clearlogo.png", true)]
        public void IsValidFileName_RejectsTraversalAndUnsafeCharacters(string fileName, bool expected)
        {
            Assert.That(LidarrImageHelper.IsValidFileName(fileName), Is.EqualTo(expected));
        }

        [Test]
        public void GetImageUrl_RequiresPositiveLibraryId()
        {
            var images = new[] { new Image { coverType = "cover", url = "/MediaCover/Albums/10/cover.jpg" } };
            Assert.That(LidarrImageHelper.GetAlbumCoverUrl(0, images), Is.Null);
            Assert.That(LidarrImageHelper.GetAlbumCoverUrl(-5, images), Is.Null);
            Assert.That(LidarrImageHelper.GetAlbumCoverUrl(10, images), Is.EqualTo("api/v2/search/lidarr/image/album/10/cover.jpg"));
        }
    }
}
