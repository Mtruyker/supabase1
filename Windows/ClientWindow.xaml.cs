using ServiceCenter._0000;
using ServiceCenter.Services;
using System;
using System.Windows;

namespace ServiceCenter.Windows
{
    public partial class ClientWindow : Window
    {
        private readonly ClientsSupabaseService _clientsService;
        private readonly Клиенты _client;
        private readonly bool _isNew;

        public ClientWindow(Клиенты client)
        {
            try
            {
                InitializeComponent();

                _clientsService = new ClientsSupabaseService();
                _client = client;
                _isNew = client.ID_Клиента == 0;

                if (_isNew)
                {
                    TitleTextBlock.Text = "Добавление клиента";
                    Title = "Добавление клиента";
                    RadioPhysical.IsChecked = true;
                }
                else
                {
                    TitleTextBlock.Text = "Редактирование клиента";
                    Title = "Редактирование клиента";
                }

                RadioPhysical.Checked += RadioPhysical_Checked;
                RadioLegal.Checked += RadioLegal_Checked;

                LoadComboBoxes();

                if (!_isNew)
                {
                    LoadClientData();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при инициализации окна: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void LoadComboBoxes()
        {
            try
            {
                ClientTypeCombo.ItemsSource = _clientsService.GetClientTypes();
                StatusCombo.ItemsSource = _clientsService.GetClientStatuses();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки справочников: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void LoadClientData()
        {
            try
            {
                if (!string.IsNullOrEmpty(_client.ФИО))
                {
                    RadioPhysical.IsChecked = true;
                    NameLabel.Text = "ФИО:*";
                    NameBox.Text = _client.ФИО;
                }
                else
                {
                    RadioLegal.IsChecked = true;
                    NameLabel.Text = "Наименование организации:*";
                    NameBox.Text = _client.НаименованиеОрганизации;
                }

                PhoneBox.Text = _client.Телефон;
                EmailBox.Text = _client.Email;
                AddressBox.Text = _client.Адрес;

                if (_client.ID_ТипаКлиента > 0)
                    ClientTypeCombo.SelectedValue = _client.ID_ТипаКлиента;

                if (_client.ID_Статуса > 0)
                    StatusCombo.SelectedValue = _client.ID_Статуса;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки данных клиента: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void RadioPhysical_Checked(object sender, RoutedEventArgs e)
        {
            if (NameLabel != null)
            {
                NameLabel.Text = "ФИО:*";
                NameBox.Text = string.Empty;
            }
        }

        private void RadioLegal_Checked(object sender, RoutedEventArgs e)
        {
            if (NameLabel != null)
            {
                NameLabel.Text = "Наименование организации:*";
                NameBox.Text = string.Empty;
            }
        }

        private void BtnManageTypes_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Управление справочниками будет переведено на Supabase отдельно.", "Информация",
                MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void BtnManageStatuses_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Управление справочниками будет переведено на Supabase отдельно.", "Информация",
                MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(NameBox.Text))
                {
                    MessageBox.Show("Заполните ФИО или наименование организации", "Ошибка",
                        MessageBoxButton.OK, MessageBoxImage.Error);
                    NameBox.Focus();
                    return;
                }

                if (string.IsNullOrWhiteSpace(PhoneBox.Text))
                {
                    MessageBox.Show("Заполните телефон", "Ошибка",
                        MessageBoxButton.OK, MessageBoxImage.Error);
                    PhoneBox.Focus();
                    return;
                }

                if (!(ClientTypeCombo.SelectedItem is ТипыКлиентов selectedType))
                {
                    MessageBox.Show("Выберите тип клиента", "Ошибка",
                        MessageBoxButton.OK, MessageBoxImage.Error);
                    ClientTypeCombo.Focus();
                    return;
                }

                if (!(StatusCombo.SelectedItem is СтатусыКлиентов selectedStatus))
                {
                    MessageBox.Show("Выберите статус клиента", "Ошибка",
                        MessageBoxButton.OK, MessageBoxImage.Error);
                    StatusCombo.Focus();
                    return;
                }

                if (RadioPhysical.IsChecked == true)
                {
                    _client.ФИО = NameBox.Text.Trim();
                    _client.НаименованиеОрганизации = null;
                }
                else
                {
                    _client.ФИО = null;
                    _client.НаименованиеОрганизации = NameBox.Text.Trim();
                }

                _client.Телефон = PhoneBox.Text.Trim();
                _client.Email = string.IsNullOrWhiteSpace(EmailBox.Text) ? null : EmailBox.Text.Trim();
                _client.Адрес = string.IsNullOrWhiteSpace(AddressBox.Text) ? null : AddressBox.Text.Trim();
                _client.ID_ТипаКлиента = selectedType.ID_ТипаКлиента;
                _client.ID_Статуса = selectedStatus.ID_Статуса;

                if (_isNew)
                {
                    _client.ДатаРегистрации = DateTime.Now;
                    var createdClient = _clientsService.CreateClient(_client);
                    if (createdClient != null)
                    {
                        _client.ID_Клиента = createdClient.ID_Клиента;
                    }
                }
                else
                {
                    _clientsService.UpdateClient(_client);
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
            DialogResult = false;
            Close();
        }
    }
}
