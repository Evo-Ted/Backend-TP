using System.Text.RegularExpressions;
using DataAccess.Account;

namespace Service.Account;

public class AccountService : IAccountService
{
    private static readonly Regex IbanFormat = new("^[A-Z]{2}[0-9]{2}[A-Z0-9]{11,30}$", RegexOptions.Compiled);

    IAccountDataAccess dataAccess;

    public AccountService(IAccountDataAccess dataAccess)
    {
        this.dataAccess = dataAccess;
    }

    private static AccountDTO ToDTO(AccountEntity account) => new()
    {
        Id = account.Id,
        CustomerId = account.CustomerId,
        Iban = account.Iban,
        Balance = account.Balance
    };

    private static AccountEntity ToEntity(AccountDTO account) => new()
    {
        Id = account.Id,
        CustomerId = account.CustomerId,
        Iban = account.Iban,
        Balance = account.Balance
    };

    public List<AccountDTO> GetAll()
    {
        List<AccountEntity> entities = dataAccess.Select();

        List<AccountDTO> accountsList = entities.Select(entity => new AccountDTO()
        {
            Id = entity.Id,
            CustomerId = entity.CustomerId,
            Iban = entity.Iban,
            Balance = entity.Balance
        }).ToList();

        return accountsList;
    }

    public List<AccountDTO> GetByCustomerId(int customerId)
    {
        List<AccountEntity> entities = dataAccess.Select().Where(account => account.CustomerId == customerId).ToList();

        List<AccountDTO> accountsList = entities.Select(entity => new AccountDTO()
        {
            Id = entity.Id,
            CustomerId = entity.CustomerId,
            Iban = entity.Iban,
            Balance = entity.Balance
        }).ToList();

        return accountsList;
    }

    public AccountDTO? GetById(int id)
    {
        var account = dataAccess.Select(id);
        return account is null ? null : ToDTO(account);
    }

    public AccountDTO CreateAccount(AccountDTO account)
    {
        if (!TryNormalizeAndValidateIban(account.Iban, out var normalizedIban))
        {
            throw new ArgumentException("L'IBAN fourni est invalide.", nameof(account.Iban));
        }

        account.Iban = normalizedIban;

        AccountEntity accountEntity = ToEntity(account);
        accountEntity = this.dataAccess.InsertInto(accountEntity);
        AccountDTO accountDTO = ToDTO(accountEntity);

        return accountDTO;
    }

    public AccountDTO UpdateAccount(AccountDTO account)
    {
        if (!TryNormalizeAndValidateIban(account.Iban, out var normalizedIban))
        {
            throw new ArgumentException("L'IBAN fourni est invalide.", nameof(account.Iban));
        }

        account.Iban = normalizedIban;

        AccountEntity entity = ToEntity(account);
        this.dataAccess.Modify(entity);
        return ToDTO(entity);
    }

    public bool DeleteAccount(AccountDTO account)
    {
        if (account.Balance != 0)
        {
            throw new InvalidOperationException("Cannot delete an account with a non-zero balance.");
        }
        return this.dataAccess.Delete(ToEntity(account));
    }

    private static bool TryNormalizeAndValidateIban(string? input, out string normalized)
    {
        normalized = string.Empty;
        if (string.IsNullOrWhiteSpace(input))
        {
            return false;
        }

        normalized = input.Replace(" ", string.Empty, StringComparison.Ordinal).ToUpperInvariant();
        if (normalized.Length is < 15 or > 34 || !IbanFormat.IsMatch(normalized))
        {
            return false;
        }

        // ISO 13616: move the first four characters to the end and check modulo 97.
        var rearranged = normalized[4..] + normalized[..4];
        var remainder = 0;
        foreach (var character in rearranged)
        {
            if (character is >= 'A' and <= 'Z')
            {
                remainder = (remainder * 100 + character - 'A' + 10) % 97;
            }
            else if (character is >= '0' and <= '9')
            {
                remainder = (remainder * 10 + character - '0') % 97;
            }
            else
            {
                return false;
            }
        }

        return remainder == 1;
    }

    public AccountDTO Depot(int accountId, decimal amount)
    {
        ValidateAmount(amount);
        ValidateAccount(accountId);

        var account = dataAccess.Select(accountId);

        account.Balance += amount;
        dataAccess.Modify(account);
        return ToDTO(account);
    }

    public AccountDTO Withdraw(int accountId, decimal amount)
    {  
        ValidateAmount(amount);
        ValidateAccount(accountId);

        var account = dataAccess.Select(accountId);
        
        if (account.Balance < amount)
        {
            throw new ArgumentException($"Insufficient balance in account with ID {accountId}.");
        }

        account.Balance -= amount;
        dataAccess.Modify(account);
        return ToDTO(account);
    }

    public List<AccountDTO> Transfer(int accountId1, TransferRequest request)
    {
        int accountId2 = request.DestinationAccountId;
        decimal amount = request.Amount;

        ValidateAccount(accountId1);
        ValidateAccount(accountId2);
        ValidateAmount(amount);

        var account1 = this.dataAccess.Select(accountId1);
        var account2 = this.dataAccess.Select(accountId2);

        if (account1.Balance < amount)
        {
            throw new ArgumentException($"Insufficient balance in account with ID {accountId1}.");
        }

        account1.Balance -= amount;
        dataAccess.Modify(account1);
        account2.Balance += amount;
        dataAccess.Modify(account2);

        AccountDTO account1DTO = ToDTO(account1);
        AccountDTO account2DTO = ToDTO(account2);
        List<AccountDTO> listAccount = new()
        {
            account1DTO,
            account2DTO
        };

        return listAccount;
    }

    public static void ValidateAmount(decimal amount)
    {
        if (amount <= 0)
        {
            throw new ArgumentException("Amount must be positive.", nameof(amount));
        }

        if (amount > 1000000)
        {
            throw new ArgumentException("Amount exceeds the maximum limit of 1,000,000.", nameof(amount));
        }

        if (decimal.Round(amount, 2) != amount)
        {
            throw new ArgumentException(
                "Le montant ne peut pas contenir plus de deux décimales.",
                nameof(amount));
        }
    }

    public void ValidateAccount(int id)
    {
        var account = dataAccess.Select(id);
        if (account is null)
        {
            throw new ArgumentException($"Account with ID {id} not found.");
        }


    }
}

public sealed class BusinessConflictException : Exception
{
    public BusinessConflictException(string message)
        : base(message)
    {
    }
}