using System.Linq;
using System.Threading.Tasks;
using Ombi.Core.Authentication;
using Ombi.Core.Settings;
using Ombi.Helpers;
using Ombi.Settings.Settings.Models;

namespace Ombi.Extensions
{
    public static class SetupStateExtensions
    {
        /// <summary>
        /// Older installs, and installs that only use a Plex admin account, never stored the wizard flag.
        /// If there is already an admin then the setup wizard has been completed, so make the setting reflect that.
        /// </summary>
        public static async Task SyncSetupState(this ISettingsService<OmbiSettings> settingsService, OmbiUserManager userManager)
        {
            var settings = await settingsService.GetSettingsAsync();
            if (settings.Wizard)
            {
                return;
            }

            var admins = await userManager.GetUsersInRoleAsync(OmbiRoles.Admin);
            if (!admins.Any())
            {
                return;
            }

            settings.Wizard = true;
            await settingsService.SaveSettingsAsync(settings);
        }
    }
}
