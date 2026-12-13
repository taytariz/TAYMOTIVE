
using System;
using System.Collections.Generic;
using TaymotiveModels.Models;

namespace TaymotiveController.Data
{
    public interface IMonthlyPaymentRepository
    {
        List<MonthlyPayment> GetPayments();

        List<MonthlyPayment> GetPaymentsByUser(
            int userId
        );

        MonthlyPayment? GetPaymentById(
            int paymentId
        );

        bool AddPayment(
            MonthlyPayment payment
        );

        bool RegisterPayment(
            int paymentId,
            DateTime paymentDate
        );
    }
}
