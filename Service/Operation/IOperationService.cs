using System;
using System.Collections.Generic;
using System.Text;

namespace Service.Operation
{
    public interface IOperationService
    {
        public OperationDTO CreateOperation(OperationDTO operation);
        public List<OperationDTO> ReadOperation(int accountId);
    }
}
