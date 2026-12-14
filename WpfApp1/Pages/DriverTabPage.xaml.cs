using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace WpfApp1.Pages
{
    public partial class DriverTabPage : Page
    {
        public DriverTabPage()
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
            IEnumerable<Driver> list = Core.DB.Driver.ToList();
            string text = TextBoxSearch.Text.Trim().ToLower();
            if (text != "")
                list = list.Where(x => x.FIO.ToLower().Contains(text) || x.Phone.Contains(text));

            switch (ComboBoxSort.SelectedIndex)
            {
                case 1:
                    list = list.OrderByDescending(x => x.ExperienceYears);
                    break;
                case 2:
                    list = list.OrderBy(x => x.ExperienceYears);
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
        }

        private void ButtonAdd_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new AddDriverPage(null));
        }

        private void ButtonEdit_Click(object sender, RoutedEventArgs e)
        {
            Driver selected = DataGridMain.SelectedItem as Driver;
            if (selected == null)
            {
                Helper.Error("Выберите запись для редактирования!");
                return;
            }
            NavigationService.Navigate(new AddDriverPage(selected));
        }

        private void ButtonDelete_Click(object sender, RoutedEventArgs e)
        {
            List<Driver> selected = DataGridMain.SelectedItems.Cast<Driver>().ToList();
            if (selected.Count == 0)
            {
                Helper.Error("Выберите записи для удаления!");
                return;
            }

            if (!Helper.Confirm("Вы точно хотите удалить выбранные записи (" + selected.Count + ")? У связанных заказов водитель станет не назначен."))
                return;

            Core.DB.Driver.RemoveRange(selected);
            if (Helper.Save())
            {
                Helper.Info("Данные успешно удалены!");
                UpdateGrid();
            }
        }
    }
}
