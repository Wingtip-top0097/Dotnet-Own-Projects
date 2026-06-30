using BlazorApp1.Pages;

namespace BlazorApp1.Data
{
    public class EmployeesService : IEmployeesService
    {
        private List<Employess> emplst = new List<Employess> {
         new Employess{
         Id=Guid.NewGuid(),
         Name  ="Sarita"
         }, 
            new Employess{
         Id=Guid.NewGuid(),
         Name  ="Vaishno"
         },
            new Employess{
         Id=Guid.NewGuid(),
         Name  ="Hari"
         },
            new Employess{
         Id=Guid.NewGuid(),
         Name  ="Murli"
         },
            new Employess{
         Id=Guid.NewGuid(),
         Name  ="Vaibhav"
         }
        };
        public List<Employess> GetEmployesses()
        {
            return emplst;
        }
        public Employess GetEmployessesById(Guid id)
        {
            return emplst.FirstOrDefault(x => x.Id == id);
        }

		public void UpdateEmployee(Employess employess)
		{
            var empobj = GetEmployessesById(employess.Id);
			empobj.Name=employess.Name;
		}
        public void AddEmployee(Employess employess)
		{
            employess.Id=Guid.NewGuid();
			employess.Name=employess.Name;
			emplst.Add(employess);
		}
        public void DeleteEmployees(Guid id)
		{
			var empobj = GetEmployessesById(id);
            emplst.Remove(empobj);
		}
	}
}
