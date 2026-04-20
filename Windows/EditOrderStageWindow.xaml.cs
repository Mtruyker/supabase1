using ServiceCenter._0000;
using System;
using System.Data.Entity;
using System.Linq;
using System.Windows;

namespace ServiceCenter.Windows
{
    public partial class EditOrderStageWindow : Window
    {
        private ЭтапыЗаказа _orderStage;
        private ServiceBitDBEntities _db;
        private bool _isNew;

        public EditOrderStageWindow(ЭтапыЗаказа orderStage)
        {
            InitializeComponent();
            _db = ServiceBitDBEntities.GetContext();
            _orderStage = orderStage;
            _isNew = orderStage.ID_Этапа == 0;

            if (_isNew)
            {
                TitleTextBlock.Text = "➕ Добавление этапа";
                this.Title = "Добавление этапа";
            }
            else
            {
                TitleTextBlock.Text = "✏️ Редактирование этапа";
                this.Title = "Редактирование этапа";
                NameBox.Text = orderStage.Наименование;
            }
        }

        private void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(NameBox.Text))
                {
                    MessageBox.Show("Введите наименование этапа", "Ошибка",
                        MessageBoxButton.OK, MessageBoxImage.Error);
                    NameBox.Focus();
                    return;
                }

                string newName = NameBox.Text.Trim();

                // Проверка на дубликат
                var existing = _db.ЭтапыЗаказа
                    .FirstOrDefault(s => s.Наименование.ToLower() == newName.ToLower());

                if (_isNew && existing != null)
                {
                    MessageBox.Show("Этап с таким наименованием уже существует", "Ошибка",
                        MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                if (!_isNew && existing != null && existing.ID_Этапа != _orderStage.ID_Этапа)
                {
                    MessageBox.Show("Этап с таким наименованием уже существует", "Ошибка",
                        MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                _orderStage.Наименование = newName;

                if (_isNew)
                {
                    _db.ЭтапыЗаказа.Add(_orderStage);
                }
                else
                {
                    _db.Entry(_orderStage).State = (EntityState)System.Data.EntityState.Modified;
                }

                _db.SaveChanges();

                MessageBox.Show("Этап успешно сохранен", "Успех",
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