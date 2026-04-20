using ServiceCenter._0000;
using System;
using System.Data.Entity;
using System.Linq;
using System.Windows;

namespace ServiceCenter.Windows
{
    public partial class EditOrderTypeWindow : Window
    {
        private ТипыЗаказов _orderType;
        private ServiceBitDBEntities _db;
        private bool _isNew;

        public EditOrderTypeWindow(ТипыЗаказов orderType)
        {
            InitializeComponent();
            _db = ServiceBitDBEntities.GetContext();
            _orderType = orderType;
            _isNew = orderType.ID_ТипаЗаказа == 0;

            if (_isNew)
            {
                TitleTextBlock.Text = "➕ Добавление типа заказа";
                this.Title = "Добавление типа заказа";
            }
            else
            {
                TitleTextBlock.Text = "✏️ Редактирование типа заказа";
                this.Title = "Редактирование типа заказа";
                NameBox.Text = orderType.Наименование;
            }
        }

        private void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(NameBox.Text))
                {
                    MessageBox.Show("Введите наименование типа заказа", "Ошибка",
                        MessageBoxButton.OK, MessageBoxImage.Error);
                    NameBox.Focus();
                    return;
                }

                string newName = NameBox.Text.Trim();

                // Проверка на дубликат
                var existing = _db.ТипыЗаказов
                    .FirstOrDefault(t => t.Наименование.ToLower() == newName.ToLower());

                if (_isNew && existing != null)
                {
                    MessageBox.Show("Тип заказа с таким наименованием уже существует", "Ошибка",
                        MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                if (!_isNew && existing != null && existing.ID_ТипаЗаказа != _orderType.ID_ТипаЗаказа)
                {
                    MessageBox.Show("Тип заказа с таким наименованием уже существует", "Ошибка",
                        MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                _orderType.Наименование = newName;

                if (_isNew)
                {
                    _db.ТипыЗаказов.Add(_orderType);
                }
                else
                {
                    _db.Entry(_orderType).State = (EntityState)System.Data.EntityState.Modified;
                }

                _db.SaveChanges();

                MessageBox.Show("Тип заказа успешно сохранен", "Успех",
                    MessageBoxButton.OK, MessageBoxImage.Information);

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
            DialogResult = false;
            Close();
        }
    }
}