
using System;

namespace TaymotiveModels.Models
{
    public class PaymentNotification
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

        public DateTime NotificationDate { get; set; }

        public int DaysRemaining { get; set; }

        public bool IsOverdue =>
            DaysRemaining < 0;

        public bool IsDueToday =>
            DaysRemaining == 0;

        public string Status
        {
            get
            {
                if (IsOverdue)
                {
                    return "Vencido";
                }

                if (IsDueToday)
                {
                    return "Vence hoy";
                }

                return "Próximo";
            }
        }

        public string Message
        {
            get
            {
                if (IsOverdue)
                {
                    int days = Math.Abs(DaysRemaining);

                    return days == 1
                        ? "Tu mensualidad está vencida desde ayer."
                        : $"Tu mensualidad tiene {days} días de atraso.";
                }

                if (IsDueToday)
                {
                    return "Tu mensualidad vence hoy.";
                }

                if (DaysRemaining == 1)
                {
                    return "Tu mensualidad vence mañana.";
                }

                return $"Tu mensualidad vence en {DaysRemaining} días.";
            }
        }
    }
}
