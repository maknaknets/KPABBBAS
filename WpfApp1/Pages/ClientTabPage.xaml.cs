using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace WpfApp1.Pages
{
    public partial class ClientTabPage : Page
    {
        public ClientTabPage()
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
            IEnumerable<Client> list = Core.DB.Client.ToList();
            string text = TextBoxSearch.Text.Trim().ToLower();
            if (text != "")
                list = list.Where(x => x.Name.ToLower().Contains(text) || x.Phone.Contains(text));

            switch (ComboBoxSort.SelectedIndex)
            {
                case 1:
                    list = list.OrderByDescending(x => x.Name);
                    break;
                default:
                    list = list.OrderBy(x => x.Name);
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
        }

        private void ButtonAdd_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new AddClientPage(null));
        }

        private void ButtonEdit_Click(object sender, RoutedEventArgs e)
        {
            Client selected = DataGridMain.SelectedItem as Client;
            if (selected == null)
            {
                Helper.Error("Выберите запись для редактирования!");
                return;
            }
            NavigationService.Navigate(new AddClientPage(selected));
        }

        private void ButtonDelete_Click(object sender, RoutedEventArgs e)
        {
            List<Client> selected = DataGridMain.SelectedItems.Cast<Client>().ToList();
            if (selected.Count == 0)
            {
                Helper.Error("Выберите записи для удаления!");
                return;
            }

            if (!Helper.Confirm("Вы точно хотите удалить выбранные записи (" + selected.Count + ")? Удалить клиента с заказами нельзя."))
                return;

            Core.DB.Client.RemoveRange(selected);
            if (Helper.Save())
            {
                Helper.Info("Данные успешно удалены!");
                UpdateGrid();
            }
        }
    }
}
