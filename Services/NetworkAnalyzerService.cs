using System.Net;
using System.Net.NetworkInformation;
using System.Net.Sockets;
using AnalyzatorSetevyhPodklyucheniy.Models;

namespace AnalyzatorSetevyhPodklyucheniy.Services;

public sealed class NetworkAnalyzerService
{
    public IReadOnlyList<InterfaceInfo> GetInterfaces()
    {
        var interfaces = NetworkInterface.GetAllNetworkInterfaces()
            .Select(ToInterfaceInfo)
            .OrderBy(item => item.Name)
            .ToList();

        return interfaces;
    }

    public async Task<UrlAnalysisResult> AnalyzeUrlAsync(string rawInput)
    {
        if (string.IsNullOrWhiteSpace(rawInput))
        {
            return UrlAnalysisResult.Failure("Введите URL или URI для анализа.");
        }

        if (!Uri.TryCreate(rawInput.Trim(), UriKind.Absolute, out var uri))
        {
            return UrlAnalysisResult.Failure("Не удалось распознать корректный абсолютный URL/URI.");
        }

        var dnsAddresses = await ResolveHostAsync(uri.Host);
        var preferredAddress = dnsAddresses.FirstOrDefault();
        var pingStatus = await PingHostAsync(uri.Host);

        return new UrlAnalysisResult
        {
            IsSuccess = true,
            Input = rawInput.Trim(),
            Scheme = uri.Scheme,
            Host = uri.Host,
            Port = uri.IsDefaultPort ? "По умолчанию" : uri.Port.ToString(),
            Path = string.IsNullOrWhiteSpace(uri.AbsolutePath) ? "/" : uri.AbsolutePath,
            Query = string.IsNullOrWhiteSpace(uri.Query) ? "Отсутствует" : uri.Query,
            Fragment = string.IsNullOrWhiteSpace(uri.Fragment) ? "Отсутствует" : uri.Fragment,
            PingStatus = pingStatus,
            DnsInfo = dnsAddresses.Count == 0
                ? "Не удалось получить DNS-записи."
                : string.Join(Environment.NewLine, dnsAddresses.Select(address => address.ToString())),
            AddressType = preferredAddress is null
                ? "Не определен"
                : GetAddressType(preferredAddress)
        };
    }

    private static InterfaceInfo ToInterfaceInfo(NetworkInterface networkInterface)
    {
        var ipProperties = networkInterface.GetIPProperties();

        var ipv4Address = ipProperties.UnicastAddresses
            .FirstOrDefault(item => item.Address.AddressFamily == AddressFamily.InterNetwork);

        var gateway = ipProperties.GatewayAddresses
            .FirstOrDefault(item => item.Address.AddressFamily == AddressFamily.InterNetwork);

        return new InterfaceInfo
        {
            Name = networkInterface.Name,
            Description = networkInterface.Description,
            InterfaceType = networkInterface.NetworkInterfaceType.ToString(),
            OperationalStatus = networkInterface.OperationalStatus.ToString(),
            Speed = FormatSpeed(networkInterface.Speed),
            MacAddress = FormatMacAddress(networkInterface.GetPhysicalAddress()),
            IpAddress = ipv4Address?.Address.ToString() ?? "Не найден",
            SubnetMask = ipv4Address?.IPv4Mask?.ToString() ?? "Не найдена",
            Gateway = gateway?.Address.ToString() ?? "Не найден"
        };
    }

    private static string FormatSpeed(long bitsPerSecond)
    {
        if (bitsPerSecond <= 0)
        {
            return "Неизвестно";
        }

        var megabits = bitsPerSecond / 1_000_000d;
        return $"{megabits:F2} Мбит/с";
    }

    private static string FormatMacAddress(PhysicalAddress address)
    {
        var bytes = address.GetAddressBytes();
        return bytes.Length == 0
            ? "Не найден"
            : string.Join("-", bytes.Select(item => item.ToString("X2")));
    }

    private static async Task<IReadOnlyList<IPAddress>> ResolveHostAsync(string host)
    {
        try
        {
            return await Dns.GetHostAddressesAsync(host);
        }
        catch
        {
            return Array.Empty<IPAddress>();
        }
    }

    private static async Task<string> PingHostAsync(string host)
    {
        try
        {
            using var ping = new Ping();
            var reply = await ping.SendPingAsync(host, 1500);

            return reply.Status == IPStatus.Success
                ? $"Доступен ({reply.RoundtripTime} мс)"
                : $"Недоступен ({reply.Status})";
        }
        catch (Exception ex)
        {
            return $"Ошибка проверки: {ex.Message}";
        }
    }

    private static string GetAddressType(IPAddress address)
    {
        if (IPAddress.IsLoopback(address))
        {
            return "Loopback";
        }

        if (address.AddressFamily == AddressFamily.InterNetworkV6)
        {
            if (address.IsIPv6LinkLocal)
            {
                return "Локальный IPv6 (link-local)";
            }

            if (address.IsIPv6Multicast)
            {
                return "Multicast IPv6";
            }

            return "Публичный IPv6";
        }

        var bytes = address.GetAddressBytes();

        if (bytes[0] == 10)
        {
            return "Локальный (10.0.0.0/8)";
        }

        if (bytes[0] == 172 && bytes[1] >= 16 && bytes[1] <= 31)
        {
            return "Локальный (172.16.0.0/12)";
        }

        if (bytes[0] == 192 && bytes[1] == 168)
        {
            return "Локальный (192.168.0.0/16)";
        }

        if (bytes[0] == 169 && bytes[1] == 254)
        {
            return "APIPA / link-local";
        }

        if (bytes[0] >= 224 && bytes[0] <= 239)
        {
            return "Multicast IPv4";
        }

        return "Публичный IPv4";
    }
}
