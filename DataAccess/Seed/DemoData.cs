using DataAccess.Account;
using DataAccess.Customer;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.Seed;

public static class DemoData
{
    public static readonly CustomerEntity[] Customers =
    [
        new()
        {
            Id = 1,
            FirstName = "Alice",
            LastName = "Martin",
            Email = "alice@banque.test",
            birthday = new DateOnly(1990, 3, 14)
        },
        new()
        {
            Id = 2,
            FirstName = "Bob",
            LastName = "Durand",
            Email = "bob@banque.test",
            birthday = new DateOnly(1985, 7, 22)
        },
        new()
        {
            Id = 3,
            FirstName = "Claire",
            LastName = "Bernard",
            Email = "claire@banque.test",
            birthday = new DateOnly(1995, 11, 8)
        }
    ];

    public static readonly AccountEntity[] Accounts =
    [
        new()
        {
            CustomerId = 1,
            Iban = "FR7630006000011234567890189",
            Balance = 0m
        },
        new()
        {
            CustomerId = 1,
            Iban = "FR1420041010050500013M02606",
            Balance = 0m
        },
        new()
        {
            CustomerId = 2,
            Iban = "DE89370400440532013000",
            Balance = 0m
        },
        new()
        {
            CustomerId = 3,
            Iban = "GB82WEST12345698765432",
            Balance = 0m
        }
    ];

    public static void Seed(DbContext context, bool storeManagementPerformed)
    {
        SeedAsync(context, storeManagementPerformed, CancellationToken.None)
            .GetAwaiter()
            .GetResult();
    }

    public static async Task SeedAsync(
        DbContext context,
        bool storeManagementPerformed,
        CancellationToken cancellationToken)
    {
        var customers = context.Set<CustomerEntity>();

        foreach (var customer in Customers)
        {
            if (!await customers.AnyAsync(c => c.Email == customer.Email, cancellationToken))
            {
                customers.Add(customer);
            }
        }

        await context.SaveChangesAsync(cancellationToken);

        var accounts = context.Set<AccountEntity>();
        foreach (var account in Accounts)
        {
            if (!await accounts.AnyAsync(a => a.Iban == account.Iban, cancellationToken))
            {
                accounts.Add(account);
            }
        }

        await context.SaveChangesAsync(cancellationToken);
    }
}
