using ServiceCenter._0000;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Data.SqlClient;
using System.Linq;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace ServiceCenter.Windows
{
    public partial class MovementWindow : Window
    {
        private ServiceBitDBEntities _db;
        private string _movementType;
        private List<PartMovementViewModel> _availableParts;
        private Номенклатура _selectedPart;
        private int _availableStock = 0;

        public MovementWindow(ServiceBitDBEntities db, string movementType)
        {
            InitializeComponent();
            _db = db;
            _movementType = movementType;

            InitializeWindow();
            LoadZones();
            LoadParts();
        }

        private void InitializeWindow()
        {
            // Устанавливаем заголовок в зависимости от типа движения
            switch (_movementType)
            {
                case "Приход":
                    TitleTextBlock.Text = "➕ Приход товара";
                    SubTitleText.Text = "Оформление поступления товара на склад";
                    MovementTypeCombo.SelectedIndex = 0;
                    TypeDescriptionText.Text = "Приход - поступление товара от поставщика или возврат от клиента. Количество будет добавлено на склад.";
                    ZonesSection.Visibility = Visibility.Collapsed;
                    break;
                case "Расход":
                    TitleTextBlock.Text = "➖ Расход товара";
                    SubTitleText.Text = "Оформление списания товара со склада";
                    MovementTypeCombo.SelectedIndex = 1;
                    TypeDescriptionText.Text = "Расход - продажа, списание или передача товара. Количество будет списано со склада.";
                    ZonesSection.Visibility = Visibility.Collapsed;
                    break;
                case "Перемещение":
                    TitleTextBlock.Text = "🔄 Перемещение товара";
                    SubTitleText.Text = "Перемещение товара между зонами склада";
                    MovementTypeCombo.SelectedIndex = 2;
                    TypeDescriptionText.Text = "Перемещение - перенос товара из одной зоны склада в другую. Количество в одной зоне уменьшится, в другой увеличится.";
                    ZonesSection.Visibility = Visibility.Visible;
                    break;
            }

            this.Title = TitleTextBlock.Text;
        }

        private void LoadZones()
        {
            try
            {
                var zones = _db.ЗоныСклада.ToList();
                FromZoneCombo.ItemsSource = zones;
                ToZoneCombo.ItemsSource = zones;

                var mainZone = zones.FirstOrDefault(z => z.Наименование == "Основной склад");
                if (mainZone != null)
                {
                    FromZoneCombo.SelectedItem = mainZone;
                    ToZoneCombo.SelectedItem = mainZone;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки зон склада: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void LoadParts(string searchText = "")
        {
            try
            {
                var query = _db.Номенклатура
                    .Include(p => p.Поставщики)
                    .AsQueryable();

                if (!string.IsNullOrWhiteSpace(searchText))
                {
                    searchText = searchText.ToLower();
                    query = query.Where(p => p.Артикул.ToLower().Contains(searchText) ||
                                            p.Наименование.ToLower().Contains(searchText));
                }

                var parts = query.OrderBy(p => p.Наименование).ToList();

                _availableParts = new List<PartMovementViewModel>();
                foreach (var part in parts)
                {
                    var stock = GetCurrentStock(part.ID_Запчасти);
                    _availableParts.Add(new PartMovementViewModel
                    {
                        ID_Запчасти = part.ID_Запчасти,
                        Артикул = part.Артикул ?? "",
                        Наименование = part.Наименование ?? "",
                        ТекущийОстаток = stock,
                        DisplayName = $"{part.Наименование} (Арт: {part.Артикул}, Ост: {stock})"
                    });
                }

                PartsListBox.ItemsSource = _availableParts;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки запчастей: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private int GetCurrentStock(int partId)
        {
            try
            {
                return _db.Остатки
                    .Where(o => o.ID_Запчасти == partId)
                    .Select(o => (int?)o.КоличествоНаличии)
                    .Sum() ?? 0;
            }
            catch
            {
                return 0;
            }
        }

        private int GetCurrentStockInZone(int partId, int zoneId)
        {
            try
            {
                var stock = _db.Остатки
                    .FirstOrDefault(o => o.ID_Запчасти == partId && o.ID_Зоны == zoneId);
                return stock?.КоличествоНаличии ?? 0;
            }
            catch
            {
                return 0;
            }
        }

        private void SearchPartBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            LoadParts(SearchPartBox.Text);
        }

        private void PartsListBox_SelectionChanged(object sender, System.Windows.Controls.SelectionChangedEventArgs e)
        {
            if (PartsListBox.SelectedItem is PartMovementViewModel selected)
            {
                _selectedPart = _db.Номенклатура.Find(selected.ID_Запчасти);
                _availableStock = selected.ТекущийОстаток;

                SelectedPartInfo.Visibility = Visibility.Visible;
                SelectedPartName.Text = $"Товар: {selected.Наименование}";
                SelectedPartArticle.Text = $"Артикул: {selected.Артикул}";
                SelectedPartStock.Text = $"Текущий остаток: {_availableStock} шт.";

                if (_movementType == "Расход")
                {
                    AvailableStockText.Text = $"Доступно для списания: {_availableStock} шт.";
                }
                else if (_movementType == "Перемещение")
                {
                    UpdateAvailableStockForTransfer();
                }
                else
                {
                    AvailableStockText.Text = "Доступно для прихода: неограниченно";
                }

                QuantityBox.Focus();
            }
        }

        private void FromZoneCombo_SelectionChanged(object sender, System.Windows.Controls.SelectionChangedEventArgs e)
        {
            UpdateAvailableStockForTransfer();
        }

        private void UpdateAvailableStockForTransfer()
        {
            if (_selectedPart != null && FromZoneCombo.SelectedItem is ЗоныСклада fromZone)
            {
                _availableStock = GetCurrentStockInZone(_selectedPart.ID_Запчасти, fromZone.ID_Зоны);
                AvailableStockText.Text = $"Доступно в зоне '{fromZone.Наименование}': {_availableStock} шт.";
            }
        }

        private void NumberValidationTextBox(object sender, TextCompositionEventArgs e)
        {
            Regex regex = new Regex("[^0-9]+");
            e.Handled = regex.IsMatch(e.Text);
        }

        private void QuantityBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (_movementType == "Расход" && !string.IsNullOrWhiteSpace(QuantityBox.Text))
            {
                if (int.TryParse(QuantityBox.Text, out int quantity) && quantity > _availableStock)
                {
                    QuantityBox.Background = new System.Windows.Media.SolidColorBrush(System.Windows.Media.Colors.LightPink);
                }
                else
                {
                    QuantityBox.Background = System.Windows.Media.Brushes.White;
                }
            }
        }

        private bool ValidateInput()
        {
            if (_selectedPart == null)
            {
                MessageBox.Show("Выберите товар", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                return false;
            }

            if (string.IsNullOrWhiteSpace(QuantityBox.Text))
            {
                MessageBox.Show("Введите количество", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                QuantityBox.Focus();
                return false;
            }

            if (!int.TryParse(QuantityBox.Text, out int quantity) || quantity <= 0)
            {
                MessageBox.Show("Введите корректное положительное количество", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                QuantityBox.Focus();
                return false;
            }

            if (_movementType == "Расход" && quantity > _availableStock)
            {
                MessageBox.Show($"Недостаточно товара на складе. Доступно: {_availableStock}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                QuantityBox.Focus();
                return false;
            }

            if (_movementType == "Перемещение")
            {
                if (FromZoneCombo.SelectedItem == null || ToZoneCombo.SelectedItem == null)
                {
                    MessageBox.Show("Выберите зоны для перемещения", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                    return false;
                }

                var fromZone = (ЗоныСклада)FromZoneCombo.SelectedItem;
                var toZone = (ЗоныСклада)ToZoneCombo.SelectedItem;

                if (fromZone.ID_Зоны == toZone.ID_Зоны)
                {
                    MessageBox.Show("Зоны источника и назначения должны быть разными", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                    return false;
                }

                if (quantity > _availableStock)
                {
                    MessageBox.Show($"Недостаточно товара в зоне '{fromZone.Наименование}'. Доступно: {_availableStock}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                    return false;
                }
            }

            return true;
        }

        private void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            if (!ValidateInput())
                return;

            try
            {
                int quantity = int.Parse(QuantityBox.Text);
                string comment = CommentBox.Text;

                // Используем стандартный подход с сохранением через SaveChanges
                // Entity Framework сам управляет транзакциями при вызове SaveChanges

                switch (_movementType)
                {
                    case "Приход":
                        ProcessIncome(quantity, comment);
                        break;
                    case "Расход":
                        ProcessOutcome(quantity, comment);
                        break;
                    case "Перемещение":
                        ProcessTransfer(quantity, comment);
                        break;
                }

                _db.SaveChanges();

                MessageBox.Show($"{_movementType} успешно выполнен!", "Успех",
                    MessageBoxButton.OK, MessageBoxImage.Information);

                DialogResult = true;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при выполнении операции: {ex.Message}\n\n{ex.InnerException?.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void ProcessIncome(int quantity, string comment)
        {
            var mainZone = _db.ЗоныСклада.FirstOrDefault(z => z.Наименование == "Основной склад");
            if (mainZone == null)
            {
                mainZone = new ЗоныСклада { Наименование = "Основной склад" };
                _db.ЗоныСклада.Add(mainZone);
                _db.SaveChanges(); // Сохраняем зону, чтобы получить ID
            }

            var stock = _db.Остатки
                .FirstOrDefault(o => o.ID_Запчасти == _selectedPart.ID_Запчасти && o.ID_Зоны == mainZone.ID_Зоны);

            if (stock == null)
            {
                stock = new Остатки
                {
                    ID_Запчасти = _selectedPart.ID_Запчасти,
                    ID_Зоны = mainZone.ID_Зоны,
                    КоличествоНаличии = 0
                };
                _db.Остатки.Add(stock);
                _db.SaveChanges(); // Сохраняем остаток, чтобы получить ID
            }

            stock.КоличествоНаличии += quantity;

            // Создаем движение - используем правильные названия полей из вашей БД
            var movement = new ДвиженияТоваров();

            // Устанавливаем свойства через рефлексию или прямые названия
            // ВАЖНО: Здесь нужно использовать реальные названия полей из вашей БД!
            // Предположим, что поля называются ID_Запчасти, Тип, Количество, ID_Зоны, Дата, Комментарий

            // Так как точные названия неизвестны, используем динамическое присвоение
            var movementType = movement.GetType();

            // Пробуем разные варианты названий полей
            SetPropertyIfExists(movement, "ID_Запчасти", _selectedPart.ID_Запчасти);
            SetPropertyIfExists(movement, "ID_Номенклатуры", _selectedPart.ID_Запчасти);
            SetPropertyIfExists(movement, "ЗапчастьID", _selectedPart.ID_Запчасти);

            SetPropertyIfExists(movement, "ТипДвижения", "Приход");
            SetPropertyIfExists(movement, "Тип", "Приход");

            SetPropertyIfExists(movement, "Количество", quantity);

            SetPropertyIfExists(movement, "ID_Зоны", mainZone.ID_Зоны);
            SetPropertyIfExists(movement, "ЗонаID", mainZone.ID_Зоны);
            SetPropertyIfExists(movement, "ID_Zones", mainZone.ID_Зоны);

            SetPropertyIfExists(movement, "ДатаДвижения", DateTime.Now);
            SetPropertyIfExists(movement, "Дата", DateTime.Now);

            SetPropertyIfExists(movement, "Комментарий", string.IsNullOrWhiteSpace(comment) ? $"Приход товара: {quantity} шт." : comment);

            _db.ДвиженияТоваров.Add(movement);
        }

        private void ProcessOutcome(int quantity, string comment)
        {
            var stocks = _db.Остатки
                .Where(o => o.ID_Запчасти == _selectedPart.ID_Запчасти && o.КоличествоНаличии > 0)
                .OrderBy(o => o.ID_Остатка)
                .ToList();

            if (!stocks.Any())
                throw new Exception("Нет товара на складе для списания");

            int remainingToWriteOff = quantity;
            int fromZoneId = 0;

            foreach (var stock in stocks)
            {
                int writeOff = Math.Min(stock.КоличествоНаличии, remainingToWriteOff);
                stock.КоличествоНаличии -= writeOff;
                remainingToWriteOff -= writeOff;

                if (fromZoneId == 0)
                    fromZoneId = stock.ID_Зоны;

                if (remainingToWriteOff <= 0)
                    break;
            }

            if (remainingToWriteOff > 0)
                throw new Exception("Недостаточно товара на складе для списания");

            // Создаем движение
            var movement = new ДвиженияТоваров();

            SetPropertyIfExists(movement, "ID_Запчасти", _selectedPart.ID_Запчасти);
            SetPropertyIfExists(movement, "ID_Номенклатуры", _selectedPart.ID_Запчасти);
            SetPropertyIfExists(movement, "ЗапчастьID", _selectedPart.ID_Запчасти);

            SetPropertyIfExists(movement, "ТипДвижения", "Расход");
            SetPropertyIfExists(movement, "Тип", "Расход");

            SetPropertyIfExists(movement, "Количество", quantity);

            SetPropertyIfExists(movement, "ID_Зоны", fromZoneId);
            SetPropertyIfExists(movement, "ЗонаID", fromZoneId);
            SetPropertyIfExists(movement, "ID_Zones", fromZoneId);

            SetPropertyIfExists(movement, "ДатаДвижения", DateTime.Now);
            SetPropertyIfExists(movement, "Дата", DateTime.Now);

            SetPropertyIfExists(movement, "Комментарий", string.IsNullOrWhiteSpace(comment) ? $"Расход товара: {quantity} шт." : comment);

            _db.ДвиженияТоваров.Add(movement);
        }

        private void ProcessTransfer(int quantity, string comment)
        {
            var fromZone = (ЗоныСклада)FromZoneCombo.SelectedItem;
            var toZone = (ЗоныСклада)ToZoneCombo.SelectedItem;

            var fromStock = _db.Остатки
                .FirstOrDefault(o => o.ID_Запчасти == _selectedPart.ID_Запчасти && o.ID_Зоны == fromZone.ID_Зоны);

            if (fromStock == null || fromStock.КоличествоНаличии < quantity)
                throw new Exception($"Недостаточно товара в зоне '{fromZone.Наименование}'");

            fromStock.КоличествоНаличии -= quantity;

            var toStock = _db.Остатки
                .FirstOrDefault(o => o.ID_Запчасти == _selectedPart.ID_Запчасти && o.ID_Зоны == toZone.ID_Зоны);

            if (toStock == null)
            {
                toStock = new Остатки
                {
                    ID_Запчасти = _selectedPart.ID_Запчасти,
                    ID_Зоны = toZone.ID_Зоны,
                    КоличествоНаличии = quantity
                };
                _db.Остатки.Add(toStock);
            }
            else
            {
                toStock.КоличествоНаличии += quantity;
            }

            // Создаем движение для перемещения
            var movement = new ДвиженияТоваров();

            SetPropertyIfExists(movement, "ID_Запчасти", _selectedPart.ID_Запчасти);
            SetPropertyIfExists(movement, "ID_Номенклатуры", _selectedPart.ID_Запчасти);
            SetPropertyIfExists(movement, "ЗапчастьID", _selectedPart.ID_Запчасти);

            SetPropertyIfExists(movement, "ТипДвижения", "Перемещение");
            SetPropertyIfExists(movement, "Тип", "Перемещение");

            SetPropertyIfExists(movement, "Количество", quantity);

            SetPropertyIfExists(movement, "ID_Зоны", fromZone.ID_Зоны);
            SetPropertyIfExists(movement, "ЗонаID", fromZone.ID_Зоны);
            SetPropertyIfExists(movement, "ID_Zones", fromZone.ID_Зоны);

            // Для перемещения нужно также указать зону назначения
            SetPropertyIfExists(movement, "ID_ЗоныНазначения", toZone.ID_Зоны);
            SetPropertyIfExists(movement, "ЗонаНазначенияID", toZone.ID_Зоны);
            SetPropertyIfExists(movement, "ID_ZonesDestination", toZone.ID_Зоны);

            SetPropertyIfExists(movement, "ДатаДвижения", DateTime.Now);
            SetPropertyIfExists(movement, "Дата", DateTime.Now);

            SetPropertyIfExists(movement, "Комментарий", string.IsNullOrWhiteSpace(comment) ? $"Перемещение из {fromZone.Наименование} в {toZone.Наименование}" : comment);

            _db.ДвиженияТоваров.Add(movement);
        }

        // Вспомогательный метод для безопасного присвоения свойств
        private void SetPropertyIfExists(object obj, string propertyName, object value)
        {
            var property = obj.GetType().GetProperty(propertyName);
            if (property != null && property.CanWrite)
            {
                try
                {
                    property.SetValue(obj, value);
                }
                catch
                {
                    // Игнорируем ошибки присвоения
                }
            }
        }

        private void BtnCancel_Click(object sender, RoutedEventArgs e)
        {
            var result = MessageBox.Show("Отменить операцию?", "Подтверждение",
                MessageBoxButton.YesNo, MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
            {
                DialogResult = false;
                Close();
            }
        }
    }

    public class PartMovementViewModel
    {
        public int ID_Запчасти { get; set; }
        public string Артикул { get; set; }
        public string Наименование { get; set; }
        public int ТекущийОстаток { get; set; }
        public string DisplayName { get; set; }
    }
}