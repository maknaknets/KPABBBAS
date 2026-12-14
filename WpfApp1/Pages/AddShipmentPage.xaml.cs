using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace WpfApp1.Pages
{
    public partial class AddShipmentPage : Page
    {
        private Shipment _shipment;

        public AddShipmentPage(Shipment selectedShipment)
        {
            InitializeComponent();

            ComboBoxClient.ItemsSource = Core.DB.Client.ToList().OrderBy(c => c.Name).ToList();
            ComboBoxType.ItemsSource = Core.DB.CargoType.ToList();
            ComboBoxRoute.ItemsSource = Core.DB.Route.ToList();
            ComboBoxStatus.ItemsSource = Core.DB.OrderStatus.ToList();

            List<Vehicle> vehicles = Core.DB.Vehicle.ToList();
            vehicles.Insert(0, new Vehicle { ID = 0, PlateNumber = "не назначен" });
            ComboBoxVehicle.ItemsSource = vehicles;

            List<Driver> drivers = Core.DB.Driver.ToList();
            drivers.Insert(0, new Driver { ID = 0, FIO = "не назначен" });
            ComboBoxDriver.ItemsSource = drivers;

            DatePickerShip.DisplayDateEnd = DateTime.Today.AddYears(1);

            if (selectedShipment == null)
            {
                _shipment = new Shipment();
                Title = "Добавление заказа";
                ComboBoxVehicle.SelectedIndex = 0;
                ComboBoxDriver.SelectedIndex = 0;
                ComboBoxStatus.SelectedIndex = 0;
                DatePickerShip.SelectedDate = DateTime.Today.AddDays(1);
            }
            else
            {
                _shipment = selectedShipment;
                Title = "Редактирование заказа №" + _shipment.ID;
                TextBoxName.Text = _shipment.Name;
                ComboBoxClient.SelectedValue = _shipment.ClientID;
                ComboBoxType.SelectedValue = _shipment.CargoTypeID;
                ComboBoxRoute.SelectedValue = _shipment.RouteID;
                ComboBoxVehicle.SelectedValue = _shipment.VehicleID ?? 0;
                ComboBoxDriver.SelectedValue = _shipment.DriverID ?? 0;
                ComboBoxStatus.SelectedValue = _shipment.StatusID;
                DatePickerShip.SelectedDate = _shipment.ShipDate;
                TextBoxWeight.Text = _shipment.Weight.ToString();
                TextBoxPrice.Text = _shipment.Price.ToString();
            }
        }

        private void Digits_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            e.Handled = !Helper.IsDigits(e.Text);
        }

        private void ButtonSave_Click(object sender, RoutedEventArgs e)
        {
            StringBuilder errors = new StringBuilder();
            string name = TextBoxName.Text.Trim();
            int id = _shipment.ID;
            int weight;
            int price;

            if (name.Length < 2)
                errors.AppendLine("Укажите название груза (минимум 2 символа)!");
            if (ComboBoxClient.SelectedValue == null)
                errors.AppendLine("Выберите клиента!");
            if (ComboBoxType.SelectedValue == null)
                errors.AppendLine("Выберите тип груза!");
            if (ComboBoxRoute.SelectedValue == null)
                errors.AppendLine("Выберите маршрут!");
            if (ComboBoxStatus.SelectedValue == null)
                errors.AppendLine("Выберите статус!");
            if (DatePickerShip.SelectedDate == null)
                errors.AppendLine("Укажите дату перевозки!");
            if (!int.TryParse(TextBoxWeight.Text, out weight) || weight < 1 || weight > 40000)
                errors.AppendLine("Вес должен быть числом от 1 до 40000 кг!");
            if (!int.TryParse(TextBoxPrice.Text, out price) || price < 100 || price > 10000000)
                errors.AppendLine("Стоимость должна быть числом от 100 до 10 000 000 руб.!");

            int? vehicleId = Helper.ToNullableId(ComboBoxVehicle.SelectedValue);
            int? driverId = Helper.ToNullableId(ComboBoxDriver.SelectedValue);

            if (errors.Length == 0)
            {
                DateTime date = DatePickerShip.SelectedDate.Value.Date;
                string status = ((OrderStatus)ComboBoxStatus.SelectedItem).Name;
                DateTime created = id == 0 ? DateTime.Today : _shipment.CreatedDate;

                if (date < created)
                    errors.AppendLine("Дата перевозки не может быть раньше даты создания заказа (" + created.ToString("dd.MM.yyyy") + ")!");
                if ((status == "В пути" || status == "Доставлен") && (vehicleId == null || driverId == null))
                    errors.AppendLine("Для статуса «" + status + "» назначьте транспорт и водителя!");
                if (vehicleId != null)
                {
                    Vehicle vehicle = Core.DB.Vehicle.Find(vehicleId.Value);
                    if (weight > vehicle.CapacityKg)
                        errors.AppendLine("Вес груза превышает грузоподъёмность транспорта (" + vehicle.CapacityKg + " кг)!");
                }
                if (status != "Отменён")
                {
                    if (vehicleId != null && Core.DB.Shipment.ToList().Any(s => s.ID != id && s.VehicleID == vehicleId && s.ShipDate == date && s.OrderStatus.Name != "Отменён"))
                        errors.AppendLine("Этот транспорт уже занят на выбранную дату!");
                    if (driverId != null && Core.DB.Shipment.ToList().Any(s => s.ID != id && s.DriverID == driverId && s.ShipDate == date && s.OrderStatus.Name != "Отменён"))
                        errors.AppendLine("Этот водитель уже занят на выбранную дату!");
                }
            }

            if (errors.Length > 0)
            {
                Helper.Error(errors.ToString());
                return;
            }

            _shipment.Name = name;
            _shipment.ClientID = (int)ComboBoxClient.SelectedValue;
            _shipment.CargoTypeID = (int)ComboBoxType.SelectedValue;
            _shipment.RouteID = (int)ComboBoxRoute.SelectedValue;
            _shipment.VehicleID = vehicleId;
            _shipment.DriverID = driverId;
            _shipment.StatusID = (int)ComboBoxStatus.SelectedValue;
            _shipment.ShipDate = DatePickerShip.SelectedDate.Value.Date;
            _shipment.Weight = weight;
            _shipment.Price = price;
            if (id == 0)
            {
                _shipment.CreatedDate = DateTime.Today;
                Core.DB.Shipment.Add(_shipment);
            }

            if (Helper.Save())
            {
                Helper.Info("Данные успешно сохранены!");
                NavigationService.GoBack();
            }
        }

        private void ButtonClean_Click(object sender, RoutedEventArgs e)
        {
            TextBoxName.Text = "";
            ComboBoxClient.SelectedIndex = -1;
            ComboBoxType.SelectedIndex = -1;
            ComboBoxRoute.SelectedIndex = -1;
            ComboBoxVehicle.SelectedIndex = 0;
            ComboBoxDriver.SelectedIndex = 0;
            ComboBoxStatus.SelectedIndex = 0;
            DatePickerShip.SelectedDate = null;
            TextBoxWeight.Text = "";
            TextBoxPrice.Text = "";
        }
    }
}
