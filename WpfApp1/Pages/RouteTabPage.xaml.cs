using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace WpfApp1.Pages
{
    public partial class RouteTabPage : Page
    {
        public RouteTabPage()
        {
            InitializeComponent();

            IsVisibleChanged += Page_IsVisibleChanged;
            UpdateGrid();
        }

        private void Page_IsVisibleChanged(object sender, DependencyPropertyChangedEventArgs e)
        {
            if ((bool)e.NewValue)
                UpdateGrid();
        }

        private void UpdateGrid()
        {
            if (!IsInitialized)
                return;
            IEnumerable<Route> list = Core.DB.Route.ToList();
            string text = TextBoxSearch.Text.Trim().ToLower();
            if (text != "")
                list = list.Where(x => x.Title.ToLower().Contains(text));

            switch (ComboBoxSort.SelectedIndex)
            {
                case 1:
                    list = list.OrderBy(x => x.DistanceKm);
                    break;
                case 2:
                    list = list.OrderByDescending(x => x.DistanceKm);
                    break;
                default:
                    list = list.OrderBy(x => x.Title);
                    break;
            }
            DataGridMain.ItemsSource = list.ToList();
        }

        private void Filter_Changed(object sender, RoutedEventArgs e)
        {
            if (!IsInitialized)
                return;
            if (sender == TextBoxSearch)
                Helper.UpdateHint(sender);
            UpdateGrid();
        }

        private void ButtonReset_Click(object sender, RoutedEventArgs e)
        {
            TextBoxSearch.Text = "";
            ComboBoxSort.SelectedIndex = 0;
        }

        private void ButtonAdd_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new AddRoutePage(null));
        }

        private void ButtonEdit_Click(object sender, RoutedEventArgs e)
        {
            Route selected = DataGridMain.SelectedItem as Route;
            if (selected == null)
            {
                Helper.Error("Выберите запись для редактирования!");
                return;
            }
            NavigationService.Navigate(new AddRoutePage(selected));
        }

        private void ButtonDelete_Click(object sender, RoutedEventArgs e)
        {
            List<Route> selected = DataGridMain.SelectedItems.Cast<Route>().ToList();
            if (selected.Count == 0)
            {
                Helper.Error("Выберите записи для удаления!");
                return;
            }

            if (!Helper.Confirm("Вы точно хотите удалить выбранные записи (" + selected.Count + ")? Удалить маршрут с заказами нельзя."))
                return;

            Core.DB.Route.RemoveRange(selected);
            if (Helper.Save())
            {
                Helper.Info("Данные успешно удалены!");
                UpdateGrid();
            }
        }
    }
}
