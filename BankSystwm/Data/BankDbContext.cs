using BankSystem.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BankSystem.Data
{
    public class BankDbContext : DbContext
    {
        public DbSet<Customer> Customers => Set<Customer>();
        public DbSet<Account> Accounts => Set<Account>();
        public DbSet<Branch> Branches => Set<Branch>();
        public DbSet<Manager> Managers => Set<Manager>();
        public DbSet<Transaction> Transactions => Set<Transaction>();
        public DbSet<CustomerAccount> CustomerAccounts => Set<CustomerAccount>();

        protected override void OnConfiguring(DbContextOptionsBuilder options)
        {
            options.UseSqlServer("Server=.;Database=BankDB;Trusted_Connection=True;TrustServerCertificate=True;");
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(BankDbContext).Assembly);

            modelBuilder.Entity<Branch>().HasData(
                new Branch { Id = 1, Code = "BR01", Name = "Main Branch", Address = "Cairo", PhoneNumber = "0100000000" }
            );

            modelBuilder.Entity<Manager>().HasData(
                new Manager { Id = 1, FullName = "Ahmed Ali", Email = "ahmed@bank.com", PhoneNumber = "0111111111", HireDate = DateTime.Now, BranchId = 1 }
            );
        }
    }
}
