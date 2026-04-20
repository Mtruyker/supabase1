using System;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Input;

namespace ServiceCenter.Windows
{
    /// <summary>
    /// Окно для ввода количества запчастей при добавлении в заказ
    /// </summary>
    public partial class InputQuantityWindow : Window
    {
        /// <summary>
        /// Введенное количество
        /// </summary>
        public int Quantity { get; private set; }

        private int _availableStock;

        /// <summary>
        /// Конструктор окна ввода количества
        /// </summary>
        /// <param name="partName">Наименование запчасти</param>
        /// <param name="availableStock">Доступное количество на складе</param>
        public InputQuantityWindow(string partName, int availableStock)
        {
            InitializeComponent();
            PartNameText.Text = $"Запчасть: {partName}";
            AvailableStockText.Text = availableStock.ToString();
            _availableStock = availableStock;

            // Устанавливаем фокус на поле ввода
            Loaded += (s, e) => QuantityBox.Focus();
        }

        /// <summary>
        /// Проверка ввода - только цифры
        /// </summary>
        private void QuantityBox_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            // Разрешаем только цифры
            e.Handled = !Regex.IsMatch(e.Text, "^[0-9]+$");
        }

        /// <summary>
        /// Обработка нажатия клавиш
        /// </summary>
        private void QuantityBox_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter)
            {
                BtnOk_Click(sender, e);
            }
            else if (e.Key == Key.Escape)
            {
                BtnCancel_Click(sender, e);
            }
        }

        /// <summary>
        /// Обработка кнопки OK
        /// </summary>
        private void BtnOk_Click(object sender, RoutedEventArgs e)
        {
            // Проверка на пустое поле
            if (string.IsNullOrWhiteSpace(QuantityBox.Text))
            {
                MessageBox.Show("Введите количество", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
                QuantityBox.Focus();
                return;
            }

            // Проверка на корректное число
            if (!int.TryParse(QuantityBox.Text, out int quantity))
            {
                MessageBox.Show("Введите корректное целое число", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
                QuantityBox.Focus();
                return;
            }

            // Проверка на положительное число
            if (quantity <= 0)
            {
                MessageBox.Show("Количество должно быть больше 0", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
                QuantityBox.Focus();
                return;
            }

            // Проверка на превышение доступного остатка
            if (quantity > _availableStock)
            {
                MessageBox.Show($"Недостаточно товара на складе. Доступно: {_availableStock}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
                QuantityBox.Focus();
                return;
            }

            // Сохраняем введенное количество
            Quantity = quantity;
            DialogResult = true;
            Close();
        }

        /// <summary>
        /// Обработка кнопки Отмена
        /// </summary>
        private void BtnCancel_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }
    }
}