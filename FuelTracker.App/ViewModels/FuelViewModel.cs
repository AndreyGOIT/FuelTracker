using FuelTracker.App.Models;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Net.Http.Json;
using System.Threading.Tasks;

namespace FuelTracker.App.ViewModels;

public class FuelViewModel : INotifyPropertyChanged
{
    private const string ApiBaseAddress = "https://localhost:7260/"; // ????????? backend
    public ObservableCollection<FuelEntry> FuelEntries { get; } = new();

    private readonly HttpClient _http = new() { BaseAddress = new Uri(ApiBaseAddress) };

    public async Task LoadAsync()
    {
        var entries = await _http.GetFromJsonAsync<List<FuelEntry>>("api/fuelentries");
        if (entries is null) return;

        FuelEntries.Clear();
        foreach (var e in entries)
            FuelEntries.Add(e);
    }

    public async Task AddEntryAsync(FuelEntry entry)
    {
        var response = await _http.PostAsJsonAsync("api/fuelentries", entry);
        response.EnsureSuccessStatusCode();
        await LoadAsync();
    }

    public event PropertyChangedEventHandler? PropertyChanged;
}
