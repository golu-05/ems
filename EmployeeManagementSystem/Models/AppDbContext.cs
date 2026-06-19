using Microsoft.EntityFrameworkCore;

namespace EmployeeManagementSystem.Models
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<Employee> Employees { get; set; }
        public DbSet<Department> Departments { get; set; }
        public DbSet<Designation> Designations { get; set; }
        public DbSet<Attendance> Attendances { get; set; }
        public DbSet<Leave> Leaves { get; set; }
        public DbSet<Salary> Salaries { get; set; }
        public DbSet<User> Users { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Employee>(entity =>
            {
                entity.HasKey(x => x.EmpID);
                entity.Property(x => x.EmpID).ValueGeneratedNever();
                entity.Ignore(x => x.FullName);
            });

            modelBuilder.Entity<Department>(entity =>
            {
                entity.HasKey(x => x.DeptID);
                entity.Property(x => x.DeptID).ValueGeneratedNever();
            });

            modelBuilder.Entity<Designation>(entity =>
            {
                entity.HasKey(x => x.DesigID);
                entity.Property(x => x.DesigID).ValueGeneratedNever();
            });

            modelBuilder.Entity<Attendance>(entity =>
            {
                entity.HasKey(x => x.AttID);
                entity.Property(x => x.AttID).ValueGeneratedNever();
            });

            modelBuilder.Entity<Leave>(entity =>
            {
                entity.HasKey(x => x.LeaveID);
                entity.Property(x => x.LeaveID).ValueGeneratedNever();
            });

            modelBuilder.Entity<Salary>(entity =>
            {
                entity.HasKey(x => x.SalaryID);
                entity.Property(x => x.SalaryID).ValueGeneratedNever();
                entity.Property(x => x.Basic).HasColumnType("NUMBER(18,2)");
                entity.Property(x => x.Allowances).HasColumnType("NUMBER(18,2)");
                entity.Property(x => x.Deductions).HasColumnType("NUMBER(18,2)");
                entity.Ignore(x => x.NetPay);
            });

            modelBuilder.Entity<User>(entity =>
            {
                entity.HasKey(x => x.UserID);
                entity.Property(x => x.UserID).ValueGeneratedNever();
            });
        }
    }
}
