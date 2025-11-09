using FuelTracker.App.ViewModels;

namespace FuelTracker.App.Views;

public partial class FuelListPage : ContentPage
{
    public FuelListPage(FuelListViewModel vm)
    {
        InitializeComponent();
        BindingContext = vm;
    }
}