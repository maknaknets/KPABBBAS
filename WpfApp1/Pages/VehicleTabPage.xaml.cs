using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace WpfApp1.Pages
{
    public partial class VehicleTabPage : Page
    {
        public VehicleTabPage()
        {
            InitializeComponent();
            List<VehicleType> filterItems = Core.DB.VehicleType.ToList();
            filterItems.Insert(0, new VehicleType { ID = 0, Name = "Все типы" });
            ComboBoxFilter.ItemsSource = filterItems;
            ComboBoxFilter.SelectedIndex = 0;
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
            IEnumerable<Vehicle> list = Core.DB.Vehicle.ToList();
            string text = TextBoxSearch.Text.Trim().ToLower();
            if (text != "")
                list = list.Where(x => x.PlateNumber.ToLower().Contains(text) || x.Brand.ToLower().Contains(text));
            int filterId = ComboBoxFilter.SelectedValue is int ? (int)ComboBoxFilter.SelectedValue : 0;
            if (filterId != 0)
                list = list.Where(x => x.VehicleTypeID == filterId);
            switch (ComboBoxSort.SelectedIndex)
            {
                case 1:
                    list = list.OrderBy(x => x.CapacityKg);
                    break;
                case 2:
                    list = list.OrderByDescending(x => x.CapacityKg);
                    break;
                case 3:
                    list = list.OrderByDescending(x => x.ProductionYear);
                    break;
                default:
                    list = list.OrderBy(x => x.PlateNumber);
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
            ComboBoxFilter.SelectedIndex = 0;
        }

        private void ButtonAdd_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new AddVehiclePage(null));
        }

        private void ButtonEdit_Click(object sender, RoutedEventArgs e)
        {
            Vehicle selected = DataGridMain.SelectedItem as Vehicle;
            if (selected == null)
            {
                Helper.Error("Выберите запись для редактирования!");
                return;
            }
            NavigationService.Navigate(new AddVehiclePage(selected));
        }

        private void ButtonDelete_Click(object sender, RoutedEventArgs e)
        {
            List<Vehicle> selected = DataGridMain.SelectedItems.Cast<Vehicle>().ToList();
            if (selected.Count == 0)
            {
                Helper.Error("Выберите записи для удаления!");
                return;
            }

            if (!Helper.Confirm("Вы точно хотите удалить выбранные записи (" + selected.Count + ")? У связанных заказов транспорт станет не назначен."))
                return;

            Core.DB.Vehicle.RemoveRange(selected);
            if (Helper.Save())
            {
                Helper.Info("Данные успешно удалены!");
                UpdateGrid();
            }
        }
    }
}
