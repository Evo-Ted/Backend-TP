using DataAccess;

namespace Service;

public interface IAccountService
{
    public List<AccountDTO> GetAll();
    public List<AccountDTO> GetByCustomerId(int customerId);
    public AccountDTO? GetById(int id);
    public AccountDTO CreateAccount(AccountDTO account);
    public AccountDTO UpdateAccount(AccountDTO account);
    public bool DeleteAccount(int id);
}
