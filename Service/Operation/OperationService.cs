using DataAccess.Operation;
using Service.Account;
using System.Text.RegularExpressions;

namespace Service.Operation
{
    public class OperationService : IOperationService
    {
        IOperationDataAccess dataAccess;

        public OperationService(IOperationDataAccess dataAccess)
        {
            this.dataAccess = dataAccess;
        }

        private static OperationDTO ToDTO(OperationEntity operation) => new()
        {
            Id = operation.Id,
            AccountId = operation.AccountId,
            Kind = operation.Kind,
            Amount = operation.Amount,
            BalanceAfter = operation.BalanceAfter,
            CounterpartAccountId = operation.CounterpartAccountId,
            CreatedAt = operation.CreatedAt
        };

        private static OperationEntity ToEntity(OperationDTO operation) => new()
        {
            Id = operation.Id,
            AccountId = operation.AccountId,
            Kind = operation.Kind,
            Amount = operation.Amount,
            BalanceAfter = operation.BalanceAfter,
            CounterpartAccountId = operation.CounterpartAccountId,
            CreatedAt = operation.CreatedAt
        };

        public OperationDTO CreateOperation(OperationDTO operation)
        {
            OperationEntity operationEntity = ToEntity(operation);
            operationEntity = dataAccess.CreateOperation(operationEntity);
            OperationDTO operationDTO = ToDTO(operationEntity);
            return operationDTO;
        }

        public List<OperationDTO> ReadOperation(int accountId)
        {
            var accountOperations = dataAccess.ReadOperation(accountId);
            List<OperationDTO> operationsList = accountOperations.Select(entity => new OperationDTO()
            {
                Id = entity.Id,
                AccountId = entity.AccountId,
                Kind = entity.Kind,
                Amount = entity.Amount,
                BalanceAfter = entity.BalanceAfter,
                CounterpartAccountId = entity.CounterpartAccountId,
                CreatedAt = entity.CreatedAt
            }).ToList();

            return operationsList;
        }
    }
}
