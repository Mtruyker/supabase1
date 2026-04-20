using ServiceCenter._0000;
using ServiceCenter.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace ServiceCenter.Pages
{
    public partial class OrdersPage : Page
    {
        private readonly OrdersSupabaseService _ordersService;
        private List<Заказы> _orders;

        public OrdersPage()
        {
            InitializeComponent();
            _ordersService = new OrdersSupabaseService();

            LoadFilters();
            LoadData();
            SearchBox.TextChanged += SearchBox_TextChanged;
        }

        private void LoadFilters()
        {
            try
            {
                var stages = _ordersService.GetOrderStages();
                stages.Insert(0, new ЭтапыЗаказа { Наименование = "Все этапы", ID_Этапа = 0 });

                FilterStage.ItemsSource = stages;
                FilterStage.DisplayMemberPath = "Наименование";
                FilterStage.SelectedValuePath = "ID_Этапа";
                FilterStage.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки фильтров: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void LoadData()
        {
            try
            {
                _orders = _ordersService.GetOrders();
                ApplyFilters();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки данных: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void ApplyFilters()
        {
            var filtered = _orders ?? new List<Заказы>();

            if (FilterStage.SelectedValue is int stageId && stageId != 0)
            {
                filtered = filtered.Where(o => o.ID_ТекущегоЭтапа == stageId).ToList();
            }

            var search = SearchBox.Text?.Trim().ToLower();
            if (!string.IsNullOrWhiteSpace(search))
            {
                filtered = filtered.Where(o =>
                    (!string.IsNullOrEmpty(o.НомерЗаказа) && o.НомерЗаказа.ToLower().Contains(search)) ||
                    (!string.IsNullOrEmpty(o.Клиенты?.ФИО) && o.Клиенты.ФИО.ToLower().Contains(search)) ||
                    (!string.IsNullOrEmpty(o.Клиенты?.НаименованиеОрганизации) && o.Клиенты.НаименованиеОрганизации.ToLower().Contains(search))
                ).ToList();
            }

            var orderViewModels = filtered.Select(o => new OrderViewModel
            {
                ID_Заказа = o.ID_Заказа,
                НомерЗаказа = o.НомерЗаказа,
                ДатаСоздания = o.ДатаСоздания ?? DateTime.MinValue,
                Клиент = GetClientDisplayName(o.Клиенты),
                ТипЗаказа = o.ТипыЗаказов?.Наименование ?? "Не указан",
                Этап = o.ЭтапыЗаказа?.Наименование ?? "Не указан",
                ОбщаяСумма = o.ОбщаяСумма ?? 0,
                Примечание = o.Примечание
            }).ToList();

            OrdersGrid.ItemsSource = orderViewModels;
        }

        private static string GetClientDisplayName(Клиенты client)
        {
            if (client == null) return "Не указан";

            if (!string.IsNullOrEmpty(client.ФИО))
                return client.ФИО;

            if (!string.IsNullOrEmpty(client.НаименованиеОрганизации))
                return client.НаименованиеОрганизации;

            return "Без имени";
        }

        private void FilterStage_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            ApplyFilters();
        }

        private void SearchBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            ApplyFilters();
        }

        private void OrdersGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            var hasSelection = OrdersGrid.SelectedItem != null;
            BtnEdit.IsEnabled = hasSelection;
            BtnDelete.IsEnabled = hasSelection;
        }

        private void BtnAdd_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var dialog = new Windows.OrderWindow(new Заказы());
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
                if (!(OrdersGrid.SelectedItem is OrderViewModel selectedOrder))
                {
                    return;
                }

                var order = _ordersService.GetOrderById(selectedOrder.ID_Заказа);
                if (order == null)
                {
                    MessageBox.Show("Заказ не найден.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                var dialog = new Windows.OrderWindow(order);
                if (dialog.ShowDialog() == true)
                {
                    LoadData();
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
                if (!(OrdersGrid.SelectedItem is OrderViewModel selectedOrder))
                {
                    return;
                }

                var result = MessageBox.Show($"Удалить заказ №{selectedOrder.НомерЗаказа}?",
                    "Подтверждение", MessageBoxButton.YesNo, MessageBoxImage.Question);

                if (result != MessageBoxResult.Yes)
                {
                    return;
                }

                _ordersService.DeleteOrder(selectedOrder.ID_Заказа);
                LoadData();

                MessageBox.Show("Заказ успешно удален", "Успех",
                    MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при удалении: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }

    public class OrderViewModel
    {
        public int ID_Заказа { get; set; }
        public string НомерЗаказа { get; set; }
        public DateTime ДатаСоздания { get; set; }
        public string Клиент { get; set; }
        public string ТипЗаказа { get; set; }
        public string Этап { get; set; }
        public decimal ОбщаяСумма { get; set; }
        public string Примечание { get; set; }
    }
}
