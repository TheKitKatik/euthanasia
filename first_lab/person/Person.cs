namespace euthanasia.first_lab
{
    /// <summary>
    /// Базовый абстрактный класс для всех людей в системе
    /// Инкапсулирует общие свойства: имя и возраст
    /// </summary>
    public abstract class Person
    {
        private string _name;
        private int _age;

        public string Name
        {
            get => _name;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Name cannot be empty");
                _name = value;
            }
        }

        public int Age
        {
            get => _age;
            set
            {
                if (value < 0 || value > 150)
                    throw new ArgumentException("Age must be between 0 and 150");
                _age = value;
            }
        }

        protected Person(string name, int age)
        {
            Name = name;
            Age = age;
        }
        
        public abstract void PrintInfo();
        
        public abstract string GenerateReport();
    }
}
