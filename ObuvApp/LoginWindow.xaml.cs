using ObuvApp.Model;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace ObuvApp
{
    /// <summary>
    /// Логика взаимодействия для LoginWindow.xaml
    /// </summary>
    public partial class LoginWindow : Window
    {
        private ShoessEntities db;
        public LoginWindow()
        {
            InitializeComponent();
            db = new ShoessEntities();
        }

        private void LoginButton_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrEmpty(LoginBox.Text) || string.IsNullOrEmpty(PasswordBox.Password))
            {
                MessageBox.Show("Введите логин и пароль", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            if (VerifyUser(LoginBox.Text, PasswordBox.Password, out Пользователи user))
            {
                new GlawnMenu(user).Show();
                Close();
            }
            else
            {
                PasswordBox.Password = "";
                MessageBox.Show("Неправильный логин или пароль", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
        private bool VerifyUser(string login, string password, out Пользователи пользователи)
        {
            пользователи = db.Пользователи.FirstOrDefault(u => u.Логин == login);

            if (пользователи != null)
            {
                return password == пользователи.Пароль;
            }
            else
            {
                return false;
            }
        }

        private void GuestButton_Click(object sender, RoutedEventArgs e)
        {
            Пользователи пользователи = new Пользователи { Логин = "guest", id_роли = 0 };
            new GlawnMenu(пользователи).Show();
            Close();
        }
    }
}
