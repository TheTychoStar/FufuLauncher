/*
Copyright (c) FufuLauncher Dev Team. All rights reserved.
Licensed under the MIT License.
*/

namespace FufuLauncher.Services;

/// <summary>
/// Remote plugin config baseline fetching is disabled in this fork.
/// </summary>
public sealed class PluginConfigGuardService
{
    public PluginConfigGuardService()
    {
        PluginConfigGuard.AttachExemptBuildProvider(() => true);
    }

    public Task<bool> RefreshBaselineAsync(CancellationToken cancellationToken = default) =>
        Task.FromResult(false);
}
