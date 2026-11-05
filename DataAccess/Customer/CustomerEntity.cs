using DataAccess.Account;
using System;
using System.Collections.Generic;
using System.Text;

namespace DataAccess.Customer
{
    public class CustomerEntity
    {
        public int Id { get; set; }
        public required string LastName { get; set; }
        public required string FirstName { get; set; }
        public required string Email { get; set; }
        public required DateOnly birthday { get; set; }

        public ICollection<AccountEntity> Accounts { get; set; } = new List<AccountEntity>();
    }
}
