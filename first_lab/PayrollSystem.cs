namespace euthanasia.first_lab
{
    /// <summary>
    /// Класс PayrollSystem - отвечает за обработку зарплат
    /// Использует полиморфизм вместо условных операторов
    /// Применение принципа единственной ответственности
    /// </summary>
    public class PayrollSystem
    {
        /// <summary>
        /// Обработка зарплаты через полиморфизм
        /// Вместо if-else используется виртуальный метод ProcessPayroll
        /// </summary>
        public void ProcessSalary(IPayable payable)
        {
            if (payable == null)
                throw new ArgumentNullException(nameof(payable));

            payable.ProcessPayroll();
        }

        /// <summary>
        /// Расчет бонуса через полиморфизм
        /// Вместо строковых сравнений используется виртуальный метод CalculateBonus
        /// </summary>
        public decimal CalculateBonus(IPayable payable, int yearsOfService, bool hasCertification)
        {
            if (payable == null)
                throw new ArgumentNullException(nameof(payable));

            if (yearsOfService < 0)
                throw new ArgumentException("Years of service cannot be negative");

            return payable.CalculateBonus(yearsOfService, hasCertification);
        }

        /// <summary>
        /// Пакетная обработка зарплат для коллекции сотрудников
        /// </summary>
        public void ProcessMultipleSalaries(IEnumerable<IPayable> payables)
        {
            if (payables == null)
                throw new ArgumentNullException(nameof(payables));

            foreach (var payable in payables)
            {
                ProcessSalary(payable);
            }
        }
    }
}
