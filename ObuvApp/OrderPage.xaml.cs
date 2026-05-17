using ObuvApp.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace ObuvApp
{
    /// <summary>
    /// Логика взаимодействия для OrderPage.xaml
    /// </summary>
    public partial class OrderPage : Page
    {
        private ShoessEntities db;
        public OrderPage()
        {
            InitializeComponent();
            db = Context.GetContext();
            OrderList.ItemsSource = db.Заказы.ToList();
            RestrictActions();
        }

        private void RestrictActions()
        {
            if (new int?[] { 2, 3, 0 }.Contains(GlawnMenu.loggedUser.id_роли))
            {
                AddButton.Visibility = Visibility.Collapsed;
            }
        }

        private void Edit_MenuClick(object sender, RoutedEventArgs e)
        {
            Заказы заказы = ((MenuItem)sender).DataContext as Заказы;

            if (new OrderForm(заказы).ShowDialog() == true)
            {
                OrderList.ItemsSource = db.Заказы.ToList();
            }
        }

        private void Delete_MenuClick(object sender, RoutedEventArgs e)
        {
            Заказы заказы = ((MenuItem)sender).DataContext as Заказы;

            if (MessageBox.Show($"Вы точно хотите удалить заказ c {(string.IsNullOrEmpty(заказы.Артикул) ? "пустым артикулом" : $"артикулом: {заказы.Артикул}")}?", "Удаление", MessageBoxButton.YesNo, MessageBoxImage.Warning) == MessageBoxResult.Yes)
            {
                db.Заказы.Remove(заказы);
                db.SaveChanges();
                OrderList.ItemsSource = db.Заказы.ToList();
            }
        }

        private void AddButton_Click(object sender, RoutedEventArgs e)
        {
            if (new OrderForm(null).ShowDialog() == true)
            {
                OrderList.ItemsSource = db.Заказы.ToList();
                ListSV.ScrollToBottom();
            }
        }

        private void OrderList_ContextMenuOpening(object sender, ContextMenuEventArgs e)
        {
            if (new int?[] { 2, 3, 0 }.Contains(GlawnMenu.loggedUser.id_роли))
            {
                e.Handled = true;
            }
        }
    }
}
