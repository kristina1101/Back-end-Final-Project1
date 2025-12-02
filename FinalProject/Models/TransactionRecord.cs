using System;

namespace FinalProject.Models
{
    public class TransactionRecord
    {
        public string User { get; set; } = "";
        public string Action { get; set; } = "";
        public decimal Amount { get; set; }
        public decimal BalanceAfter { get; set; }
        public DateTime Timestamp { get; set; } = DateTime.UtcNow;
    }
}