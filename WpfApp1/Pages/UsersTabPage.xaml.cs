using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace WpfApp1.Pages
{
    public partial class UsersTabPage : Page
    {
        public UsersTabPage()
        {
            InitializeComponent();
            List<Role> filterItems = Core.DB.Role.ToList();
            filterItems.Insert(0, new Role { ID = 0, Name = "Все роли" });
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
            IEnumerable<Users> list = Core.DB.Users.ToList();
            string text = TextBoxSearch.Text.Trim().ToLower();
            if (text != "")
                list = list.Where(x => x.Login.ToLower().Contains(text) || x.FIO.ToLower().Contains(text));
            int filterId = ComboBoxFilter.SelectedValue is int ? (int)ComboBoxFilter.SelectedValue : 0;
            if (filterId != 0)
                list = list.Where(x => x.RoleID == filterId);
            switch (ComboBoxSort.SelectedIndex)
            {
                case 1:
                    list = list.OrderByDescending(x => x.CreatedAt);
                    break;
                case 2:
                    list = list.OrderBy(x => x.Login);
                    break;
                default:
                    list = list.OrderBy(x => x.FIO);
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
            NavigationService.Navigate(new AddUserPage(null));
        }

        private void ButtonEdit_Click(object sender, RoutedEventArgs e)
        {
            Users selected = DataGridMain.SelectedItem as Users;
            if (selected == null)
            {
                Helper.Error("Выберите запись для редактирования!");
                return;
            }
            NavigationService.Navigate(new AddUserPage(selected));
        }

        private void ButtonDelete_Click(object sender, RoutedEventArgs e)
        {
            List<Users> selected = DataGridMain.SelectedItems.Cast<Users>().ToList();
            if (selected.Count == 0)
            {
                Helper.Error("Выберите записи для удаления!");
                return;
            }
            if (selected.Any(u => u.ID == Core.CurrentUser.ID))
            {
                Helper.Error("Нельзя удалить текущего пользователя!");
                return;
            }
            if (!Helper.Confirm("Вы точно хотите удалить выбранные записи (" + selected.Count + ")? Профиль клиента сохранится без учётной записи."))
                return;

            Core.DB.Users.RemoveRange(selected);
            if (Helper.Save())
            {
                Helper.Info("Данные успешно удалены!");
                UpdateGrid();
            }
        }
    }
}
