using System;
using System.Linq;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace WpfApp1.Pages
{
    public partial class AddPaymentPage : Page
    {
        private Payment _payment;

        public AddPaymentPage(Payment selectedPayment)
        {
            InitializeComponent();
            ComboBoxShipment.ItemsSource = Core.DB.Shipment.ToList().OrderByDescending(s => s.ID).ToList();
            ComboBoxMethod.ItemsSource = new string[] { "Наличные", "Безналичный", "Карта" };
            DatePickerPay.DisplayDateEnd = DateTime.Today;

            if (selectedPayment == null)
            {
                _payment = new Payment();
                Title = "Добавление оплаты";
                DatePickerPay.SelectedDate = DateTime.Today;
                ComboBoxMethod.SelectedIndex = 0;
            }
            else
            {
                _payment = selectedPayment;
                Title = "Редактирование оплаты";
                ComboBoxShipment.SelectedValue = _payment.ShipmentID;
                DatePickerPay.SelectedDate = _payment.PayDate;
                TextBoxAmount.Text = _payment.Amount.ToString();
                ComboBoxMethod.SelectedItem = _payment.Method;
            }
        }

        private void Digits_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            e.Handled = !Helper.IsDigits(e.Text);
        }

        private void ButtonSave_Click(object sender, RoutedEventArgs e)
        {
            StringBuilder errors = new StringBuilder();
            int id = _payment.ID;
            int amount;

            if (ComboBoxShipment.SelectedValue == null)
                errors.AppendLine("Выберите заказ!");
            if (DatePickerPay.SelectedDate == null)
                errors.AppendLine("Укажите дату оплаты!");
            if (ComboBoxMethod.SelectedItem == null)
                errors.AppendLine("Выберите способ оплаты!");
            if (!int.TryParse(TextBoxAmount.Text, out amount) || amount < 1 || amount > 10000000)
                errors.AppendLine("Сумма должна быть числом от 1 до 10 000 000 руб.!");

            if (errors.Length == 0)
            {
                int shipmentId = (int)ComboBoxShipment.SelectedValue;
                Shipment shipment = Core.DB.Shipment.Find(shipmentId);
                int alreadyPaid = Core.DB.Payment.ToList().Where(p => p.ShipmentID == shipmentId && p.ID != id).Sum(p => p.Amount);
                if (shipment.OrderStatus.Name == "Отменён")
                    errors.AppendLine("Нельзя принять оплату по отменённому заказу!");
                else if (alreadyPaid + amount > shipment.Price)
                    errors.AppendLine("Сумма превышает остаток по заказу. Осталось оплатить: " + (shipment.Price - alreadyPaid) + " руб.");
            }

            if (errors.Length > 0)
            {
                Helper.Error(errors.ToString());
                return;
            }

            _payment.ShipmentID = (int)ComboBoxShipment.SelectedValue;
            _payment.PayDate = DatePickerPay.SelectedDate.Value.Date;
            _payment.Amount = amount;
            _payment.Method = ComboBoxMethod.SelectedItem.ToString();
            if (id == 0)
                Core.DB.Payment.Add(_payment);

            if (Helper.Save())
            {
                Helper.Info("Данные успешно сохранены!");
                NavigationService.GoBack();
            }
        }

        private void ButtonClean_Click(object sender, RoutedEventArgs e)
        {
            ComboBoxShipment.SelectedIndex = -1;
            DatePickerPay.SelectedDate = null;
            TextBoxAmount.Text = "";
            ComboBoxMethod.SelectedIndex = -1;
        }
    }
}
