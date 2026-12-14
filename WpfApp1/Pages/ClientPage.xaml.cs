using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace WpfApp1.Pages
{
    public partial class ClientPage : Page
    {
        private int _clientId;

        public ClientPage()
        {
            InitializeComponent();
            Title = "Мои заказы - " + Core.CurrentUser.FIO;

            int userId = Core.CurrentUser.ID;
            Client client = Core.DB.Client.FirstOrDefault(c => c.UserID == userId);
            if (client == null)
                Helper.Error("Для вашей учётной записи не найден профиль клиента. Обратитесь к администратору.");
            else
                _clientId = client.ID;

            List<OrderStatus> statuses = Core.DB.OrderStatus.ToList();
            statuses.Insert(0, new OrderStatus { ID = 0, Name = "Все статусы" });
            ComboBoxStatus.ItemsSource = statuses;
            ComboBoxStatus.SelectedIndex = 0;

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
            int statusId = ComboBoxStatus.SelectedValue is int ? (int)ComboBoxStatus.SelectedValue : 0;
            List<Shipment> list = new List<Shipment>();
            if (_clientId != 0)
                list = Helper.GetShipments(_clientId, TextBoxSearch.Text, ComboBoxSort.SelectedIndex, statusId);
            DataGridMain.ItemsSource = list;
            TextBlockTotal.Text = "Заказов: " + list.Count + ". Общая стоимость: " + list.Sum(s => s.Price) +
                                  " руб. Оплачено: " + list.Sum(s => s.PaidAmount) + " руб.";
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
            ComboBoxStatus.SelectedIndex = 0;
        }
    }
}
