using System.IO;
using System.Threading.Tasks;
using log4net;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Stripe;
using Gamma.Business.Contracts;
using Gamma.Business.Models;
using Gamma.Fondation.Logging;

namespace Gamma.Service.WebApiHost.Controllers
{
    /// <summary>
    /// Représente le contrôleur en "SECRET" qui traite les notifications de paiments d'Orange et Stripe 
    /// pour approver ou refuser un paiement effectué.
    /// Il ne faut pas absolument publier ces APIs secrets au client.
    /// </summary>
    [ApiVersion("1.0")]
    [Route("api/secret/[controller]/[action]")]
    [ApiExplorerSettings(GroupName = "Payment")]
    public class PaymentWebhookController : Controller
    {
        private readonly IPaymentManager _paymentManager;
        private readonly IConfigurationRoot _configuration;
        private readonly string _stripeEndPoint;

        public PaymentWebhookController(IPaymentManager paymentManager, IConfigurationRoot configuration)
        {
            _configuration = configuration;
            _paymentManager = paymentManager;
            _stripeEndPoint = _configuration["Stripe:EndpointSecret"];
        }

        [HttpPost]
        public async Task<IActionResult> CompletePaymentStripe()
        {
            LogProvider.CurrentDefaultLogger.Information($"{this.GetType().Name}.CompletePaymentStripe being awakened to process request...");
            var json = await new StreamReader(HttpContext.Request.Body).ReadToEndAsync();

            try
            {
                // check webhood signature to verify that the events were sent by Stripe
                var stripeEvent = EventUtility.ConstructEvent(json,
                    Request.Headers["Stripe-Signature"], _stripeEndPoint);

                /*if (stripeEvent.Type == Events.PaymentIntentSucceeded)
                {
                    var paymentIntent = stripeEvent.Data.Object as PaymentIntent;
                    await _paymentManager.ApprovePayment(paymentIntent.Id, paymentIntent.PaymentMethodId);
                }
                else if (stripeEvent.Type == Events.PaymentIntentPaymentFailed)
                {
                    var paymentIntent = stripeEvent.Data.Object as PaymentIntent;
                    await _paymentManager.RefusePayment(paymentIntent.Id);
                }
                else
                {
                    LogProvider.CurrentDefaultLogger.Information($"{this.GetType().Name}.CompletePaymentStripe Unhandled event type: " + stripeEvent.Type);
                }*/
                return Ok();
            }
            catch (StripeException e)
            {
                LogProvider.CurrentDefaultLogger.Error(e, $"{this.GetType().Name}.CompletePaymentStripe->Exception: {e.GetType()}, {e.Message}");
                return BadRequest();
            }
        }

        [HttpPost]
        public async Task<IActionResult> CompletePaymentOrange([FromBody] OrangePaymentNotification paymentNotification)
        {
            LogProvider.CurrentDefaultLogger.Information($"{this.GetType().Name}.CompletePaymentOrange being awakened to process request...");
            if (paymentNotification.Status == "SUCCESS")
            {
                await _paymentManager.ApprovePayment(paymentNotification.NotificationToken, paymentNotification.TransactionId);
            }
            else if (paymentNotification.Status == "FAILED")
            {
                await _paymentManager.RefusePayment(paymentNotification.NotificationToken, paymentNotification.TransactionId);
            }
            else
            {
                LogProvider.CurrentDefaultLogger.Information($"{this.GetType().Name}.CompletePaymentOrange Unhandled orange notification: " + paymentNotification.NotificationToken);
            }
            return Ok();
        }
    }
    
}