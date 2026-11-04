namespace DataAccess;

public class AccountEntity
{
    public int Id { get; set; }
    public int CustomerId { get; set; }
    public required string Iban { get; set; }
    public decimal Balance { get; set; }

    public CustomerEntity Customer { get; set; } = null!;
}
