using Microsoft.Win32;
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
using System.Windows.Shapes;
using Path = System.IO.Path;

namespace ObuvApp
{
    /// <summary>
    /// Логика взаимодействия для ProductForm.xaml
    /// </summary>
    public partial class OrderForm : Window
    {
        private ShoessEntities db;
        private Заказы заказы;
        private bool isNew;
        public OrderForm(Заказы заказы)
        {
            InitializeComponent();
            db = Context.GetContext();
            LocationsCB.ItemsSource = db.Места_доставки.ToList();
            if (заказы != null)
            {
                this.заказы = заказы;
                LocationsCB.SelectedItem = this.заказы.Места_доставки;
                switch (this.заказы.статус_заказа)
                {
                    case true:
                        StatusCB.SelectedIndex = 1;
                        break;
                    case false:
                        StatusCB.SelectedIndex = 0;
                        break;
                }
                Title = "Редактирование заказа";
                isNew = false;
            }
            else
            {
                this.заказы = new Заказы { ID_заказа = db.Заказы.Max(p => p.ID_заказа) + 1, дата_заказа = DateTime.Today, дата_доставки = DateTime.Today.AddDays(1), id_пользователя = GlawnMenu.loggedUser.ID_пользователя };
                StatusCB.SelectedIndex = 0;
                LocationsCB.SelectedIndex = 0;
                isNew = true;
            }
            DataContext = this.заказы;
        }

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            заказы.id_адресса_доставки = (LocationsCB.SelectedItem as Места_доставки).ID_адреса;
            switch (StatusCB.SelectedIndex)
            {
                case 0:
                    заказы.статус_заказа = false;
                    break;
                case 1:
                    заказы.статус_заказа = true;
                    break;
            }

            if (!isNew)
            {
                db.Entry(заказы).State = System.Data.Entity.EntityState.Modified;
            }
            else
            {
                db.Заказы.Add(заказы);
            }
            db.SaveChanges();
            DialogResult = true;
            Close();
        }

        private void Cancel_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }
    }
}
