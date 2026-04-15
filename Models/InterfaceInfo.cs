namespace AnalyzatorSetevyhPodklyucheniy.Models;

public sealed class InterfaceInfo
{
    public string Name { get; init; } = string.Empty;
    public string Description { get; init; } = string.Empty;
    public string InterfaceType { get; init; } = string.Empty;
    public string OperationalStatus { get; init; } = string.Empty;
    public string Speed { get; init; } = string.Empty;
    public string MacAddress { get; init; } = string.Empty;
    public string IpAddress { get; init; } = string.Empty;
    public string SubnetMask { get; init; } = string.Empty;
    public string Gateway { get; init; } = string.Empty;

    public string Summary =>
        $"{Name} ({InterfaceType})";
}
