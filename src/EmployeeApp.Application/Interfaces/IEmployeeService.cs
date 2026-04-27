using EmployeeApp.Application.Common;
using EmployeeApp.Application.DTOs;

namespace EmployeeApp.Application.Interfaces
{
    public interface IEmployeeService
    {
        Task<PaginatedResult<EmployeeReadDto>> GetAllAsync(int page, int pageSize, CancellationToken cancellationToken = default);
        Task<Result<EmployeeReadDto>> GetByIdAsync(int id, CancellationToken cancellationToken = default);
        Task<Result<EmployeeReadDto>> CreateAsync(EmployeeCreateDto dto, CancellationToken cancellationToken = default);
    }
}
