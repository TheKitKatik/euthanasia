namespace second_lab
{
    using System.Linq;
    
    public interface IInventoryService
    {
        void UpdateInventory(List<string> items);
    }

    public interface IOrderLogger
    {
        void Log(string message);
    }

    public interface IReceiptGenerator
    {
        void GenerateReceipt(Order order);
    }

    public class PaymentProcessor : IPaymentProcessor
    {
        public void ProcessPayment(string paymentMethod, decimal amount)
        {
            Console.WriteLine($"Processing {paymentMethod} payment of {amount:C}");
        }
    }

    public class InventoryService : IInventoryService
    {
        public void UpdateInventory(List<string> items)
        {
            Console.WriteLine($"Inventory updated for {items.Count} item(s)");
        }
    }

    public class OrderLogger : IOrderLogger
    {
        public void Log(string message)
        {
            Console.WriteLine($"[LOG] {message}");
        }
    }

    public class ReceiptGenerator : IReceiptGenerator
    {
        public void GenerateReceipt(Order order)
        {
            Console.WriteLine($"Receipt generated for order {order.Id}");
        }
    }

    public class ReportService
    {
        private readonly List<Order> _orders;

        public ReportService(List<Order> orders)
        {
            _orders = orders;
        }

        public void GenerateMonthlyReport()
        {
            decimal totalRevenue = _orders.Sum(o => o.TotalAmount);
            int totalOrders = _orders.Count;
            Console.WriteLine($"Monthly Report: {totalOrders} orders, Revenue: {totalRevenue:C}");
        }

        public void ExportToExcel(string filePath)
        {
            Console.WriteLine($"Exporting orders to {filePath}");
        }
    }

    public class OrderProcessor
    {
        private readonly List<Order> _orders = new List<Order>();

        private readonly IPaymentProcessor _paymentProcessor;
        private readonly IInventoryService _inventoryService;
        private readonly IEmailService _emailService;
        private readonly IOrderLogger _logger;
        private readonly IReceiptGenerator _receiptGenerator;

        public OrderProcessor(
            IPaymentProcessor paymentProcessor,
            IInventoryService inventoryService,
            IEmailService emailService,
            IOrderLogger logger,
            IReceiptGenerator receiptGenerator)
        {
            _paymentProcessor = paymentProcessor;
            _inventoryService = inventoryService;
            _emailService     = emailService;
            _logger           = logger;
            _receiptGenerator = receiptGenerator;
        }

        public void AddOrder(Order order)
        {
            _orders.Add(order);
            Console.WriteLine($"Order {order.Id} added");
        }

        public void ProcessOrder(int orderId)
        {
            var order = _orders.FirstOrDefault(o => o.Id == orderId);
            if (order == null) return;

            Console.WriteLine($"Processing order {orderId}");

            if (order.TotalAmount <= 0)
                throw new Exception("Invalid order amount");

            _paymentProcessor.ProcessPayment(order.PaymentMethod, order.TotalAmount);
            _inventoryService.UpdateInventory(order.Items);
            _emailService.SendEmail(order.CustomerEmail, "Order Confirmation", $"Order {orderId} processed");
            _logger.Log($"Order {orderId} processed at {DateTime.Now}");
            _receiptGenerator.GenerateReceipt(order);
        }

        public List<Order> GetOrders() => _orders;
    }
}
