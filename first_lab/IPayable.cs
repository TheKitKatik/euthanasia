namespace euthanasia.first_lab
{
    /// <summary>
    /// Интерфейс для объектов, которые могут получать зарплату
    /// Применение принципа разделения интерфейсов
    /// </summary>
    public interface IPayable
    {
        decimal Salary { get; set; }
        void ProcessPayroll();
        decimal CalculateBonus(int yearsOfService, bool hasCertification);
    }
}
