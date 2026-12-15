using NszDesktop.Models;

namespace NszDesktop.Services.Interfaces;

public interface IArgumentBuilder
{
    IReadOnlyList<string> Build(OperationRequest request, string input);
}
