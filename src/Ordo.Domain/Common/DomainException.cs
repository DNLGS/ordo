namespace Ordo.Domain.Common;

/// <summary>A broken business rule. The UI translates <see cref="Code"/> to the user's language.</summary>
public sealed class DomainException(string code, string message) : Exception(message)
{
    public string Code { get; } = code;
}
