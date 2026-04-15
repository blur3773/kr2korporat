namespace AnalyzatorSetevyhPodklyucheniy.Models;

public sealed class UrlHistoryEntry
{
    public DateTime CheckedAt { get; init; }
    public string Source { get; init; } = string.Empty;
    public string Host { get; init; } = string.Empty;
    public string AddressType { get; init; } = string.Empty;
    public string PingStatus { get; init; } = string.Empty;

    public string DisplayText =>
        $"{CheckedAt:dd.MM.yyyy HH:mm:ss} | {Host} | {AddressType} | {PingStatus}";
}
