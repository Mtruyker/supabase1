using ServiceCenter.Pages;
using ServiceCenter.Services;
using System;
using System.Windows;

namespace ServiceCenter
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            Loaded += MainWindow_Loaded;

            CheckDatabaseConnection();

            if (MainFrame != null)
            {
                MainFrame.Navigate(new ClientsPage());
            }

            BtnClients.Click += (s, e) => NavigateToPage("Clients");
            BtnOrders.Click += (s, e) => NavigateToPage("Orders");
            BtnParts.Click += (s, e) => NavigateToPage("Parts");
            BtnWarehouse.Click += (s, e) => NavigateToPage("Warehouse");
            BtnSuppliers.Click += (s, e) => NavigateToPage("Suppliers");
            BtnReports.Click += (s, e) => NavigateToPage("Reports");
            BtnExit.Click += (s, e) => ExitApplication();
        }

        private void MainWindow_Loaded(object sender, RoutedEventArgs e)
        {
            WindowStartupLocation = WindowStartupLocation.CenterScreen;
            WindowState = WindowState.Normal;
            Topmost = true;
            Activate();
            Topmost = false;
            Focus();
        }

        private void CheckDatabaseConnection()
        {
            try
            {
                var service = new ClientsSupabaseService();
                service.Ping();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка подключения к Supabase:\n{ex}\n\n" +
                    "Приложение будет работать, но некоторые функции могут быть недоступны.",
                    "Предупреждение", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private void NavigateToPage(string pageName)
        {
            if (MainFrame == null) return;

            switch (pageName)
            {
                case "Clients":
                    MainFrame.Navigate(new ClientsPage());
                    break;
                case "Orders":
                    MainFrame.Navigate(new OrdersPage());
                    break;
                case "Parts":
                    MainFrame.Navigate(new PartsPage());
                    break;
                case "Warehouse":
                    MainFrame.Navigate(new WarehousePage());
                    break;
                default:
                    MessageBox.Show("Этот модуль еще не переведен на Supabase REST. Сейчас доступны клиенты, заказы, номенклатура и склад.",
                        "В процессе миграции", MessageBoxButton.OK, MessageBoxImage.Information);
                    break;
            }
        }

        private void ExitApplication()
        {
            var result = MessageBox.Show("Вы уверены, что хотите выйти?", "Подтверждение",
                MessageBoxButton.YesNo, MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
            {
                Application.Current.Shutdown();
            }
        }
    }
}
