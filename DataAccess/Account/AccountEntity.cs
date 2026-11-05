using DataAccess.Customer;
using System.ComponentModel.DataAnnotations;

namespace DataAccess.Account;

public class AccountEntity
{
    public int Id { get; set; }
    public int CustomerId { get; set; }
    public required string Iban { get; set; }

    [Range(0, int.MaxValue)]
    public decimal Balance { get; set; }

    public CustomerEntity Customer { get; set; } = null!;
}
