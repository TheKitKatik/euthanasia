namespace second_lab
{
    public class Order
    {
        private int _id;
        private decimal _totalAmount;
        private string _paymentMethod;
        private List<string> _items;
        private string _customerEmail;
        private string _customerPhone;

        public int Id
        {
            get => _id;
            set => _id = value;
        }

        public decimal TotalAmount
        {
            get => _totalAmount;
            set => _totalAmount = value;
        }

        public string PaymentMethod
        {
            get => _paymentMethod;
            set => _paymentMethod = value;
        }

        public List<string> Items
        {
            get => _items;
            set => _items = value;
        }

        public string CustomerEmail
        {
            get => _customerEmail;
            set => _customerEmail = value;
        }

        public string CustomerPhone
        {
            get => _customerPhone;
            set => _customerPhone = value;
        }
    }
}
