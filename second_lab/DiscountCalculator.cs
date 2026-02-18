namespace second_lab
{

    public interface IDiscountStrategy
    {
        decimal Calculate(decimal orderAmount);
    }

    public class RegularDiscount : IDiscountStrategy
    {
        public decimal Calculate(decimal orderAmount) => orderAmount * 0.05m;
    }

    public class PremiumDiscount : IDiscountStrategy
    {
        public decimal Calculate(decimal orderAmount) => orderAmount * 0.10m;
    }

    public class VipDiscount : IDiscountStrategy
    {
        public decimal Calculate(decimal orderAmount) => orderAmount * 0.15m;
    }

    public class StudentDiscount : IDiscountStrategy
    {
        public decimal Calculate(decimal orderAmount) => orderAmount * 0.08m;
    }

    public class SeniorDiscount : IDiscountStrategy
    {
        public decimal Calculate(decimal orderAmount) => orderAmount * 0.07m;
    }

    public class NoDiscount : IDiscountStrategy
    {
        public decimal Calculate(decimal orderAmount) => 0m;
    }

    // ── Доставка ─────────────────────────────────────────────────────────────

    public interface IShippingStrategy
    {
        decimal Calculate(decimal weight, string destination);
    }

    public class StandardShipping : IShippingStrategy
    {
        public decimal Calculate(decimal weight, string destination) => 5.00m + weight * 0.5m;
    }

    public class ExpressShipping : IShippingStrategy
    {
        public decimal Calculate(decimal weight, string destination) => 15.00m + weight * 1.0m;
    }

    public class OvernightShipping : IShippingStrategy
    {
        public decimal Calculate(decimal weight, string destination) => 25.00m + weight * 2.0m;
    }

    public class InternationalShipping : IShippingStrategy
    {
        public decimal Calculate(decimal weight, string destination)
        {
            return destination switch
            {
                "USA"    => 30.00m,
                "Europe" => 35.00m,
                "Asia"   => 40.00m,
                _        => 50.00m
            };
        }
    }

    // ── Калькулятор ──────────────────────────────────────────────────────────

    public class DiscountCalculator
    {
        private readonly IDiscountStrategy _discountStrategy;

        public DiscountCalculator(IDiscountStrategy discountStrategy)
        {
            _discountStrategy = discountStrategy;
        }

        public decimal CalculateDiscount(decimal orderAmount)
        {
            return _discountStrategy.Calculate(orderAmount);
        }
    }

    public class ShippingCalculator
    {
        private readonly IShippingStrategy _shippingStrategy;

        public ShippingCalculator(IShippingStrategy shippingStrategy)
        {
            _shippingStrategy = shippingStrategy;
        }

        public decimal CalculateShippingCost(decimal weight, string destination)
        {
            return _shippingStrategy.Calculate(weight, destination);
        }
    }
}
