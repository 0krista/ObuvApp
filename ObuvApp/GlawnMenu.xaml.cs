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
    /// Логика взаимодействия для GlawnMenu.xaml
    /// </summary>
    public partial class GlawnMenu : Window
    {
        public static Пользователи loggedUser;

        public GlawnMenu(Пользователи пользователи)
        {
            InitializeComponent();
            loggedUser = пользователи;
            if (loggedUser.ID_пользователя != 0)
            {
                UserNameTB.Text = $"{loggedUser.Имя} {loggedUser.Фамилия[0]}. {loggedUser.Отчество[0]}.";
            }
            else
            {
                UserNameTB.Text = "Гость";
            }
            ProductFrame.Navigate(new ProductPage());
            if (new int?[] { 1, 2 }.Contains(loggedUser.id_роли))
            {
                OrderTab.Visibility = Visibility.Visible;
                OrderFrame.Navigate(new OrderPage());
            }
        }

        private void Logout_Click(object sender, RoutedEventArgs e)
        {
            new LoginWindow().Show();
            Close();
        }
    }
}
