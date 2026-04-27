namespace EmployeeApp.Application.DTOs
{
    public record EmployeeReadDto
    {
        public int Id { get; init; }
        public string FirstName { get; init; } = "";
        public string LastName { get; init; } = "";
        public string Address { get; init; } = "";
        public DateTime BirthDate { get; init; }
        public string FullName => $"{FirstName} {LastName}";

        public int Age => DateTime.UtcNow.Year - BirthDate.Year -
                          (DateTime.UtcNow.DayOfYear < BirthDate.DayOfYear ? 1 : 0);
    }
}
