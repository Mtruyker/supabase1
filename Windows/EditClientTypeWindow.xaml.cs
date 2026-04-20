using ServiceCenter._0000;
using System;
using System.Data.Entity;
using System.Linq;
using System.Windows;

namespace ServiceCenter.Windows
{
    public partial class EditClientTypeWindow : Window
    {
        private ТипыКлиентов _clientType;
        private ServiceBitDBEntities _db;
        private bool _isNew;

        public EditClientTypeWindow(ТипыКлиентов clientType)
        {
            InitializeComponent();
            _db = ServiceBitDBEntities.GetContext();
            _clientType = clientType;
            _isNew = clientType.ID_ТипаКлиента == 0;

            if (_isNew)
            {
                TitleTextBlock.Text = "Добавление типа клиента";
                this.Title = "Добавление типа клиента";
            }
            else
            {
                TitleTextBlock.Text = "Редактирование типа клиента";
                this.Title = "Редактирование типа клиента";
                NameBox.Text = clientType.Наименование;
            }
        }

        private void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(NameBox.Text))
                {
                    MessageBox.Show("Введите наименование типа клиента", "Ошибка",
                        MessageBoxButton.OK, MessageBoxImage.Error);
                    NameBox.Focus();
                    return;
                }

                // Проверка на дубликат
                var existing = _db.ТипыКлиентов
                    .FirstOrDefault(t => t.Наименование.ToLower() == NameBox.Text.Trim().ToLower());

                if (_isNew && existing != null)
                {
                    MessageBox.Show("Тип клиента с таким наименованием уже существует", "Ошибка",
                        MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                if (!_isNew && existing != null && existing.ID_ТипаКлиента != _clientType.ID_ТипаКлиента)
                {
                    MessageBox.Show("Тип клиента с таким наименованием уже существует", "Ошибка",
                        MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                _clientType.Наименование = NameBox.Text.Trim();

                if (_isNew)
                {
                    _db.ТипыКлиентов.Add(_clientType);
                }
                else
                {
                    _db.Entry(_clientType).State = (EntityState)System.Data.EntityState.Modified;
                }

                _db.SaveChanges();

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