public readonly struct PackageVerificationReport
{
    public readonly bool Verified { get; init; }

    public required string[] UnknownFiles { get; init; }
    public required string[] MissingRequired { get; init; }
    public required string[] MissingOptional { get; init; }

    public required string[] CriticalErrors { get; init; }
    public required string[] NonCriticalErrors { get; init; }
}
