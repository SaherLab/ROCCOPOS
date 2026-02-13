using RaccoonWarehouse.Domain.Base;
using RaccoonWarehouse.Domain.Cashiers;
using RaccoonWarehouse.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RaccoonWarehouse.Domain.FinancialTransactions
{
    public class FinancialTransaction:BaseEntity 
    {
        public string TransactionNumber { get; set; }
        public FinancialTransactionType Type { get; set; }
        public PaymentMethod Method { get; set; }
        public decimal Amount { get; set; }
        public DateTime Date { get; set; }
        public int? InvoiceId { get; set; }
        public int? VoucherId { get; set; } 
        public int? CasherId { get; set; }
        public CashierSession? CashierSession { get; set; }
        public int? CashierSessionId { get; set; }
        public string? Notes { get; set; }
    }
}
