namespace EmployeeAdminPortal.Models.Entities
{
    public class Employee
    {
        public Guid Id {  get; set; }//Global unique identifier
        public required string Name { get; set; }//we should complusory give this field specify value
        public required string Email {  get; set; }
        public string? Phone { get; set; }//it is a nullable optional
        public decimal Salary { get; set; }
    }
}
