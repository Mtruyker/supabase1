using ServiceCenter._0000;
using System;
using System.Data.Entity;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace ServiceCenter.Windows
{
    public partial class OrderTypesWindow : Window
    {
        private ServiceBitDBEntities _db;

        public OrderTypesWindow()
        {
            InitializeComponent();
            _db = ServiceBitDBEntities.GetContext();
            LoadData();
        }

        private void LoadData()
        {
            try
            {
                TypesGrid.ItemsSource = _db.ТипыЗаказов
                    .OrderBy(t => t.ID_ТипаЗаказа)
                    .ToList();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки данных: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void TypesGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            bool hasSelection = TypesGrid.SelectedItem != null;
            BtnEdit.IsEnabled = hasSelection;
            BtnDelete.IsEnabled = hasSelection;
        }

        private void BtnAdd_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var dialog = new EditOrderTypeWindow(new ТипыЗаказов());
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
                if (TypesGrid.SelectedItem is ТипыЗаказов selectedType)
                {
                    var dialog = new EditOrderTypeWindow(selectedType);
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
                if (TypesGrid.SelectedItem is ТипыЗаказов selectedType)
                {
                    var result = MessageBox.Show($"Удалить тип заказа '{selectedType.Наименование}'?",
                        "Подтверждение", MessageBoxButton.YesNo, MessageBoxImage.Question);

                    if (result == MessageBoxResult.Yes)
                    {
                        // Проверяем, есть ли заказы с этим типом
                        if (_db.Заказы.Any(o => o.ID_ТипаЗаказа == selectedType.ID_ТипаЗаказа))
                        {
                            MessageBox.Show("Нельзя удалить тип, который используется в заказах",
                                "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                            return;
                        }

                        _db.ТипыЗаказов.Remove(selectedType);
                        _db.SaveChanges();
                        LoadData();

                        MessageBox.Show("Тип заказа успешно удален", "Успех",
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

        private void BtnClose_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}