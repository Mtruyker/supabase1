using ServiceCenter._0000;
using System;
using System.Data.Entity;
using System.Linq;
using System.Windows;

namespace ServiceCenter.Windows
{
    public partial class ClientTypesWindow : Window
    {
        private ServiceBitDBEntities _db;

        public ClientTypesWindow()
        {
            InitializeComponent();
            _db = ServiceBitDBEntities.GetContext();
            LoadData();
        }

        private void LoadData()
        {
            try
            {
                TypesGrid.ItemsSource = _db.ТипыКлиентов
                    .OrderBy(t => t.ID_ТипаКлиента)
                    .ToList();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки данных: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void TypesGrid_SelectionChanged(object sender, System.Windows.Controls.SelectionChangedEventArgs e)
        {
            bool hasSelection = TypesGrid.SelectedItem != null;
            BtnEdit.IsEnabled = hasSelection;
            BtnDelete.IsEnabled = hasSelection;
        }

        private void BtnAdd_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new EditClientTypeWindow(new ТипыКлиентов());
            if (dialog.ShowDialog() == true)
            {
                LoadData();
            }
        }

        private void BtnEdit_Click(object sender, RoutedEventArgs e)
        {
            if (TypesGrid.SelectedItem is ТипыКлиентов selectedType)
            {
                var dialog = new EditClientTypeWindow(selectedType);
                if (dialog.ShowDialog() == true)
                {
                    LoadData();
                }
            }
        }

        private void BtnDelete_Click(object sender, RoutedEventArgs e)
        {
            if (TypesGrid.SelectedItem is ТипыКлиентов selectedType)
            {
                var result = MessageBox.Show($"Удалить тип клиента '{selectedType.Наименование}'?",
                    "Подтверждение", MessageBoxButton.YesNo, MessageBoxImage.Question);

                if (result == MessageBoxResult.Yes)
                {
                    try
                    {
                        // Проверяем, есть ли клиенты с этим типом
                        if (_db.Клиенты.Any(c => c.ID_ТипаКлиента == selectedType.ID_ТипаКлиента))
                        {
                            MessageBox.Show("Нельзя удалить тип, который используется клиентами",
                                "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                            return;
                        }

                        _db.ТипыКлиентов.Remove(selectedType);
                        _db.SaveChanges();
                        LoadData();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Ошибка при удалении: {ex.Message}", "Ошибка",
                            MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                }
            }
        }

        private void BtnClose_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}