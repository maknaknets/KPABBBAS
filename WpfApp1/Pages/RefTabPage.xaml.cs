using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace WpfApp1.Pages
{
    public partial class RefTabPage : Page
    {
        private Type _type;
        private string _title;

        public RefTabPage(Type type, string title)
        {
            InitializeComponent();
            _type = type;
            _title = title;
            Title = title;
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
            IEnumerable<IRef> list = ((IEnumerable)Core.DB.Set(_type)).Cast<IRef>();
            string text = TextBoxSearch.Text.Trim().ToLower();
            if (text != "")
                list = list.Where(x => x.Name.ToLower().Contains(text));
            if (ComboBoxSort.SelectedIndex == 1)
                list = list.OrderByDescending(x => x.Name);
            else
                list = list.OrderBy(x => x.Name);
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
            NavigationService.Navigate(new AddRefPage(_type, null, _title));
        }

        private void ButtonEdit_Click(object sender, RoutedEventArgs e)
        {
            IRef selected = DataGridMain.SelectedItem as IRef;
            if (selected == null)
            {
                Helper.Error("Выберите запись для редактирования!");
                return;
            }
            NavigationService.Navigate(new AddRefPage(_type, selected, _title));
        }

        private void ButtonDelete_Click(object sender, RoutedEventArgs e)
        {
            List<IRef> selected = DataGridMain.SelectedItems.Cast<IRef>().ToList();
            if (selected.Count == 0)
            {
                Helper.Error("Выберите записи для удаления!");
                return;
            }
            if (!Helper.Confirm("Вы точно хотите удалить выбранные записи (" + selected.Count + ")? Если они используются в других таблицах, удаление будет невозможно."))
                return;

            foreach (IRef item in selected)
                Core.DB.Set(_type).Remove(item);
            if (Helper.Save())
            {
                Helper.Info("Данные успешно удалены!");
                UpdateGrid();
            }
        }
    }
}
