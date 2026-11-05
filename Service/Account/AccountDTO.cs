using System.ComponentModel.DataAnnotations;

namespace Service.Account;

public class AccountDTO
{
    public int Id { get; set; }
    public int CustomerId { get; set; }
    public required string Iban { get; set; }
    
    [Range(0, int.MaxValue)]
    public decimal Balance { get; set; }
}

public sealed class TransferRequest
{
    public int DestinationAccountId { get; set; }

    public decimal Amount { get; set; }
}