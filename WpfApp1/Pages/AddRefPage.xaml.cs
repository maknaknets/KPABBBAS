using System;
using System.Collections;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace WpfApp1.Pages
{
    public partial class AddRefPage : Page
    {
        private Type _type;
        private IRef _item;

        public AddRefPage(Type type, IRef selectedItem, string title)
        {
            InitializeComponent();
            _type = type;
            if (selectedItem == null)
            {
                _item = (IRef)Activator.CreateInstance(_type);
                Title = "Добавление: " + title;
            }
            else
            {
                _item = selectedItem;
                Title = "Редактирование: " + title;
                TextBoxName.Text = _item.Name;
            }
        }

        private void ButtonSave_Click(object sender, RoutedEventArgs e)
        {
            string name = TextBoxName.Text.Trim();
            int id = _item.ID;

            if (name.Length < 2)
            {
                Helper.Error("Название должно содержать минимум 2 символа!");
                return;
            }
            bool exists = ((IEnumerable)Core.DB.Set(_type)).Cast<IRef>().Any(r => r.Name.ToLower() == name.ToLower() && r.ID != id);
            if (exists)
            {
                Helper.Error("Такая запись уже существует!");
                return;
            }

            _item.Name = name;
            if (id == 0)
                Core.DB.Set(_type).Add(_item);

            if (Helper.Save())
            {
                Helper.Info("Данные успешно сохранены!");
                NavigationService.GoBack();
            }
        }

        private void ButtonClean_Click(object sender, RoutedEventArgs e)
        {
            TextBoxName.Text = "";
        }
    }
}
