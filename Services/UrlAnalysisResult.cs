namespace AnalyzatorSetevyhPodklyucheniy.Services;

public sealed class UrlAnalysisResult
{
    public bool IsSuccess { get; init; }
    public string ErrorMessage { get; init; } = string.Empty;
    public string Input { get; init; } = string.Empty;
    public string Scheme { get; init; } = string.Empty;
    public string Host { get; init; } = string.Empty;
    public string Port { get; init; } = string.Empty;
    public string Path { get; init; } = string.Empty;
    public string Query { get; init; } = string.Empty;
    public string Fragment { get; init; } = string.Empty;
    public string PingStatus { get; init; } = string.Empty;
    public string DnsInfo { get; init; } = string.Empty;
    public string AddressType { get; init; } = string.Empty;

    public static UrlAnalysisResult Failure(string errorMessage) =>
        new()
        {
            IsSuccess = false,
            ErrorMessage = errorMessage
        };
}
