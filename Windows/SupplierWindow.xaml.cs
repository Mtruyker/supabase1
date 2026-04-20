using ServiceCenter._0000;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.Entity;
using System.Linq;
using System.Text.RegularExpressions;
using System.Windows;
using EntityState = System.Data.Entity.EntityState;

namespace ServiceCenter.Windows
{
    public partial class SupplierWindow : Window
    {
        private Поставщики _supplier;
        private ServiceBitDBEntities _db;
        private bool _isNew;
        private List<Номенклатура> _parts;

        public SupplierWindow(Поставщики supplier)
        {
            InitializeComponent();
            _db = ServiceBitDBEntities.GetContext();
            _supplier = supplier;
            _isNew = supplier.ID_Поставщика == 0;
            _parts = new List<Номенклатура>();

            if (_isNew)
            {
                TitleTextBlock.Text = "Добавление поставщика";
                this.Title = "Добавление поставщика";
            }
            else
            {
                TitleTextBlock.Text = "Редактирование поставщика";
                this.Title = "Редактирование поставщика";
                LoadSupplierData();
                LoadParts();
            }
        }

        /// <summary>
        /// Загрузка данных поставщика в форму
        /// </summary>
        private void LoadSupplierData()
        {
            NameBox.Text = _supplier.Наименование;
            InnBox.Text = _supplier.ИНН;
            ContactPersonBox.Text = _supplier.КонтактноеЛицо;
            PhoneBox.Text = _supplier.Телефон;
            EmailBox.Text = _supplier.Email;
            AddressBox.Text = _supplier.Адрес;
            DeliveryTermsBox.Text = _supplier.УсловияПоставки;
            StorageTermsBox.Text = _supplier.УсловияХранения;
        }

        /// <summary>
        /// Загрузка запчастей поставщика
        /// </summary>
        private void LoadParts()
        {
            try
            {
                _parts = _db.Номенклатура
                    .Where(p => p.ID_Поставщика == _supplier.ID_Поставщика)
                    .ToList();

                PartsGrid.ItemsSource = _parts;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки запчастей: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        /// <summary>
        /// Проверка корректности email
        /// </summary>
        private bool IsValidEmail(string email)
        {
            if (string.IsNullOrWhiteSpace(email))
                return true;

            try
            {
                var addr = new System.Net.Mail.MailAddress(email);
                return addr.Address == email;
            }
            catch
            {
                return false;
            }
        }

        /// <summary>
        /// Проверка корректности ИНН
        /// </summary>
        private bool IsValidInn(string inn)
        {
            if (string.IsNullOrWhiteSpace(inn))
                return true;

            return Regex.IsMatch(inn, @"^\d{10}$|^\d{12}$");
        }

        /// <summary>
        /// Проверка корректности телефона
        /// </summary>
        private bool IsValidPhone(string phone)
        {
            if (string.IsNullOrWhiteSpace(phone))
                return false;

            return Regex.IsMatch(phone, @"^[\d\s\-\(\)\+]+$");
        }

        private void PartsGrid_SelectionChanged(object sender, System.Windows.Controls.SelectionChangedEventArgs e)
        {
            bool hasSelection = PartsGrid.SelectedItem != null;
            BtnEditPart.IsEnabled = hasSelection;
            BtnDeletePart.IsEnabled = hasSelection;
        }

        private void BtnAddPart_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                // Сначала сохраняем поставщика, если он новый
                if (_isNew)
                {
                    var result = MessageBox.Show("Сначала нужно сохранить поставщика. Сохранить сейчас?",
                        "Подтверждение", MessageBoxButton.YesNo, MessageBoxImage.Question);

                    if (result == MessageBoxResult.Yes)
                    {
                        // Валидация обязательных полей перед сохранением
                        if (string.IsNullOrWhiteSpace(NameBox.Text))
                        {
                            MessageBox.Show("Введите наименование организации", "Ошибка",
                                MessageBoxButton.OK, MessageBoxImage.Error);
                            return;
                        }

                        if (string.IsNullOrWhiteSpace(PhoneBox.Text))
                        {
                            MessageBox.Show("Введите контактный телефон", "Ошибка",
                                MessageBoxButton.OK, MessageBoxImage.Error);
                            return;
                        }

                        // Сохраняем поставщика
                        _supplier.Наименование = NameBox.Text.Trim();
                        _supplier.Телефон = PhoneBox.Text.Trim();
                        _supplier.ИНН = string.IsNullOrWhiteSpace(InnBox.Text) ? null : InnBox.Text.Trim();
                        _supplier.КонтактноеЛицо = string.IsNullOrWhiteSpace(ContactPersonBox.Text) ? null : ContactPersonBox.Text.Trim();
                        _supplier.Email = string.IsNullOrWhiteSpace(EmailBox.Text) ? null : EmailBox.Text.Trim();
                        _supplier.Адрес = string.IsNullOrWhiteSpace(AddressBox.Text) ? null : AddressBox.Text.Trim();
                        _supplier.УсловияПоставки = string.IsNullOrWhiteSpace(DeliveryTermsBox.Text) ? null : DeliveryTermsBox.Text.Trim();
                        _supplier.УсловияХранения = string.IsNullOrWhiteSpace(StorageTermsBox.Text) ? null : StorageTermsBox.Text.Trim();

                        _db.Поставщики.Add(_supplier);
                        _db.SaveChanges();
                        _isNew = false;
                        TitleTextBlock.Text = "Редактирование поставщика";
                    }
                    else
                    {
                        return;
                    }
                }

                // Создаем новую запчасть и привязываем к поставщику
                var newPart = new Номенклатура
                {
                    ID_Поставщика = _supplier.ID_Поставщика
                };

                var partWindow = new PartWindow(newPart, _db, _supplier.ID_Поставщика);
                if (partWindow.ShowDialog() == true)
                {
                    // Обновляем список запчастей
                    LoadParts();

                    // Обновляем данные на складе
                    try
                    {
                        // Проверяем, есть ли уже остаток для этой запчасти
                        var existingStock = _db.Остатки.FirstOrDefault(o => o.ID_Запчасти == newPart.ID_Запчасти);
                        if (existingStock == null)
                        {
                            // Создаем запись на основном складе с нулевым остатком
                            var mainZone = _db.ЗоныСклада.FirstOrDefault(z => z.Наименование == "Основной склад");
                            if (mainZone != null)
                            {
                                _db.Остатки.Add(new Остатки
                                {
                                    ID_Запчасти = newPart.ID_Запчасти,
                                    ID_Зоны = mainZone.ID_Зоны,
                                    КоличествоНаличии = 0
                                });
                                _db.SaveChanges();
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Запчасть сохранена, но ошибка при создании записи на складе: {ex.Message}",
                            "Предупреждение", MessageBoxButton.OK, MessageBoxImage.Warning);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при добавлении запчасти: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void BtnEditPart_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (PartsGrid.SelectedItem is Номенклатура selectedPart)
                {
                    var partWindow = new PartWindow(selectedPart, _db, _supplier.ID_Поставщика);
                    if (partWindow.ShowDialog() == true)
                    {
                        LoadParts();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при редактировании запчасти: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void BtnDeletePart_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (PartsGrid.SelectedItem is Номенклатура selectedPart)
                {
                    var result = MessageBox.Show($"Удалить запчасть '{selectedPart.Наименование}'?",
                        "Подтверждение", MessageBoxButton.YesNo, MessageBoxImage.Question);

                    if (result == MessageBoxResult.Yes)
                    {
                        // Проверяем, есть ли связанные остатки или движения
                        var stocks = _db.Остатки.Where(o => o.ID_Запчасти == selectedPart.ID_Запчасти).ToList();
                        foreach (var stock in stocks)
                        {
                            _db.Остатки.Remove(stock);
                        }

                        var movements = _db.ДвиженияТоваров.Where(m => m.ID_Запчасти == selectedPart.ID_Запчасти).ToList();
                        foreach (var movement in movements)
                        {
                            _db.ДвиженияТоваров.Remove(movement);
                        }

                        var orderItems = _db.СоставЗаказа.Where(i => i.ID_Запчасти == selectedPart.ID_Запчасти).ToList();
                        foreach (var item in orderItems)
                        {
                            _db.СоставЗаказа.Remove(item);
                        }

                        _db.Номенклатура.Remove(selectedPart);
                        _db.SaveChanges();
                        LoadParts();

                        MessageBox.Show("Запчасть успешно удалена", "Успех",
                            MessageBoxButton.OK, MessageBoxImage.Information);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при удалении запчасти: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        /// <summary>
        /// Сохранение поставщика
        /// </summary>
        private void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            // Валидация обязательных полей
            if (string.IsNullOrWhiteSpace(NameBox.Text))
            {
                MessageBox.Show("Введите наименование организации", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
                NameBox.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(PhoneBox.Text))
            {
                MessageBox.Show("Введите контактный телефон", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
                PhoneBox.Focus();
                return;
            }

            // Проверка телефона
            if (!IsValidPhone(PhoneBox.Text))
            {
                MessageBox.Show("Телефон содержит недопустимые символы. Разрешены: цифры, пробелы, скобки, дефис, плюс",
                    "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                PhoneBox.Focus();
                return;
            }

            // Проверка email (если указан)
            if (!string.IsNullOrWhiteSpace(EmailBox.Text) && !IsValidEmail(EmailBox.Text))
            {
                MessageBox.Show("Указан некорректный email адрес", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
                EmailBox.Focus();
                return;
            }

            // Проверка ИНН (если указан)
            if (!string.IsNullOrWhiteSpace(InnBox.Text) && !IsValidInn(InnBox.Text))
            {
                MessageBox.Show("ИНН должен содержать 10 или 12 цифр", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
                InnBox.Focus();
                return;
            }

            try
            {
                // Заполняем данные поставщика
                _supplier.Наименование = NameBox.Text.Trim();
                _supplier.ИНН = string.IsNullOrWhiteSpace(InnBox.Text) ? null : InnBox.Text.Trim();
                _supplier.КонтактноеЛицо = string.IsNullOrWhiteSpace(ContactPersonBox.Text) ? null : ContactPersonBox.Text.Trim();
                _supplier.Телефон = PhoneBox.Text.Trim();
                _supplier.Email = string.IsNullOrWhiteSpace(EmailBox.Text) ? null : EmailBox.Text.Trim();
                _supplier.Адрес = string.IsNullOrWhiteSpace(AddressBox.Text) ? null : AddressBox.Text.Trim();
                _supplier.УсловияПоставки = string.IsNullOrWhiteSpace(DeliveryTermsBox.Text) ? null : DeliveryTermsBox.Text.Trim();
                _supplier.УсловияХранения = string.IsNullOrWhiteSpace(StorageTermsBox.Text) ? null : StorageTermsBox.Text.Trim();

                // Проверка на дубликат наименования
                if (_isNew)
                {
                    var existingSupplier = _db.Поставщики
                        .FirstOrDefault(s => s.Наименование.ToLower() == _supplier.Наименование.ToLower());

                    if (existingSupplier != null)
                    {
                        MessageBox.Show("Поставщик с таким наименованием уже существует", "Ошибка",
                            MessageBoxButton.OK, MessageBoxImage.Error);
                        return;
                    }

                    _db.Поставщики.Add(_supplier);
                }
                else
                {
                    // Проверка на дубликат при изменении (исключая текущего)
                    var existingSupplier = _db.Поставщики
                        .FirstOrDefault(s => s.Наименование.ToLower() == _supplier.Наименование.ToLower()
                                           && s.ID_Поставщика != _supplier.ID_Поставщика);

                    if (existingSupplier != null)
                    {
                        MessageBox.Show("Поставщик с таким наименованием уже существует", "Ошибка",
                            MessageBoxButton.OK, MessageBoxImage.Error);
                        return;
                    }

                    _db.Entry(_supplier).State = EntityState.Modified;
                }

                _db.SaveChanges();

                MessageBox.Show("Поставщик успешно сохранен", "Успех",
                    MessageBoxButton.OK, MessageBoxImage.Information);

                DialogResult = true;
                Close();
            }
            catch (System.Data.Entity.Validation.DbEntityValidationException ex)
            {
                var errors = ex.EntityValidationErrors
                    .SelectMany(ve => ve.ValidationErrors)
                    .Select(err => $"{err.PropertyName}: {err.ErrorMessage}");

                MessageBox.Show($"Ошибка валидации данных:\n{string.Join("\n", errors)}",
                    "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при сохранении: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void BtnCancel_Click(object sender, RoutedEventArgs eventArgs)
        {
            var result = MessageBox.Show("Отменить изменения?", "Подтверждение",
                MessageBoxButton.YesNo, MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
            {
                DialogResult = false;
                Close();
            }
        }

        protected override void OnClosing(CancelEventArgs cancelEventArgs)
        {
            base.OnClosing(cancelEventArgs);
        }
    }
}