using System;
using System.Data;
using System.Windows;
using System.Windows.Controls;
using SportEventsApp.Database;
using SportEventsApp.Services;

namespace SportEventsApp.Views.AdminViews
{
    public partial class ExportView : UserControl
    {
        private DatabaseHelper _dbHelper;
        private ExportService _exportService;

        public ExportView()
        {
            InitializeComponent();
            _dbHelper = new DatabaseHelper();
            _exportService = new ExportService();
        }

        // Клиенты
        private void ExportClientsExcelBtn_Click(object sender, RoutedEventArgs e)
        {
            DataTable data = _dbHelper.GetExportCustomers();
            _exportService.ExportToExcel(data, "Клиенты");
        }

        private void ExportClientsWordBtn_Click(object sender, RoutedEventArgs e)
        {
            DataTable data = _dbHelper.GetExportCustomers();
            _exportService.ExportToWord(data, "Список клиентов");
        }

        // Мероприятия
        private void ExportEventsExcelBtn_Click(object sender, RoutedEventArgs e)
        {
            DataTable data = _dbHelper.GetExportEvents();
            _exportService.ExportToExcel(data, "Мероприятия");
        }

        private void ExportEventsWordBtn_Click(object sender, RoutedEventArgs e)
        {
            DataTable data = _dbHelper.GetExportEvents();
            _exportService.ExportToWord(data, "Список мероприятий");
        }

        // Заявки
        private void ExportOrdersExcelBtn_Click(object sender, RoutedEventArgs e)
        {
            DataTable data = _dbHelper.GetExportOrders();
            _exportService.ExportToExcel(data, "Заявки");
        }

        private void ExportOrdersWordBtn_Click(object sender, RoutedEventArgs e)
        {
            DataTable data = _dbHelper.GetExportOrders();
            _exportService.ExportToWord(data, "Список заявок");
        }

        // Отзывы
        private void ExportReviewsExcelBtn_Click(object sender, RoutedEventArgs e)
        {
            DataTable data = _dbHelper.GetExportReviews();
            _exportService.ExportToExcel(data, "Отзывы");
        }

        private void ExportReviewsWordBtn_Click(object sender, RoutedEventArgs e)
        {
            DataTable data = _dbHelper.GetExportReviews();
            _exportService.ExportToWord(data, "Отзывы клиентов");
        }

        // Доходы по клиентам
        private void ExportRevenueExcelBtn_Click(object sender, RoutedEventArgs e)
        {
            DataTable data = _dbHelper.GetExportClientRevenue();
            _exportService.ExportToExcel(data, "Доходы_по_клиентам");
        }

        private void ExportRevenueWordBtn_Click(object sender, RoutedEventArgs e)
        {
            DataTable data = _dbHelper.GetExportClientRevenue();
            _exportService.ExportToWord(data, "Доходы по клиентам");
        }

        // Экспорт всех данных
        private void ExportAllExcelBtn_Click(object sender, RoutedEventArgs e)
        {
            System.Data.DataTable[] tables = {
                _dbHelper.GetExportCustomers(),
                _dbHelper.GetExportEvents(),
                _dbHelper.GetExportOrders(),
                _dbHelper.GetExportReviews(),
                _dbHelper.GetExportClientRevenue()
            };
            string[] sheetNames = { "Клиенты", "Мероприятия", "Заявки", "Отзывы", "Доходы_по_клиентам" };

            _exportService.ExportMultipleToExcel(tables, sheetNames, "Полный_отчет");
        }
    }
}