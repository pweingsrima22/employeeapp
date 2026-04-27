namespace EmployeeApp.Application.Common
{
    public record PaginatedResult<T>(
        int PageNumber,
        int PageSize,
        int Count,
        IReadOnlyList<T> Data
    );
}
