using System.Linq;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace WpfApp1.Pages
{
    public partial class AddUserPage : Page
    {
        private Users _user;

        public AddUserPage(Users selectedUser)
        {
            InitializeComponent();
            ComboBoxRole.ItemsSource = Core.DB.Role.ToList();

            if (selectedUser == null)
            {
                _user = new Users();
                Title = "Добавление пользователя";
                ComboBoxRole.SelectedIndex = 0;
            }
            else
            {
                _user = selectedUser;
                Title = "Редактирование пользователя";
                TextBoxLogin.Text = _user.Login;
                TextBoxFio.Text = _user.FIO;
                TextBoxPhoto.Text = _user.Photo;
                ComboBoxRole.SelectedValue = _user.RoleID;
            }
        }

        private void Fio_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            e.Handled = !Helper.IsFioText(e.Text);
        }

        private void ButtonSave_Click(object sender, RoutedEventArgs e)
        {
            string login = TextBoxLogin.Text.Trim();
            string fio = TextBoxFio.Text.Trim();
            int id = _user.ID;
            bool isNew = id == 0;
            StringBuilder errors = new StringBuilder();

            if (!Helper.IsLogin(login))
                errors.AppendLine("Логин: 3-30 символов, только английские буквы и цифры!");
            else if (Core.DB.Users.Any(u => u.Login == login && u.ID != id))
                errors.AppendLine("Пользователь с таким логином уже существует!");

            if (!Helper.IsFio(fio))
                errors.AppendLine("ФИО должно содержать только буквы, пробелы и дефис!");

            if (ComboBoxRole.SelectedValue == null)
                errors.AppendLine("Выберите роль!");
            else if (!isNew && id == Core.CurrentUser.ID && (int)ComboBoxRole.SelectedValue != _user.RoleID)
                errors.AppendLine("Нельзя менять роль текущего пользователя!");

            if (isNew || PasswordBoxUser.Password.Length > 0)
            {
                string error = Helper.CheckPassword(PasswordBoxUser.Password);
                if (error != null)
                    errors.AppendLine(error);
            }

            if (errors.Length > 0)
            {
                Helper.Error(errors.ToString());
                return;
            }

            _user.Login = login;
            _user.FIO = fio;
            _user.RoleID = (int)ComboBoxRole.SelectedValue;
            _user.Photo = string.IsNullOrWhiteSpace(TextBoxPhoto.Text) ? null : TextBoxPhoto.Text.Trim();
            if (PasswordBoxUser.Password.Length > 0)
                _user.Password = Helper.GetHash(PasswordBoxUser.Password);

            if (isNew)
                Core.DB.Users.Add(_user);

            if (Helper.Save())
            {
                Helper.Info("Данные успешно сохранены!");
                NavigationService.GoBack();
            }
        }

        private void ButtonClean_Click(object sender, RoutedEventArgs e)
        {
            TextBoxLogin.Text = "";
            PasswordBoxUser.Clear();
            ComboBoxRole.SelectedIndex = 0;
            TextBoxFio.Text = "";
            TextBoxPhoto.Text = "";
        }
    }
}
