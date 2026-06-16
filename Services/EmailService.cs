using System;
using System.Threading.Tasks;
using System.Windows;
using MailKit.Net.Smtp;
using MailKit.Security;
using MimeKit;

namespace SportEventsApp.Services
{
    public class EmailService
    {
        // Настройки Яндекс почты
        private const string SmtpServer = "smtp.yandex.ru";
        private const int SmtpPort = 587;
        private const string SenderEmail = "per3vezserg@yandex.ru";
        private const string SenderPassword = "kdqmpfpewanqzfds"; // Замените на новый пароль

        public async Task<bool> SendStatusNotificationAsync(string toEmail, string customerName, int orderId, string oldStatus, string newStatus)
        {
            try
            {
                // Проверка на пустые данные
                if (string.IsNullOrEmpty(toEmail))
                {
                    MessageBox.Show("Email получателя не указан!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return false;
                }

                var message = new MimeMessage();
                message.From.Add(new MailboxAddress("Спортивные мероприятия", SenderEmail));
                message.To.Add(new MailboxAddress(customerName, toEmail));
                message.Subject = $"Изменение статуса заявки №{orderId}";

                string body = GetEmailBody(customerName, orderId, oldStatus, newStatus);
                message.Body = new TextPart("html") { Text = body };

               

                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка отправки письма: {ex.Message}\n\nПодробности: {ex.InnerException?.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
                return false;
            }
        }

        public async Task<bool> SendOrderCreatedNotificationAsync(string toEmail, string customerName, int orderId, decimal totalCost, string eventName)
        {
            try
            {
                if (string.IsNullOrEmpty(toEmail))
                {
                    MessageBox.Show("Email получателя не указан!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return false;
                }

                var message = new MimeMessage();
                message.From.Add(new MailboxAddress("Спортивные мероприятия", SenderEmail));
                message.To.Add(new MailboxAddress(customerName, toEmail));
                message.Subject = $"Заявка №{orderId} успешно создана";

                string body = GetOrderCreatedBody(customerName, orderId, totalCost, eventName);
                message.Body = new TextPart("html") { Text = body };

                using (var client = new SmtpClient())
                {
                    await client.ConnectAsync(SmtpServer, SmtpPort, SecureSocketOptions.StartTls);
                    await client.AuthenticateAsync(SenderEmail, SenderPassword);
                    await client.SendAsync(message);
                    await client.DisconnectAsync(true);
                }

                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка отправки письма: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return false;
            }
        }

        private string GetEmailBody(string customerName, int orderId, string oldStatus, string newStatus)
        {
            return $@"
                <html>
                <head>
                    <style>
                        body {{ font-family: Arial, sans-serif; }}
                        .container {{ max-width: 600px; margin: 0 auto; padding: 20px; }}
                        .header {{ background-color: #2C3E50; color: white; padding: 15px; text-align: center; }}
                        .content {{ padding: 20px; background-color: #F0F4F8; }}
                        .status-new {{ color: #F39C12; }}
                        .status-confirmed {{ color: #27AE60; }}
                        .status-progress {{ color: #3498DB; }}
                        .status-completed {{ color: #95A5A6; }}
                        .status-cancelled {{ color: #E74C3C; }}
                        .footer {{ background-color: #34495E; color: white; padding: 10px; text-align: center; font-size: 12px; }}
                    </style>
                </head>
                <body>
                    <div class='container'>
                        <div class='header'>
                            <h2>🏆 SportEvents Management</h2>
                        </div>
                        <div class='content'>
                            <h3>Уважаемый(ая) {customerName}!</h3>
                            <p>Статус вашей заявки №<strong>{orderId}</strong> был изменен.</p>
                            <p><strong>Новый статус:</strong> <strong class='status-{GetStatusClass(newStatus)}'>{GetStatusText(newStatus)}</strong></p>
                            <p>Вы можете отслеживать статус заявки в личном кабинете.</p>
                        </div>
                        <div class='footer'>
                            <p>© 2025 SportEvents Management. Все права защищены.</p>
                        </div>
                    </div>
                </body>
                </html>
            ";
        }

        private string GetOrderCreatedBody(string customerName, int orderId, decimal totalCost, string eventName)
        {
            return $@"
                <html>
                <head>
                    <style>
                        body {{ font-family: Arial, sans-serif; }}
                        .container {{ max-width: 600px; margin: 0 auto; padding: 20px; }}
                        .header {{ background-color: #2C3E50; color: white; padding: 15px; text-align: center; }}
                        .content {{ padding: 20px; background-color: #F0F4F8; }}
                        .info {{ background-color: white; padding: 15px; border-radius: 8px; margin: 10px 0; }}
                        .footer {{ background-color: #34495E; color: white; padding: 10px; text-align: center; font-size: 12px; }}
                    </style>
                </head>
                <body>
                    <div class='container'>
                        <div class='header'>
                            <h2>🏆 SportEvents Management</h2>
                        </div>
                        <div class='content'>
                            <h3>Уважаемый(ая) {customerName}!</h3>
                            <p>Ваша заявка успешно создана!</p>
                            <div class='info'>
                                <p><strong>📋 Номер заявки:</strong> {orderId}</p>
                                <p><strong>🏟️ Мероприятие:</strong> {eventName}</p>
                                <p><strong>💰 Сумма:</strong> {totalCost:N0} ₽</p>
                            </div>
                            <p>Статус заявки: <strong style='color: #F39C12;'>Новая</strong></p>
                        </div>
                        <div class='footer'>
                            <p>© 2025 SportEvents Management. Все права защищены.</p>
                        </div>
                    </div>
                </body>
                </html>
            ";
        }

        private string GetStatusText(string status)
        {
            return status switch
            {
                "Новая" => "🟡 Новая",
                "Подтверждена" => "🟢 Подтверждена",
                "Выполняется" => "🔵 Выполняется",
                "Завершена" => "⚪ Завершена",
                "Отменена" => "🔴 Отменена",
                _ => status
            };
        }

        private string GetStatusClass(string status)
        {
            return status switch
            {
                "Новая" => "new",
                "Подтверждена" => "confirmed",
                "Выполняется" => "progress",
                "Завершена" => "completed",
                "Отменена" => "cancelled",
                _ => "new"
            };
        }
    }
}