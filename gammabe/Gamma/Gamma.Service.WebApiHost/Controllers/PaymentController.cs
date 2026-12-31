using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Stripe;
using Gamma.Business.Contracts;
using Gamma.Business.Models;
using Gamma.Business.Models.Requests;
using Gamma.Business.Models.DTO;
using Gamma.Data.Entities;
using Gamma.Data.Entities.Enums;
using Gamma.Fondation.Logging;
using System;
using System.Globalization;
using System.Threading.Tasks;

namespace Gamma.Service.WebApiHost.Controllers
{
    /// <summary>
    /// Représente le contrôleur des opérations du payment.
    /// </summary>
    [ApiController]
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    [ApiVersion("1.0")]
    [Route("api/[controller]/[action]")]
    [ApiExplorerSettings(GroupName = "Payment")]
    public class PaymentController : Controller
    {
        private readonly IConfigurationRoot _configuration;
        private readonly IPaymentManager _paymentManager;
        private readonly IOrangeMoneyClient _orangeClient;

        /// <summary>
        /// Initialise une nouvelle instance de la classe <see cref="PaymentController"/>.
        /// </summary>
        /// <param name="paymentManager">Le gestionnaire des paiements.</param>
        public PaymentController(IPaymentManager paymentManager, IConfigurationRoot configuration, IOrangeMoneyClient orangeClient)
        {
            _configuration = configuration;
            _paymentManager = paymentManager;
            _orangeClient = orangeClient;
            StripeConfiguration.ApiKey = _configuration["Stripe:ApiKey"];
        }

        [Authorize(Roles = "Employee,Person")]
        [HttpPost]
        [ProducesResponseType(typeof(PaymentResponse), 200)]
        public async Task<ActionResult<PaymentResponse>> RequestPaymentAppointment([FromBody] PaymentRequest paymentRequest)
        {
            LogProvider.CurrentDefaultLogger.Information($"{this.GetType().Name}.RequestPaymentAppointment being awakened to process request...");
            Transaction payment = await _paymentManager.ConvertPaymentAppointment(paymentRequest, TransactionMode.BankingCard);
            var paymentIntents = new PaymentIntentService();

            var paymentIntent = paymentIntents.Create(new PaymentIntentCreateOptions
            {
                Amount = Convert.ToInt64(payment.Amount),
                Currency = payment.Currency
            });

            payment.NotificationToken = paymentIntent.Id;
            await _paymentManager.CreateAsync(payment);

            return new PaymentResponse
            {
                ClientSecret = paymentIntent.ClientSecret,
                PaymentCode = paymentIntent.Id
            };
        }

        [Authorize(Roles = "Employee,Person")]
        [HttpPost]
        [ProducesResponseType(typeof(OrangePaymentResponse), 200)]
        public async Task<ActionResult<OrangePaymentResponse>> RequestPaymentAppointmentOrange([FromBody] PaymentRequest paymentRequest)
        {
            LogProvider.CurrentDefaultLogger.Information($"{this.GetType().Name}.RequestPaymentAppointmentOrange being awakened to process request...");
            Transaction payment = await _paymentManager.ConvertPaymentAppointment(paymentRequest, TransactionMode.OrangeMoney);
            var response = await _orangeClient.RequestPayment(payment.Amount);
            if (response.Status == 201)
            {
                payment.NotificationToken = response.NotificationToken;
                payment.OrderId = response.OrderId;
                await _paymentManager.CreateAsync(payment);
            }
            return response;
        }

        [Authorize(Roles = "Employee,Person")]
        [HttpPost]
        [ProducesResponseType(typeof(PaymentResponse), 200)]
        public async Task<ActionResult<PaymentResponse>> RequestPaymentAppointmentCash([FromBody] PaymentRequest paymentRequest)
        {
            LogProvider.CurrentDefaultLogger.Information($"{this.GetType().Name}.RequestPaymentAppointmentCash being awakened to process request...");
            Transaction payment = await _paymentManager.ConvertPaymentAppointment(paymentRequest, TransactionMode.Cashing);
            if (payment.Amount.CompareTo(paymentRequest.Amount) != 0)
            {
                return BadRequest("Amount is incorrect");
            }
            payment.NotificationToken = "pc_" + DateTime.UtcNow.ToString("yyyy-MM-dd-HH-mm-ss-fff", CultureInfo.InvariantCulture);
            payment.Status = TransactionStatus.Approved;
            payment.TransactionTime = DateTime.UtcNow;
            await _paymentManager.CreateAsync(payment);
            return new PaymentResponse
            {
                PaymentCode = payment.NotificationToken
            };
        }

        [Authorize(Roles = "Employee,Person")]
        [HttpPost]
        [ProducesResponseType(typeof(GetOrangePaymentStatusResponse), 200)]
        public async Task<ActionResult<GetOrangePaymentStatusResponse>> GetPaymentStatusOrange([FromBody] GetOrangePaymentStatusRequest request)
        {
            LogProvider.CurrentDefaultLogger.Information($"{this.GetType().Name}.GetPaymentStatusOrange being awakened to process request...");
            return await _orangeClient.GetTransactionStatus(request.OrderId, request.PaymentToken, request.Amount);
        }

        [Authorize(Roles = "Employee")]
        [HttpPost]
        [ProducesResponseType(typeof(DefaultSearchResults<Payment>), 200)]
        public async Task<DefaultSearchResults<Payment>> GetPaymentsManagementPage([FromBody] PagingSearch searchRequest)
        {
            LogProvider.CurrentDefaultLogger.Information($"{this.GetType().Name}.GetPaymentsManagementPage being awakened to process request...");
            return _paymentManager.GetPaymentsListPageAsync(searchRequest.PageIndex, searchRequest.PageSize, searchRequest.Sort, searchRequest.Filters);
        }
    }
}
