using Assignment_4_EF.Models;
using BankManagementSystem.Data;
using Microsoft.EntityFrameworkCore;

var db = new BankDbContext();

while (true)
{
    Console.Clear();
    Console.WriteLine("        National Bank - Management      ");
    Console.WriteLine("  1) Add a new Customer");
    Console.WriteLine("  2) Open a new Account for a Customer");
    Console.WriteLine("  3) Update Account Status (Active / Closed)");
    Console.WriteLine("  4) Remove an Account from a Customer");
    Console.WriteLine("  5) List all Customers (with accounts)");
    Console.WriteLine("  0) Exit");
    Console.WriteLine("----------------------------------------");
    Console.Write("  Enter choice: ");

    string input = Console.ReadLine();

    if (!int.TryParse(input, out int choice))
    {
        Console.WriteLine("Invalid input! Please enter a number.");
        Console.WriteLine("\nPress any key to return to the menu...");
        Console.ReadKey();
        continue;
    }

    switch (choice)
    {
        case 1: AddCustomer(db); break;
        case 2: OpenAccount(db); break;
        case 3: UpdateAccountStatus(db); break;
        case 4: RemoveAccountFromCustomer(db); break;
        case 5: ListCustomers(db); break;
        case 0:
            Console.WriteLine("Goodbye!");
            return;
        default:
            Console.WriteLine("Invalid choice.");
            break;
    }

    Console.WriteLine("\nPress any key to return to the menu...");
    Console.ReadKey();
}

void AddCustomer(BankDbContext db)
{
    Console.WriteLine("\n--- Add New Customer ---");

    Console.Write("Full Name      : ");
    string name = Console.ReadLine();

    Console.Write("National ID    : ");
    string nationalId = Console.ReadLine();

    Console.Write("Date of Birth  : (yyyy-MM-dd) ");
    if (!DateTime.TryParse(Console.ReadLine(), out DateTime dob))
    {
        Console.WriteLine("Invalid date format!");
        return;
    }

    Console.Write("Email          : ");
    string email = Console.ReadLine();

    Console.Write("Phone          : ");
    string phone = Console.ReadLine();

    Console.Write("Address        : ");
    string address = Console.ReadLine();

    Console.WriteLine("Customer Type:");
    Console.WriteLine("     1) Individual");
    Console.WriteLine("     2) Business");
    Console.Write("  Choice: ");
    string typeChoice = Console.ReadLine();
    string customerType = typeChoice == "2" ? "Business" : "Individual";

    var customer = new Customer
    {
        FullName = name,
        NationalId = nationalId,
        DateOfBirth = dob,
        Email = email,
        Phone = phone,
        Address = address,
        CustomerType = customerType
    };

    db.Customers.Add(customer);
    db.SaveChanges();

    Console.ForegroundColor = ConsoleColor.Green;
    Console.WriteLine($"\nCustomer created successfully. CustomerId = {customer.CustomerId}");
    Console.ResetColor();
}

void OpenAccount(BankDbContext db)
{
    Console.WriteLine("\n--- Open New Account ---");

    Console.Write("Account Number : ");
    string accNumber = Console.ReadLine();

    Console.WriteLine("Account Type:");
    Console.WriteLine("     1) Savings");
    Console.WriteLine("     2) Current");
    Console.WriteLine("     3) Business");
    Console.Write("  Choice: ");
    string typeInput = Console.ReadLine();
    string accType = typeInput switch
    {
        "1" => "Savings",
        "2" => "Current",
        "3" => "Business",
        _ => "Savings"
    };

    Console.Write("Branch Code    : ");
    string branchCode = Console.ReadLine();

    Console.Write("Customer Id    : ");
    if (!int.TryParse(Console.ReadLine(), out int customerId))
    {
        Console.WriteLine("Invalid Customer Id!");
        return;
    }

    Console.WriteLine("Ownership Role:");
    Console.WriteLine("     1) Primary");
    Console.WriteLine("     2) CoHolder");
    Console.Write("  Choice: ");
    string roleInput = Console.ReadLine();
    string ownershipRole = roleInput == "2" ? "CoHolder" : "Primary";

    Console.ForegroundColor = ConsoleColor.Yellow;
    Console.WriteLine($"\nValidating branch '{branchCode}' and customer #{customerId}...");
    Console.ResetColor();

    var branch = db.Branches.FirstOrDefault(b => b.BranchCode == branchCode);
    if (branch == null)
    {
        Console.WriteLine($"Branch '{branchCode}' not found!");
        return;
    }

    var customer = db.Customers.Find(customerId);
    if (customer == null)
    {
        Console.WriteLine($"Customer #{customerId} not found!");
        return;
    }

    var account = new Account
    {
        AccountNumber = accNumber,
        AccountType = accType,
        OpeningDate = DateTime.Now,
        Balance = 0,
        BranchId = branch.BranchId
    };

    db.Accounts.Add(account);
    db.SaveChanges();

    var customerAccount = new CustomerAccount
    {
        CustomerId = customerId,
        AccountId = account.AccountId,
        OwnershipStartDate = DateTime.Now,
        OwnershipType = ownershipRole,
        Status = "Active"
    };

    db.CustomerAccounts.Add(customerAccount);
    db.SaveChanges();

    Console.ForegroundColor = ConsoleColor.Green;
    Console.WriteLine($"Account '{accNumber}' created and linked to customer {customerId} as {ownershipRole} owner.");
    Console.ResetColor();
}

void UpdateAccountStatus(BankDbContext db)
{
    Console.WriteLine("\n--- Update Account Status ---");

    Console.Write("Account Number : ");
    string accNumber = Console.ReadLine();

    Console.Write("Customer Id    : ");
    if (!int.TryParse(Console.ReadLine(), out int customerId))
    {
        Console.WriteLine("Invalid Customer Id!");
        return;
    }

    Console.WriteLine("New Status:");
    Console.WriteLine("     1) Active");
    Console.WriteLine("     2) Closed");
    Console.Write("  Choice: ");
    string statusInput = Console.ReadLine();
    string newStatus = statusInput == "2" ? "Closed" : "Active";

    var account = db.Accounts.FirstOrDefault(a => a.AccountNumber == accNumber);
    if (account == null) { Console.WriteLine("Account not found!"); return; }

    var ca = db.CustomerAccounts
        .FirstOrDefault(x => x.AccountId == account.AccountId && x.CustomerId == customerId);

    if (ca == null) { Console.WriteLine("No link found between this customer and account!"); return; }

    ca.Status = newStatus;
    db.SaveChanges();

    Console.ForegroundColor = ConsoleColor.Green;
    Console.WriteLine($"Status updated to {newStatus}.");
    Console.ResetColor();
}

void RemoveAccountFromCustomer(BankDbContext db)
{
    Console.WriteLine("\n--- Remove Account From Customer ---");

    Console.Write("Account Number : ");
    string accNumber = Console.ReadLine();

    Console.Write("Customer Id    : ");
    if (!int.TryParse(Console.ReadLine(), out int customerId))
    {
        Console.WriteLine("Invalid Customer Id!");
        return;
    }

    var account = db.Accounts.FirstOrDefault(a => a.AccountNumber == accNumber);
    if (account == null) { Console.WriteLine("Account not found!"); return; }

    var ca = db.CustomerAccounts
        .FirstOrDefault(x => x.AccountId == account.AccountId && x.CustomerId == customerId);

    if (ca == null) { Console.WriteLine("Link not found!"); return; }

    db.CustomerAccounts.Remove(ca);
    db.SaveChanges();

    Console.ForegroundColor = ConsoleColor.Green;
    Console.WriteLine("  Ownership link deleted.");
    Console.ResetColor();

    bool hasOwners = db.CustomerAccounts.Any(x => x.AccountId == account.AccountId);
    if (!hasOwners)
    {
        db.Accounts.Remove(account);
        db.SaveChanges();
        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.WriteLine($"      That was the last owner — account '{accNumber}' was also removed.");
        Console.ResetColor();
    }
}

void ListCustomers(BankDbContext db)
{
    Console.WriteLine("\n--- All Customers ---\n");

    var customers = db.Customers
        .Include(c => c.CustomerAccounts)
            .ThenInclude(ca => ca.Account)
                .ThenInclude(a => a.Branch)
        .ToList();

    foreach (var c in customers)
    {
        Console.WriteLine($"  #{c.CustomerId} {c.FullName} ({c.CustomerType})");

        if (!c.CustomerAccounts.Any())
        {
            Console.WriteLine("       (no accounts)");
        }
        else
        {
            foreach (var ca in c.CustomerAccounts)
            {
                var acc = ca.Account;
                Console.WriteLine($"       {acc.AccountNumber,-10} {acc.AccountType,-10} Balance: {acc.Balance,10:F2}  {ca.OwnershipType,-10} {ca.Status,-8} @ {acc.Branch?.Name}");
            }
        }
    }
}