using Gamma.Business.Models;
using Gamma.Business.Models.Requests;
using Gamma.Data.Entities;
using Gamma.Data.Entities.Enums;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Gamma.Business.Contracts
{
    public interface IPaymentManager
    {
        Task<Transaction> ConvertPaymentAppointment(PaymentRequest paymentRequest, TransactionMode mode);
        Task<Transaction> CreateAsync(Transaction payment);
        Task<Transaction> ApprovePayment(string notificationToken, string transactionId = null);
        Task<Transaction> RefusePayment(string notificationToken, string transactionId = null);
        DefaultSearchResults<Payment> GetPaymentsListPageAsync(int pageIndex, int pageSize, Sort sort, Dictionary<string, string> filters);
    }
}
