namespace NszDesktop.Models;

public sealed record OperationProgress(string Message, int? Percentage, bool IsError = false);
