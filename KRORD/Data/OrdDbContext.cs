using KRORD.Models;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Reflection.Emit;

namespace OrdApp.Data
{
    public class OrdDbContext : DbContext
    {
        public DbSet<Employee> Employees { get; set; } = null!;
        public DbSet<Person> Persons { get; set; } = null!;
        public DbSet<Case> Cases { get; set; } = null!;
        public DbSet<Operation> Operations { get; set; } = null!;
        public DbSet<Rank> Ranks { get; set; } = null!;
        public DbSet<Department> Departments { get; set; } = null!;
        public DbSet<CaseStatus> CaseStatuses { get; set; } = null!;
        public DbSet<EmployeeCase> EmployeeCases { get; set; } = null!;
        public DbSet<CasePerson> CasePersons { get; set; } = null!;
        public DbSet<AccessLog> AccessLogs { get; set; } = null!;

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer(
                @"Server=MIARIK\SQLEXPRESS;Database=ORD_DB;Trusted_Connection=True;TrustServerCertificate=True");
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<EmployeeCase>()
                .HasKey(ec => new { ec.EmployeeId, ec.CaseId });

            modelBuilder.Entity<CasePerson>()
                .HasKey(cp => new { cp.CaseId, cp.PersonId });
        }
    }
}
