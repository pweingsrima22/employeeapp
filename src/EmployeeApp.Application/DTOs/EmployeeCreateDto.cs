namespace EmployeeApp.Application.DTOs
{
    public class EmployeeCreateDto
    {
        public string FirstName { get; set; } = "";
        public string LastName { get; set; } = "";
        public DateTime BirthDate { get; set; }
        public string Address { get; set; } = "";
    }
}
