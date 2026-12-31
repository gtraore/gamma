using log4net;
using Gamma.Business.Contracts;
using Gamma.Business.Models.Requests;
using Gamma.Data.Contracts;
using Gamma.Data.Entities;
using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Net;
using System.Net.Mail;
using System.Threading.Tasks;

namespace Gamma.Business
{
    /// <summary>
    /// Représente les services d'un espace de travail.
    /// </summary>
    public class CommunicationManager : ICommunicationManager
    {
        private static readonly ILog Logger = LogManager.GetLogger(typeof(CommunicationManager));

        private readonly IApplicationUnitOfWork _uow;

        private SmtpClient _smtp;

        /// <summary>
        /// Initialise une nouvelle instance de la classe <see cref="CommunicationManager"/>.
        /// </summary>
        /// <param name="uow">Unité de travail de l'application.</param>
        public CommunicationManager(IApplicationUnitOfWork uow)
        {
            _uow = uow;
            _smtp = new SmtpClient();
            _smtp.Host = uow.MailConfig.Host;
            _smtp.Port = uow.MailConfig.Port;
            _smtp.EnableSsl = true;
            _smtp.Timeout = 10000;
            _smtp.DeliveryMethod = SmtpDeliveryMethod.Network;
            _smtp.UseDefaultCredentials = false;
            _smtp.Credentials = new NetworkCredential(uow.MailConfig.UserName, uow.MailConfig.Password);
        }

        /// <inheritdoc/>
        public async Task CreateManyAsync(Guid senderUserId, string templateCode, SendCommunicationMode mode, List<Guid> userIds, bool saveTemplate)
        {
            List<Communication> createdCommunications = new List<Communication>();

            foreach (Guid receiverUserId in userIds)
            {
                var communication = new Communication
                {
                    SenderUserId = senderUserId,
                    TemplateCode = templateCode,
                    ReceiverUserId = receiverUserId
                };
                createdCommunications.AddRange(await CreateAsync(communication, mode, new Dictionary<string, string>()));
            }

            if (!saveTemplate)
            {
                List<string> templatesIds = new List<string>();

                foreach (var com in createdCommunications) 
                {
                    if (!templatesIds.Contains(com.TemplateId.ToString()))
                    { 
                        templatesIds.Add(com.TemplateId.ToString()); 
                    }
                    await _uow.CommunicationStore.DeleteAsync(com.Id);
                }

                foreach (var tempId in templatesIds)
                {
                    await _uow.TemplateStore.DeleteAsync(new Guid(tempId));
                }
            }
        }

        /// <inheritdoc/>
        public async Task<List<Communication>> CreateAsync(Communication entity, SendCommunicationMode mode, Dictionary<string, string> messageParams)
        {
            List<Communication> createdCommunications = new List<Communication>();

            User receiverUser = await _uow.UserStore.FindAsync(entity.ReceiverUserId);
            IEnumerable<Template> templates = _uow.TemplateStore.FindAllAsync(t => t.Code == entity.TemplateCode).Result;

            entity.Status = Data.Entities.Enums.CommunicationStatus.Pending;
            entity.DiffusionDate = DateTime.UtcNow;
            entity.CreationTime = DateTime.UtcNow;

            try
            {
                if (receiverUser != null)
                {
                    messageParams.Add("{data.prenom}", receiverUser.FirstName);
                    messageParams.Add("{data.nom}", receiverUser.Name);

                    foreach (var template in templates)
                    {
                        entity.TemplateId = template.Id;
                        entity.Id = Guid.Empty;

                        if (template.Type == Data.Entities.Enums.TemplateType.Email && (mode == SendCommunicationMode.All || mode == SendCommunicationMode.Email))
                        {
                            if (!string.IsNullOrEmpty(receiverUser.Email))
                            {
                                SendEmail(receiverUser, template, messageParams);
                                entity.Status = Data.Entities.Enums.CommunicationStatus.Sent;
                            }
                            else
                            {
                                entity.Status = Data.Entities.Enums.CommunicationStatus.MissingContactInfo;
                            }
                        }
                        else if (template.Type == Data.Entities.Enums.TemplateType.SMS && (mode == SendCommunicationMode.All || mode == SendCommunicationMode.SMS))
                        {
                            if (!string.IsNullOrEmpty(receiverUser.Phone))
                            {
                                SendSMS(receiverUser, template, messageParams);
                                entity.Status = Data.Entities.Enums.CommunicationStatus.Sent;
                            }
                            else
                            {
                                entity.Status = Data.Entities.Enums.CommunicationStatus.MissingContactInfo;
                            }
                        }

                        createdCommunications.Add(await _uow.CommunicationStore.CreateAsync(entity));
                    }
                }
                return createdCommunications;
            }
            catch (Exception)
            {
                entity.Status = Data.Entities.Enums.CommunicationStatus.SendError;
                if (entity.Id == null || entity.Id == Guid.Empty)
                {
                    createdCommunications.Add(await _uow.CommunicationStore.CreateAsync(entity));
                }
                else
                {
                    createdCommunications.Add(await _uow.CommunicationStore.UpdateAsync(entity));
                }
                return createdCommunications;
            }
        }

        /// <inheritdoc/>
        public async Task<Data.Entities.Communication> UpdateAsync(Data.Entities.Communication entity)
        {
            return await _uow.CommunicationStore.UpdateAsync(entity);
        }

        /// <inheritdoc/>
        public async Task<Data.Entities.Communication> DeleteAsync(Guid id)
        {
            return await _uow.CommunicationStore.DeleteAsync(id);
        }

        /// <inheritdoc/>
        public async Task<IEnumerable<Data.Entities.Communication>> GetCommunicationListAsync()
        {
            IEnumerable<Data.Entities.Communication> communicationList = await _uow.CommunicationStore.AllAsync();

            foreach (Data.Entities.Communication communication in communicationList)
            {
                communication.ReceiverUser = await _uow.UserStore.FindAsync(communication.ReceiverUserId);
                communication.SenderUser = await _uow.UserStore.FindAsync(communication.SenderUserId);
            }

            return communicationList;
        }

        /// <inheritdoc/>
        public async Task<bool> ExistsAsync(Expression<Func<Data.Entities.Communication, bool>> whereExpression)
        {
            return await _uow.CommunicationStore.ExistsAsync(whereExpression);
        }

        /// <inheritdoc/>
        public async Task<Data.Entities.Communication> FindAsync(Guid id)
        {
            return await _uow.CommunicationStore.FindAsync(id);
        }

        private void SendEmail(User receiverUser, Template template, Dictionary<string, string> messageParams)
        {
            string messageContent = template.Message;

            foreach (var param in messageParams)
            {
                messageContent = messageContent.Replace(param.Key, param.Value);
            }

            try
            {
                MailMessage message = new MailMessage();
                message.From = new MailAddress(_uow.MailConfig.Sender);
                message.To.Add(new MailAddress(receiverUser.Email));
                message.Subject = template.Subject;
                message.IsBodyHtml = true;
                message.Body = messageContent;
                _smtp.Send(message);
            }
            catch (Exception e)
            {
                throw e;
            }
        }

        private void SendSMS(User receiverUser, Template template, Dictionary<string, string> messageParams)
        {
            string messageContent = template.Message;

            foreach (var param in messageParams)
            {
                messageContent = messageContent.Replace(param.Key, param.Value);
            }

            _uow.OrangeSMSClient.SendSMS(receiverUser.Phone, messageContent);
        }
    }
}
