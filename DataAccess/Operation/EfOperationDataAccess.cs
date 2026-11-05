using System;
using System.Collections.Generic;
using System.Text;

namespace DataAccess.Operation
{
    public class EfOperationDataAccess : IOperationDataAccess
    {
        private readonly AppDbContext _context;

        public EfOperationDataAccess (AppDbContext context)
        {
            _context = context;
        }

        public OperationEntity CreateOperation(OperationEntity operation)
        {
            _context.Operation.Add(operation);
            _context.SaveChanges();
            return operation;
        }

        public List<OperationEntity> ReadOperation(int accountId)
        {
            return _context.Operation.Where(o => o.AccountId == accountId).ToList();
        }
    }
}
