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
    public partial class ProductForm : Window
    {
        private ShoessEntities db;
        private Продукты product;
        private bool isNew;
        public ProductForm(Продукты product)
        {
            InitializeComponent();
            db = ShoessEntities.GetContext();
            SupplierCB.ItemsSource = db.Поставщики.ToList();
            ManufacturerCB.ItemsSource = db.Производители.ToList();
            UnitCB.ItemsSource = db.Единицы.ToList();
            CategoryCB.ItemsSource = db.Категории.ToList();
            if (product != null)
            {
                this.product = product;
                DiscountTB.Text = $"{this.product.Активная_Скидка * 100:F0}%";
                SupplierCB.SelectedItem = this.product.Поставщики;
                ManufacturerCB.SelectedItem = this.product.Производители;
                UnitCB.SelectedItem = this.product.Единицы;
                CategoryCB.SelectedItem = this.product.Категории;
                Title = "Редактирование продукта";
                isNew = false;
            }
            else
            {
                this.product = new Продукты { ID_продукта = db.Продукты.Max(p => p.ID_продукта) + 1 };
                SupplierCB.SelectedIndex = 0;
                ManufacturerCB.SelectedIndex = 0;
                UnitCB.SelectedIndex = 0;
                CategoryCB.SelectedIndex = 0;
                isNew = true;
            }
            DataContext = this.product;
        }

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrEmpty(product.Артикул) || string.IsNullOrEmpty(product.Название_продукта) || string.IsNullOrEmpty(product.Описание_))
            {
                MessageBox.Show("Не все поля заполнены", "Ошибка сохранения", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            product.id_поставщика = (SupplierCB.SelectedItem as Поставщики).ID_поставщика;
            product.id_производителя = (ManufacturerCB.SelectedItem as Производители).ID_производителя;
            product.id_единицы = (UnitCB.SelectedItem as Единицы).ID_единицы;
            product.id_категории = (CategoryCB.SelectedItem as Категории).ID_категории;
            product.Активная_Скидка = (double?)(decimal.Parse(DiscountTB.Text.TrimEnd(new char[] { '%' })) / 100);
            if (!isNew)
            {
                db.Entry(product).State = System.Data.Entity.EntityState.Modified;
            }
            else
            {
                db.Продукты.Add(product);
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
        private void ChangeImage_Click(object sender, RoutedEventArgs e)
        {
            OpenFileDialog fileDialog = new OpenFileDialog();
            fileDialog.Filter = "Все файлы (*.*)|*.*";
            if (fileDialog.ShowDialog() == true)
            {
                File.Copy(fileDialog.FileName, $"{AppContext.BaseDirectory}Images\\{fileDialog.SafeFileName}", true);
                product.Изображение = $"/Images/{fileDialog.SafeFileName}";
                ProductImage.Source = new BitmapImage(new Uri(AppContext.BaseDirectory + product.Изображение));
            }
        }
    }
}
