using ServiceCenter._0000;
using ServiceCenter.Services;
using System;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Input;

namespace ServiceCenter.Windows
{
    public partial class PartWindow : Window
    {
        private readonly Номенклатура _part;
        private readonly PartsSupabaseService _partsService;
        private readonly bool _isNew;
        private readonly int? _supplierId;
        private int _currentStock;

        public PartWindow(Номенклатура part, ServiceBitDBEntities db, int? supplierId = null)
        {
            InitializeComponent();
            _partsService = new PartsSupabaseService();
            _part = part;
            _supplierId = supplierId;
            _isNew = part.ID_Запчасти == 0;

            LoadSupplierInfo();
            LoadCurrentStock();

            if (_isNew)
            {
                TitleTextBlock.Text = "Добавление новой запчасти";
                SubTitleText.Text = "Заполните информацию о новой запчасти";
                Title = "Добавление запчасти";

                if (_supplierId.HasValue && _supplierId.Value > 0)
                {
                    _part.ID_Поставщика = _supplierId.Value;
                }

                CurrentStockText.Text = "0";
                AddStockBox.Text = "10";
                AddStockBox.IsEnabled = true;
            }
            else
            {
                TitleTextBlock.Text = "Редактирование запчасти";
                SubTitleText.Text = "Измените информацию о запчасти";
                Title = "Редактирование запчасти";
                LoadPartData();

                AddStockBox.Text = "0";
                AddStockBox.IsEnabled = true;
            }
        }

        private void LoadSupplierInfo()
        {
            try
            {
                if (_supplierId.HasValue && _supplierId.Value > 0)
                {
                    var supplier = _partsService.GetSuppliers().Find(s => s.ID_Поставщика == _supplierId.Value);
                    SupplierInfoText.Text = supplier != null
                        ? $"Поставщик: {supplier.Наименование}"
                        : "Поставщик не найден";
                }
                else if (_part.ID_Поставщика.HasValue && _part.ID_Поставщика.Value > 0)
                {
                    var supplier = _partsService.GetSuppliers().Find(s => s.ID_Поставщика == _part.ID_Поставщика.Value);
                    SupplierInfoText.Text = supplier != null
                        ? $"Поставщик: {supplier.Наименование}"
                        : "Поставщик не указан";
                }
                else
                {
                    SupplierInfoText.Text = "Поставщик не указан";
                }
            }
            catch
            {
                SupplierInfoText.Text = "Информация о поставщике недоступна";
            }
        }

        private void LoadCurrentStock()
        {
            try
            {
                if (!_isNew)
                {
                    _currentStock = _partsService.GetCurrentStock(_part.ID_Запчасти);
                    CurrentStockText.Text = _currentStock.ToString();
                }
            }
            catch
            {
                CurrentStockText.Text = "0";
            }
        }

        private void LoadPartData()
        {
            try
            {
                ArticleBox.Text = _part.Артикул ?? "";
                NameBox.Text = _part.Наименование ?? "";
                UnitBox.Text = string.IsNullOrEmpty(_part.ЕдиницаИзмерения) ? "шт." : _part.ЕдиницаИзмерения;
                PurchasePriceBox.Text = _part.ЦенаЗакупочная?.ToString("0.##") ?? "";
                RetailPriceBox.Text = _part.ЦенаРозничная?.ToString("0.##") ?? "";
                MinStockBox.Text = _part.МинимальныйОстаток?.ToString() ?? "0";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при загрузке данных: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void NumberValidationTextBox(object sender, TextCompositionEventArgs e)
        {
            var regex = new Regex("[^0-9]+");
            e.Handled = regex.IsMatch(e.Text);
        }

        private void AddStockBox_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter)
            {
                BtnSave.Focus();
            }
        }

        private void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(ArticleBox.Text))
                {
                    MessageBox.Show("Заполните артикул", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                    ArticleBox.Focus();
                    return;
                }

                if (string.IsNullOrWhiteSpace(NameBox.Text))
                {
                    MessageBox.Show("Заполните наименование", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                    NameBox.Focus();
                    return;
                }

                var addStock = 0;
                if (!string.IsNullOrWhiteSpace(AddStockBox.Text))
                {
                    if (!int.TryParse(AddStockBox.Text, out addStock))
                    {
                        MessageBox.Show("Введите корректное количество для добавления (целое число)", "Ошибка",
                            MessageBoxButton.OK, MessageBoxImage.Error);
                        AddStockBox.Focus();
                        return;
                    }

                    if (addStock < 0)
                    {
                        MessageBox.Show("Количество для добавления не может быть отрицательным", "Ошибка",
                            MessageBoxButton.OK, MessageBoxImage.Error);
                        AddStockBox.Focus();
                        return;
                    }
                }

                var article = ArticleBox.Text.Trim();
                if (_partsService.PartArticleExists(article, _isNew ? (int?)null : _part.ID_Запчасти))
                {
                    MessageBox.Show("Запчасть с таким артикулом уже существует", "Ошибка",
                        MessageBoxButton.OK, MessageBoxImage.Error);
                    ArticleBox.Focus();
                    return;
                }

                _part.Артикул = article;
                _part.Наименование = NameBox.Text.Trim();
                _part.ЕдиницаИзмерения = string.IsNullOrWhiteSpace(UnitBox.Text) ? "шт." : UnitBox.Text.Trim();
                _part.ЦенаЗакупочная = decimal.TryParse(PurchasePriceBox.Text, out var purchasePrice) ? purchasePrice : (decimal?)null;
                _part.ЦенаРозничная = decimal.TryParse(RetailPriceBox.Text, out var retailPrice) ? retailPrice : (decimal?)null;
                _part.МинимальныйОстаток = int.TryParse(MinStockBox.Text, out var minStock) ? minStock : (int?)null;

                if (_isNew)
                {
                    var created = _partsService.CreatePart(_part, addStock, _supplierId);
                    _part.ID_Запчасти = created.ID_Запчасти;
                    MessageBox.Show($"Запчасть успешно добавлена на склад с количеством: {Math.Max(0, addStock)}", "Успех",
                        MessageBoxButton.OK, MessageBoxImage.Information);
                }
                else
                {
                    _partsService.UpdatePart(_part, addStock, _supplierId);
                    if (addStock > 0)
                    {
                        var currentStock = _partsService.GetCurrentStock(_part.ID_Запчасти);
                        MessageBox.Show($"Количество на складе увеличено на {addStock}. Текущий остаток: {currentStock}", "Успех",
                            MessageBoxButton.OK, MessageBoxImage.Information);
                    }
                    else
                    {
                        MessageBox.Show("Запчасть успешно обновлена", "Успех",
                            MessageBoxButton.OK, MessageBoxImage.Information);
                    }
                }

                DialogResult = true;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при сохранении: {ex.Message}", "Ошибка",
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
}
