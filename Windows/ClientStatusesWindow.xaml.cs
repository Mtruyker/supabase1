using ServiceCenter._0000;
using System;
using System.Data.Entity;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace ServiceCenter.Windows
{
    /// <summary>
    /// Логика взаимодействия для ClientStatusesWindow.xaml
    /// </summary>
    public partial class ClientStatusesWindow : Window
    {
        private ServiceBitDBEntities _db;

        public ClientStatusesWindow()
        {
            InitializeComponent();
            _db = ServiceBitDBEntities.GetContext();
            LoadData();
        }

        private void LoadData()
        {
            try
            {
                StatusesGrid.ItemsSource = _db.СтатусыКлиентов
                    .OrderBy(s => s.ID_Статуса)
                    .ToList();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки данных: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void StatusesGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            bool hasSelection = StatusesGrid.SelectedItem != null;
            BtnEdit.IsEnabled = hasSelection;
            BtnDelete.IsEnabled = hasSelection;
        }

        private void BtnAdd_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var dialog = new EditClientStatusWindow(new СтатусыКлиентов());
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
                if (StatusesGrid.SelectedItem is СтатусыКлиентов selectedStatus)
                {
                    var dialog = new EditClientStatusWindow(selectedStatus);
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
                if (StatusesGrid.SelectedItem is СтатусыКлиентов selectedStatus)
                {
                    var result = MessageBox.Show($"Удалить статус клиента '{selectedStatus.Наименование}'?",
                        "Подтверждение", MessageBoxButton.YesNo, MessageBoxImage.Question);

                    if (result == MessageBoxResult.Yes)
                    {
                        // Проверяем, есть ли клиенты с этим статусом
                        if (_db.Клиенты.Any(c => c.ID_Статуса == selectedStatus.ID_Статуса))
                        {
                            MessageBox.Show("Нельзя удалить статус, который используется клиентами",
                                "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                            return;
                        }

                        _db.СтатусыКлиентов.Remove(selectedStatus);
                        _db.SaveChanges();
                        LoadData();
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