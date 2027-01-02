using System.Collections.Generic;
using System.Security.Claims;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Moq;
using Moq.AutoMock;
using NUnit.Framework;
using Ombi.Controllers.V1;
using Ombi.Core.Authentication;
using Ombi.Core.Models.UI;
using Ombi.Helpers;
using Ombi.Store.Entities;
using Ombi.Test.Common;

namespace Ombi.Tests
{
    [TestFixture]
    public class IdentityControllerUserTests
    {
        private const string EmptyToken = "00000000000000000000000000000000";

        private OmbiUser _admin;
        private OmbiUser _user;
        private Mock<OmbiUserManager> _userManager;
        private IdentityController _subject;

        [SetUp]
        public void Setup()
        {
            _admin = new OmbiUser { Id = "admin-id", UserName = "admin", Alias = "original", UserAccessToken = "admin-token" };
            _user = new OmbiUser { Id = "user-id", UserName = "user", Alias = "original", UserAccessToken = "user-token" };

            _userManager = MockHelper.MockUserManager(new List<OmbiUser> { _admin, _user });
            _userManager.Setup(x => x.GetRolesAsync(_admin)).ReturnsAsync(new List<string> { OmbiRoles.Admin });
            _userManager.Setup(x => x.GetRolesAsync(_user)).ReturnsAsync(new List<string> { OmbiRoles.RequestMovie });

            var mocker = new AutoMocker();
            mocker.Use(_userManager.Object);
            _subject = mocker.CreateInstance<IdentityController>();
        }

        private void SignInAs(string role)
        {
            _subject.ControllerContext = new ControllerContext
            {
                HttpContext = new DefaultHttpContext
                {
                    User = new ClaimsPrincipal(new ClaimsIdentity(new[]
                    {
                        new Claim(ClaimTypes.Name, "caller"),
                        new Claim(ClaimTypes.Role, role)
                    }, "Test"))
                }
            };
        }

        private static UserViewModel UpdateFor(string id) => new UserViewModel
        {
            Id = id,
            Alias = "changed",
            EmailAddress = "someone@test.local",
            Claims = new List<ClaimCheckboxes>()
        };

        [Test]
        public async Task UpdateUser_PowerUser_LeavesAdminUnchanged()
        {
            SignInAs(OmbiRoles.PowerUser);

            var result = await _subject.UpdateUser(UpdateFor("admin-id"));

            Assert.That(result.Successful, Is.False);
            Assert.That(result.Errors, Is.Not.Empty);
            Assert.That(_admin.Alias, Is.EqualTo("original"));
            _userManager.Verify(x => x.UpdateAsync(It.IsAny<OmbiUser>()), Times.Never);
            _userManager.Verify(x => x.RemoveFromRoleAsync(It.IsAny<OmbiUser>(), It.IsAny<string>()), Times.Never);
        }

        [TestCase(OmbiRoles.PowerUser, "user-id")]
        [TestCase(OmbiRoles.Admin, "user-id")]
        [TestCase(OmbiRoles.Admin, "admin-id")]
        public async Task UpdateUser_UpdatesUser(string callerRole, string targetId)
        {
            SignInAs(callerRole);

            var result = await _subject.UpdateUser(UpdateFor(targetId));

            Assert.That(result.Successful, Is.True);
            Assert.That((targetId == "admin-id" ? _admin : _user).Alias, Is.EqualTo("changed"));
        }

        [Test]
        public async Task UpdateUser_ReturnsError_WhenUserDoesNotExist()
        {
            SignInAs(OmbiRoles.Admin);

            var result = await _subject.UpdateUser(UpdateFor("missing"));

            Assert.That(result.Successful, Is.False);
            Assert.That(result.Errors, Is.Not.Empty);
        }

        [TestCase(OmbiRoles.PowerUser, "user-id", "user-token")]
        [TestCase(OmbiRoles.Admin, "user-id", "user-token")]
        [TestCase(OmbiRoles.Admin, "admin-id", "admin-token")]
        [TestCase(OmbiRoles.PowerUser, "admin-id", EmptyToken)]
        [TestCase(OmbiRoles.Admin, "missing", EmptyToken)]
        public async Task GetUserAccessToken_ReturnsExpectedValue(string callerRole, string targetId, string expected)
        {
            SignInAs(callerRole);

            var result = await _subject.GetUserAccessToken(targetId);

            Assert.That(result, Is.EqualTo(expected));
        }
    }
}
