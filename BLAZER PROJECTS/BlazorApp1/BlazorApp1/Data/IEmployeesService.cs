namespace BlazorApp1.Data
{
    public interface IEmployeesService
    {
        List<Employess> GetEmployesses();
        Employess GetEmployessesById(Guid id);
        void UpdateEmployee(Employess employess);
        void AddEmployee(Employess employess);
        void DeleteEmployees(Guid id);

	}
}
