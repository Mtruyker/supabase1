using ServiceCenter._0000;
using ServiceCenter.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace ServiceCenter.Pages
{
    public partial class PartsPage : Page
    {
        private readonly PartsSupabaseService _partsService;
        private List<Номенклатура> _parts;

        public PartsPage()
        {
            InitializeComponent();
            _partsService = new PartsSupabaseService();
            LoadData();

            SearchBox.TextChanged += SearchBox_TextChanged;
        }

        private void LoadData()
        {
            try
            {
                _parts = _partsService.GetParts();
                ApplySearch();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки данных: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void SearchBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            ApplySearch();
        }

        private void ApplySearch()
        {
            var data = _parts ?? new List<Номенклатура>();
            var search = SearchBox.Text?.Trim().ToLower();

            if (!string.IsNullOrWhiteSpace(search))
            {
                data = data.Where(p =>
                        (!string.IsNullOrEmpty(p.Артикул) && p.Артикул.ToLower().Contains(search)) ||
                        (!string.IsNullOrEmpty(p.Наименование) && p.Наименование.ToLower().Contains(search)))
                    .ToList();
            }

            PartsGrid.ItemsSource = data.OrderBy(p => p.Наименование).ToList();
        }

        private void PartsGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            BtnEdit.IsEnabled = PartsGrid.SelectedItem != null;
            BtnDelete.IsEnabled = PartsGrid.SelectedItem != null;
        }

        private void BtnAdd_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var newPart = new Номенклатура();
                var dialog = new Windows.PartWindow(newPart, null, null);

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
                if (!(PartsGrid.SelectedItem is Номенклатура part))
                {
                    return;
                }

                var dialog = new Windows.PartWindow(part, null, part.ID_Поставщика);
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
                if (!(PartsGrid.SelectedItem is Номенклатура part))
                {
                    return;
                }

                var result = MessageBox.Show($"Удалить запчасть '{part.Наименование}'?",
                    "Подтверждение", MessageBoxButton.YesNo, MessageBoxImage.Question);

                if (result != MessageBoxResult.Yes)
                {
                    return;
                }

                _partsService.DeletePart(part.ID_Запчасти);
                LoadData();

                MessageBox.Show("Запчасть успешно удалена", "Успех",
                    MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при удалении: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}
