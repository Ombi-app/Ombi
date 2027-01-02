using System;
using System.Collections.Generic;
using System.Security.Principal;
using System.Threading.Tasks;
using System.Linq;
using System.Threading;
using AutoFixture;
using Hqub.MusicBrainz.API.Entities;
using Moq;
using NUnit.Framework;
using Ombi.Api.External.ExternalApis.Lidarr;
using Ombi.Api.External.ExternalApis.Lidarr.Models;
using Ombi.Api.External.ExternalApis.MusicBrainz;
using Ombi.Core.Engine.V2;
using Ombi.Core.Models.Requests;
using Ombi.Core.Models.Search.V2.Music;
using Ombi.Core.Rule.Interfaces;
using Ombi.Core.Settings;
using Ombi.Helpers;
using Ombi.Settings.Settings.Models;
using Ombi.Settings.Settings.Models.External;
using Ombi.Store.Entities;
using Ombi.Store.Repository;
using Ombi.Test.Common;
using Artist = Hqub.MusicBrainz.API.Entities.Artist;
using Ombi.Core.Helpers;

namespace Ombi.Core.Tests.Engine.V2
{
    [TestFixture]
    public class MusicSearchEngineV2Tests
    {

        private MusicSearchEngineV2 _engine;

        private Mock<IMusicBrainzApi> _musicApi;
        private Mock<ILidarrApi> _lidarrApi;
        private Mock<ISettingsService<LidarrSettings>> _lidarrSettings;
        private Fixture F;

        [SetUp]
        public void Setup()
        {
            F = new Fixture();
            F.Behaviors.OfType<ThrowingRecursionBehavior>().ToList()
                .ForEach(b => F.Behaviors.Remove(b));
            F.Behaviors.Add(new OmitOnRecursionBehavior());

            var principle = new Mock<ICurrentUser>();
            var requestService = new Mock<IRequestServiceMain>();
            var ruleEval = new Mock<IRuleEvaluator>();
            var um = MockHelper.MockUserManager(new List<OmbiUser>());
            var cache = new Mock<ICacheService>();
            var ombiSettings = new Mock<ISettingsService<OmbiSettings>>();
            var requestSub = new Mock<IRepository<RequestSubscription>>();
            _musicApi = new Mock<IMusicBrainzApi>();
            _lidarrSettings = new Mock<ISettingsService<LidarrSettings>>();
            _lidarrApi = new Mock<ILidarrApi>();
            _lidarrSettings.Setup(x => x.GetSettingsAsync()).ReturnsAsync(new LidarrSettings());
            _engine = new MusicSearchEngineV2(principle.Object, requestService.Object, ruleEval.Object,
                um.Object, cache.Object, ombiSettings.Object, requestSub.Object, _musicApi.Object,
                _lidarrSettings.Object, _lidarrApi.Object);
        }


        [Test]
        public async Task GetBasicArtistInformation_SingleArtist_Test()
        {
            _musicApi.Setup(x => x.GetArtistInformation("pretend-artist-id")).ReturnsAsync(F.Create<Artist>());

            var result = await _engine.GetArtistInformation("pretend-artist-id");

            Assert.That(result, Is.Not.Null);
            Assert.That(result.ReleaseGroups.Any(), Is.True, "Release Groups are null");
            Assert.That(result.Members.Any(), Is.False, "Members somehow populated?");
        }

        [Test]
        public async Task GetBasicArtistInformation_Group_Test()
        {
            var musicReturnVal = F.Build<Artist>().With(x => x.Relations, new List<Relation>
            {
                new Relation
                {
                    TypeId = RelationLinks.BandMember,
                    Artist = new Artist
                    {
                        Name = "Mr Artist"
                    },
                    Attributes = new []{"a nobody"},
                    Begin = "1992",
                    End = "2019",
                    Ended = true
                },
                new Relation
                {
                    TypeId = RelationLinks.BandMember,
                    Artist = new Artist
                    {
                        Name = "Mr Artist2"
                    },
                    Attributes = new []{"a nobody2"},
                    Begin = "1993",
                }
            });
            _musicApi.Setup(x => x.GetArtistInformation("pretend-artist-id")).ReturnsAsync(musicReturnVal.Create());

            var result = await _engine.GetArtistInformation("pretend-artist-id");

            Assert.That(result, Is.Not.Null);
            Assert.That(result.ReleaseGroups.Any(), Is.True, "Release Groups are null");
            Assert.That(result.Members.Any(), Is.True, "Members IS NULL!");

            Assert.That(result.Members.FirstOrDefault(x => x.Name == "Mr Artist").End, Is.EqualTo("2019"));
            Assert.That(result.Members.FirstOrDefault(x => x.Name == "Mr Artist").Attributes.Length, Is.EqualTo(1));
            Assert.That(result.Members.FirstOrDefault(x => x.Name == "Mr Artist").IsCurrentMember, Is.EqualTo(false));
            Assert.That(result.Members.FirstOrDefault(x => x.Name == "Mr Artist").Start, Is.EqualTo("1992"));

            Assert.That(result.Members.FirstOrDefault(x => x.Name == "Mr Artist2").IsCurrentMember, Is.EqualTo(true));
        }

        [TestCaseSource(nameof(LinksData))]
        public async Task<string> GetBasicArtistInformation_Links_Test(string url, string typeId, Func<ArtistInformation, string> func)
        {
            var musicReturnVal = F.Build<Artist>().With(x => x.Relations, new List<Relation>
            {
                new Relation
                {
                    TypeId = typeId,
                    Url = new Url
                    {
                        Resource = url
                    }
                },

            });
            _musicApi.Setup(x => x.GetArtistInformation("pretend-artist-id")).ReturnsAsync(musicReturnVal.Create());

            var result = await _engine.GetArtistInformation("pretend-artist-id");

            Assert.That(result, Is.Not.Null);
            return func(result);
        }

        private static IEnumerable<TestCaseData> LinksData
        {
            get
            {
                yield return new TestCaseData("twitter.com", RelationLinks.SocialNetwork, new Func<ArtistInformation, string>(artist => artist.Links.Twitter)).Returns("twitter.com").SetName("ArtistInformation_Links_Twitter");
                yield return new TestCaseData("allmusic", RelationLinks.AllMusic, new Func<ArtistInformation, string>(artist => artist.Links.AllMusic)).Returns("allmusic").SetName("ArtistInformation_Links_AllMusic");
                yield return new TestCaseData("bbcmusic", RelationLinks.BbcMusic, new Func<ArtistInformation, string>(artist => artist.Links.BbcMusic)).Returns("bbcmusic").SetName("ArtistInformation_Links_BbcMusic");
                yield return new TestCaseData("discogs", RelationLinks.Discogs, new Func<ArtistInformation, string>(artist => artist.Links.Discogs)).Returns("discogs").SetName("ArtistInformation_Links_Discogs");
                yield return new TestCaseData("homepage", RelationLinks.Homepage, new Func<ArtistInformation, string>(artist => artist.Links.HomePage)).Returns("homepage").SetName("ArtistInformation_Links_Homepage");
                yield return new TestCaseData("imdb", RelationLinks.Imdb, new Func<ArtistInformation, string>(artist => artist.Links.Imdb)).Returns("imdb").SetName("ArtistInformation_Links_Imdb");
                yield return new TestCaseData("lastfm", RelationLinks.LastFm, new Func<ArtistInformation, string>(artist => artist.Links.LastFm)).Returns("lastfm").SetName("ArtistInformation_Links_LastFm");
                yield return new TestCaseData("myspace", RelationLinks.MySpace, new Func<ArtistInformation, string>(artist => artist.Links.MySpace)).Returns("myspace").SetName("ArtistInformation_Links_MySpace");
                yield return new TestCaseData("onlinecommunity", RelationLinks.OnlineCommunity, new Func<ArtistInformation, string>(artist => artist.Links.OnlineCommunity)).Returns("onlinecommunity").SetName("ArtistInformation_Links_OnlineCommunity");
                yield return new TestCaseData("www.facebook.com", RelationLinks.SocialNetwork, new Func<ArtistInformation, string>(artist => artist.Links.Facebook)).Returns("www.facebook.com").SetName("ArtistInformation_Links_Facebook");
                yield return new TestCaseData("www.instagram.com", RelationLinks.SocialNetwork, new Func<ArtistInformation, string>(artist => artist.Links.Instagram)).Returns("www.instagram.com").SetName("ArtistInformation_Links_insta");
                yield return new TestCaseData("www.vk.com", RelationLinks.SocialNetwork, new Func<ArtistInformation, string>(artist => artist.Links.Vk)).Returns("www.vk.com").SetName("ArtistInformation_Links_vk");
                yield return new TestCaseData("app.spotify.com", RelationLinks.Streams, new Func<ArtistInformation, string>(artist => artist.Links.Spotify)).Returns("app.spotify.com").SetName("ArtistInformation_Links_Spotify");
                yield return new TestCaseData("deezer.com", RelationLinks.Streams, new Func<ArtistInformation, string>(artist => artist.Links.Deezer)).Returns("deezer.com").SetName("ArtistInformation_Links_Deezer");
                yield return new TestCaseData("play.google.com", RelationLinks.Download, new Func<ArtistInformation, string>(artist => artist.Links.Google)).Returns("play.google.com").SetName("ArtistInformation_Links_Google");
                yield return new TestCaseData("itunes.apple.com", RelationLinks.Download, new Func<ArtistInformation, string>(artist => artist.Links.Apple)).Returns("itunes.apple.com").SetName("ArtistInformation_Links_Apple");
            }
        }

        [Test]
        public async Task GetArtistInformation_WithPosters()
        {
            _lidarrSettings.Setup(x => x.GetSettingsAsync()).ReturnsAsync(new LidarrSettings
            {
                Enabled = true,
                ApiKey = "dasdsa",
                Ip = "192.168.1.7"
            });
            _lidarrApi.Setup(x => x.GetArtistByForeignId(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), CancellationToken.None))
                .ReturnsAsync(new ArtistResult
                {
                    images = new Image[]
                    {
                        new Image
                        {
                            coverType = "poster",
                            url = "posterUrl"
                        },
                        new Image
                        {
                            coverType = "logo",
                            url = "logoUrl"
                        },
                        new Image
                        {
                            coverType = "banner",
                            url = "bannerUrl"
                        },
                        new Image
                        {
                            coverType = "fanArt",
                            url = "fanartUrl"
                        },
                    }
                });
            _musicApi.Setup(x => x.GetArtistInformation("pretend-artist-id")).ReturnsAsync(F.Create<Artist>());

            var result = await _engine.GetArtistInformation("pretend-artist-id");

            Assert.That(result.Banner, Is.EqualTo("bannerUrl"));
            Assert.That(result.Poster, Is.EqualTo("posterUrl"));
            Assert.That(result.Logo, Is.EqualTo("logoUrl"));
            Assert.That(result.FanArt, Is.EqualTo("fanartUrl"));
        }

        private void UseLidarrOnlySettings()
        {
            _lidarrSettings.Setup(x => x.GetSettingsAsync()).ReturnsAsync(new LidarrSettings
            {
                Enabled = true,
                SearchForMusicUsingLidarr = true,
                ApiKey = "lidarr-key",
                Ip = "192.168.1.50",
                Port = 8686
            });
        }

        [Test]
        public async Task LidarrOnly_GetArtistInformation_LibraryArtist_UsesOnlyLidarr()
        {
            UseLidarrOnlySettings();
            _lidarrApi.Setup(x => x.GetArtistByForeignId("pj-mbid", It.IsAny<string>(), It.IsAny<string>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(new ArtistResult
                {
                    id = 483,
                    artistName = "Pearl Jam",
                    artistType = "Group",
                    overview = "Bio from Lidarr",
                    images = new[]
                    {
                        new Image { coverType = "poster", url = "/MediaCover/483/poster.jpg?lastWrite=123" },
                        new Image { coverType = "clearlogo", url = "/MediaCover/483/clearlogo.png?lastWrite=456" },
                        new Image { coverType = "banner", url = "/MediaCoverProxy/abc123/banner.jpg" },
                        new Image { coverType = "fanart", url = "/MediaCover/483/fanart.jpg" }
                    },
                    links = new[]
                    {
                        new Link { name = "spotify", url = "https://open.spotify.com/artist/1" },
                        new Link { name = "discogs", url = "http://discogs.com/artist/1" }
                    }
                });

            _lidarrApi.Setup(x => x.GetAllAlbumsByArtistId(483, It.IsAny<string>(), It.IsAny<string>()))
                .ReturnsAsync(new List<AlbumResponse>
                {
                    new AlbumResponse
                    {
                        id = 4674,
                        foreignAlbumId = "ten-mbid",
                        title = "Ten",
                        albumType = "Album",
                        releaseDate = new DateTime(1991, 8, 27),
                        monitored = true,
                        statistics = new Statistics { percentOfTracks = 100 },
                        images = new[]
                        {
                            new Image { coverType = "cover", url = "/MediaCover/Albums/4674/cover.jpg?lastWrite=123" }
                        }
                    },
                    new AlbumResponse
                    {
                        id = 749,
                        foreignAlbumId = "vitalogy-mbid",
                        title = "Vitalogy",
                        albumType = "Album",
                        releaseDate = new DateTime(1994, 11, 22),
                        monitored = false,
                        images = new[]
                        {
                            new Image { coverType = "cover", url = "/MediaCoverProxy/zzz/front-500" }
                        }
                    }
                });

            var result = await _engine.GetArtistInformation("pj-mbid");

            Assert.That(result, Is.Not.Null);
            Assert.That(result.Name, Is.EqualTo("Pearl Jam"));
            Assert.That(result.Overview, Is.EqualTo("Bio from Lidarr"));
            Assert.That(result.Poster, Is.EqualTo("api/v2/search/lidarr/image/artist/483/poster.jpg"));
            Assert.That(result.Logo, Is.EqualTo("api/v2/search/lidarr/image/artist/483/clearlogo.png"));
            Assert.That(result.FanArt, Is.EqualTo("api/v2/search/lidarr/image/artist/483/fanart.jpg"));
            Assert.That(result.Banner, Is.Null, "MediaCoverProxy URL must never be emitted");
            Assert.That(result.Links, Is.Not.Null);
            Assert.That(result.Links.Spotify, Is.EqualTo("https://open.spotify.com/artist/1"));
            Assert.That(result.Links.Discogs, Is.EqualTo("https://discogs.com/artist/1"));
            Assert.That(result.ReleaseGroups, Has.Count.EqualTo(2));

            var ten = result.ReleaseGroups.Single(x => x.Id == "ten-mbid");
            Assert.That(ten.Image, Is.EqualTo("api/v2/search/lidarr/image/album/4674/cover.jpg"));
            Assert.That(ten.ReleaseDate, Is.EqualTo("1991-08-27"));
            Assert.That(ten.Monitored, Is.True);
            Assert.That(ten.PercentOfTracks, Is.EqualTo(100));

            var vitalogy = result.ReleaseGroups.Single(x => x.Id == "vitalogy-mbid");
            Assert.That(vitalogy.Image, Is.Null, "Non-local cover proxy URLs must not be used");

            _musicApi.Verify(x => x.GetArtistInformation(It.IsAny<string>()), Times.Never);
            _musicApi.Verify(x => x.SearchArtist(It.IsAny<string>()), Times.Never);
            _musicApi.Verify(x => x.GetCoverArtForReleaseGroup(It.IsAny<string>(), It.IsAny<CancellationToken>()), Times.Never);
            _lidarrApi.Verify(x => x.AlbumLookup(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>()), Times.Never);
        }

        [Test]
        public async Task LidarrOnly_GetArtistInformation_NonLibraryArtist_UsesBestEffortLidarrOnlyDiscography()
        {
            UseLidarrOnlySettings();
            _lidarrApi.Setup(x => x.GetArtistByForeignId("ja-rule-mbid", It.IsAny<string>(), It.IsAny<string>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(new ArtistResult
                {
                    id = 0,
                    artistName = "Ja Rule",
                    artistType = "Person",
                    images = new[] { new Image { coverType = "poster", url = "/MediaCoverProxy/hash/poster.jpg" } }
                });

            var album1 = new AlbumLookup
            {
                id = null,
                foreignAlbumId = "alb-1",
                title = "Mesmerize",
                albumType = "Album",
                releaseDate = new DateTime(2002, 1, 1),
                remoteCover = "https://coverartarchive.org/release-group/alb-1/front-500",
                images = new[] { new Image { coverType = "cover", url = "/MediaCoverProxy/hash/front-500" } },
                artist = new Ombi.Api.External.ExternalApis.Lidarr.Models.Artist { foreignArtistId = "ja-rule-mbid", artistName = "Ja Rule" }
            };
            var otherArtistAlbum = new AlbumLookup
            {
                foreignAlbumId = "other-alb",
                title = "Other",
                artist = new Ombi.Api.External.ExternalApis.Lidarr.Models.Artist { foreignArtistId = "someone-else", artistName = "Other Artist" }
            };
            var album3 = new AlbumLookup
            {
                foreignAlbumId = "alb-3",
                title = "Pain Is Love",
                albumType = "Album",
                releaseDate = new DateTime(2001, 10, 1),
                artist = new Ombi.Api.External.ExternalApis.Lidarr.Models.Artist { foreignArtistId = "ja-rule-mbid", artistName = "Ja Rule" }
            };

            _lidarrApi.Setup(x => x.AlbumLookup("Ja Rule", It.IsAny<string>(), It.IsAny<string>()))
                .ReturnsAsync(new List<AlbumLookup> { album1, otherArtistAlbum, album3 });

            _lidarrApi.Setup(x => x.Search("Ja Rule", It.IsAny<string>(), It.IsAny<string>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(new List<LidarrSearchResult>
                {
                    new LidarrSearchResult { album = album1 },
                    new LidarrSearchResult
                    {
                        album = new AlbumLookup
                        {
                            foreignAlbumId = "alb-4",
                            title = "Another Album",
                            albumType = "Album",
                            artist = new Ombi.Api.External.ExternalApis.Lidarr.Models.Artist { foreignArtistId = "ja-rule-mbid" }
                        }
                    }
                });

            var result = await _engine.GetArtistInformation("ja-rule-mbid");

            Assert.That(result, Is.Not.Null);
            Assert.That(result.Name, Is.EqualTo("Ja Rule"));
            Assert.That(result.Poster, Is.Null);
            Assert.That(result.Links, Is.Not.Null);
            Assert.That(result.ReleaseGroups.Select(x => x.Id), Is.EquivalentTo(new[] { "alb-1", "alb-3", "alb-4" }));
            Assert.That(result.ReleaseGroups.All(x => x.Image == null), Is.True, "Non-library albums have no local covers");
            Assert.That(result.ReleaseGroups.All(x => !x.Title.Contains("coverartarchive")), Is.True);

            _lidarrApi.Verify(x => x.GetAllAlbumsByArtistId(It.IsAny<int>(), It.IsAny<string>(), It.IsAny<string>()), Times.Never);
            _musicApi.Verify(x => x.GetArtistInformation(It.IsAny<string>()), Times.Never);
            _musicApi.Verify(x => x.SearchArtist(It.IsAny<string>()), Times.Never);
        }

        [Test]
        public async Task LidarrOnly_GetArtistInformation_NullLidarrArtist_ReturnsEmptyModelWithoutMusicBrainz()
        {
            UseLidarrOnlySettings();
            _lidarrApi.Setup(x => x.GetArtistByForeignId(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync((ArtistResult)null);

            var result = await _engine.GetArtistInformation("missing-mbid");

            Assert.That(result, Is.Not.Null);
            Assert.That(result.Id, Is.EqualTo("missing-mbid"));
            Assert.That(result.Links, Is.Not.Null);
            Assert.That(result.ReleaseGroups, Is.Not.Null.And.Empty);
            _musicApi.Verify(x => x.GetArtistInformation(It.IsAny<string>()), Times.Never);
        }

        [Test]
        public async Task LidarrOnly_GetReleaseGroupArt_UsesLidarrFirstThenFallsBackToCoverArtArchive()
        {
            UseLidarrOnlySettings();
            _lidarrApi.Setup(x => x.AlbumInformation("lib-album", It.IsAny<string>(), It.IsAny<string>()))
                .ReturnsAsync(new AlbumByForeignId
                {
                    id = 4674,
                    foreignAlbumId = "lib-album",
                    images = new[] { new Image { coverType = "cover", url = "/MediaCover/Albums/4674/cover.jpg?lastWrite=1" } }
                });
            _lidarrApi.Setup(x => x.AlbumInformation("non-lib-album", It.IsAny<string>(), It.IsAny<string>()))
                .ReturnsAsync((AlbumByForeignId)null);
            _musicApi.Setup(x => x.GetCoverArtForReleaseGroup("non-lib-album", It.IsAny<CancellationToken>()))
                .ReturnsAsync(new Ombi.Api.External.ExternalApis.MusicBrainz.Models.ReleaseGroupArt
                {
                    images = new[]
                    {
                        new Ombi.Api.External.ExternalApis.MusicBrainz.Models.Image
                        {
                            thumbnails = new Ombi.Api.External.ExternalApis.MusicBrainz.Models.Thumbnails { small = "http://coverartarchive.org/release-group/non-lib/front-250.jpg" }
                        }
                    }
                });

            var libArt = await _engine.GetReleaseGroupArt("lib-album", CancellationToken.None);
            var nonLibArt = await _engine.GetReleaseGroupArt("non-lib-album", CancellationToken.None);

            Assert.That(libArt.Image, Is.EqualTo("api/v2/search/lidarr/image/album/4674/cover.jpg"));
            Assert.That(nonLibArt.Image, Is.EqualTo("https://coverartarchive.org/release-group/non-lib/front-250.jpg"));
            _musicApi.Verify(x => x.GetCoverArtForReleaseGroup("lib-album", It.IsAny<CancellationToken>()), Times.Never);
            _musicApi.Verify(x => x.GetCoverArtForReleaseGroup("non-lib-album", It.IsAny<CancellationToken>()), Times.Once);
        }

        [Test]
        public async Task LidarrOnly_GetAlbum_UsesLidarrInsteadOfMusicBrainz()
        {
            UseLidarrOnlySettings();
            _lidarrApi.Setup(x => x.GetAlbumByForeignId("ten-mbid", It.IsAny<string>(), It.IsAny<string>()))
                .ReturnsAsync(new AlbumLookup
                {
                    id = 4674,
                    foreignAlbumId = "ten-mbid",
                    title = "Ten",
                    albumType = "Album",
                    releaseDate = new DateTime(1991, 8, 27),
                    images = new[] { new Image { coverType = "cover", url = "/MediaCover/Albums/4674/cover.jpg" } }
                });

            var result = await _engine.GetAlbum("ten-mbid");

            Assert.That(result, Is.Not.Null);
            Assert.That(result.Id, Is.EqualTo("ten-mbid"));
            Assert.That(result.Title, Is.EqualTo("Ten"));
            Assert.That(result.Image, Is.EqualTo("api/v2/search/lidarr/image/album/4674/cover.jpg"));
            _musicApi.Verify(x => x.GetAlbumInformation(It.IsAny<string>()), Times.Never);
        }
    }
}