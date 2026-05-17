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
    /// Логика взаимодействия для ProductPage.xaml
    /// </summary>
    public partial class ProductPage : Page
    {
        private ShoessEntities db;
        private bool isLoaded = false;
        public ProductPage()
        {
   

            InitializeComponent();
           // CheckEnvironment();
            db = ShoessEntities.GetContext();
            var поставщики = db.Поставщики.ToList();
            поставщики.Insert(0, new Поставщики { Наименование_поставщика = "Все поставщики", ID_поставщика = 0 });
            SupplierCB.ItemsSource = поставщики;
            SupplierCB.SelectedIndex = 0;
            UpdateAndFilterList();
            RestrictActions();
        }
        private void CheckEnvironment()
        {
            try
            {
                var sb = new System.Text.StringBuilder();

                sb.AppendLine("=== ДИАГНОСТИКА ОКРУЖЕНИЯ ===\n");

                // 1. Текущая директория
                sb.AppendLine($"1. Текущая директория: {Environment.CurrentDirectory}");

                // 2. Проверка файлов конфигурации
                string appConfigPath = System.IO.Path.Combine(Environment.CurrentDirectory, "App.config");
                string exeConfigPath = System.IO.Path.Combine(Environment.CurrentDirectory, "ObuvApp.exe.config");

                sb.AppendLine($"2. App.config существует: {System.IO.File.Exists(appConfigPath)}");
                sb.AppendLine($"   Путь: {appConfigPath}");
                sb.AppendLine($"3. ObuvApp.exe.config существует: {System.IO.File.Exists(exeConfigPath)}");
                sb.AppendLine($"   Путь: {exeConfigPath}");

                // 3. Чтение App.config вручную
                if (System.IO.File.Exists(appConfigPath))
                {
                    try
                    {
                        string content = System.IO.File.ReadAllText(appConfigPath);
                        sb.AppendLine($"4. App.config прочитан, размер: {content.Length} символов");

                        // Поиск строки подключения в файле
                        if (content.Contains("ShoessEntities"))
                        {
                            sb.AppendLine($"   Строка 'ShoessEntities' найдена в App.config");

                            // Простой парсинг строки подключения
                            int startIndex = content.IndexOf("ShoessEntities");
                            int endIndex = content.IndexOf("/>", startIndex);
                            if (endIndex > startIndex)
                            {
                                string connStringLine = content.Substring(startIndex, endIndex - startIndex);
                                sb.AppendLine($"   Строка подключения: {connStringLine}");
                            }
                        }
                        else
                        {
                            sb.AppendLine($"   Строка 'ShoessEntities' НЕ найдена в App.config");
                        }
                    }
                    catch (Exception ex)
                    {
                        sb.AppendLine($"4. Ошибка чтения App.config: {ex.Message}");
                    }
                }
                else
                {
                    sb.AppendLine($"4. App.config не найден для чтения");
                }

                // 5. Проверка exe.config
                if (System.IO.File.Exists(exeConfigPath))
                {
                    sb.AppendLine($"5. ObuvApp.exe.config существует и доступен");

                    try
                    {
                        string content = System.IO.File.ReadAllText(exeConfigPath);
                        if (content.Contains("ShoessEntities"))
                        {
                            sb.AppendLine($"   Строка 'ShoessEntities' найдена в ObuvApp.exe.config");
                        }
                    }
                    catch { }
                }
                else
                {
                    sb.AppendLine($"5. ObuvApp.exe.config не найден");
                }

                MessageBox.Show(sb.ToString(), "Диагностика окружения",
                    MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при диагностике: {ex.Message}",
                    "Ошибка диагностики", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void RestrictActions()
        {
            if (new int?[] { 3, 0}.Contains(GlawnMenu.loggedUser.id_роли))
            {
                MainPanel.Visibility = Visibility.Collapsed;
            }

            if (new int?[] {2, 3, 0}.Contains(GlawnMenu.loggedUser.id_роли))
            {
                AddButton.Visibility = Visibility.Collapsed;
            }
        }

        private void UpdateAndFilterList()
        {
            isLoaded = false;
            int selectedSort = SortCB.SelectedIndex;
            Поставщики поставщики = SupplierCB.SelectedItem as Поставщики;
            string searchQuery = SearchTB.Text.ToLower().Trim();

            List<Продукты> products = db.Продукты.ToList();

            if (!string.IsNullOrEmpty(searchQuery))
                products = products.Where(p => p.Производители.Наименование_производителя.ToLower().Contains(searchQuery)
                || p.Название_продукта.ToLower().Contains(searchQuery)
                || p.Описание_.ToLower().Contains(searchQuery)
                || p.Категории.Название_категории.ToLower().Contains(searchQuery)).ToList();

            switch (selectedSort)
            {
                case 1:
                    products = products.OrderBy(p => p.Кол_во_на_складе).ToList();
                    break;
                case 2:
                    products = products.OrderByDescending(p => p.Кол_во_на_складе).ToList();
                    break;
            }

            products = products.Where(p => p.Поставщики == поставщики || поставщики.ID_поставщика == 0).ToList();

            ProductList.ItemsSource = products;
            isLoaded = true;
        }

        private void SearchTB_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (isLoaded)
            {
                UpdateAndFilterList();
                ListSV.ScrollToTop();
            }
        }

        private void SortType_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (isLoaded)
            {
                UpdateAndFilterList();
                ListSV.ScrollToTop();
            }
        }

        private void Edit_MenuClick(object sender, RoutedEventArgs e)
        {
            Продукты product = ((MenuItem)sender).DataContext as Продукты;

            if (new ProductForm(product).ShowDialog() == true)
            {
                if (isLoaded)
                    UpdateAndFilterList();
            }
        }

        private void Delete_MenuClick(object sender, RoutedEventArgs e)
        {
            Продукты product = ((MenuItem)sender).DataContext as Продукты;

            if (product.Детали_заказов.Count > 0)
            {
                MessageBox.Show("Этот продукт заказан, его нельзя удалить", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            if (MessageBox.Show($"Вы точно хотите удалить {product.Название_продукта}?", "Удаление", MessageBoxButton.YesNo, MessageBoxImage.Warning) == MessageBoxResult.Yes)
            {
                db.Продукты.Remove(product);
                db.SaveChanges();
                if (isLoaded)
                    UpdateAndFilterList();
            }
        }

        private void AddButton_Click(object sender, RoutedEventArgs e)
        {
            if (new ProductForm(null).ShowDialog() == true)
            {
                if (isLoaded)
                    UpdateAndFilterList();
                SortCB.SelectedIndex = 0;
                ListSV.ScrollToBottom();
            }
        }

        private void ProductList_ContextMenuOpening(object sender, ContextMenuEventArgs e)
        {
            if (new int?[] {2, 3, 0}.Contains(GlawnMenu.loggedUser.id_роли))
            {
                e.Handled = true;
            }
        }
    }
}
