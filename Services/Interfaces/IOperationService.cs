using NszDesktop.Models;

namespace NszDesktop.Services.Interfaces;

public interface IOperationService
{
    Task ExecuteAsync(OperationRequest request, IProgress<OperationProgress> progress,
        CancellationToken cancellationToken = default);
}
