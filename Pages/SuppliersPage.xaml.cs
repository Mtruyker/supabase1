using ServiceCenter._0000;
using System;
using System.Data.Entity;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace ServiceCenter.Pages
{
    public partial class SuppliersPage : Page
    {
        private ServiceBitDBEntities _db;

        public SuppliersPage()
        {
            InitializeComponent();
            _db = ServiceBitDBEntities.GetContext();
            LoadData();
            SearchBox.TextChanged += SearchBox_TextChanged;
        }

        private void LoadData()
        {
            try
            {
                SuppliersGrid.ItemsSource = _db.Поставщики.ToList();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки данных: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void SearchBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            try
            {
                string search = SearchBox.Text.ToLower();

                if (string.IsNullOrWhiteSpace(search))
                {
                    SuppliersGrid.ItemsSource = _db.Поставщики.ToList();
                }
                else
                {
                    SuppliersGrid.ItemsSource = _db.Поставщики
                        .Where(s => s.Наименование.ToLower().Contains(search) ||
                                    (s.ИНН != null && s.ИНН.Contains(search)) ||
                                    (s.Телефон != null && s.Телефон.Contains(search)))
                        .ToList();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка поиска: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void SuppliersGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            BtnEdit.IsEnabled = SuppliersGrid.SelectedItem != null;
            BtnDelete.IsEnabled = SuppliersGrid.SelectedItem != null;
        }

        private void BtnAdd_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var dialog = new Windows.SupplierWindow(new Поставщики());
                if (dialog.ShowDialog() == true)
                {
                    LoadData();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при открытии окна добавления: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void BtnEdit_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (SuppliersGrid.SelectedItem is Поставщики supplier)
                {
                    var dialog = new Windows.SupplierWindow(supplier);
                    if (dialog.ShowDialog() == true)
                    {
                        LoadData();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при открытии окна редактирования: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void BtnDelete_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (SuppliersGrid.SelectedItem is Поставщики supplier)
                {
                    // Проверяем, есть ли связанные запчасти
                    var partsCount = _db.Номенклатура.Count(p => p.ID_Поставщика == supplier.ID_Поставщика);

                    string message = partsCount > 0
                        ? $"У поставщика есть {partsCount} запчастей. Удалить поставщика и все его запчасти?"
                        : $"Удалить поставщика {supplier.Наименование}?";

                    var result = MessageBox.Show(message,
                        "Подтверждение", MessageBoxButton.YesNo, MessageBoxImage.Question);

                    if (result == MessageBoxResult.Yes)
                    {
                        // Получаем все запчасти поставщика
                        var parts = _db.Номенклатура
                            .Where(p => p.ID_Поставщика == supplier.ID_Поставщика)
                            .ToList();

                        foreach (var part in parts)
                        {
                            // Удаляем остатки запчастей (используем цикл вместо RemoveRange)
                            var stocks = _db.Остатки
                                .Where(o => o.ID_Запчасти == part.ID_Запчасти)
                                .ToList();

                            foreach (var stock in stocks)
                            {
                                _db.Остатки.Remove(stock);
                            }

                            // Удаляем движения (используем цикл вместо RemoveRange)
                            var movements = _db.ДвиженияТоваров
                                .Where(m => m.ID_Запчасти == part.ID_Запчасти)
                                .ToList();

                            foreach (var movement in movements)
                            {
                                _db.ДвиженияТоваров.Remove(movement);
                            }
                        }

                        // Удаляем запчасти (используем цикл вместо RemoveRange)
                        foreach (var part in parts)
                        {
                            _db.Номенклатура.Remove(part);
                        }

                        // Удаляем поставщика
                        _db.Поставщики.Remove(supplier);

                        // Сохраняем изменения
                        _db.SaveChanges();

                        // Обновляем данные
                        LoadData();

                        MessageBox.Show("Поставщик и все связанные данные успешно удалены", "Успех",
                            MessageBoxButton.OK, MessageBoxImage.Information);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при удалении: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}