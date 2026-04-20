using ServiceCenter._0000;
using System;
using System.Data.Entity;
using System.Linq;
using System.Windows;

namespace ServiceCenter.Windows
{
    public partial class EditClientStatusWindow : Window
    {
        private СтатусыКлиентов _clientStatus;
        private ServiceBitDBEntities _db;
        private bool _isNew;

        public EditClientStatusWindow(СтатусыКлиентов clientStatus)
        {
            InitializeComponent();
            _db = ServiceBitDBEntities.GetContext();
            _clientStatus = clientStatus;
            _isNew = clientStatus.ID_Статуса == 0;

            if (_isNew)
            {
                TitleTextBlock.Text = "Добавление статуса клиента";
                this.Title = "Добавление статуса клиента";
            }
            else
            {
                TitleTextBlock.Text = "Редактирование статуса клиента";
                this.Title = "Редактирование статуса клиента";
                NameBox.Text = clientStatus.Наименование;
            }
        }

        private void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(NameBox.Text))
                {
                    MessageBox.Show("Введите наименование статуса", "Ошибка",
                        MessageBoxButton.OK, MessageBoxImage.Error);
                    NameBox.Focus();
                    return;
                }

                string newName = NameBox.Text.Trim();

                // Проверка на дубликат
                var existing = _db.СтатусыКлиентов
                    .FirstOrDefault(s => s.Наименование.ToLower() == newName.ToLower());

                if (_isNew && existing != null)
                {
                    MessageBox.Show("Статус с таким наименованием уже существует", "Ошибка",
                        MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                if (!_isNew && existing != null && existing.ID_Статуса != _clientStatus.ID_Статуса)
                {
                    MessageBox.Show("Статус с таким наименованием уже существует", "Ошибка",
                        MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                _clientStatus.Наименование = newName;

                if (_isNew)
                {
                    _db.СтатусыКлиентов.Add(_clientStatus);
                }
                else
                {
                    _db.Entry(_clientStatus).State = (EntityState)System.Data.EntityState.Modified;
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