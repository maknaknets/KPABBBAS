using System;
using System.Linq;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace WpfApp1.Pages
{
    public partial class AddVehiclePage : Page
    {
        private Vehicle _vehicle;

        public AddVehiclePage(Vehicle selectedVehicle)
        {
            InitializeComponent();
            ComboBoxType.ItemsSource = Core.DB.VehicleType.ToList();

            if (selectedVehicle == null)
            {
                _vehicle = new Vehicle();
                Title = "Добавление транспорта";
            }
            else
            {
                _vehicle = selectedVehicle;
                Title = "Редактирование транспорта";
                TextBoxPlate.Text = _vehicle.PlateNumber;
                ComboBoxType.SelectedValue = _vehicle.VehicleTypeID;
                TextBoxBrand.Text = _vehicle.Brand;
                TextBoxYear.Text = _vehicle.ProductionYear.ToString();
                TextBoxCapacity.Text = _vehicle.CapacityKg.ToString();
            }
        }

        private void Plate_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            e.Handled = !Helper.IsPlateText(e.Text);
        }

        private void Digits_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            e.Handled = !Helper.IsDigits(e.Text);
        }

        private void ButtonSave_Click(object sender, RoutedEventArgs e)
        {
            string plate = TextBoxPlate.Text.Trim().ToUpper();
            string brand = TextBoxBrand.Text.Trim();
            int id = _vehicle.ID;
            int year;
            int capacity;
            StringBuilder errors = new StringBuilder();

            if (!Helper.IsPlate(plate))
                errors.AppendLine("Госномер должен быть в формате А123ВС77!");
            else if (Core.DB.Vehicle.Any(v => v.PlateNumber == plate && v.ID != id))
                errors.AppendLine("Транспорт с таким госномером уже существует!");
            if (ComboBoxType.SelectedValue == null)
                errors.AppendLine("Выберите тип транспорта!");
            if (brand.Length < 2)
                errors.AppendLine("Укажите марку (минимум 2 символа)!");
            if (!int.TryParse(TextBoxYear.Text, out year) || year < 1990 || year > DateTime.Today.Year)
                errors.AppendLine("Год выпуска должен быть числом от 1990 до " + DateTime.Today.Year + "!");
            if (!int.TryParse(TextBoxCapacity.Text, out capacity) || capacity < 100 || capacity > 40000)
                errors.AppendLine("Грузоподъёмность должна быть числом от 100 до 40000 кг!");

            if (errors.Length > 0)
            {
                Helper.Error(errors.ToString());
                return;
            }

            _vehicle.PlateNumber = plate;
            _vehicle.VehicleTypeID = (int)ComboBoxType.SelectedValue;
            _vehicle.Brand = brand;
            _vehicle.ProductionYear = year;
            _vehicle.CapacityKg = capacity;
            if (id == 0)
                Core.DB.Vehicle.Add(_vehicle);

            if (Helper.Save())
            {
                Helper.Info("Данные успешно сохранены!");
                NavigationService.GoBack();
            }
        }

        private void ButtonClean_Click(object sender, RoutedEventArgs e)
        {
            TextBoxPlate.Text = "";
            ComboBoxType.SelectedIndex = -1;
            TextBoxBrand.Text = "";
            TextBoxYear.Text = "";
            TextBoxCapacity.Text = "";
        }
    }
}
