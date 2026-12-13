
using System;

namespace TaymotiveModels.Models
{
    public class MonthlyPayment
    {
        public int Id { get; set; }

        public int UserId { get; set; }

        public decimal Amount { get; set; }

        public DateTime BillingMonth { get; set; }

        public DateTime DueDate { get; set; }

        public DateTime? PaymentDate { get; set; }

        public bool IsPaid { get; set; }

        public MonthlyPayment()
        {
        }

        public MonthlyPayment(
            int id,
            int userId,
            decimal amount,
            DateTime billingMonth,
            DateTime dueDate)
        {
            Id = id;
            UserId = userId;
            Amount = amount;

            BillingMonth = new DateTime(
                billingMonth.Year,
                billingMonth.Month,
                1, 0, 0, 0, DateTimeKind.Unspecified
            );

            DueDate = dueDate.Date;

            PaymentDate = null;

            IsPaid = false;
        }

        public bool IsOverdue()
        {
            return !IsPaid &&
                   DueDate.Date < DateTime.Today;
        }

        public string GetStatus()
        {
            if (IsPaid)
            {
                return "Pagado";
            }

            if (IsOverdue())
            {
                return "Vencido";
            }

            return "Pendiente";
        }
    }
}



