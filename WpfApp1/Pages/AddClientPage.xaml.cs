using System.Linq;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace WpfApp1.Pages
{
    public partial class AddClientPage : Page
    {
        private Client _client;

        public AddClientPage(Client selectedClient)
        {
            InitializeComponent();
            if (selectedClient == null)
            {
                _client = new Client();
                Title = "Добавление клиента";
            }
            else
            {
                _client = selectedClient;
                Title = "Редактирование клиента";
                TextBoxName.Text = _client.Name;
                TextBoxPhone.Text = _client.Phone;
                TextBoxEmail.Text = _client.Email;
            }
        }

        private void Phone_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            e.Handled = !Helper.IsPhoneText(e.Text);
        }

        private void ButtonSave_Click(object sender, RoutedEventArgs e)
        {
            string name = TextBoxName.Text.Trim();
            string phone = TextBoxPhone.Text.Trim();
            string email = TextBoxEmail.Text.Trim();
            int id = _client.ID;
            StringBuilder errors = new StringBuilder();

            if (name.Length < 2)
                errors.AppendLine("Укажите название или ФИО клиента (минимум 2 символа)!");
            if (!Helper.IsPhone(phone))
                errors.AppendLine("Телефон должен быть в формате +79991234567!");
            else if (Core.DB.Client.Any(c => c.Phone == phone && c.ID != id))
                errors.AppendLine("Клиент с таким телефоном уже существует!");
            if (email != "" && !Helper.IsEmail(email))
                errors.AppendLine("Введите корректный email!");

            if (errors.Length > 0)
            {
                Helper.Error(errors.ToString());
                return;
            }

            _client.Name = name;
            _client.Phone = phone;
            _client.Email = email == "" ? null : email;
            if (id == 0)
                Core.DB.Client.Add(_client);

            if (Helper.Save())
            {
                Helper.Info("Данные успешно сохранены!");
                NavigationService.GoBack();
            }
        }

        private void ButtonClean_Click(object sender, RoutedEventArgs e)
        {
            TextBoxName.Text = "";
            TextBoxPhone.Text = "";
            TextBoxEmail.Text = "";
        }
    }
}
