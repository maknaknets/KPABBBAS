using System.Linq;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace WpfApp1.Pages
{
    public partial class AddRoutePage : Page
    {
        private Route _route;

        public AddRoutePage(Route selectedRoute)
        {
            InitializeComponent();
            ComboBoxFrom.ItemsSource = Core.DB.City.ToList();
            ComboBoxTo.ItemsSource = Core.DB.City.ToList();

            if (selectedRoute == null)
            {
                _route = new Route();
                Title = "Добавление маршрута";
            }
            else
            {
                _route = selectedRoute;
                Title = "Редактирование маршрута";
                ComboBoxFrom.SelectedValue = _route.FromCityID;
                ComboBoxTo.SelectedValue = _route.ToCityID;
                TextBoxDistance.Text = _route.DistanceKm.ToString();
            }
        }

        private void Digits_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            e.Handled = !Helper.IsDigits(e.Text);
        }

        private void ButtonSave_Click(object sender, RoutedEventArgs e)
        {
            int id = _route.ID;
            int distance;
            StringBuilder errors = new StringBuilder();

            if (ComboBoxFrom.SelectedValue == null || ComboBoxTo.SelectedValue == null)
                errors.AppendLine("Выберите города отправления и назначения!");
            else if ((int)ComboBoxFrom.SelectedValue == (int)ComboBoxTo.SelectedValue)
                errors.AppendLine("Города отправления и назначения должны отличаться!");
            else
            {
                int from = (int)ComboBoxFrom.SelectedValue;
                int to = (int)ComboBoxTo.SelectedValue;
                if (Core.DB.Route.Any(r => r.FromCityID == from && r.ToCityID == to && r.ID != id))
                    errors.AppendLine("Такой маршрут уже существует!");
            }
            if (!int.TryParse(TextBoxDistance.Text, out distance) || distance < 1 || distance > 10000)
                errors.AppendLine("Расстояние должно быть числом от 1 до 10000 км!");

            if (errors.Length > 0)
            {
                Helper.Error(errors.ToString());
                return;
            }

            _route.FromCityID = (int)ComboBoxFrom.SelectedValue;
            _route.ToCityID = (int)ComboBoxTo.SelectedValue;
            _route.DistanceKm = distance;
            if (id == 0)
                Core.DB.Route.Add(_route);

            if (Helper.Save())
            {
                Helper.Info("Данные успешно сохранены!");
                NavigationService.GoBack();
            }
        }

        private void ButtonClean_Click(object sender, RoutedEventArgs e)
        {
            ComboBoxFrom.SelectedIndex = -1;
            ComboBoxTo.SelectedIndex = -1;
            TextBoxDistance.Text = "";
        }
    }
}
