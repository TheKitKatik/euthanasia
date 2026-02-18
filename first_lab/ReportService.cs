namespace euthanasia.first_lab
{
    /// <summary>
    /// Класс ReportService - отвечает за генерацию отчетов
    /// Использует полиморфизм вместо отдельных статических методов
    /// Применение принципа единственной ответственности
    /// </summary>
    public class ReportService
    {
        /// <summary>
        /// Генерация отчета через полиморфизм
        /// Вместо отдельных статических методов используется абстрактный метод GenerateReport
        /// </summary>
        public void GenerateReport(Person person)
        {
            if (person == null)
                throw new ArgumentNullException(nameof(person));

            Console.WriteLine(person.GenerateReport());
        }

        /// <summary>
        /// Генерация отчетов для коллекции людей
        /// </summary>
        public void GenerateMultipleReports(IEnumerable<Person> people)
        {
            if (people == null)
                throw new ArgumentNullException(nameof(people));

            foreach (var person in people)
            {
                GenerateReport(person);
                Console.WriteLine(); // Пустая строка между отчетами
            }
        }

        /// <summary>
        /// Сохранение отчета в файл
        /// </summary>
        public void SaveReportToFile(Person person, string filePath)
        {
            if (person == null)
                throw new ArgumentNullException(nameof(person));
            
            if (string.IsNullOrWhiteSpace(filePath))
                throw new ArgumentException("File path cannot be empty");

            File.WriteAllText(filePath, person.GenerateReport());
            Console.WriteLine($"Report saved to {filePath}");
        }
    }
}
