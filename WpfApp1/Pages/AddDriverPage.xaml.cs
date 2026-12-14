using System.Linq;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace WpfApp1.Pages
{
    public partial class AddDriverPage : Page
    {
        private Driver _driver;

        public AddDriverPage(Driver selectedDriver)
        {
            InitializeComponent();
            if (selectedDriver == null)
            {
                _driver = new Driver();
                Title = "Добавление водителя";
            }
            else
            {
                _driver = selectedDriver;
                Title = "Редактирование водителя";
                TextBoxFio.Text = _driver.FIO;
                TextBoxPhone.Text = _driver.Phone;
                TextBoxLicense.Text = _driver.LicenseNumber;
                TextBoxExperience.Text = _driver.ExperienceYears.ToString();
            }
        }

        private void Fio_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            e.Handled = !Helper.IsFioText(e.Text);
        }

        private void Phone_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            e.Handled = !Helper.IsPhoneText(e.Text);
        }

        private void Digits_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            e.Handled = !Helper.IsDigits(e.Text);
        }

        private void ButtonSave_Click(object sender, RoutedEventArgs e)
        {
            string fio = TextBoxFio.Text.Trim();
            string phone = TextBoxPhone.Text.Trim();
            string license = TextBoxLicense.Text.Trim();
            int id = _driver.ID;
            int experience;
            StringBuilder errors = new StringBuilder();

            if (!Helper.IsFio(fio))
                errors.AppendLine("ФИО должно содержать только буквы, пробелы и дефис!");
            if (!Helper.IsPhone(phone))
                errors.AppendLine("Телефон должен быть в формате +79991234567!");
            else if (Core.DB.Driver.Any(d => d.Phone == phone && d.ID != id))
                errors.AppendLine("Водитель с таким телефоном уже существует!");
            if (license.Length != 10)
                errors.AppendLine("Номер водительского удостоверения должен состоять из 10 цифр!");
            else if (Core.DB.Driver.Any(d => d.LicenseNumber == license && d.ID != id))
                errors.AppendLine("Водитель с таким номером удостоверения уже существует!");
            if (!int.TryParse(TextBoxExperience.Text, out experience) || experience < 0 || experience > 50)
                errors.AppendLine("Стаж должен быть числом от 0 до 50 лет!");

            if (errors.Length > 0)
            {
                Helper.Error(errors.ToString());
                return;
            }

            _driver.FIO = fio;
            _driver.Phone = phone;
            _driver.LicenseNumber = license;
            _driver.ExperienceYears = experience;
            if (id == 0)
                Core.DB.Driver.Add(_driver);

            if (Helper.Save())
            {
                Helper.Info("Данные успешно сохранены!");
                NavigationService.GoBack();
            }
        }

        private void ButtonClean_Click(object sender, RoutedEventArgs e)
        {
            TextBoxFio.Text = "";
            TextBoxPhone.Text = "";
            TextBoxLicense.Text = "";
            TextBoxExperience.Text = "";
        }
    }
}
