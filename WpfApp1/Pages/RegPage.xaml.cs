using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace WpfApp1.Pages
{
    public partial class RegPage : Page
    {
        public RegPage()
        {
            InitializeComponent();
        }

        private void Field_Changed(object sender, RoutedEventArgs e)
        {
            Helper.UpdateHint(sender);
        }

        private void Phone_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            e.Handled = !Helper.IsPhoneText(e.Text);
        }

        private void ButtonReg_Click(object sender, RoutedEventArgs e)
        {
            string login = TextBoxLogin.Text.Trim();
            string name = TextBoxFio.Text.Trim();
            string phone = TextBoxPhone.Text.Trim();

            if (login == "" || name == "" || phone == "" || PasswordBox1.Password == "" || PasswordBox2.Password == "")
            {
                Helper.Error("Заполните все поля!");
                return;
            }
            if (!Helper.IsLogin(login))
            {
                Helper.Error("Логин: 3-30 символов, только английские буквы и цифры!");
                return;
            }
            if (name.Length < 2)
            {
                Helper.Error("Название или ФИО должно содержать минимум 2 символа!");
                return;
            }
            if (!Helper.IsPhone(phone))
            {
                Helper.Error("Телефон должен быть в формате +79991234567!");
                return;
            }
            if (Core.DB.Users.Any(u => u.Login == login))
            {
                Helper.Error("Пользователь с таким логином уже существует!");
                return;
            }
            if (Core.DB.Client.Any(c => c.Phone == phone))
            {
                Helper.Error("Клиент с таким телефоном уже зарегистрирован!");
                return;
            }
            string error = Helper.CheckPassword(PasswordBox1.Password);
            if (error != null)
            {
                Helper.Error(error);
                return;
            }
            if (PasswordBox1.Password != PasswordBox2.Password)
            {
                Helper.Error("Пароли не совпадают!");
                return;
            }

            Users user = new Users();
            user.Login = login;
            user.Password = Helper.GetHash(PasswordBox1.Password);
            user.RoleID = Core.DB.Role.First(r => r.Name == "Клиент").ID;
            user.FIO = name;

            Client client = new Client();
            client.Name = name;
            client.Phone = phone;
            client.Users = user;
            Core.DB.Client.Add(client);

            if (Helper.Save())
            {
                Helper.Info("Вы зарегистрированы как клиент! Теперь можно войти.");
                NavigationService.GoBack();
            }
        }
    }
}
