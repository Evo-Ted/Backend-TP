using System;
using System.Collections.Generic;
using System.Text;

namespace DataAccess.Operation
{
    public interface IOperationDataAccess
    {
        public OperationEntity CreateOperation(OperationEntity operation);
        public List<OperationEntity> ReadOperation(int accountId);
    }
}
