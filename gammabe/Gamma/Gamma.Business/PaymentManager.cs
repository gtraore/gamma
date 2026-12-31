using log4net;
using Gamma.Business.Contracts;
using Gamma.Business.Models;
using Gamma.Business.Models.Requests;
using Gamma.Data.Contracts;
using Gamma.Data.Entities;
using Gamma.Data.Entities.Enums;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;

namespace Gamma.Business
{
    public class PaymentManager : IPaymentManager
    {
        private static readonly ILog Logger = LogManager.GetLogger(typeof(PaymentManager));

        private readonly IApplicationUnitOfWork _uow;

        /// <summary>
        /// Initialise une nouvelle instance de la classe <see cref="PaymentManager"/>.
        /// </summary>
        /// <param name="uow">Unité de travail de l'application.</param>
        public PaymentManager(IApplicationUnitOfWork uow)
        {
            _uow = uow;
        }

        public async Task<Transaction> ConvertPaymentAppointment(PaymentRequest paymentRequest, TransactionMode mode)
        {
            return new Transaction
            {
                UserId = paymentRequest.UserId,
                //ServiceId = service.Id,
                Mode = mode,
                Status = TransactionStatus.InProcess,
                CreationTime = DateTime.UtcNow,
                //Amount = service.PriceGNF * paymentRequest.NumberItems,
                Currency = "CFA"
            };
        }

        public Task<Transaction> CreateAsync(Transaction payment)
        {
            return _uow.TransactionStore.CreateAsync(payment);
        }
        public async Task<Transaction> ApprovePayment(string notificationToken, string transactionId = null)
        {
            Logger.Info("Approve the payment with notification token: " + notificationToken);
            Transaction payment = await _uow.TransactionStore.FindAsync(payment => payment.NotificationToken == notificationToken);
            payment.Status = TransactionStatus.Approved;
            payment.TransactionTime = DateTime.UtcNow;
            payment.TransactionId = transactionId;
            return await _uow.TransactionStore.UpdateAsync(payment);
        }
        public async Task<Transaction> RefusePayment(string notificationToken, string transactionId = null)
        {
            Logger.Info("Refuse the payment with notification token: " + notificationToken);
            Transaction payment = await _uow.TransactionStore.FindAsync(payment => payment.NotificationToken == notificationToken);
            payment.Status = TransactionStatus.Failed;
            payment.TransactionId = transactionId;
            return await _uow.TransactionStore.UpdateAsync(payment);
        }

        private IQueryable<Transaction> SortQuery(IQueryable<Transaction> query, string nameKey, bool IsAscending)
        {
            switch (nameKey)
            {

                case "paymentType":
                    query = _uow.TransactionStore.OrderQuery(query, x => x.Mode, IsAscending);
                    break;

                /*case "serviceName":
                    query = _uow.TransactionStore.OrderQuery(query, x => x.Service.Name, IsAscending);
                    break;*/

                case "status":
                    query = _uow.TransactionStore.OrderQuery(query, x => x.Status, IsAscending);
                    break;

                case "amount":
                    query = _uow.TransactionStore.OrderQuery(query, x => x.Amount, IsAscending);
                    break;

                case "transactionNumber":
                    query = _uow.TransactionStore.OrderQuery(query, x => x.TransactionId, IsAscending);
                    break;

                case "transactionTime":
                    query = _uow.TransactionStore.OrderQuery(query, x => x.TransactionTime, IsAscending);
                    break;

                default:
                    // Sorting does not exist
                    break;
            }
            return query;
        }

        public DefaultSearchResults<Payment> GetPaymentsListPageAsync(int pageIndex, int pageSize, Sort sort, Dictionary<string, string> filters)
        {

            IQueryable<Transaction> query = _uow.TransactionStore.GetQueryWithCommand();

            foreach (string key in filters.Keys)
            {
                if (string.IsNullOrEmpty(filters[key]))
                {
                    continue;
                }
                switch (key)
                {
                    case "name":
                        query = query.Where(x => x.User.Name.StartsWith(filters[key]));
                        break;
                    case "firstName":
                        query = query.Where(x => x.User.FirstName.StartsWith(filters[key]));
                        break;
                    case "startDate":
                        DateTime startDate = DateTime.Parse(filters[key], null, DateTimeStyles.AdjustToUniversal);
                        query = query.Where(x => x.TransactionTime >= startDate);
                        break;

                    case "endDate":
                        DateTime endDate = DateTime.Parse(filters[key], null, DateTimeStyles.AdjustToUniversal);
                        query = query.Where(x => x.TransactionTime <= endDate);
                        break;
                }
            }

            query = sort == null ? query : SortQuery(query, sort.NameKey, sort.IsAscending);
            IEnumerable<Transaction> pagedList = query.Skip(pageIndex * pageSize).Take(pageSize).ToList();
            IEnumerable<Guid> userIds = pagedList.Select(x => x.UserId);
            IEnumerable<Person> persons = _uow.PersonStore.FindAllAsync(person => userIds.Contains(person.UserId)).Result;

            return new DefaultSearchResults<Payment>
            {
                Page = pageIndex,
                CountPerPage = pageSize,
                TotalCount = query.Count(),
                Results = pagedList.Select(payment =>
                {
                    return new Payment
                    {
                        Id = payment.Id,
                        Mode = payment.Mode,
                        Status = payment.Status,
                        Amount = payment.Amount,
                        TransactionId = payment.TransactionId,
                        TransactionTime = payment.TransactionTime
                    };
                })
            };
        }
    }
}
