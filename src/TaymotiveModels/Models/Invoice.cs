
using System;

namespace TaymotiveModels.Models
{
    public class Invoice
    {
        public int PaymentId { get; set; }

        public int UserId { get; set; }

        public string CustomerName { get; set; }
            = string.Empty;

        public string Username { get; set; }
            = string.Empty;

        public decimal Amount { get; set; }

        public DateTime BillingMonth { get; set; }

        public DateTime DueDate { get; set; }

        public DateTime PaymentDate { get; set; }

        public string InvoiceNumber =>
            $"TM-{PaymentId:D6}";

        public string Description { get; }
            = "Mensualidad de gimnasio";

        public decimal Total => Amount;

        public decimal PendingBalance { get; }
            = 0m;

        public string Status { get; }
            = "Pagado";
    }
}
