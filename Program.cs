using ConsoleApp1.Data;
using ConsoleApp1.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Linq.Expressions;
using System.Threading.Tasks;
using System.Transactions;


class Program
{
    static async Task Main(string[] args)
    {
        AppDbContext context = new AppDbContext();

        while (true)
        {
            Console.Clear();
            Console.WriteLine("=== High Performance Fraud Detection Management System ===");
            Console.WriteLine("1. Add Bank");
            Console.WriteLine("2. Add User");
            Console.WriteLine("3. Add Account");
            Console.WriteLine("4. Record  Transaction");
            Console.WriteLine("5. View Acounts by Bank");
            Console.WriteLine("6. View Transactions by Account");
            Console.WriteLine("7. Filter Transactions");
            Console.WriteLine("8. Group Transactions");
            Console.WriteLine("9. Join account & User Info");
            Console.WriteLine("10. Dynamic Account Filter");
            Console.WriteLine("11. Delete Account");
            Console.WriteLine("0. Exit");
            Console.Write("\nSelect an option: ");

            string? choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    await AddBank(context); break;
                case "2":
                    await AddUser(context); break;
                case "3":
                    await AddAccount(context); break;
                case "4":
                    await RecordTransaction(context); break;
                case "5":
                    ViewAccountsByBank(context); break;
                case "6":
                    ViewTransactionsByAccount(context); break;
                case "7":
                    FilterTransactions(context); break;
                case "8":
                    GroupTransactions(context); break;
                case "9":
                    JoinAccountUserInfo(context); break;
                 case "10":
                    DynamicFilter(context); break;
                
                case "11":
                   TopTransactions(context); break;
                case "0": return;
                default:
                    Console.WriteLine("Invalid choice. Press Enter to try again.");
                    Console.ReadLine();
                    break;
            }
        }
    }
    static void Pause()
    {
        Console.WriteLine("\nPress Enter to continue...");
        Console.ReadLine();
    }

    static async Task AddBank(AppDbContext context)
    {
        Console.Write("Enter bank Name: ");
        string? name = Console.ReadLine();
        Console.Write("Enter Location: ");
        string? location = Console.ReadLine();

        var bank = new Bank { BankName = name!, Location = location! };
        await context.Banks.AddAsync(bank);
        await context.SaveChangesAsync();

        Console.WriteLine("\n bank added successfully.");
        Pause();
    }

    static async Task AddUser(AppDbContext context)
    {
        Console.Write("Enter User Name: ");
        string? name = Console.ReadLine();
        Console.Write("Enter Email Info: ");
        string? email = Console.ReadLine();

        var user = new User { UserName = name!, UserEmail = email! };
        await context.Users.AddAsync(user);
        await context.SaveChangesAsync();

        Console.WriteLine("\n User added successfully.");
        Pause();
    }

    static async Task AddAccount(AppDbContext context)
    {
        Console.Write("Enter Account Number: ");
        int accountNumber = int.Parse(Console.ReadLine() ?? "0");
        Console.Write("Enter Balance: ");
        decimal balance = Convert.ToDecimal(Console.ReadLine());
        Console.Write("Enter UserId: ");
        int userId = Convert.ToInt32(Console.ReadLine());
        Console.Write("Enter Bank ID: ");
        int bankId = Convert.ToInt32(Console.ReadLine());
        var account = new Account
        {
            AccountNumber = accountNumber!,
            Balance = balance,
            UserId = userId,
            BankId = bankId
        };
        await context.Accounts.AddAsync(account);
        await context.SaveChangesAsync();
        Console.WriteLine("\n Account added successfully.");
        Pause();
    }

    static async Task RecordTransaction(AppDbContext context)
    {
        Console.Write("Enter Account ID: ");
        int accountId = Convert.ToInt32(Console.ReadLine());
        Console.Write("Enter Amount: ");
        decimal transactionAmount = Convert.ToDecimal(Console.ReadLine());
        Console.Write("Enter Transaction Type (IN/OUT): ");
        string? transactionType = Console.ReadLine().ToUpper().Trim();
        Console.Write("Enter Date (yyyy-MM-dd): ");
        DateTime transactionDate = DateTime.Parse(Console.ReadLine() ?? "");

        var account = await context.Accounts.FindAsync(accountId);

        if (account == null)
        {
            Console.WriteLine(" Account not found.");
            Pause();
            return;
        }

        if (transactionType == "OUT" && account.Balance < transactionAmount)
        {
            Console.WriteLine(" Not enough Ammount.");
            Pause();
            return;
        }

        var transaction = new ConsoleApp1.Models.Transaction
        {
            AccountId = accountId,
            TransactionAmount = transactionAmount,
            TransactionType = transactionType!,
            TransactionDate = transactionDate
        };

        await context.Transactions.AddAsync(transaction);
        account.Balance += (transactionType == "IN" ? transactionAmount : -transactionAmount);
        await context.SaveChangesAsync();

        Console.WriteLine("\n Transaction recorded and Account Balance updated.");
        Pause();
    }

    static void ViewAccountsByBank(AppDbContext context)
    {
        Console.Write("Enter Bank ID: ");
        int bankId = Convert.ToInt32(Console.ReadLine());

        var accounts = context.Accounts
            .Where(p => p.BankId == bankId)
            .ToList();
        if (accounts.Count <= 0)
        {
            Console.WriteLine("There are nor transactions recorded for this Account");
            Pause();
            return;
        }
        Console.WriteLine($"\nAccounts in Bank {bankId}:");
        foreach (var account in accounts)
        {
            Console.WriteLine($"{account.AccountId} -AccountNumber: {account.AccountNumber} | Balance: {account.Balance} ");
        }

        Pause();
    }

    static void ViewTransactionsByAccount(AppDbContext context)
    {
        Console.Write("Enter Account ID: ");
        int accountId = Convert.ToInt32(Console.ReadLine());

        var transactions = context.Transactions
            .Where(t => t.AccountId == accountId)
            .ToList();
        if (transactions.Count <= 0)
        {
            Console.WriteLine("There are nor transactions recorded for this account");
            Pause();
            return;
        }
        Console.WriteLine($"\nTransactions for Account {accountId}:");
        foreach (var t in transactions)
        {
            Console.WriteLine($"{t.TransactionType} | Ammount: {t.TransactionAmount} | Date: {t.TransactionDate.ToShortDateString()}");
        }

        Pause();
    }
    static async Task DeleteAccount(AppDbContext context)
    {
        Console.Write("Enter Account ID to Delete: ");
        int accountId = Convert.ToInt32(Console.ReadLine());

        var account = await context.Accounts.FindAsync(accountId);
        if (account == null)
        {
            Console.WriteLine(" Account not found.");
            Pause();
            return;
        }

        context.Accounts.Remove(account);
        await context.SaveChangesAsync();

        Console.WriteLine("\n Account deleted successfully.");
        Pause();
    }

    static void FilterTransactions(AppDbContext context)
    {
        Console.Write("Enter Transaction Type (IN/OUT or leave blank): ");
        string? type = Console.ReadLine();
        Console.Write("Enter Minimum Transaction Ammount (or leave blank): ");
        string? amountInput = Console.ReadLine();

        var query = context.Transactions.AsQueryable();

        if (!string.IsNullOrWhiteSpace(type))
            query = query.Where(t => t.TransactionType == type);

        if (int.TryParse(amountInput, out int minAmmount))
            query = query.Where(t => t.TransactionAmount >= minAmmount);

        var results = query.ToList();
        if (results.Count <= 0)
        {
            Console.WriteLine("No transactions under this");
            Pause();
            return;

        }
        Console.WriteLine("\nFiltered Transactions:");
        foreach (var t in results)
        {
            Console.WriteLine($"{t.TransactionType} | TransactionAmmount: {t.TransactionAmount} | Date: {t.TransactionDate.ToShortDateString()}");
        }

        Pause();
    }

    static void GroupTransactions(AppDbContext context)
    {
        Console.WriteLine("Group Transactions by:");
        Console.WriteLine("1. Account");
        Console.WriteLine("2. Date (Month-Year)");
        Console.Write("Choose option: ");
        string? choice = Console.ReadLine();

        if (choice == "1")
        {
            var grouped = context.Transactions
                .GroupBy(t => t.AccountId)
                .Select(g => new
                {
                    AccountId = g.Key,
                    TotalAmmount = g.Sum(t => t.TransactionAmount),
                    Count = g.Count()
                });

            Console.WriteLine("\nTransactions Grouped by Account:");
            foreach (var item in grouped)
            {
                Console.WriteLine($"Account {item.AccountId}: {item.TotalAmmount} rupees in {item.Count} transactions");
            }
        }
        else if (choice == "2")
        {
            var grouped = context.Transactions
                .GroupBy(t => new { t.TransactionDate.Year, t.TransactionDate.Month })
                .Select(g => new
                {
                    Period = $"{g.Key.Month}-{g.Key.Year}",
                    TotalAmmount = g.Sum(t => t.TransactionAmount),
                    Count = g.Count()
                });

            Console.WriteLine("\nTransactions Grouped by Month-Year:");
            foreach (var item in grouped)
            {
                Console.WriteLine($"{item.Period}: {item.TotalAmmount} Rupees in {item.Count} transactions");
            }
        }

        Pause();
    }

    static void JoinAccountUserInfo(AppDbContext context)
    {
        var joined = context.Accounts
            .Join(context.Users,
                  a => a.AccountId,
                  u => u.UserId,
                  (a, u) => new
                  {
                      a.AccountNumber,
                      a.Balance,
                      u.UserName,
                      u.UserEmail
                  });

        Console.WriteLine("\nAccount & User Info:");
        foreach (var item in joined)
        {
            Console.WriteLine($"Product: {item.AccountNumber} | Balance: {item.Balance} | User: {item.UserName} | Email: {item.UserEmail}");
        }

        Pause();
    }

    static void DynamicFilter(AppDbContext context)
    {
        var param = Expression.Parameter(typeof(Account), "a");
        Expression? combined = null;
        while (true)
        {
            Console.WriteLine("\nChoose a filter:");
            Console.WriteLine("1. Ammount > 5000");
            Console.WriteLine("2. Bank Location");
            Console.WriteLine("3. Done");
            Expression? filter = null;
            var choice = Console.ReadLine();
            if (choice == "3") break;

            if (choice == "1")
            {
                var property = Expression.Property(param, nameof(Account.Balance));
                var constant = Expression.Constant(5000m);
                filter = Expression.GreaterThan(property, constant);
            }
            if (choice == "2")
            {
                Console.WriteLine("Enter Bank Location:");
                var location = Console.ReadLine();
                var bankProperty = Expression.Property(param, nameof(Account.Bank));
                var locationProperty = Expression.Property(bankProperty, nameof(Bank.Location));
                var constant = Expression.Constant(location);
                filter = Expression.Equal(locationProperty, constant);

            }
            if (filter != null)
            {
                if (combined == null)
                {
                    combined = filter;
                }
                else
                {
                    Console.WriteLine("Combine with previous filters using AND or OR?");
                    var logic = Console.ReadLine()?.ToUpper();
                    combined = logic == "OR"
                        ? Expression.OrElse(combined, filter)
                        : Expression.AndAlso(combined, filter);
                }
            }
        }
        if (combined != null)
        {
            var lambda = Expression.Lambda<Func<Account, bool>>(combined, param);
            var results = context.Accounts.Include(a => a.Bank).Where(lambda).ToList();
            Console.WriteLine("\nFiltered Accounts:");
            foreach (var account in results)
            {
                Console.WriteLine($"AccountNumber: {account.AccountNumber} | Balance: {account.Balance} | Bank Location: {account.Bank.Location}");
            }
        }
    }
    static void TopTransactions(AppDbContext context)
    {
        var grouped = context.Transactions.Include(t => t.Account).ThenInclude(a => a.User)
                .GroupBy(t => t.Account!.User)
                .Select(g => new
                {
                    Account = g.Key,
                    TotalAmmount = g.Sum(t => t.TransactionAmount),
                    Count = g.Count()
                }).OrderByDescending(t => t.TotalAmmount).Take(10).ToList();
        if (grouped.Count == 0)
        {
            Console.WriteLine("No data found");
            Pause();
            return;
        }
        Console.WriteLine("\nTop 10 Active Users:");
        foreach (var item in grouped)
        {
                Console.WriteLine($"UserName:{item.Account.UserName} UserEmail:{item.Account.UserEmail}");
            
        }
        Pause();
    }
}


