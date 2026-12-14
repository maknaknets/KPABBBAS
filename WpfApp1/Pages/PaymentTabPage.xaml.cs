using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace WpfApp1.Pages
{
    public partial class PaymentTabPage : Page
    {
        public PaymentTabPage()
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
            IEnumerable<Payment> list = Core.DB.Payment.ToList();
            string text = TextBoxSearch.Text.Trim().ToLower();
            if (text != "")
                list = list.Where(x => x.Shipment.Name.ToLower().Contains(text) || x.Shipment.Client.Name.ToLower().Contains(text));
            if (ComboBoxFilter.SelectedIndex > 0)
            {
                string method = ((ComboBoxItem)ComboBoxFilter.SelectedItem).Content.ToString();
                list = list.Where(x => x.Method == method);
            }
            switch (ComboBoxSort.SelectedIndex)
            {
                case 1:
                    list = list.OrderBy(x => x.PayDate);
                    break;
                case 2:
                    list = list.OrderBy(x => x.Amount);
                    break;
                case 3:
                    list = list.OrderByDescending(x => x.Amount);
                    break;
                default:
                    list = list.OrderByDescending(x => x.PayDate);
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
            NavigationService.Navigate(new AddPaymentPage(null));
        }

        private void ButtonEdit_Click(object sender, RoutedEventArgs e)
        {
            Payment selected = DataGridMain.SelectedItem as Payment;
            if (selected == null)
            {
                Helper.Error("Выберите запись для редактирования!");
                return;
            }
            NavigationService.Navigate(new AddPaymentPage(selected));
        }

        private void ButtonDelete_Click(object sender, RoutedEventArgs e)
        {
            List<Payment> selected = DataGridMain.SelectedItems.Cast<Payment>().ToList();
            if (selected.Count == 0)
            {
                Helper.Error("Выберите записи для удаления!");
                return;
            }

            if (!Helper.Confirm("Вы точно хотите удалить выбранные записи (" + selected.Count + ")?"))
                return;

            Core.DB.Payment.RemoveRange(selected);
            if (Helper.Save())
            {
                Helper.Info("Данные успешно удалены!");
                UpdateGrid();
            }
        }
    }
}
