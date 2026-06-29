using EntityFrameMiniProject.DAL;
using EntityFrameMiniProject.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace EntityFrameMiniProject.Services
{
    internal class EmployeeServices
    {
        private readonly ManagementDbContext _context;

        public EmployeeServices()
        {
            _context = new ManagementDbContext();
        }

        // Sırf bazaya işçi əlavə edir
        public void Add(string name, string surname, decimal salary, int departmentId)
        {
            Employee emp = new Employee
            {
                Name = name,
                Surname = surname,
                Salary = salary,
                DepartmentId = departmentId
            };
            _context.Employees.Add(emp);
            _context.SaveChanges();
        }

        // Sırf bazadan işçiləri gətirir
        public List<Employee> GetAll()
        {
            return _context.Employees.Include(e => e.Department).ToList();
        }

        public bool Delete(int id)
        {
            using (var context = new ManagementDbContext())
            {
                var employee = context.Employees.FirstOrDefault(e => e.Id == id);
                if (employee != null)
                {
                    context.Employees.Remove(employee);
                    context.SaveChanges();
                    return true;
                }
                return false;
            }
        }

        public bool Update(int id, decimal newSalary, int newDeptId)
        {
            using (var context = new ManagementDbContext())
            {
                var employee = context.Employees.FirstOrDefault(e => e.Id == id);
                if (employee != null)
                {
                    employee.Salary = newSalary;
                    employee.DepartmentId = newDeptId;
                    context.SaveChanges();
                    return true; // Uğurla yeniləndi
                }
                return false; // Belə bir işçi tapılmadı
            }
        }
    }
}
