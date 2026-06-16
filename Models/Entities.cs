using System;

namespace SportEventsApp.Models
{
    public class Customer
    {
        public int CustomerID { get; set; }
        public string LastName { get; set; } = "";
        public string FirstName { get; set; } = "";
        public string Email { get; set; } = "";
        public string Phone { get; set; } = "";
        public string PasswordHash { get; set; } = "";
        public DateTime RegistrationDate { get; set; }

        public string FullName => $"{LastName} {FirstName}";
    }

    public class Employee
    {
        public int EmployeeID { get; set; }
        public string FullName { get; set; } = "";
        public string Position { get; set; } = "";
        public string ContactInfo { get; set; } = "";
        public string Role { get; set; } = "";
    }

    public class Event
    {
        public int EventID { get; set; }
        public string EventName { get; set; } = "";
        public DateTime EventDate { get; set; }
        public string Location { get; set; } = "";
        public string Description { get; set; } = "";
        public int Capacity { get; set; }
        public string Status { get; set; } = "";
    }

    public class Service
    {
        public int ServiceID { get; set; }
        public string ServiceName { get; set; } = "";
        public string Description { get; set; } = "";
        public decimal Cost { get; set; }
    }

    public class Order
    {
        public int OrderID { get; set; }
        public int CustomerID { get; set; }
        public int? EventID { get; set; }
        public DateTime OrderDate { get; set; }
        public string OrderStatus { get; set; } = "";
        public decimal TotalCost { get; set; }
        public int? ResponsibleEmployeeID { get; set; }
    }

    public class Payment
    {
        public int PaymentID { get; set; }
        public int OrderID { get; set; }
        public DateTime PaymentDate { get; set; }
        public decimal Amount { get; set; }
        public string PaymentMethod { get; set; } = "";
        public string PaymentStatus { get; set; } = "";
    }

    public class Notification
    {
        public int NotificationID { get; set; }
        public int CustomerID { get; set; }
        public string NotificationText { get; set; } = "";
        public DateTime CreateDate { get; set; }
        public bool IsRead { get; set; }
    }

    public class Review
    {
        public int ReviewID { get; set; }
        public int CustomerID { get; set; }
        public int EventID { get; set; }
        public string ReviewText { get; set; } = "";
        public int Rating { get; set; }
        public DateTime PublishDate { get; set; }
    }

    public class ServiceItem
    {
        public int ServiceID { get; set; }
        public string ServiceName { get; set; } = "";
        public decimal Cost { get; set; }
        public bool IsSelected { get; set; }
    }

}
