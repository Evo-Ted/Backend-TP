using DataAccess.Operation;
using System;
using System.Collections.Generic;
using System.Text;

namespace Service.Operation
{
    public class OperationDTO
    {
        public int Id { get; set; }
        public int AccountId { get; set; }
        public OperationKind Kind { get; set; } // stocké en texte
        public decimal Amount { get; set; } // positif, Kind donne le sens
        public decimal BalanceAfter { get; set; }
        public int? CounterpartAccountId { get; set; } // compte d'en face, virement
        public DateTimeOffset CreatedAt { get; set; }
    }
}
