using System.Collections.Generic;
using EmployeeManagement.Models;

namespace EmployeeManagement.Services
{
    public interface IEmployeeService
    {
        IEnumerable<Employee> GetAll();
        Employee? GetById(int id);
        Employee Create(Employee emp);
        bool Update(Employee emp);
        bool Delete(int id);
    }
}
