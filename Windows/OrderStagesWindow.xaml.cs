using ServiceCenter._0000;
using System;
using System.Data.Entity;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace ServiceCenter.Windows
{
    public partial class OrderStagesWindow : Window
    {
        private ServiceBitDBEntities _db;

        public OrderStagesWindow()
        {
            InitializeComponent();
            _db = ServiceBitDBEntities.GetContext();
            LoadData();
        }

        private void LoadData()
        {
            try
            {
                StagesGrid.ItemsSource = _db.ЭтапыЗаказа
                    .OrderBy(s => s.ID_Этапа)
                    .ToList();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки данных: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void StagesGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            bool hasSelection = StagesGrid.SelectedItem != null;
            BtnEdit.IsEnabled = hasSelection;
            BtnDelete.IsEnabled = hasSelection;
        }

        private void BtnAdd_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var dialog = new EditOrderStageWindow(new ЭтапыЗаказа());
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
                if (StagesGrid.SelectedItem is ЭтапыЗаказа selectedStage)
                {
                    var dialog = new EditOrderStageWindow(selectedStage);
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
                if (StagesGrid.SelectedItem is ЭтапыЗаказа selectedStage)
                {
                    var result = MessageBox.Show($"Удалить этап '{selectedStage.Наименование}'?",
                        "Подтверждение", MessageBoxButton.YesNo, MessageBoxImage.Question);

                    if (result == MessageBoxResult.Yes)
                    {
                        // Проверяем, есть ли заказы на этом этапе
                        if (_db.Заказы.Any(o => o.ID_ТекущегоЭтапа == selectedStage.ID_Этапа))
                        {
                            MessageBox.Show("Нельзя удалить этап, который используется в заказах",
                                "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                            return;
                        }

                        _db.ЭтапыЗаказа.Remove(selectedStage);
                        _db.SaveChanges();
                        LoadData();

                        MessageBox.Show("Этап успешно удален", "Успех",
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