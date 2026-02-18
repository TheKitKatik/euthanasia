namespace euthanasia.first_lab
{
    /// <summary>
    /// Класс Customer - представляет клиента
    /// Наследуется от Person, переопределяет абстрактные методы
    /// </summary>
    public class Customer : Person
    {
        public Customer(string name, int age) : base(name, age)
        {
        }

        /// <summary>
        /// Полиморфная реализация вывода информации о клиенте
        /// </summary>
        public override void PrintInfo()
        {
            Console.WriteLine($"Customer: {Name}, {Age} years old");
        }

        /// <summary>
        /// Полиморфная реализация генерации отчета
        /// </summary>
        public override string GenerateReport()
        {
            return $"Customer Report:\n  Name: {Name}\n  Age: {Age}";
        }
    }
}
