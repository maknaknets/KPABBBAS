using System.Windows;
using System.Windows.Controls;

namespace WpfApp1.Pages
{
    public partial class MenuPage : Page
    {
        public MenuPage()
        {
            InitializeComponent();
            TextBlockWelcome.Text = Core.CurrentUser.Role.Name + ": " + Core.CurrentUser.FIO;

            Visibility adminOnly = Helper.IsAdmin() ? Visibility.Visible : Visibility.Collapsed;
            ButtonUsers.Visibility = adminOnly;
            ButtonRoutes.Visibility = adminOnly;
            ButtonCargoTypes.Visibility = adminOnly;
            ButtonCities.Visibility = adminOnly;
            ButtonVehicleTypes.Visibility = adminOnly;
        }

        private void ButtonShipments_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new ShipmentTabPage());
        }

        private void ButtonPayments_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new PaymentTabPage());
        }

        private void ButtonClients_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new ClientTabPage());
        }

        private void ButtonVehicles_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new VehicleTabPage());
        }

        private void ButtonDrivers_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new DriverTabPage());
        }

        private void ButtonReports_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new ReportPage());
        }

        private void ButtonUsers_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new UsersTabPage());
        }

        private void ButtonRoutes_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new RouteTabPage());
        }

        private void ButtonCargoTypes_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new RefTabPage(typeof(CargoType), "Типы грузов"));
        }

        private void ButtonCities_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new RefTabPage(typeof(City), "Города"));
        }

        private void ButtonVehicleTypes_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new RefTabPage(typeof(VehicleType), "Типы транспорта"));
        }
    }
}
