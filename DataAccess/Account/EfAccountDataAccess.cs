using System;
using System.Collections.Generic;
using System.Text;

namespace DataAccess.Account
{
    public class EfAccountDataAccess : IAccountDataAccess
    {
        private readonly AppDbContext _context;

        public EfAccountDataAccess(AppDbContext context)
        {
            _context = context;
        }

        public AccountEntity InsertInto(AccountEntity entity)
        {
            _context.Accounts.Add(entity);
            _context.SaveChanges();
            return entity;
        }

        public List<AccountEntity> Select()
        {
            return _context.Accounts.ToList();
        }

        public AccountEntity Select(int id)
        {
            return _context.Accounts
                .FirstOrDefault(account => account.Id == id)!;
        }

        public AccountEntity Modify(AccountEntity entity)
        {
            var account = _context.Accounts
                .FirstOrDefault(account => account.Id == entity.Id);
            if (account is null)
            {
                return null!;
            }
            account.CustomerId = entity.CustomerId;
            account.Iban = entity.Iban;
            account.Balance = entity.Balance;
            _context.SaveChanges();
            return account;
        }

        public bool Delete(AccountEntity entity)
        {
            var account = _context.Accounts
                .FirstOrDefault(account => account.Id == entity.Id);
            if (account is null)
            {
                return false;
            }
            _context.Accounts.Remove(account);
            _context.SaveChanges();
            return true;
        }
    }
}
