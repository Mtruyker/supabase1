using ServiceCenter._0000;
using ServiceCenter.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;

namespace ServiceCenter.Windows
{
    public partial class OrderWindow : Window
    {
        private readonly Заказы _order;
        private readonly OrdersSupabaseService _ordersService;
        private readonly bool _isNew;
        private readonly List<OrderItemViewModel> _orderItems;

        public OrderWindow(Заказы order)
        {
            InitializeComponent();
            _ordersService = new OrdersSupabaseService();
            _order = order;
            _isNew = order.ID_Заказа == 0;
            _orderItems = new List<OrderItemViewModel>();

            LoadComboBoxes();

            if (_isNew)
            {
                TitleTextBlock.Text = "Добавление нового заказа";
                Title = "Добавление заказа";
                OrderNumberBox.Text = GenerateOrderNumber();

                if (OrderTypeCombo.Items.Count > 0) OrderTypeCombo.SelectedIndex = 0;
                if (StageCombo.Items.Count > 0) StageCombo.SelectedIndex = 0;
            }
            else
            {
                TitleTextBlock.Text = "Редактирование заказа";
                Title = "Редактирование заказа";
                LoadOrderData();
            }

            UpdateTotalAmount();
        }

        private static string GenerateOrderNumber()
        {
            return $"ЗАКАЗ-{DateTime.Now:yyyyMMdd}-{new Random().Next(1000, 9999)}";
        }

        private void LoadComboBoxes()
        {
            try
            {
                var clients = _ordersService.GetClients()
                    .Select(c => new ClientViewModel
                    {
                        ID_Клиента = c.ID_Клиента,
                        ФИО = c.ФИО,
                        НаименованиеОрганизации = c.НаименованиеОрганизации,
                        Телефон = c.Телефон,
                        DisplayName = !string.IsNullOrEmpty(c.ФИО)
                            ? c.ФИО
                            : (!string.IsNullOrEmpty(c.НаименованиеОрганизации) ? c.НаименованиеОрганизации : "Без имени")
                    })
                    .OrderBy(c => c.DisplayName)
                    .ToList();

                ClientCombo.ItemsSource = clients;
                ClientCombo.SelectedValuePath = "ID_Клиента";

                LoadOrderTypes();
                LoadOrderStages();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки справочников: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void LoadOrderData()
        {
            try
            {
                OrderNumberBox.Text = _order.НомерЗаказа;
                if (_order.ID_Клиента > 0) ClientCombo.SelectedValue = _order.ID_Клиента;
                if (_order.ID_ТипаЗаказа > 0) OrderTypeCombo.SelectedValue = _order.ID_ТипаЗаказа;
                if (_order.ID_ТекущегоЭтапа > 0) StageCombo.SelectedValue = _order.ID_ТекущегоЭтапа;
                NotesBox.Text = _order.Примечание;

                var items = _ordersService.GetOrderItems(_order.ID_Заказа);
                _orderItems.Clear();
                foreach (var item in items)
                {
                    _orderItems.Add(new OrderItemViewModel
                    {
                        ID_Запчасти = item.ID_Запчасти,
                        Номенклатура = item.Номенклатура,
                        Количество = item.Количество,
                        Цена = item.ЦенаФиксация,
                        Сумма = item.Количество * item.ЦенаФиксация
                    });
                }

                OrderItemsGrid.ItemsSource = _orderItems;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки данных заказа: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void UpdateTotalAmount()
        {
            var total = _orderItems.Any() ? _orderItems.Sum(i => i.Сумма) : 0;
            TotalAmountText.Text = total.ToString("N2");
        }

        private int GetAvailableStock(int partId)
        {
            try
            {
                return _ordersService.GetAvailableStock(partId);
            }
            catch
            {
                return 0;
            }
        }

        private void OrderItemsGrid_SelectionChanged(object sender, System.Windows.Controls.SelectionChangedEventArgs e)
        {
            BtnRemovePart.IsEnabled = OrderItemsGrid.SelectedItem != null;
        }

        private void BtnAddPart_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var dialog = new SelectPartWindow(_ordersService);
                if (dialog.ShowDialog() != true || dialog.SelectedPart == null)
                {
                    return;
                }

                var selectedPart = dialog.SelectedPart;
                var availableStock = GetAvailableStock(selectedPart.ID_Запчасти);

                var quantityDialog = new InputQuantityWindow(selectedPart.Наименование, availableStock);
                if (quantityDialog.ShowDialog() != true)
                {
                    return;
                }

                var quantity = quantityDialog.Quantity;
                var price = selectedPart.ЦенаРозничная;
                var existingItem = _orderItems.FirstOrDefault(i => i.ID_Запчасти == selectedPart.ID_Запчасти);

                if (existingItem != null)
                {
                    if (availableStock < existingItem.Количество + quantity)
                    {
                        MessageBox.Show($"Недостаточно товара на складе. Доступно: {availableStock}, уже в заказе: {existingItem.Количество}",
                            "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                        return;
                    }

                    existingItem.Количество += quantity;
                    existingItem.Сумма = existingItem.Количество * existingItem.Цена;
                }
                else
                {
                    if (availableStock < quantity)
                    {
                        MessageBox.Show($"Недостаточно товара на складе. Доступно: {availableStock}",
                            "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                        return;
                    }

                    _orderItems.Add(new OrderItemViewModel
                    {
                        ID_Запчасти = selectedPart.ID_Запчасти,
                        Номенклатура = new Номенклатура
                        {
                            ID_Запчасти = selectedPart.ID_Запчасти,
                            Артикул = selectedPart.Артикул,
                            Наименование = selectedPart.Наименование,
                            ЦенаРозничная = selectedPart.ЦенаРозничная
                        },
                        Количество = quantity,
                        Цена = price,
                        Сумма = quantity * price
                    });
                }

                OrderItemsGrid.ItemsSource = null;
                OrderItemsGrid.ItemsSource = _orderItems;
                UpdateTotalAmount();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при добавлении запчасти: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void BtnRemovePart_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (!(OrderItemsGrid.SelectedItem is OrderItemViewModel selectedItem))
                {
                    MessageBox.Show("Выберите позицию для удаления", "Ошибка",
                        MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                _orderItems.Remove(selectedItem);
                OrderItemsGrid.ItemsSource = null;
                OrderItemsGrid.ItemsSource = _orderItems;
                UpdateTotalAmount();
                BtnRemovePart.IsEnabled = false;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при удалении позиции: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(OrderNumberBox.Text))
            {
                MessageBox.Show("Введите номер заказа", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                OrderNumberBox.Focus();
                return;
            }

            if (ClientCombo.SelectedItem == null)
            {
                MessageBox.Show("Выберите клиента", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                ClientCombo.Focus();
                return;
            }

            if (OrderTypeCombo.SelectedItem == null)
            {
                MessageBox.Show("Выберите тип заказа", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                OrderTypeCombo.Focus();
                return;
            }

            if (StageCombo.SelectedItem == null)
            {
                MessageBox.Show("Выберите этап заказа", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                StageCombo.Focus();
                return;
            }

            if (_orderItems.Count == 0)
            {
                MessageBox.Show("Добавьте хотя бы одну позицию в заказ", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            var insufficientItems = new List<string>();
            foreach (var item in _orderItems)
            {
                var currentStock = GetAvailableStock(item.ID_Запчасти);
                if (currentStock < item.Количество)
                {
                    insufficientItems.Add($"{item.Номенклатура?.Наименование} (заказано: {item.Количество}, доступно: {currentStock})");
                }
            }

            if (insufficientItems.Any())
            {
                MessageBox.Show("Недостаточно товара на складе:\n" + string.Join("\n", insufficientItems), "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            try
            {
                _order.НомерЗаказа = OrderNumberBox.Text.Trim();
                _order.ID_Клиента = (int)ClientCombo.SelectedValue;
                _order.ID_ТипаЗаказа = (int)OrderTypeCombo.SelectedValue;
                _order.ID_ТекущегоЭтапа = (int)StageCombo.SelectedValue;
                _order.Примечание = NotesBox.Text;
                _order.ОбщаяСумма = _orderItems.Sum(i => i.Сумма);

                var inputs = _orderItems.Select(i => new OrderItemInput
                {
                    ID_Запчасти = i.ID_Запчасти,
                    Количество = i.Количество,
                    Цена = i.Цена
                }).ToList();

                if (_isNew)
                {
                    _order.ДатаСоздания = DateTime.Now;
                    var created = _ordersService.CreateOrder(_order, inputs);
                    _order.ID_Заказа = created.ID_Заказа;
                }
                else
                {
                    _ordersService.UpdateOrder(_order, inputs);
                }

                MessageBox.Show("Заказ успешно сохранен", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                DialogResult = true;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при сохранении: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void BtnManageTypes_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Управление справочниками будет переведено на Supabase отдельно.", "Информация",
                MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void BtnManageStages_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Управление справочниками будет переведено на Supabase отдельно.", "Информация",
                MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void LoadOrderTypes()
        {
            try
            {
                var orderTypes = _ordersService.GetOrderTypes();
                OrderTypeCombo.ItemsSource = orderTypes;
                OrderTypeCombo.SelectedValuePath = "ID_ТипаЗаказа";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки типов заказов: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void LoadOrderStages()
        {
            try
            {
                var stages = _ordersService.GetOrderStages();
                StageCombo.ItemsSource = stages;
                StageCombo.SelectedValuePath = "ID_Этапа";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки этапов: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void BtnCancel_Click(object sender, RoutedEventArgs e)
        {
            var result = MessageBox.Show("Отменить изменения?", "Подтверждение",
                MessageBoxButton.YesNo, MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
            {
                DialogResult = false;
                Close();
            }
        }
    }

    public class OrderItemViewModel
    {
        public int ID_Запчасти { get; set; }
        public Номенклатура Номенклатура { get; set; }
        public int Количество { get; set; }
        public decimal Цена { get; set; }
        public decimal Сумма { get; set; }
    }

    public class ClientViewModel
    {
        public int ID_Клиента { get; set; }
        public string ФИО { get; set; }
        public string НаименованиеОрганизации { get; set; }
        public string Телефон { get; set; }
        public string DisplayName { get; set; }
    }
}
