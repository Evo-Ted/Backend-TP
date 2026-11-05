using DataAccess;

namespace Service.Account;

public interface IAccountService
{
    public List<AccountDTO> GetAll();
    public List<AccountDTO> GetByCustomerId(int customerId);
    public AccountDTO? GetById(int id);
    public AccountDTO CreateAccount(AccountDTO account);
    public AccountDTO UpdateAccount(AccountDTO account);
    public bool DeleteAccount(AccountDTO account);
    public AccountDTO Depot(int accountId, decimal amount);
    public AccountDTO Withdraw(int accountId, decimal amount);
    public List<AccountDTO> Transfer(int accountId1, TransferRequest request);
}
