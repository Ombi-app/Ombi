using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Moq;
using NUnit.Framework;
using Ombi.Attributes;
using Ombi.Controllers.V1;
using Ombi.Controllers.V1.External;
using Ombi.Core.Authentication;
using Ombi.Core.Settings;
using Ombi.Extensions;
using Ombi.Helpers;
using Ombi.Settings.Settings.Models;
using Ombi.Store.Entities;
using Ombi.Test.Common;

namespace Ombi.Tests
{
    [TestFixture]
    public class SetupStateTests
    {
        private Mock<OmbiUserManager> _userManager;
        private Mock<ISettingsService<OmbiSettings>> _settingsService;

        [SetUp]
        public void Setup()
        {
            _userManager = MockHelper.MockUserManager(new List<OmbiUser>());
            _settingsService = new Mock<ISettingsService<OmbiSettings>>();
        }

        [TestCase(false, true, true, 1)]
        [TestCase(false, false, false, 0)]
        [TestCase(true, true, true, 0)]
        public async Task SyncSetupState_UpdatesWizardFlag(bool wizard, bool adminExists, bool expected, int saves)
        {
            var settings = new OmbiSettings { Wizard = wizard };
            _settingsService.Setup(x => x.GetSettingsAsync()).ReturnsAsync(settings);
            _userManager.Setup(x => x.GetUsersInRoleAsync(OmbiRoles.Admin))
                .ReturnsAsync(adminExists ? new List<OmbiUser> { new OmbiUser() } : new List<OmbiUser>());

            await _settingsService.Object.SyncSetupState(_userManager.Object);

            Assert.That(settings.Wizard, Is.EqualTo(expected));
            _settingsService.Verify(x => x.SaveSettingsAsync(settings), Times.Exactly(saves));
        }

        [TestCase(typeof(IdentityController), nameof(IdentityController.CreateWizardUser))]
        [TestCase(typeof(EmbyController), nameof(EmbyController.SignIn))]
        [TestCase(typeof(JellyfinController), nameof(JellyfinController.SignIn))]
        public void SetupActions_UseWizardActionFilter(Type controller, string action)
        {
            var filters = controller.GetMethod(action, BindingFlags.Public | BindingFlags.Instance | BindingFlags.DeclaredOnly)
                .GetCustomAttributes<ServiceFilterAttribute>();

            Assert.That(filters.Select(x => x.ServiceType), Does.Contain(typeof(WizardActionFilter)));
        }
    }
}
