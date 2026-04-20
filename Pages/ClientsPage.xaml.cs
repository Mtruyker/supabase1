using ServiceCenter._0000;
using ServiceCenter.Services;
using System;
using System.Windows;
using System.Windows.Controls;

namespace ServiceCenter.Pages
{
    public partial class ClientsPage : Page
    {
        private readonly ClientsSupabaseService _clientsService;

        public ClientsPage()
        {
            InitializeComponent();
            _clientsService = new ClientsSupabaseService();
            LoadData();

            SearchBox.TextChanged += SearchBox_TextChanged;
        }

        private void LoadData(string search = null)
        {
            try
            {
                ClientsGrid.ItemsSource = _clientsService.GetClients(search);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки данных:\n{ex}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void SearchBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            var search = SearchBox.Text;
            LoadData(string.IsNullOrWhiteSpace(search) ? null : search);
        }

        private void ClientsGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            BtnEdit.IsEnabled = ClientsGrid.SelectedItem != null;
            BtnDelete.IsEnabled = ClientsGrid.SelectedItem != null;
        }

        private void BtnAdd_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var dialog = new Windows.ClientWindow(new Клиенты());
                if (dialog.ShowDialog() == true)
                {
                    LoadData(SearchBox.Text);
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
                if (ClientsGrid.SelectedItem is Клиенты client)
                {
                    var dialog = new Windows.ClientWindow(client);
                    if (dialog.ShowDialog() == true)
                    {
                        LoadData(SearchBox.Text);
                    }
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
                if (ClientsGrid.SelectedItem is Клиенты client)
                {
                    var clientName = client.ФИО ?? client.НаименованиеОрганизации ?? "Неизвестный клиент";
                    var result = MessageBox.Show($"Удалить клиента {clientName}?",
                        "Подтверждение", MessageBoxButton.YesNo, MessageBoxImage.Question);

                    if (result == MessageBoxResult.Yes)
                    {
                        if (_clientsService.HasOrders(client.ID_Клиента))
                        {
                            MessageBox.Show("Нельзя удалить клиента, у которого есть заказы",
                                "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                            return;
                        }

                        _clientsService.DeleteClient(client.ID_Клиента);
                        LoadData(SearchBox.Text);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при удалении: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}
