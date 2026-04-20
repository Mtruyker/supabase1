using ServiceCenter.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace ServiceCenter.Windows
{
    public partial class SelectPartWindow : Window
    {
        private readonly OrdersSupabaseService _ordersService;
        private List<PartStockViewModel> _allParts;
        public PartSelectionViewModel SelectedPart { get; private set; }

        public SelectPartWindow(OrdersSupabaseService ordersService)
        {
            InitializeComponent();
            _ordersService = ordersService;
            LoadFilters();
            LoadParts();
        }

        private void LoadFilters()
        {
            try
            {
                var suppliers = _ordersService.GetPartsWithStock()
                    .Select(p => new SupplierFilterItem { ID_Поставщика = p.SupplierId, Наименование = p.SupplierName })
                    .GroupBy(s => s.ID_Поставщика)
                    .Select(g => g.First())
                    .OrderBy(s => s.Наименование)
                    .ToList();

                suppliers.Insert(0, new SupplierFilterItem { Наименование = "Все поставщики", ID_Поставщика = 0 });
                FilterSupplierCombo.ItemsSource = suppliers;
                FilterSupplierCombo.DisplayMemberPath = "Наименование";
                FilterSupplierCombo.SelectedValuePath = "ID_Поставщика";
                FilterSupplierCombo.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки фильтров: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void LoadParts()
        {
            try
            {
                var parts = _ordersService.GetPartsWithStock();
                _allParts = parts.Select(p => new PartStockViewModel
                {
                    ID_Запчасти = p.Part.ID_Запчасти,
                    Артикул = p.Part.Артикул ?? string.Empty,
                    Наименование = p.Part.Наименование ?? string.Empty,
                    Поставщик = p.SupplierName,
                    ID_Поставщика = p.SupplierId,
                    ЦенаРозничная = p.Part.ЦенаРозничная ?? 0,
                    Остаток = p.Stock,
                    Статус = GetStockStatus(p.Stock, p.Part.МинимальныйОстаток ?? 0),
                    StatusStyle = GetStockStatusStyle(p.Stock, p.Part.МинимальныйОстаток ?? 0)
                }).ToList();

                PartsGrid.ItemsSource = _allParts;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки запчастей: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private static string GetStockStatus(int stock, int minStock)
        {
            if (stock <= 0) return "Нет в наличии";
            if (stock < minStock) return "Мало";
            return "В наличии";
        }

        private static Style GetStockStatusStyle(int stock, int minStock)
        {
            var style = new Style(typeof(Border));
            if (stock <= 0)
            {
                style.Setters.Add(new Setter(Border.BackgroundProperty, new SolidColorBrush(Colors.Red)));
            }
            else if (stock < minStock)
            {
                style.Setters.Add(new Setter(Border.BackgroundProperty, new SolidColorBrush(Colors.Orange)));
            }
            else
            {
                style.Setters.Add(new Setter(Border.BackgroundProperty, new SolidColorBrush(Colors.Green)));
            }

            style.Setters.Add(new Setter(Border.CornerRadiusProperty, new CornerRadius(3)));
            style.Setters.Add(new Setter(Border.PaddingProperty, new Thickness(5)));
            return style;
        }

        private void FilterParts()
        {
            if (_allParts == null) return;

            var filtered = _allParts.AsEnumerable();

            var search = SearchBox?.Text?.ToLower() ?? string.Empty;
            if (!string.IsNullOrWhiteSpace(search))
            {
                filtered = filtered.Where(p =>
                    p.Артикул.ToLower().Contains(search) ||
                    p.Наименование.ToLower().Contains(search));
            }

            if (FilterSupplierCombo.SelectedValue is int supplierId && supplierId != 0)
            {
                filtered = filtered.Where(p => p.ID_Поставщика == supplierId);
            }

            if (ShowInStockOnly.IsChecked == true)
            {
                filtered = filtered.Where(p => p.Остаток > 0);
            }

            PartsGrid.ItemsSource = filtered.ToList();
        }

        private void SearchBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            FilterParts();
        }

        private void FilterSupplierCombo_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            FilterParts();
        }

        private void ShowInStockOnly_Checked(object sender, RoutedEventArgs e)
        {
            FilterParts();
        }

        private void ShowInStockOnly_Unchecked(object sender, RoutedEventArgs e)
        {
            FilterParts();
        }

        private void PartsGrid_MouseDoubleClick(object sender, System.Windows.Input.MouseButtonEventArgs e)
        {
            SelectPart();
        }

        private void BtnSelect_Click(object sender, RoutedEventArgs e)
        {
            SelectPart();
        }

        private void SelectPart()
        {
            try
            {
                if (!(PartsGrid.SelectedItem is PartStockViewModel selected))
                {
                    MessageBox.Show("Выберите запчасть из списка", "Ошибка",
                        MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                if (selected.Остаток <= 0)
                {
                    var result = MessageBox.Show("Данной запчасти нет в наличии. Всё равно добавить в заказ?",
                        "Предупреждение", MessageBoxButton.YesNo, MessageBoxImage.Warning);

                    if (result == MessageBoxResult.No)
                    {
                        return;
                    }
                }

                SelectedPart = new PartSelectionViewModel
                {
                    ID_Запчасти = selected.ID_Запчасти,
                    Артикул = selected.Артикул,
                    Наименование = selected.Наименование,
                    ЦенаРозничная = selected.ЦенаРозничная,
                    Остаток = selected.Остаток
                };

                DialogResult = true;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при выборе запчасти: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void BtnCancel_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }
    }

    public class PartSelectionViewModel
    {
        public int ID_Запчасти { get; set; }
        public string Артикул { get; set; }
        public string Наименование { get; set; }
        public decimal ЦенаРозничная { get; set; }
        public int Остаток { get; set; }
    }

    public class PartStockViewModel
    {
        public int ID_Запчасти { get; set; }
        public string Артикул { get; set; }
        public string Наименование { get; set; }
        public string Поставщик { get; set; }
        public int ID_Поставщика { get; set; }
        public decimal ЦенаРозничная { get; set; }
        public int Остаток { get; set; }
        public string Статус { get; set; }
        public Style StatusStyle { get; set; }
    }

    internal class SupplierFilterItem
    {
        public int ID_Поставщика { get; set; }
        public string Наименование { get; set; }
    }
}
