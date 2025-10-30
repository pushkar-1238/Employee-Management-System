using System.ComponentModel.DataAnnotations;

namespace EmployeeManagement.Models
{
    public class Employee
    {
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string? Name { get; set; }

        [Required]
        [EmailAddress]
        public string? Email { get; set; }

        [StringLength(50)]
        public string? Department { get; set; }

        [Range(18, 100)]
        public int Age { get; set; }

        [Range(0, 10000000)]
        public decimal Salary { get; set; }
    }
}
