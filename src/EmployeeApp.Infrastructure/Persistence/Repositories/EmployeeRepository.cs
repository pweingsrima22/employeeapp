using EmployeeApp.Application.Interfaces;
using EmployeeApp.Domain.Entities;

namespace EmployeeApp.Infrastructure.Persistence.Repositories
{
    public class EmployeeRepository : GenericRepository<Employee>, IEmployeeRepository
    {
        public EmployeeRepository(AppDbContext context) : base(context) { }
    }
}
