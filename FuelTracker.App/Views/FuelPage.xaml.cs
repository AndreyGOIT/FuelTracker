using FuelTracker.App.Models;
using FuelTracker.App.ViewModels;
using System;

namespace FuelTracker.App.Views;

public partial class FuelPage : ContentPage
{
    private FuelViewModel ViewModel => (FuelViewModel)BindingContext;

    public FuelPage()
    {
        InitializeComponent();
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await ViewModel.LoadAsync();
    }

    private async void OnAddClicked(object sender, EventArgs e)
    {
        if (int.TryParse(kmEntry.Text, out int km) &&
            decimal.TryParse(litersEntry.Text, out decimal liters) &&
            decimal.TryParse(amountEntry.Text, out decimal amount))
        {
            var entry = new FuelEntry
            {
                OdometerKm = km,
                Liters = liters,
                AmountEur = amount,
                DateUtc = DateTime.UtcNow
            };
            await ViewModel.AddEntryAsync(entry);

            kmEntry.Text = litersEntry.Text = amountEntry.Text = string.Empty;
        }
        else
        {
            await DisplayAlert("Invalid input", "Please fill in all fields correctly.", "OK");
        }
    }
}
