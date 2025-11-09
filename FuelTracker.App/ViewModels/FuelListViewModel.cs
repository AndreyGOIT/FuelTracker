using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using FuelTracker.App.Models;
using FuelTracker.App.Services;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Globalization;
using System.Windows.Input;

namespace FuelTracker.App.ViewModels;

public class FuelListViewModel : INotifyPropertyChanged
{
    private readonly IFuelApiService _api;

    public ObservableCollection<FuelEntry> Entries { get; } = new();

    public ICommand LoadCommand { get; }
    public ICommand AddCommand { get; }

    public FuelListViewModel(IFuelApiService api)
    {
        _api = api;

        LoadCommand = new Command(async () => await LoadAsync());
        AddCommand = new Command(async () => await AddAsync());
    }

    public async Task LoadAsync()
    {
        var items = await _api.GetAllAsync();
        Entries.Clear();
        foreach (var i in items) Entries.Add(i);
    }

    public async Task AddAsync()
    {
        // (позже добавим заполнение полей из UI)
    }

    public event PropertyChangedEventHandler? PropertyChanged;
}

