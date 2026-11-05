using System;
using System.Collections.Generic;
using System.Text;

namespace DataAccess.Account
{
    public interface IAccountDataAccess
    {
        public AccountEntity InsertInto(AccountEntity entity);
        public List<AccountEntity> Select();
        public AccountEntity Select(int id);
        public AccountEntity Modify(AccountEntity entity);
        public bool Delete(AccountEntity entity);
    }
}
