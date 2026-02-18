namespace euthanasia.first_lab
{
    /// <summary>
    /// Интерфейс для объектов с управленческими функциями
    /// Применение принципа разделения интерфейсов
    /// </summary>
    public interface IManageable
    {
        IReadOnlyList<Employee> Team { get; }
        void AddTeamMember(Employee employee);
        void RemoveTeamMember(Employee employee);
        void AssignTask(Employee employee, string task);
    }
}
