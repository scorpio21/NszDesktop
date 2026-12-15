using NszDesktop.Models;

namespace NszDesktop.Services.Interfaces;

public interface IConfigurationService
{
    Task<AppSettings> LoadAsync(CancellationToken cancellationToken = default);
    Task SaveAsync(AppSettings settings, CancellationToken cancellationToken = default);
}
