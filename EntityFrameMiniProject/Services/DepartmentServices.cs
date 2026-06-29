using EntityFrameMiniProject.DAL;
using EntityFrameMiniProject.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace EntityFrameMiniProject.Services
{
    internal class DepartmentServices
    {
        private readonly ManagementDbContext _context;

        public DepartmentServices()
        {
            _context = new ManagementDbContext();
        }

        // Sırf bazaya şöbə əlavə edir
        public void Add(string name)
        {
            Department dept = new Department { Name = name };
            _context.Departments.Add(dept);
            _context.SaveChanges();
        }

        // Sırf bazadan şöbələri gətirir
        public List<Department> GetAll()
        {
            return _context.Departments.ToList();
        }

    }
}
