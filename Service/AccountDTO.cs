namespace Service;

public class AccountDTO
{
    public int Id { get; set; }
    public int CustomerId { get; set; }
    public required string Iban { get; set; }
    public decimal Balance { get; set; }
}

public class CreateAccountDTO
{
    public string? Iban { get; set; }
}
