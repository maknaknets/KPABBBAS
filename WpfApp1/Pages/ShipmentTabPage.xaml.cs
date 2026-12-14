using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace WpfApp1.Pages
{
    public partial class ShipmentTabPage : Page
    {
        public ShipmentTabPage()
        {
            InitializeComponent();
            List<OrderStatus> filterItems = Core.DB.OrderStatus.ToList();
            filterItems.Insert(0, new OrderStatus { ID = 0, Name = "Все статусы" });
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
            IEnumerable<Shipment> list = Core.DB.Shipment.ToList();
            string text = TextBoxSearch.Text.Trim().ToLower();
            if (text != "")
                list = list.Where(x => x.Name.ToLower().Contains(text) || x.Client.Name.ToLower().Contains(text));
            int filterId = ComboBoxFilter.SelectedValue is int ? (int)ComboBoxFilter.SelectedValue : 0;
            if (filterId != 0)
                list = list.Where(x => x.StatusID == filterId);
            switch (ComboBoxSort.SelectedIndex)
            {
                case 1:
                    list = list.OrderBy(x => x.ShipDate);
                    break;
                case 2:
                    list = list.OrderBy(x => x.Price);
                    break;
                case 3:
                    list = list.OrderByDescending(x => x.Price);
                    break;
                default:
                    list = list.OrderByDescending(x => x.ShipDate);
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
            NavigationService.Navigate(new AddShipmentPage(null));
        }

        private void ButtonEdit_Click(object sender, RoutedEventArgs e)
        {
            Shipment selected = DataGridMain.SelectedItem as Shipment;
            if (selected == null)
            {
                Helper.Error("Выберите запись для редактирования!");
                return;
            }
            NavigationService.Navigate(new AddShipmentPage(selected));
        }

        private void ButtonDelete_Click(object sender, RoutedEventArgs e)
        {
            List<Shipment> selected = DataGridMain.SelectedItems.Cast<Shipment>().ToList();
            if (selected.Count == 0)
            {
                Helper.Error("Выберите записи для удаления!");
                return;
            }

            if (!Helper.Confirm("Вы точно хотите удалить выбранные записи (" + selected.Count + ")?"))
                return;

            Core.DB.Shipment.RemoveRange(selected);
            if (Helper.Save())
            {
                Helper.Info("Данные успешно удалены!");
                UpdateGrid();
            }
        }
    }
}
