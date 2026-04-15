using System.Collections.ObjectModel;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Input;
using AnalyzatorSetevyhPodklyucheniy.Models;
using AnalyzatorSetevyhPodklyucheniy.Services;

namespace AnalyzatorSetevyhPodklyucheniy;

public partial class MainWindow : Window
{
    private readonly NetworkAnalyzerService _networkAnalyzerService = new();
    private readonly ObservableCollection<InterfaceInfo> _interfaces = [];
    private readonly ObservableCollection<UrlHistoryEntry> _history = [];

    public MainWindow()
    {
        InitializeComponent();

        InterfacesListBox.ItemsSource = _interfaces;
        HistoryListBox.ItemsSource = _history;

        Opened += async (_, _) =>
        {
            LoadInterfaces();
            await AnalyzeCurrentUrlAsync();
        };
    }

    private void LoadInterfaces()
    {
        _interfaces.Clear();

        foreach (var item in _networkAnalyzerService.GetInterfaces())
        {
            _interfaces.Add(item);
        }

        if (_interfaces.Count > 0)
        {
            InterfacesListBox.SelectedItem = _interfaces[0];
            ShowInterface(_interfaces[0]);
        }
    }

    private void ShowInterface(InterfaceInfo selected)
    {
        InterfaceNameText.Text = selected.Name;
        InterfaceDescriptionText.Text = selected.Description;
        InterfaceTypeText.Text = selected.InterfaceType;
        InterfaceStatusText.Text = selected.OperationalStatus;
        InterfaceSpeedText.Text = selected.Speed;
        InterfaceMacText.Text = selected.MacAddress;
        InterfaceIpText.Text = selected.IpAddress;
        InterfaceMaskText.Text = selected.SubnetMask;
        InterfaceGatewayText.Text = selected.Gateway;
    }

    private void InterfacesListBox_SelectionChanged(object? sender, SelectionChangedEventArgs e)
    {
        if (InterfacesListBox.SelectedItem is InterfaceInfo selected)
        {
            ShowInterface(selected);
        }
    }

    private void RefreshInterfaces_Click(object? sender, RoutedEventArgs e)
    {
        LoadInterfaces();
    }

    private async void AnalyzeUrl_Click(object? sender, RoutedEventArgs e)
    {
        await AnalyzeCurrentUrlAsync();
    }

    private async void UrlTextBox_KeyDown(object? sender, KeyEventArgs e)
    {
        if (e.Key != Key.Enter)
        {
            return;
        }

        e.Handled = true;
        await AnalyzeCurrentUrlAsync();
    }

    private async Task AnalyzeCurrentUrlAsync()
    {
        SetLoadingState();

        var result = await _networkAnalyzerService.AnalyzeUrlAsync(UrlTextBox.Text ?? string.Empty);

        if (!result.IsSuccess)
        {
            ResultStatusText.Text = result.ErrorMessage;
            ClearResultFields();
            return;
        }

        ResultStatusText.Text = "URL успешно проанализирован.";
        ResultSchemeText.Text = result.Scheme;
        ResultHostText.Text = result.Host;
        ResultPortText.Text = result.Port;
        ResultPathText.Text = result.Path;
        ResultQueryText.Text = result.Query;
        ResultFragmentText.Text = result.Fragment;
        ResultAddressTypeText.Text = result.AddressType;
        ResultPingText.Text = result.PingStatus;
        ResultDnsText.Text = result.DnsInfo;

        _history.Insert(0, new UrlHistoryEntry
        {
            CheckedAt = DateTime.Now,
            Source = result.Input,
            Host = result.Host,
            AddressType = result.AddressType,
            PingStatus = result.PingStatus
        });

        while (_history.Count > 10)
        {
            _history.RemoveAt(_history.Count - 1);
        }
    }

    private void SetLoadingState()
    {
        ResultStatusText.Text = "Выполняется анализ...";
        ResultSchemeText.Text = string.Empty;
        ResultHostText.Text = string.Empty;
        ResultPortText.Text = string.Empty;
        ResultPathText.Text = string.Empty;
        ResultQueryText.Text = string.Empty;
        ResultFragmentText.Text = string.Empty;
        ResultAddressTypeText.Text = string.Empty;
        ResultPingText.Text = string.Empty;
        ResultDnsText.Text = string.Empty;
    }

    private void ClearResultFields()
    {
        ResultSchemeText.Text = string.Empty;
        ResultHostText.Text = string.Empty;
        ResultPortText.Text = string.Empty;
        ResultPathText.Text = string.Empty;
        ResultQueryText.Text = string.Empty;
        ResultFragmentText.Text = string.Empty;
        ResultAddressTypeText.Text = string.Empty;
        ResultPingText.Text = string.Empty;
        ResultDnsText.Text = string.Empty;
    }
}
