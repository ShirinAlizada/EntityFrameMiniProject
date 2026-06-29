using EntityFrameMiniProject.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace EntityFrameMiniProject.Configurations
{
    internal class EmployeeConfiguration
    {
        public void Configure(EntityTypeBuilder<Employee> builder)
        {
            builder.ToTable("Employees");

            builder.HasKey(e => e.Id);

            // Ad və Soyad məhdudiyyətləri
            builder.Property(e => e.Name)
                   .IsRequired()
                   .HasMaxLength(30);

            builder.Property(e => e.Surname)
                   .IsRequired()
                   .HasMaxLength(30);

            // Maaş sütununun tipi (SQL-də decimal(8,2) olaraq yaranması üçün)
            builder.Property(e => e.Salary)
                   .HasColumnType("decimal(8,2)");

            // ƏLAQƏ (Relationship) TƏNZİMLƏNMƏSİ:
            // Bir işçinin bir şöbəsi olar, bir şöbənin çoxlu işçisi olar.
            builder.HasOne(e => e.Department)
                   .WithMany() // Əgər Department klassında 'List<Employee> Employees' yoxdursa, içi boş qalır
                   .HasForeignKey(e => e.DepartmentId)
                   .OnDelete(DeleteBehavior.Restrict); // Şöbə silinəndə işçilər silinməsin (təhlükəsizlik)
        }
    }
}
