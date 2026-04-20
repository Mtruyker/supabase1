using ServiceCenter._0000;
using System;
using System.Data.Entity;
using System.Linq;
using System.Windows;

namespace ServiceCenter.Windows
{
    public partial class OrderHistoryWindow : Window
    {
        private ServiceBitDBEntities _db;

        public OrderHistoryWindow(Заказы order)
        {
            InitializeComponent();
            _db = ServiceBitDBEntities.GetContext();
            LoadHistory(order.ID_Заказа);
        }

        private void LoadHistory(int orderId)
        {
            try
            {
                // Проверяем, есть ли связь с пользователями
                var history = _db.ИсторияЗаказов
                    .Where(h => h.ID_Заказа == orderId)
                    .Include(h => h.ЭтапыЗаказа)
                    .OrderByDescending(h => h.ДатаСменыЭтапа)
                    .ToList();

                var historyViewModels = history.Select(h => new HistoryViewModel
                {
                    Дата = (DateTime)h.ДатаСменыЭтапа,
                    Этап = h.ЭтапыЗаказа?.Наименование ?? "Неизвестный этап",
                    Пользователь = h.Пользователь ?? "Система", // Прямое использование строки
                    Комментарий = h.Комментарий ?? ""
                }).ToList();

                HistoryGrid.ItemsSource = historyViewModels;

                if (!historyViewModels.Any())
                {
                    // Если нет истории, показываем информационное сообщение
                    HistoryGrid.ItemsSource = new[] { new HistoryViewModel
                    {
                        Дата = DateTime.Now,
                        Этап = "Информация",
                        Пользователь = "Система",
                        Комментарий = "История изменений отсутствует"
                    }};
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки истории: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }

    public class HistoryViewModel
    {
        public DateTime Дата { get; set; }
        public string Этап { get; set; }
        public string Пользователь { get; set; }
        public string Комментарий { get; set; }
    }
}