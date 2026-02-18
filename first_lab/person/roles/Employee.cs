namespace euthanasia.first_lab
{
    /// <summary>
    /// Класс Employee - представляет сотрудника
    /// Наследуется от Person, реализует интерфейс IPayable
    /// Применение наследования и полиморфизма
    /// </summary>
    public class Employee : Person, IPayable
    {
        private decimal _salary;
        private string _position;

        public decimal Salary
        {
            get => _salary;
            set
            {
                if (value < 0)
                    throw new ArgumentException("Salary cannot be negative");
                _salary = value;
            }
        }

        public string Position
        {
            get => _position;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Position cannot be empty");
                _position = value;
            }
        }

        public Employee(string name, int age, decimal salary, string position) 
            : base(name, age)
        {
            Salary = salary;
            Position = position;
        }

        /// <summary>
        /// Полиморфная реализация вывода информации о сотруднике
        /// </summary>
        public override void PrintInfo()
        {
            Console.WriteLine($"Employee: {Name}, {Age} years old, Position: {Position}");
        }

        /// <summary>
        /// Полиморфная реализация генерации отчета
        /// </summary>
        public override string GenerateReport()
        {
            return $"Employee Report:\n  Name: {Name}\n  Age: {Age}\n  Position: {Position}\n  Salary: {Salary:C}";
        }

        /// <summary>
        /// Увеличение зарплаты с валидацией
        /// </summary>
        public void IncreaseSalary(decimal amount)
        {
            if (amount < 0)
                throw new ArgumentException("Salary increase cannot be negative");
            Salary += amount;
        }

        /// <summary>
        /// Виртуальный метод обработки зарплаты
        /// Может быть переопределен в производных классах
        /// </summary>
        public virtual void ProcessPayroll()
        {
            Console.WriteLine($"Processing payroll for {Name}: {Salary:C}");
            IncreaseSalary(1000);
        }

        /// <summary>
        /// Виртуальный метод расчета бонуса
        /// Может быть переопределен в производных классах
        /// </summary>
        public virtual decimal CalculateBonus(int yearsOfService, bool hasCertification)
        {
            decimal bonus = Salary * 0.1m;

            if (yearsOfService > 5)
                bonus += 500;

            if (hasCertification)
                bonus += 300;

            return bonus;
        }
    }
}
