namespace second_lab
{

    public interface IOrderCrud
    {
        void CreateOrder(Order order);
        void UpdateOrder(Order order);
        void DeleteOrder(int orderId);
    }

    public interface IPaymentProcessor
    {
        void ProcessPayment(string paymentMethod, decimal amount);
    }

    public interface IShippingProcessor
    {
        void ShipOrder(Order order);
    }

    public interface IInvoiceGenerator
    {
        void GenerateInvoice(Order order);
    }

    public interface INotificationSender
    {
        void SendNotification(Order order);
    }

    public interface IReportGenerator
    {
        void GenerateReport(DateTime from, DateTime to);
        void ExportToExcel(string filePath);
    }

    public interface IDatabaseAdmin
    {
        void BackupDatabase();
        void RestoreDatabase();
    }

    // OrderManager — полноправный администратор, реализует все интерфейсы
    public class OrderManager
        : IOrderCrud,
          IPaymentProcessor,
          IShippingProcessor,
          IInvoiceGenerator,
          INotificationSender,
          IReportGenerator,
          IDatabaseAdmin
    {
        public void CreateOrder(Order order)       => Console.WriteLine("Order created");
        public void UpdateOrder(Order order)       => Console.WriteLine("Order updated");
        public void DeleteOrder(int orderId)       => Console.WriteLine("Order deleted");
        public void ProcessPayment(string paymentMethod, decimal amount) => Console.WriteLine($"Payment processed: {paymentMethod}, {amount:C}");
        public void ShipOrder(Order order)         => Console.WriteLine("Order shipped");
        public void GenerateInvoice(Order order)   => Console.WriteLine("Invoice generated");
        public void SendNotification(Order order)  => Console.WriteLine("Notification sent");
        public void GenerateReport(DateTime from, DateTime to) => Console.WriteLine("Report generated");
        public void ExportToExcel(string filePath) => Console.WriteLine("Exported to Excel");
        public void BackupDatabase()               => Console.WriteLine("Database backed up");
        public void RestoreDatabase()              => Console.WriteLine("Database restored");
    }

    // CustomerPortal — только то, что нужно покупателю
    public class CustomerPortal : IOrderCrud
    {
        public void CreateOrder(Order order)  => Console.WriteLine("Order created by customer");
        public void UpdateOrder(Order order)  => Console.WriteLine("Order updated by customer");
        public void DeleteOrder(int orderId)  => Console.WriteLine("Order deleted by customer");
    }
}
