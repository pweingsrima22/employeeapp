using EmployeeApp.Application.Common;
using EmployeeApp.Application.DTOs;
using EmployeeApp.Application.Interfaces;
using EmployeeApp.Domain.Entities;
using Microsoft.Extensions.Logging;

namespace EmployeeApp.Application.Services
{
    public class EmployeeService : IEmployeeService
    {
        private readonly IEmployeeRepository _repository;
        private readonly ILogger<EmployeeService> _logger;
        public EmployeeService(ILogger<EmployeeService> logger, IEmployeeRepository repository)
        {
            _repository = repository;
            _logger = logger;
        }

        public async Task<PaginatedResult<EmployeeReadDto>> GetAllAsync(int page, int pageSize, CancellationToken cancellationToken = default)
        {
            _logger.LogInformation("Fetching employees - Page: {PageNumber}, Size: {PageSize}", page, pageSize);
            var employees = await _repository.GetAllAsync(page, pageSize, cancellationToken);
            var count = await _repository.CountAsync(cancellationToken);

            var data = employees.Select(e => new EmployeeReadDto
            {
                Id = e.Id,
                FirstName = e.FirstName,
                LastName = e.LastName,
                Address = e.Address,
                BirthDate = e.BirthDate.ToDateTime(TimeOnly.MinValue)
            }).ToList();

            _logger.LogInformation("Fetched {Count} employees out of total {Total}", data.Count, count);

            return new PaginatedResult<EmployeeReadDto>(page, pageSize, count, data);
        }

        public async Task<Result<EmployeeReadDto>> GetByIdAsync(int id, CancellationToken cancellationToken = default)
        {
            _logger.LogInformation("Fetching employee with Id {Id}", id);

            try
            {
                var employee = await _repository.GetByIdAsync(id, cancellationToken);
                if (employee == null)
                {
                    _logger.LogWarning("Employee with Id {Id} not found", id);
                    return Result<EmployeeReadDto>.Fail($"Employee with Id {id} not found");
                }

                var data = new EmployeeReadDto
                {
                    Id = employee.Id,
                    FirstName = employee.FirstName,
                    LastName = employee.LastName,
                    Address = employee.Address,
                    BirthDate = employee.BirthDate.ToDateTime(TimeOnly.MinValue)
                };

                _logger.LogInformation("Get Employee with Id {Id} retrieved successfully", id);

                return Result<EmployeeReadDto>.Ok(data);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching employee with Id {Id}", id);
                return Result<EmployeeReadDto>.Fail($"Error fetching employee: {ex.Message}");
            }
        }

        public async Task<Result<EmployeeReadDto>> CreateAsync(EmployeeCreateDto dto, CancellationToken cancellationToken = default)
        {
            try
            {
                var employee = new Employee
                {
                    FirstName = dto.FirstName,
                    LastName = dto.LastName,
                    BirthDate = DateOnly.FromDateTime(dto.BirthDate),
                    Address = dto.Address,
                    CreatedAt = DateTime.Now,
                    CreatedBy = "Administrator"
                };

                await _repository.AddAsync(employee, cancellationToken);

                var data = new EmployeeReadDto
                {
                    Id = employee.Id,
                    FirstName = employee.FirstName,
                    LastName = employee.LastName,
                    Address = employee.Address,
                    BirthDate = employee.BirthDate.ToDateTime(TimeOnly.MinValue)
                };

                return Result<EmployeeReadDto>.Ok(data);
            }
            catch (Exception ex)
            {
                return Result<EmployeeReadDto>.Fail($"Error creating employee: {ex.Message}");
            }
        }
    }
}
