/*
Copyright (c) FufuLauncher Dev Team. All rights reserved.
Licensed under the MIT License.
*/

using FufuLauncher.Contracts.Services;

namespace FufuLauncher.Services
{
    /// <summary>
    /// Server-side policy constraint checks are disabled in this fork.
    /// </summary>
    public class ConstraintService
    {
        public const string ActiveSettingKey = "ConstraintActive";
        public const string ForcedSettingKey = "ConstraintForced";
        public const string PreviousLightweightModeKey = "ConstraintPreviousLightweightMode";
        public const string IgnoreSettingKey = "IgnoreConstraintRestrictions";

        private readonly ILocalSettingsService _localSettings;

        public ConstraintService(ILocalSettingsService localSettings)
        {
            _localSettings = localSettings;
        }

        public bool IsRestricted => false;

        public bool IgnoreRestrictions => false;

        public string DialogText => string.Empty;

        public string BlockMessage => string.Empty;

        public Task<string> GetBlockMessageAsync() => Task.FromResult(string.Empty);

        public async Task InitializeAsync()
        {
            try
            {
                await _localSettings.SaveSettingAsync(ActiveSettingKey, false);
                await _localSettings.SaveSettingAsync(ForcedSettingKey, false);
            }
            catch
            {
                // Ignore legacy setting cleanup failures
            }
        }

        public void TriggerBackgroundRefresh()
        {
        }

        public Task RefreshAsync() => Task.CompletedTask;

        public Task SetIgnoreRestrictionsAsync(bool value) => Task.CompletedTask;
    }
}
