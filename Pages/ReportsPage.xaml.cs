using ServiceCenter._0000;
using System;
using System.Data.Entity;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace ServiceCenter.Pages
{
    public partial class ReportsPage : Page
    {
        private ServiceBitDBEntities _db;

        public ReportsPage()
        {
            InitializeComponent();
            _db = ServiceBitDBEntities.GetContext();

            StartDate.SelectedDate = DateTime.Now.AddMonths(-1);
            EndDate.SelectedDate = DateTime.Now;
        }

        private void BtnStockReport_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var report = _db.Остатки
                    .Include(o => o.Номенклатура)
                    .Include(o => o.ЗоныСклада)
                    .Select(o => new
                    {
                        Запчасть = o.Номенклатура != null ? o.Номенклатура.Наименование : "Неизвестно",
                        Артикул = o.Номенклатура != null ? o.Номенклатура.Артикул : "",
                        Зона = o.ЗоныСклада != null ? o.ЗоныСклада.Наименование : "Не указана",
                        Количество = o.КоличествоНаличии,
                        МинимальныйОстаток = o.Номенклатура != null && o.Номенклатура.МинимальныйОстаток.HasValue
                                             ? o.Номенклатура.МинимальныйОстаток.Value : 0,
                        Статус = (o.Номенклатура != null && o.Номенклатура.МинимальныйОстаток.HasValue
                                 && o.КоличествоНаличии <= o.Номенклатура.МинимальныйОстаток.Value)
                                 ? "Требуется заказ" : "Норма"
                    })
                    .ToList();

                if (!report.Any())
                {
                    MessageBox.Show("Нет данных для отображения", "Информация",
                        MessageBoxButton.OK, MessageBoxImage.Information);
                }

                ReportGrid.ItemsSource = report;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки отчета: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void BtnOrdersReport_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (!StartDate.SelectedDate.HasValue || !EndDate.SelectedDate.HasValue)
                {
                    MessageBox.Show("Выберите период", "Ошибка",
                        MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                var start = StartDate.SelectedDate.Value.Date;
                var end = EndDate.SelectedDate.Value.Date.AddDays(1).AddSeconds(-1);

                var report = _db.Заказы
                    .Include(o => o.Клиенты)
                    .Include(o => o.ТипыЗаказов)
                    .Include(o => o.ЭтапыЗаказа)
                    .Where(o => o.ДатаСоздания >= start && o.ДатаСоздания <= end)
                    .Select(o => new
                    {
                        Номер = o.НомерЗаказа ?? "",
                        Дата = o.ДатаСоздания,
                        Клиент = o.Клиенты != null
                                ? (o.Клиенты.ФИО ?? o.Клиенты.НаименованиеОрганизации ?? "Не указан")
                                : "Не указан",
                        Тип = o.ТипыЗаказов != null ? o.ТипыЗаказов.Наименование : "Не указан",
                        Этап = o.ЭтапыЗаказа != null ? o.ЭтапыЗаказа.Наименование : "Не указан",
                        Сумма = o.ОбщаяСумма ?? 0
                    })
                    .OrderByDescending(o => o.Дата)
                    .ToList();

                if (!report.Any())
                {
                    MessageBox.Show("Заказы за выбранный период не найдены", "Информация",
                        MessageBoxButton.OK, MessageBoxImage.Information);
                }

                ReportGrid.ItemsSource = report;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки отчета: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void BtnClientsReport_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                // Сначала загружаем клиентов
                var clients = _db.Клиенты
                    .Include(c => c.ТипыКлиентов)
                    .Include(c => c.СтатусыКлиентов)
                    .Include(c => c.Заказы) // Загружаем связанные заказы
                    .ToList();

                // Затем формируем отчет в памяти
                var report = clients.Select(c => new
                {
                    Наименование = c.ФИО ?? c.НаименованиеОрганизации ?? "Не указано",
                    Телефон = c.Телефон ?? "",
                    Email = c.Email ?? "",
                    Тип = c.ТипыКлиентов != null ? c.ТипыКлиентов.Наименование : "Не указан",
                    Статус = c.СтатусыКлиентов != null ? c.СтатусыКлиентов.Наименование : "Не указан",
                    ДатаРегистрации = c.ДатаРегистрации,
                    КоличествоЗаказов = c.Заказы != null ? c.Заказы.Count : 0
                })
                .OrderByDescending(c => c.ДатаРегистрации)
                .ToList();

                if (!report.Any())
                {
                    MessageBox.Show("Нет данных для отображения", "Информация",
                        MessageBoxButton.OK, MessageBoxImage.Information);
                }

                ReportGrid.ItemsSource = report;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки отчета: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}