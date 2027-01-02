using System.Net;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Extensions.DependencyInjection;
using NUnit.Framework;
using Ombi.Api.IntegrationTests.Harness;
using Ombi.Core.Settings;
using Ombi.Helpers;
using Ombi.Settings.Settings.Models;

namespace Ombi.Api.IntegrationTests.Tests
{
    /// <summary>
    /// Contract tests for the endpoints used by the setup wizard, and the issue status endpoint.
    /// </summary>
    [TestFixture]
    public class SetupContractTests : IntegrationTestBase
    {
        private bool _originalWizard;

        [SetUp]
        public async Task StoreWizardFlag() => _originalWizard = await SetWizard(true);

        [TearDown]
        public async Task RestoreWizardFlag() => await SetWizard(_originalWizard);

        [TestCase("/api/v1/Identity/Wizard", "{\"username\":\"\",\"password\":\"\",\"usePlexAdminAccount\":true}")]
        [TestCase("/api/v1/Emby", "{\"servers\":[]}")]
        [TestCase("/api/v1/Jellyfin", "{\"servers\":[]}")]
        public async Task SetupEndpoint_IsUnavailable_OnceSetupIsComplete(string url, string json)
        {
            Assert.That(await PostAsync(url, json), Is.EqualTo(HttpStatusCode.Unauthorized));
        }

        [Test]
        public async Task CreateWizardUser_IsAvailable_DuringSetup()
        {
            await SetWizard(false);

            // There is already a local user in the test database, so the controller itself answers with a result
            Assert.That(await PostAsync("/api/v1/Identity/Wizard", "{\"username\":\"a\",\"password\":\"b\"}"), Is.EqualTo(HttpStatusCode.OK));
        }

        [TestCase(OmbiRoles.RequestMovie, HttpStatusCode.Forbidden)]
        [TestCase(OmbiRoles.PowerUser, HttpStatusCode.OK)]
        [TestCase(OmbiRoles.Admin, HttpStatusCode.OK)]
        public async Task IssueStatus_UsesManagementRoles(string role, HttpStatusCode expected)
        {
            Assert.That(await PostAsync("/api/v1/Issues/status", "{\"issueId\":-1,\"status\":0}", role), Is.EqualTo(expected));
        }

        private async Task<HttpStatusCode> PostAsync(string url, string json, string role = null)
        {
            using var request = new HttpRequestMessage(HttpMethod.Post, url)
            {
                Content = new StringContent(json, Encoding.UTF8, "application/json")
            };
            if (role != null)
            {
                request.Headers.Add(TestAuthHandler.RolesHeader, role);
            }
            using var response = await Client.SendAsync(request);
            return response.StatusCode;
        }

        private async Task<bool> SetWizard(bool value)
        {
            using var scope = Factory.Services.CreateScope();
            var service = scope.ServiceProvider.GetRequiredService<ISettingsService<OmbiSettings>>();
            var settings = await service.GetSettingsAsync();
            var previous = settings.Wizard;
            settings.Wizard = value;
            await service.SaveSettingsAsync(settings);
            return previous;
        }
    }
}
