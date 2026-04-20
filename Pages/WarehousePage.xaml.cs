using ServiceCenter.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace ServiceCenter.Pages
{
    public partial class WarehousePage : Page
    {
        private readonly PartsSupabaseService _partsService;
        private List<StockViewModel> _allStock;

        public WarehousePage()
        {
            InitializeComponent();
            _partsService = new PartsSupabaseService();
            LoadFilters();
            LoadData();

            SearchStockBox.TextChanged += SearchStockBox_TextChanged;
        }

        private void LoadFilters()
        {
            try
            {
                var suppliers = _partsService.GetSuppliers();
                suppliers.Insert(0, new _0000.Поставщики { Наименование = "Все поставщики", ID_Поставщика = 0 });
                FilterSupplierCombo.ItemsSource = suppliers;
                FilterSupplierCombo.DisplayMemberPath = "Наименование";
                FilterSupplierCombo.SelectedValuePath = "ID_Поставщика";
                FilterSupplierCombo.SelectedIndex = 0;

                var zones = _partsService.GetZones();
                zones.Insert(0, new _0000.ЗоныСклада { Наименование = "Все зоны", ID_Зоны = 0 });
                FilterZoneCombo.ItemsSource = zones;
                FilterZoneCombo.DisplayMemberPath = "Наименование";
                FilterZoneCombo.SelectedValuePath = "ID_Зоны";
                FilterZoneCombo.SelectedIndex = 0;

                SuppliersListBox.ItemsSource = _partsService.GetSuppliers();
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
                var allParts = _partsService.GetParts();
                var stocks = _partsService.GetStocks();
                var zones = _partsService.GetZones().ToDictionary(z => z.ID_Зоны, z => z);
                var defaultZone = zones.Values.FirstOrDefault(z => z.Наименование == "Основной склад") ?? zones.Values.FirstOrDefault();

                var stockList = new List<StockViewModel>();

                foreach (var part in allParts)
                {
                    var partStocks = stocks.Where(s => s.ID_Запчасти == part.ID_Запчасти).ToList();

                    if (partStocks.Any())
                    {
                        foreach (var stock in partStocks)
                        {
                            var zoneName = zones.ContainsKey(stock.ID_Зоны) ? zones[stock.ID_Зоны].Наименование : string.Empty;
                            var minStock = part.МинимальныйОстаток ?? 0;
                            var isLow = stock.КоличествоНаличии <= minStock;

                            stockList.Add(new StockViewModel
                            {
                                ID_Запчасти = part.ID_Запчасти,
                                Артикул = part.Артикул ?? string.Empty,
                                Наименование = part.Наименование ?? string.Empty,
                                Поставщик = part.Поставщики?.Наименование ?? "Не указан",
                                ID_Поставщика = part.ID_Поставщика ?? 0,
                                Зона = zoneName,
                                ID_Зоны = stock.ID_Зоны,
                                Количество = stock.КоличествоНаличии,
                                МинОстаток = minStock,
                                Статус = isLow ? "Низкий" : "Норма",
                                СтатусЦвет = isLow ? new SolidColorBrush(Colors.Orange) : new SolidColorBrush(Colors.Green)
                            });
                        }
                    }
                    else
                    {
                        var zoneId = defaultZone?.ID_Зоны ?? 0;
                        var zoneName = defaultZone?.Наименование ?? "Основной склад";
                        var minStock = part.МинимальныйОстаток ?? 0;

                        stockList.Add(new StockViewModel
                        {
                            ID_Запчасти = part.ID_Запчасти,
                            Артикул = part.Артикул ?? string.Empty,
                            Наименование = part.Наименование ?? string.Empty,
                            Поставщик = part.Поставщики?.Наименование ?? "Не указан",
                            ID_Поставщика = part.ID_Поставщика ?? 0,
                            Зона = zoneName,
                            ID_Зоны = zoneId,
                            Количество = 0,
                            МинОстаток = minStock,
                            Статус = 0 <= minStock ? "Низкий" : "Норма",
                            СтатусЦвет = 0 <= minStock ? new SolidColorBrush(Colors.Orange) : new SolidColorBrush(Colors.Green)
                        });
                    }
                }

                _allStock = stockList;
                ApplyFilters();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки данных: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void ApplyFilters()
        {
            try
            {
                if (_allStock == null) return;

                var filtered = _allStock.AsEnumerable();
                var search = SearchStockBox?.Text?.ToLower() ?? string.Empty;
                if (!string.IsNullOrWhiteSpace(search))
                {
                    filtered = filtered.Where(s =>
                        s.Артикул.ToLower().Contains(search) ||
                        s.Наименование.ToLower().Contains(search));
                }

                if (FilterSupplierCombo.SelectedValue != null && int.TryParse(FilterSupplierCombo.SelectedValue.ToString(), out var supplierId) && supplierId != 0)
                {
                    filtered = filtered.Where(s => s.ID_Поставщика == supplierId);
                }

                if (FilterZoneCombo.SelectedValue != null && int.TryParse(FilterZoneCombo.SelectedValue.ToString(), out var zoneId) && zoneId != 0)
                {
                    filtered = filtered.Where(s => s.ID_Зоны == zoneId);
                }

                if (ShowLowStockOnly.IsChecked == true)
                {
                    filtered = filtered.Where(s => s.Количество <= s.МинОстаток);
                }

                StockGrid.ItemsSource = filtered.ToList();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при фильтрации: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void SearchStockBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            ApplyFilters();
        }

        private void FilterSupplierCombo_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            ApplyFilters();
        }

        private void FilterZoneCombo_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            ApplyFilters();
        }

        private void ShowLowStockOnly_Checked(object sender, RoutedEventArgs e)
        {
            ApplyFilters();
        }

        private void ShowLowStockOnly_Unchecked(object sender, RoutedEventArgs e)
        {
            ApplyFilters();
        }

        private void BtnRefreshStock_Click(object sender, RoutedEventArgs e)
        {
            LoadData();
            ApplyFilters();
        }

        private void SuppliersListBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            try
            {
                if (!(SuppliersListBox.SelectedItem is _0000.Поставщики supplier))
                {
                    return;
                }

                SelectedSupplierTitle.Text = $"Запчасти поставщика: {supplier.Наименование}";

                var parts = _partsService.GetSupplierParts(supplier.ID_Поставщика)
                    .Select(p => new
                    {
                        p.Артикул,
                        p.Наименование,
                        ЦенаЗакупочная = p.ЦенаЗакупочная,
                        ЦенаРозничная = p.ЦенаРозничная,
                        Остаток = _partsService.GetCurrentStock(p.ID_Запчасти)
                    })
                    .ToList();

                SupplierPartsGrid.ItemsSource = parts;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки запчастей поставщика: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }

    public class StockViewModel
    {
        public int ID_Запчасти { get; set; }
        public string Артикул { get; set; }
        public string Наименование { get; set; }
        public string Поставщик { get; set; }
        public int ID_Поставщика { get; set; }
        public string Зона { get; set; }
        public int ID_Зоны { get; set; }
        public int Количество { get; set; }
        public int МинОстаток { get; set; }
        public string Статус { get; set; }
        public SolidColorBrush СтатусЦвет { get; set; }
    }
}
