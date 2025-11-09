using FuelTracker.App.Views;

namespace FuelTracker.App
{
    public partial class App : Application
    {
        public App(FuelListPage page)
        {
            InitializeComponent();
            MainPage = new NavigationPage(page);
        }
    }
}
