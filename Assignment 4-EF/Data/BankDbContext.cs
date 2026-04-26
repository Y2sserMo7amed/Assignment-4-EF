using Assignment_4_EF.Models;
using Microsoft.EntityFrameworkCore;

namespace BankManagementSystem.Data
{
    public class BankDbContext : DbContext
    {
        public DbSet<Branch> Branches { get; set; }
        public DbSet<Manager> Managers { get; set; }
        public DbSet<Customer> Customers { get; set; }
        public DbSet<Account> Accounts { get; set; }
        public DbSet<CustomerAccount> CustomerAccounts { get; set; }
        public DbSet<Transaction> Transactions { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder options)
        {
            options.UseSqlServer(
                "Server=(localdb)\\mssqllocaldb;Database=BankDB;Trusted_Connection=True;");
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<CustomerAccount>()
                .HasKey(ca => new { ca.CustomerId, ca.AccountId });

            modelBuilder.Entity<Branch>()
                .HasIndex(b => b.BranchCode)
                .IsUnique();

            modelBuilder.Entity<Account>()
                .HasIndex(a => a.AccountNumber)
                .IsUnique();


            modelBuilder.Entity<Manager>().HasData(
                new Manager
                {
                    ManagerId = 1,
                    FullName = "Ahmed Ali",
                    Email = "ahmed@bank.com",
                    Phone = "01001234567",
                    HireDate = new DateTime(2015, 3, 10)
                },
                new Manager
                {
                    ManagerId = 2,
                    FullName = "Sara Hassan",
                    Email = "sara@bank.com",
                    Phone = "01109876543",
                    HireDate = new DateTime(2018, 7, 1)
                }
            );

            modelBuilder.Entity<Branch>().HasData(
                new Branch
                {
                    BranchId = 1,
                    BranchCode = "CAI-01",
                    Name = "Cairo Main Branch",
                    Address = "10 Tahrir Square, Cairo",
                    Phone = "0223456789",
                    ManagerId = 1
                },
                new Branch
                {
                    BranchId = 2,
                    BranchCode = "ALX-01",
                    Name = "Alexandria Branch",
                    Address = "5 Corniche St, Alexandria",
                    Phone = "0334567890",
                    ManagerId = 2
                }
            );
        }
    }
}