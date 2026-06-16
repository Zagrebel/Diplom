using System;
using System.Data;
using System.Data.SqlClient;
using SportEventsApp.Models;

namespace SportEventsApp.Database
{
    public class DatabaseHelper
    {
        private readonly string connectionString;

        public DatabaseHelper()
        {
            connectionString = @"Data Source=localhost\SQLEXPRESS;Initial Catalog=SportEventsManagement;Integrated Security=True;TrustServerCertificate=True";
        }

        public bool TestConnection()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    return true;
                }
            }
            catch
            {
                return false;
            }
        }

        public Customer? AuthenticateUser(string email, string password)
        {
            string query = "SELECT * FROM Customers WHERE Email = @Email AND PasswordHash = @Password";

            using (SqlConnection conn = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@Email", email);
                cmd.Parameters.AddWithValue("@Password", password);

                conn.Open();
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        return new Customer
                        {
                            CustomerID = Convert.ToInt32(reader["CustomerID"]),
                            LastName = reader["LastName"]?.ToString() ?? "",
                            FirstName = reader["FirstName"]?.ToString() ?? "",
                            Email = reader["Email"]?.ToString() ?? "",
                            Phone = reader["Phone"]?.ToString() ?? "",
                            PasswordHash = reader["PasswordHash"]?.ToString() ?? "",
                            RegistrationDate = Convert.ToDateTime(reader["RegistrationDate"])
                        };
                    }
                    return null;
                }
            }
        }

        public bool IsManager(string email)
        {
            string query = @"SELECT COUNT(*) FROM Employees 
                    WHERE ContactInfo = @Email AND (Role = 'Manager' OR Role = 'Admin')";

            using (SqlConnection conn = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@Email", email);
                conn.Open();
                int count = Convert.ToInt32(cmd.ExecuteScalar());
                return count > 0;
            }
        }

        public bool IsAdmin(string email)
        {
            string query = @"SELECT COUNT(*) FROM Employees 
                    WHERE ContactInfo = @Email AND Role = 'Admin'";

            using (SqlConnection conn = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@Email", email);
                conn.Open();
                int count = Convert.ToInt32(cmd.ExecuteScalar());
                return count > 0;
            }
        }

        public bool RegisterCustomer(Customer customer, string password)
        {
            string query = @"INSERT INTO Customers (LastName, FirstName, Email, Phone, PasswordHash) 
                            VALUES (@LastName, @FirstName, @Email, @Phone, @PasswordHash)";

            using (SqlConnection conn = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@LastName", customer.LastName);
                cmd.Parameters.AddWithValue("@FirstName", customer.FirstName);
                cmd.Parameters.AddWithValue("@Email", customer.Email);
                cmd.Parameters.AddWithValue("@Phone", customer.Phone);
                cmd.Parameters.AddWithValue("@PasswordHash", password);

                conn.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public DataTable GetAllEvents()
        {
            string query = @"SELECT 
                        EventID,
                        EventName,
                        EventDate,
                        Location,
                        Description,
                        Capacity,
                        Status
                    FROM Events 
                    ORDER BY EventDate";
            return ExecuteQuery(query);
        }
        // Получение данных о клиентах для экспорта
        public DataTable GetExportCustomers()
        {
            string query = @"SELECT 
                        CustomerID as 'ID',
                        LastName as 'Фамилия',
                        FirstName as 'Имя',
                        Email as 'Email',
                        Phone as 'Телефон',
                        FORMAT(RegistrationDate, 'dd.MM.yyyy') as 'Дата регистрации'
                    FROM Customers 
                    ORDER BY CustomerID";
            return ExecuteQuery(query);
        }
        public string GetCustomerEmail(int customerID)
        {
            string query = "SELECT Email FROM Customers WHERE CustomerID = @CustomerID";
            using (SqlConnection conn = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@CustomerID", customerID);
                conn.Open();
                object result = cmd.ExecuteScalar();
                return result?.ToString() ?? "";
            }
        }

        public string GetCustomerName(int customerID)
        {
            string query = "SELECT LastName + ' ' + FirstName FROM Customers WHERE CustomerID = @CustomerID";
            using (SqlConnection conn = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@CustomerID", customerID);
                conn.Open();
                object result = cmd.ExecuteScalar();
                return result?.ToString() ?? "";
            }
        }

        // Получение данных о мероприятиях для экспорта
        public DataTable GetExportEvents()
        {
            string query = @"SELECT 
                        EventID as 'ID',
                        EventName as 'Название',
                        FORMAT(EventDate, 'dd.MM.yyyy HH:mm') as 'Дата',
                        Location as 'Место',
                        Description as 'Описание',
                        Capacity as 'Вместимость',
                        Status as 'Статус'
                    FROM Events 
                    ORDER BY EventDate";
            return ExecuteQuery(query);
        }

        // Получение данных о заявках для экспорта
        public DataTable GetExportOrders()
        {
            string query = @"SELECT 
                        o.OrderID as 'ID',
                        c.LastName + ' ' + c.FirstName as 'Клиент',
                        e.EventName as 'Мероприятие',
                        FORMAT(o.OrderDate, 'dd.MM.yyyy') as 'Дата заказа',
                        o.OrderStatus as 'Статус',
                        o.TotalCost as 'Сумма'
                    FROM Orders o
                    LEFT JOIN Customers c ON o.CustomerID = c.CustomerID
                    LEFT JOIN Events e ON o.EventID = e.EventID
                    ORDER BY o.OrderDate DESC";
            return ExecuteQuery(query);
        }
        public bool UpdateEvent(Event updatedEvent)
        {
            string query = @"UPDATE Events 
                    SET EventName = @EventName, 
                        EventDate = @EventDate, 
                        Location = @Location, 
                        Description = @Description, 
                        Capacity = @Capacity, 
                        Status = @Status
                    WHERE EventID = @EventID";

            using (SqlConnection conn = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@EventID", updatedEvent.EventID);
                cmd.Parameters.AddWithValue("@EventName", updatedEvent.EventName);
                cmd.Parameters.AddWithValue("@EventDate", updatedEvent.EventDate);
                cmd.Parameters.AddWithValue("@Location", updatedEvent.Location);
                cmd.Parameters.AddWithValue("@Description", updatedEvent.Description);
                cmd.Parameters.AddWithValue("@Capacity", updatedEvent.Capacity);
                cmd.Parameters.AddWithValue("@Status", updatedEvent.Status);

                conn.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }
        public bool DeleteEvent(int eventID)
        {
            // Проверяем, есть ли связанные данные
            string checkReviews = "SELECT COUNT(*) FROM Reviews WHERE EventID = @EventID";
            string checkOrders = "SELECT COUNT(*) FROM Orders WHERE EventID = @EventID";

            int reviewsCount = 0;
            int ordersCount = 0;

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();

                using (SqlCommand cmd = new SqlCommand(checkReviews, conn))
                {
                    cmd.Parameters.AddWithValue("@EventID", eventID);
                    reviewsCount = (int)cmd.ExecuteScalar();
                }

                using (SqlCommand cmd = new SqlCommand(checkOrders, conn))
                {
                    cmd.Parameters.AddWithValue("@EventID", eventID);
                    ordersCount = (int)cmd.ExecuteScalar();
                }
            }

            // Если есть связанные данные, показываем предупреждение
            if (reviewsCount > 0 || ordersCount > 0)
            {
                string message = $"Внимание! Мероприятие имеет связанные данные:\n";
                if (ordersCount > 0) message += $"- Заявки: {ordersCount} шт.\n";
                if (reviewsCount > 0) message += $"- Отзывы: {reviewsCount} шт.\n\n";
                message += "Все связанные данные будут удалены. Продолжить?";

                if (System.Windows.MessageBox.Show(message, "Подтверждение удаления",
                    System.Windows.MessageBoxButton.YesNo, System.Windows.MessageBoxImage.Warning) != System.Windows.MessageBoxResult.Yes)
                {
                    return false;
                }
            }

            // Удаляем с использованием транзакции
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                using (SqlTransaction transaction = conn.BeginTransaction())
                {
                    try
                    {
                        // Удаляем отзывы
                        if (reviewsCount > 0)
                        {
                            string deleteReviews = "DELETE FROM Reviews WHERE EventID = @EventID";
                            using (SqlCommand cmd = new SqlCommand(deleteReviews, conn, transaction))
                            {
                                cmd.Parameters.AddWithValue("@EventID", eventID);
                                cmd.ExecuteNonQuery();
                            }
                        }

                        // Обновляем заявки (устанавливаем EventID = NULL)
                        if (ordersCount > 0)
                        {
                            string updateOrders = "UPDATE Orders SET EventID = NULL WHERE EventID = @EventID";
                            using (SqlCommand cmd = new SqlCommand(updateOrders, conn, transaction))
                            {
                                cmd.Parameters.AddWithValue("@EventID", eventID);
                                cmd.ExecuteNonQuery();
                            }
                        }

                        // Удаляем мероприятие
                        string deleteEvent = "DELETE FROM Events WHERE EventID = @EventID";
                        using (SqlCommand cmd = new SqlCommand(deleteEvent, conn, transaction))
                        {
                            cmd.Parameters.AddWithValue("@EventID", eventID);
                            cmd.ExecuteNonQuery();
                        }

                        transaction.Commit();
                        return true;
                    }
                    catch
                    {
                        transaction.Rollback();
                        throw;
                    }
                }
            }
        }


        // Получение данных об отзывах для экспорта
        public DataTable GetExportReviews()
        {
            string query = @"SELECT 
                        r.ReviewID as 'ID',
                        c.LastName + ' ' + c.FirstName as 'Клиент',
                        e.EventName as 'Мероприятие',
                        r.Rating as 'Оценка',
                        r.ReviewText as 'Отзыв',
                        FORMAT(r.PublishDate, 'dd.MM.yyyy') as 'Дата'
                    FROM Reviews r
                    LEFT JOIN Customers c ON r.CustomerID = c.CustomerID
                    LEFT JOIN Events e ON r.EventID = e.EventID
                    ORDER BY r.PublishDate DESC";
            return ExecuteQuery(query);
        }

        // Получение данных о доходах по клиентам для экспорта
        public DataTable GetExportClientRevenue()
        {
            string query = @"SELECT 
                        c.CustomerID as 'ID',
                        c.LastName + ' ' + c.FirstName as 'Клиент',
                        COUNT(o.OrderID) as 'Кол-во заказов',
                        ISNULL(SUM(o.TotalCost), 0) as 'Сумма',
                        MAX(o.OrderDate) as 'Последний заказ'
                    FROM Customers c
                    LEFT JOIN Orders o ON c.CustomerID = o.CustomerID AND o.OrderStatus = 'Завершена'
                    GROUP BY c.CustomerID, c.LastName, c.FirstName
                    HAVING COUNT(o.OrderID) > 0 OR SUM(o.TotalCost) > 0
                    ORDER BY SUM(o.TotalCost) DESC";
            return ExecuteQuery(query);
        }

        public DataTable GetAllServices()
        {
            return ExecuteQuery("SELECT * FROM Services");
        }

        public int CreateOrder(Order order)
        {
            string query = @"INSERT INTO Orders (CustomerID, EventID, TotalCost, OrderStatus) 
                            OUTPUT INSERTED.OrderID
                            VALUES (@CustomerID, @EventID, @TotalCost, 'Новая')";

            using (SqlConnection conn = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@CustomerID", order.CustomerID);
                cmd.Parameters.AddWithValue("@EventID", order.EventID.HasValue ? (object)order.EventID.Value : DBNull.Value);
                cmd.Parameters.AddWithValue("@TotalCost", order.TotalCost);

                conn.Open();
                return Convert.ToInt32(cmd.ExecuteScalar());
            }
        }

        public DataTable GetCustomerOrders(int customerID)
        {
            string query = @"SELECT o.OrderID as '№',
                            o.OrderDate as 'Дата заказа',
                            o.OrderStatus as 'Статус',
                            o.TotalCost as 'Сумма',
                            e.EventName as 'Мероприятие',
                            e.EventDate as 'Дата мероприятия'
                    FROM Orders o
                    LEFT JOIN Events e ON o.EventID = e.EventID
                    WHERE o.CustomerID = @CustomerID
                    ORDER BY o.OrderDate DESC";

            using (SqlConnection conn = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@CustomerID", customerID);
                SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                adapter.Fill(dt);
                return dt;
            }
        }

        public DataTable GetAllOrdersForManager()
        {
            string query = @"SELECT o.OrderID, 
                                    c.CustomerID,
                                    c.LastName + ' ' + c.FirstName AS CustomerName,
                                    c.Email, c.Phone,
                                    ISNULL(e.EventName, 'Не указано') AS EventName,
                                    o.OrderDate, 
                                    o.OrderStatus, 
                                    o.TotalCost
                            FROM Orders o
                            JOIN Customers c ON o.CustomerID = c.CustomerID
                            LEFT JOIN Events e ON o.EventID = e.EventID
                            ORDER BY 
                                CASE o.OrderStatus 
                                    WHEN 'Новая' THEN 1
                                    WHEN 'Подтверждена' THEN 2
                                    WHEN 'Выполняется' THEN 3
                                    WHEN 'Завершена' THEN 4
                                    WHEN 'Отменена' THEN 5
                                    ELSE 6
                                END,
                                o.OrderDate DESC";
            return ExecuteQuery(query);
        }

        public bool UpdateOrderStatus(int orderID, string status)
        {
            string query = "UPDATE Orders SET OrderStatus = @Status WHERE OrderID = @OrderID";

            using (SqlConnection conn = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@OrderID", orderID);
                cmd.Parameters.AddWithValue("@Status", status);
                conn.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public bool CancelOrder(int orderID, string reason)
        {
            string query = "UPDATE Orders SET OrderStatus = 'Отменена' WHERE OrderID = @OrderID";

            using (SqlConnection conn = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@OrderID", orderID);
                conn.Open();
                bool result = cmd.ExecuteNonQuery() > 0;

                if (result)
                {
                    int customerID = GetCustomerIdByOrderId(orderID);
                    if (customerID > 0)
                    {
                        AddNotification(customerID, $"❌ Заявка №{orderID} отменена. Причина: {reason}");
                    }
                }
                return result;
            }
        }

        private int GetCustomerIdByOrderId(int orderID)
        {
            string query = "SELECT CustomerID FROM Orders WHERE OrderID = @OrderID";
            using (SqlConnection conn = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@OrderID", orderID);
                conn.Open();
                object result = cmd.ExecuteScalar();
                return result != null ? Convert.ToInt32(result) : 0;
            }
        }

        public bool AddPayment(Payment payment)
        {
            string query = @"INSERT INTO Payments (OrderID, Amount, PaymentMethod, PaymentStatus) 
                            VALUES (@OrderID, @Amount, @PaymentMethod, 'Оплачено')";

            using (SqlConnection conn = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@OrderID", payment.OrderID);
                cmd.Parameters.AddWithValue("@Amount", payment.Amount);
                cmd.Parameters.AddWithValue("@PaymentMethod", payment.PaymentMethod);

                conn.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public void AddNotification(int customerID, string text)
        {
            string query = @"INSERT INTO Notifications (CustomerID, NotificationText) 
                            VALUES (@CustomerID, @Text)";

            using (SqlConnection conn = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@CustomerID", customerID);
                cmd.Parameters.AddWithValue("@Text", text);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public DataTable GetNotifications(int customerID)
        {
            string query = @"SELECT NotificationID as '№',
                            NotificationText as 'Уведомление',
                            CreateDate as 'Дата создания',
                            CASE WHEN IsRead = 0 THEN 'Новое' ELSE 'Прочитано' END AS 'Статус'
                    FROM Notifications 
                    WHERE CustomerID = @CustomerID 
                    ORDER BY CreateDate DESC";

            using (SqlConnection conn = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@CustomerID", customerID);
                SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                adapter.Fill(dt);
                return dt;
            }
        }

        public bool AddReview(Review review)
        {
            string query = @"INSERT INTO Reviews (CustomerID, EventID, ReviewText, Rating) 
                    VALUES (@CustomerID, @EventID, @ReviewText, @Rating)";

            using (SqlConnection conn = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@CustomerID", review.CustomerID);
                cmd.Parameters.AddWithValue("@EventID", review.EventID);
                cmd.Parameters.AddWithValue("@ReviewText", review.ReviewText);
                cmd.Parameters.AddWithValue("@Rating", review.Rating);

                conn.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public DataTable GetOrdersStatistics()
        {
            string query = @"SELECT 
                        OrderStatus,
                        COUNT(*) as Count
                    FROM Orders 
                    GROUP BY OrderStatus
                    ORDER BY 
                        CASE OrderStatus 
                            WHEN 'Новая' THEN 1
                            WHEN 'Подтверждена' THEN 2
                            WHEN 'Выполняется' THEN 3
                            WHEN 'Завершена' THEN 4
                            WHEN 'Отменена' THEN 5
                        END";
            return ExecuteQuery(query);
        }

        public DataTable GetMonthlyRevenue()
        {
            string query = @"SELECT 
                        FORMAT(p.PaymentDate, 'yyyy-MM') as Month,
                        COUNT(p.PaymentID) as PaymentsCount,
                        SUM(p.Amount) as TotalRevenue
                    FROM Payments p
                    WHERE p.PaymentStatus = 'Оплачено'
                    GROUP BY FORMAT(p.PaymentDate, 'yyyy-MM')
                    ORDER BY Month DESC";

            return ExecuteQuery(query);
        }
        // Получение статистики по доходам от клиентов
        public DataTable GetClientRevenue()
        {
            string query = @"SELECT 
                        c.CustomerID,
                        c.LastName + ' ' + c.FirstName AS ClientName,
                        COUNT(o.OrderID) AS OrdersCount,
                        SUM(o.TotalCost) AS TotalSpent,
                        MAX(o.OrderDate) AS LastOrderDate
                    FROM Customers c
                    LEFT JOIN Orders o ON c.CustomerID = o.CustomerID
                    WHERE o.OrderStatus = 'Завершена' OR o.OrderStatus IS NULL
                    GROUP BY c.CustomerID, c.LastName, c.FirstName
                    HAVING SUM(o.TotalCost) > 0 OR COUNT(o.OrderID) > 0
                    ORDER BY TotalSpent DESC";
            return ExecuteQuery(query);
        }

        // Получение общего дохода за все время
        public decimal GetTotalRevenue()
        {
            string query = @"SELECT ISNULL(SUM(TotalCost), 0) FROM Orders WHERE OrderStatus = 'Завершена'";
            using (SqlConnection conn = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                conn.Open();
                object result = cmd.ExecuteScalar();
                return result != null ? Convert.ToDecimal(result) : 0;
            }
        }

        // Получение среднего чека
        public decimal GetAverageOrderValue()
        {
            string query = @"SELECT ISNULL(AVG(TotalCost), 0) FROM Orders WHERE OrderStatus = 'Завершена'";
            using (SqlConnection conn = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                conn.Open();
                object result = cmd.ExecuteScalar();
                return result != null ? Convert.ToDecimal(result) : 0;
            }
        }

        // Получение количества уникальных клиентов, сделавших заказ
        public int GetUniqueClientsCount()
        {
            string query = @"SELECT COUNT(DISTINCT CustomerID) FROM Orders WHERE OrderStatus = 'Завершена'";
            using (SqlConnection conn = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                conn.Open();
                object result = cmd.ExecuteScalar();
                return result != null ? Convert.ToInt32(result) : 0;
            }
        }

        public bool CreateEvent(Event newEvent)
        {
            string query = @"INSERT INTO Events (EventName, EventDate, Location, Description, Capacity, Status) 
                            VALUES (@EventName, @EventDate, @Location, @Description, @Capacity, @Status)";

            using (SqlConnection conn = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@EventName", newEvent.EventName);
                cmd.Parameters.AddWithValue("@EventDate", newEvent.EventDate);
                cmd.Parameters.AddWithValue("@Location", newEvent.Location);
                cmd.Parameters.AddWithValue("@Description", newEvent.Description);
                cmd.Parameters.AddWithValue("@Capacity", newEvent.Capacity);
                cmd.Parameters.AddWithValue("@Status", newEvent.Status);

                conn.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }
        // Получение общего количества заказов
        public int GetTotalOrdersCount()
        {
            string query = "SELECT COUNT(*) FROM Orders";
            using (SqlConnection conn = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                conn.Open();
                object result = cmd.ExecuteScalar();
                return result != null ? Convert.ToInt32(result) : 0;
            }
        }

        // Получение завершенных заказов с суммами
        public DataTable GetCompletedOrders()
        {
            string query = @"SELECT 
                        OrderID,
                        CustomerID,
                        TotalCost,
                        OrderDate
                    FROM Orders 
                    WHERE OrderStatus = 'Завершена'
                    ORDER BY OrderDate DESC";
            return ExecuteQuery(query);
        }
        public bool UpdateCustomerProfile(Customer customer)
        {
            string query = @"UPDATE Customers 
                    SET LastName = @LastName, 
                        FirstName = @FirstName, 
                        Phone = @Phone
                    WHERE CustomerID = @CustomerID";

            using (SqlConnection conn = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@CustomerID", customer.CustomerID);
                cmd.Parameters.AddWithValue("@LastName", customer.LastName);
                cmd.Parameters.AddWithValue("@FirstName", customer.FirstName);
                cmd.Parameters.AddWithValue("@Phone", customer.Phone);

                conn.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public bool ExecuteNonQuery(string query)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                conn.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public DataTable ExecuteQuery(string query)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                adapter.Fill(dt);
                return dt;
            }
        }
    }
}