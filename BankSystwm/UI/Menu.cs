using BankSystem.Data;
using BankSystem.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BankSystem.UI
{
    public class Menu(BankDbContext context)
    {
        private readonly BankDbContext _context = context;

        public void Start()
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine("===== BANK SYSTEM =====");
                Console.WriteLine("1. Add Customer");
                Console.WriteLine("2. Open Account");
                Console.WriteLine("3. Update Account Status");
                Console.WriteLine("4. Remove Account");
                Console.WriteLine("5. List Customers");
                Console.WriteLine("0. Exit");

                var choice = Console.ReadLine();

                switch (choice)
                {
                    case "1": AddCustomer(_context); break;
                    case "2": OpenAccount(_context); break;
                    case "3": UpdateAccountStatus(_context); break;
                    case "4": RemoveAccount(_context); break;
                    case "5": ListCustomers(_context); break;
                    case "0": return;
                    default:
                        Console.WriteLine("Invalid!");
                        Pause();
                        break;
                }
            }
        }

        static void Pause()
        {
            Console.WriteLine("\nPress any key to return...");
            Console.ReadKey();
        }

        static int ReadInt(string message)
        {
            int value;
            while (true)
            {
                Console.Write(message);
                if (int.TryParse(Console.ReadLine(), out value))
                    return value;

                Console.WriteLine("Invalid number, try again.");
            }
        }

        static void AddCustomer(BankDbContext context)
        {
            Console.Clear();

            Console.Write("Full Name: ");
            var name = Console.ReadLine();

            Console.Write("National ID: ");
            var nationalId = Console.ReadLine();

            Console.Write("DOB (yyyy-mm-dd): ");
            DateTime dob = DateTime.Parse(Console.ReadLine()!);

            Console.Write("Email: ");
            var email = Console.ReadLine();

            Console.Write("Phone: ");
            var phone = Console.ReadLine();

            Console.Write("Address: ");
            var address = Console.ReadLine();

            Console.Write("Customer Type (Individual/Business): ");
            var type = Console.ReadLine();

            var customer = new Customer
            {
                FullName = name!,
                NationalId = nationalId!,
                DateOfBirth = dob,
                Email = email!,
                PhoneNumber = phone!,
                Address = address!,
                CustomerType = type!
            };

            context.Customers.Add(customer);
            context.SaveChanges();

            Console.WriteLine("Customer added successfully!");
            Pause();
        }

        static void OpenAccount(BankDbContext context)
        {
            Console.Clear();

            Console.Write("Account Number: ");
            var accNum = Console.ReadLine();

            Console.Write("Account Type: ");
            var accType = Console.ReadLine();

            var branchCode = Console.ReadLine();
            Console.Write("Branch Code: ");
            branchCode = Console.ReadLine();

            int customerId = ReadInt("Customer Id: ");

            Console.Write("Ownership Type (Primary/CoHolder): ");
            var ownership = Console.ReadLine();

            var branch = context.Branches.FirstOrDefault(b => b.Code == branchCode);
            var customer = context.Customers.Find(customerId);

            if (branch == null || customer == null)
            {
                Console.WriteLine("Invalid branch or customer!");
                Pause();
                return;
            }

            var account = new Account
            {
                AccountNumber = accNum!,
                AccountType = accType!,
                BranchId = branch.Id,
                OpeningDate = DateTime.Now,
                CurrentBalance = 0
            };

            context.Accounts.Add(account);
            context.SaveChanges();

            var customerAccount = new CustomerAccount
            {
                CustomerId = customerId,
                AccountId = account.Id,
                OwnershipType = ownership!,
                OwnershipStartDate = DateTime.Now,
                AccountStatus = "Active"
            };

            context.CustomerAccounts.Add(customerAccount);
            context.SaveChanges();

            Console.WriteLine("Account created successfully!");
            Pause();
        }

        static void UpdateAccountStatus(BankDbContext context)
        {
            Console.Clear();

            Console.Write("Account Number: ");
            var accNum = Console.ReadLine();

            int customerId = ReadInt("Customer Id: ");

            var account = context.Accounts.FirstOrDefault(a => a.AccountNumber == accNum);

            if (account == null)
            {
                Console.WriteLine("Account not found!");
                Pause();
                return;
            }

            var relation = context.CustomerAccounts
                .FirstOrDefault(ca => ca.AccountId == account.Id && ca.CustomerId == customerId);

            if (relation == null)
            {
                Console.WriteLine("Relation not found!");
                Pause();
                return;
            }

            relation.AccountStatus = relation.AccountStatus == "Active" ? "Inactive" : "Active";

            context.SaveChanges();

            Console.WriteLine($"Status updated to: {relation.AccountStatus}");
            Pause();
        }

        static void RemoveAccount(BankDbContext context)
        {
            Console.Clear();

            Console.Write("Account Number: ");
            var accNum = Console.ReadLine();

            int customerId = ReadInt("Customer Id: ");

            var account = context.Accounts.FirstOrDefault(a => a.AccountNumber == accNum);

            if (account == null)
            {
                Console.WriteLine("Account not found!");
                Pause();
                return;
            }

            var relation = context.CustomerAccounts
                .FirstOrDefault(ca => ca.AccountId == account.Id && ca.CustomerId == customerId);

            if (relation == null)
            {
                Console.WriteLine("Relation not found!");
                Pause();
                return;
            }

            context.CustomerAccounts.Remove(relation);
            context.SaveChanges();

            Console.WriteLine("Account removed from customer.");
            Pause();
        }

        static void ListCustomers(BankDbContext context)
        {
            Console.Clear();

            var customers = context.Customers
                .Include(c => c.CustomerAccounts)
                .ThenInclude(ca => ca.Account)
                .ToList();

            foreach (var c in customers)
            {
                Console.WriteLine($"Customer: {c.FullName} ({c.CustomerType})");

                foreach (var ca in c.CustomerAccounts)
                {
                    Console.WriteLine($"   Account: {ca.Account.AccountNumber} | Status: {ca.AccountStatus}");
                }

                Console.WriteLine("--------------------------------");
            }

            Pause();
        }
    }
}
