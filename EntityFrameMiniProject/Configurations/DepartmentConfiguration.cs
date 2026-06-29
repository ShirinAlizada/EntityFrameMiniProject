using EntityFrameMiniProject.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace EntityFrameMiniProject.Configurations
{
    internal class DepartmentConfiguration : IEntityTypeConfiguration<Department>
    {
        public void Configure(EntityTypeBuilder<Department> builder)
        {
            // Cədvəlin SQL-dəki adı
            builder.ToTable("Departments");

            // Primary Key təyini
            builder.HasKey(d => d.Id);

            // Şöbə adı boş ola bilməz və maksimum 50 simvol ola bilər
            builder.Property(d => d.Name)
                   .IsRequired()
                   .HasMaxLength(50);
        }
    }
}
