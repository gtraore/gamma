using System.Threading.Tasks;
using Gamma.Business.Models.DTO;

namespace Gamma.Business.Contracts
{
    public interface IOrangeMoneyClient
    {
        void RefressAccessToken();
        Task<OrangePaymentResponse> RequestPayment(decimal amount);
        Task<GetOrangePaymentStatusResponse> GetTransactionStatus(string orderId, string paymentToken, decimal amount);
    }
}
