using System.Collections.Generic;
using System.Linq;
using EmployeeManagement.Models;

namespace EmployeeManagement.Services
{
    public class InMemoryEmployeeService : IEmployeeService
    {
        private readonly List<Employee> _employees = new();
        private int _nextId = 1;

        public InMemoryEmployeeService()
        {
            Create(new Employee { Name = "Neha Verma", Email = "neha@example.com", Department = "HR", Age = 28, Salary = 45000 });
            Create(new Employee { Name = "Amit Singh", Email = "amit@example.com", Department = "Development", Age = 30, Salary = 60000 });
        }

        public Employee Create(Employee emp)
        {
            emp.Id = _nextId++;
            _employees.Add(emp);
            return emp;
        }

        public bool Delete(int id)
        {
            var e = _employees.FirstOrDefault(x => x.Id == id);
            if (e == null) return false;
            _employees.Remove(e);
            return true;
        }

        public IEnumerable<Employee> GetAll() => _employees;

        public Employee? GetById(int id) => _employees.FirstOrDefault(x => x.Id == id);

        public bool Update(Employee emp)
        {
            var existing = _employees.FirstOrDefault(x => x.Id == emp.Id);
            if (existing == null) return false;
            existing.Name = emp.Name;
            existing.Email = emp.Email;
            existing.Department = emp.Department;
            existing.Age = emp.Age;
            existing.Salary = emp.Salary;
            return true;
        }
    }
}
