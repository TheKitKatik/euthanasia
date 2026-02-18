namespace euthanasia.first_lab
{
    public class Manager : Employee, IManageable
    {
        private string _department;
        private readonly List<Employee> _team;

        private string Department
        {
            get => _department;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Department cannot be empty");
                _department = value;
            }
        }
        
        public IReadOnlyList<Employee> Team => _team.AsReadOnly();

        public Manager(string name, int age, decimal salary, string department) 
            : base(name, age, salary, "Manager")
        {
            Department = department;
            _team = new List<Employee>();
        }
        
        public void AddTeamMember(Employee employee)
        {
            if (employee == null)
                throw new ArgumentNullException(nameof(employee));
            
            if (_team.Contains(employee))
                throw new InvalidOperationException("Employee is already in the team");

            _team.Add(employee);
        }
        
        public void RemoveTeamMember(Employee employee)
        {
            if (employee == null)
                throw new ArgumentNullException(nameof(employee));

            if (!_team.Remove(employee))
                throw new InvalidOperationException("Employee is not in the team");
        }
        
        public void AssignTask(Employee employee, string task)
        {
            if (employee == null)
                throw new ArgumentNullException(nameof(employee));
            
            if (string.IsNullOrWhiteSpace(task))
                throw new ArgumentException("Task cannot be empty");

            Console.WriteLine($"[{Name}] Assigning task '{task}' to {employee.Name}");
        }
        
        public override void PrintInfo()
        {
            Console.WriteLine($"Manager: {Name}, {Age} years old, Department: {Department}, Team Size: {Team.Count}");
        }
        
        public override string GenerateReport()
        {
            return $"Manager Report:\n  Name: {Name}\n  Age: {Age}\n  Department: {Department}\n  Salary: {Salary:C}\n  Team Size: {Team.Count}";
        }
        
        public override void ProcessPayroll()
        {
            Console.WriteLine($"Processing payroll for Manager {Name}: {Salary:C}");
            IncreaseSalary(2000);
        }
        
        public override decimal CalculateBonus(int yearsOfService, bool hasCertification)
        {
            decimal bonus = Salary * 0.2m;

            if (yearsOfService > 5)
                bonus += 500;

            if (hasCertification)
                bonus += 300;

            return bonus;
        }
    }
}
