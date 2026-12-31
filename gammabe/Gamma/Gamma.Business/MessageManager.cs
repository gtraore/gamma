using log4net;
using Gamma.Business.Contracts;
using Gamma.Business.Models.DTO;
using Gamma.Business.Extensions;
using Gamma.Business.Helpers;
using Gamma.Data.Contracts;
using Gamma.Data.Entities;
using Gamma.Data.Entities.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Threading.Tasks;
using Gamma.Business.Models.Exceptions;

namespace Gamma.Business
{
    /// <summary>
    /// Représente les services d'un espace de travail.
    /// </summary>
    public class MessageManager : IMessageManager
    {
        private static readonly ILog Logger = LogManager.GetLogger(typeof(MessageManager));

        private readonly IApplicationUnitOfWork _uow;

        /// <summary>
        /// Initialise une nouvelle instance de la classe <see cref="MessageManager"/>.
        /// </summary>
        /// <param name="uow">Unité de travail de l'application.</param>
        public MessageManager(IApplicationUnitOfWork uow)
        {
            _uow = uow;
        }

        /// <inheritdoc/>
        public async Task<GroupConversation> SearchGroupConversationAsync(List<Guid> userIds, Guid requestingUserId)
        {
            var groupId = new Guid();
            var memberships = await _uow.MembershipStore.FindAllAsync(x => userIds.Contains(x.UserId));
            var groupList = memberships.GroupBy(m => m.GroupId).Select(group => new
            {
                Id = group.Key,
                Count = group.Count()
            }).OrderBy(x => x.Id);

            var group = groupList.Where(g => g.Count == userIds.Count).FirstOrDefault();

            if (group != default)
            {
                groupId = group.Id;
            }
            else
            {
                var newGroup = await _uow.GroupStore.CreateAsync(new Group
                {
                    Name = "Sans nom",
                    InitiatingUserId = requestingUserId,
                    Status = GroupStatus.Active
                });

                await _uow.MembershipStore.CreateAsync(new Membership
                {
                    GroupId = newGroup.Id,
                    UserId = requestingUserId,
                    Status = MembershipStatus.Active
                });

                foreach (var userId in userIds)
                {
                    await _uow.MembershipStore.CreateAsync(new Membership
                    {
                        GroupId = newGroup.Id,
                        UserId = userId,
                        Status = MembershipStatus.Active
                    });
                }

                groupId = newGroup.Id;
            }

            var conversation = (await _uow.GroupConversationStore.FindAllAsync(x => x.GroupId == groupId)).FirstOrDefault();

            if (conversation != default(GroupConversation))
            {
                return conversation;
            }
            else
            {
                return await _uow.GroupConversationStore.CreateAsync(new GroupConversation
                {
                    GroupId = groupId,
                    UserId = requestingUserId,
                    Status = GroupConversationStatus.New
                });
            }
        }

        /// <inheritdoc/>
        public async Task<PersonConversation> SearchPersonConversationAsync(Guid userId, Guid requestingUserId)
        {
            var conversation = (await _uow.PersonConversationStore.FindAllAsync(x => (x.SenderUserId == requestingUserId && x.UserId == userId) || (x.SenderUserId == userId && x.UserId == requestingUserId))).FirstOrDefault();

            if (conversation != default(PersonConversation))
            {
                return conversation;
            }
            else
            {
                var senderPerson = await _uow.PersonStore.FindAsync(x => x.UserId == requestingUserId);
                var person = await _uow.PersonStore.FindAsync(x => x.UserId == userId);

                return await _uow.PersonConversationStore.CreateAsync(new PersonConversation
                {
                    SenderUserId = requestingUserId,
                    SenderPersonId = senderPerson.Id,
                    UserId = userId,
                    PersonId = person.Id,
                    Status = PersonConversationStatus.New
                });
            }
        }
        public async Task<CommunityConversation> SearchCommunityConversationAsync(Guid communityId, Guid requestingUserId)
        {
            var conversation = (await _uow.CommunityConversationStore.FindAllAsync(x => x.CommunityId == communityId && x.UserId == requestingUserId)).FirstOrDefault();

            if (conversation != default(CommunityConversation))
            {
                return conversation;
            }
            else
            {
                return await _uow.CommunityConversationStore.CreateAsync(new CommunityConversation
                {
                    CommunityId = communityId,
                    UserId = requestingUserId,
                    Status = CommunityConversationStatus.New
                });
            }
        }

        /// <inheritdoc/>
        public async Task<MessageItem> CreateAsync(MessageDetail entity)
        {
			MessageItem messageItem = null;
				
            if(entity.Type == MessageType.Group && entity.GroupConversationId.HasValue)
            {
                var conversation = await _uow.GroupConversationStore.FindAsync(entity.GroupConversationId.Value);

                if (conversation.Status == GroupConversationStatus.New) 
                {
                    conversation.Status = GroupConversationStatus.Active;
                    await _uow.GroupConversationStore.UpdateAsync(conversation);
                }

                var message = entity.ToNewEntity<MessageDetail, GroupMessage>();
				message = await _uow.GroupMessageStore.CreateAsync(message);
                var groupMessage = await _uow.GroupMessageStore.FindIncludeAsync<GroupMessage>("SenderUser", x => x.Id == message.Id, x => x);
                var messageDetail = groupMessage.ToDetail<GroupMessage, MessageDetail>();

                messageItem = new MessageItem()
                {
                    Id = messageDetail.Id,
                    SenderUserId = messageDetail.SenderUserId,
                    GroupConversationId = messageDetail.GroupConversationId,
                    Content = messageDetail.Content,
                    SenderUserName = AccountUtils.GetUserFullName(groupMessage.SenderUser),
                    StatusName = EnumUtils.GetNameOfMessageStatus(messageDetail.Status),
                    CreationTime = messageDetail.CreationTime
                };
            }
            else if (entity.Type == MessageType.Person && entity.PersonConversationId.HasValue)
            {
                var conversation = await _uow.PersonConversationStore.FindAsync(entity.PersonConversationId.Value);

                if (conversation.Status == PersonConversationStatus.New)
                {
                    conversation.Status = PersonConversationStatus.Active;
                    await _uow.PersonConversationStore.UpdateAsync(conversation);
                }

                var message = entity.ToNewEntity<MessageDetail, UserMessage>();
                message = await _uow.UserMessageStore.CreateAsync(message);
                var userMessage = await _uow.UserMessageStore.FindIncludeAsync<UserMessage>("SenderUser", x => x.Id == message.Id, x => x);
                var messageDetail = userMessage.ToDetail<UserMessage, MessageDetail>();

                messageItem = new MessageItem()
                {
                    Id = messageDetail.Id,
                    SenderUserId = messageDetail.SenderUserId,
                    GroupConversationId = messageDetail.GroupConversationId,
                    Content = messageDetail.Content,
                    SenderUserName = AccountUtils.GetUserFullName(userMessage.SenderUser),
                    StatusName = EnumUtils.GetNameOfMessageStatus(messageDetail.Status),
                    CreationTime = messageDetail.CreationTime
                };
            }
            else if (entity.Type == MessageType.Community && entity.CommunityConversationId.HasValue)
            {
                var conversation = await _uow.CommunityConversationStore.FindAsync(entity.CommunityConversationId.Value);

                if (conversation.Status == CommunityConversationStatus.New)
                {
                    conversation.Status = CommunityConversationStatus.Active;
                    await _uow.CommunityConversationStore.UpdateAsync(conversation);
                }

                var message = entity.ToNewEntity<MessageDetail, CommunityMessage>();
                message = await _uow.CommunityMessageStore.CreateAsync(message);
                var communityMessage = await _uow.CommunityMessageStore.FindIncludeAsync<CommunityMessage>("SenderUser", x => x.Id == message.Id, x => x);
                var messageDetail = communityMessage.ToDetail<CommunityMessage, MessageDetail>();

                messageItem = new MessageItem()
                {
                    Id = messageDetail.Id,
                    SenderUserId = messageDetail.SenderUserId,
                    GroupConversationId = messageDetail.GroupConversationId,
                    Content = messageDetail.Content,
                    SenderUserName = AccountUtils.GetUserFullName(communityMessage.SenderUser),
                    StatusName = EnumUtils.GetNameOfMessageStatus(messageDetail.Status),
                    CreationTime = messageDetail.CreationTime
                };
            }

            return messageItem;
        }

        /// <inheritdoc/>
        public async Task<MessageDetail> UpdateAsync(MessageDetail entity)
        {
            if(entity.Type == MessageType.Group && entity.GroupConversationId.HasValue)
            {
				var message = await _uow.GroupMessageStore.FindAsync(x => x.Id == entity.Id);

				message.Content = entity.Content;
				message.Status = entity.Status;

				await _uow.GroupMessageStore.UpdateAsync(message);
            }
            else if (entity.Type == MessageType.Person && entity.PersonConversationId.HasValue)
            {
                var message = await _uow.UserMessageStore.FindAsync(x => x.Id == entity.Id);

                message.Content = entity.Content;
                message.Status = entity.Status;

                await _uow.UserMessageStore.UpdateAsync(message);
            }
            else if (entity.Type == MessageType.Community && entity.CommunityConversationId.HasValue)
            {
                var message = await _uow.CommunityMessageStore.FindAsync(x => x.Id == entity.Id);

                message.Content = entity.Content;
                message.Status = entity.Status;

                await _uow.CommunityMessageStore.UpdateAsync(message);
            }

            return entity;
        }

        /// <inheritdoc/>
        public async Task<Guid> DeleteAsync(Guid id, MessageType type)
        {
            if(type == MessageType.Group)
            {
				var message = await _uow.GroupMessageStore.FindAsync(x => x.Id == id);
				message.Status = MessageStatus.Deleted;
				await _uow.GroupMessageStore.UpdateAsync(message);
            }
            else if (type == MessageType.Person)
            {
                var message = await _uow.UserMessageStore.FindAsync(x => x.Id == id);
                message.Status = MessageStatus.Deleted;
                await _uow.UserMessageStore.UpdateAsync(message);
            }
            else if (type == MessageType.Community)
            {
                var message = await _uow.CommunityMessageStore.FindAsync(x => x.Id == id);
                message.Status = MessageStatus.Deleted;
                await _uow.CommunityMessageStore.UpdateAsync(message);
            }

            return id;
        }

        /// <inheritdoc/>
        public async Task<MessageDetail> FindAsync(Guid id, MessageType type)
        {
			MessageDetail messageDetail = null;
				
            if(type == MessageType.Group)
            {
				var message = await _uow.GroupMessageStore.FindAsync(id);
				messageDetail = message.ToNewEntity<GroupMessage, MessageDetail>();
            }
            else if (type == MessageType.Person)
            {
                var message = await _uow.UserMessageStore.FindAsync(id);
                messageDetail = message.ToNewEntity<UserMessage, MessageDetail>();
            }
            else if (type == MessageType.Community)
            {
                var message = await _uow.CommunityMessageStore.FindAsync(id);
                messageDetail = message.ToNewEntity<CommunityMessage, MessageDetail>();
            }

            return messageDetail;
        }

        /// <inheritdoc/>
        public async Task<ConversationItem> GetGroupConversationAsync(Guid id)
        {
            var conversation = await _uow.GroupConversationStore.FindIncludeAsync<GroupConversation>("Group", x => x.Id == id, x => x);
            var conversationItem = conversation.ToNewEntity<GroupConversation, ConversationItem>();
            conversationItem.ConversationTitle = conversation.Group.Name;
            return conversationItem;
        }

        /// <inheritdoc/>
        public async Task<ConversationItem> GetPersonConversationAsync(Guid id, Guid requestingUserId)
        {
            var conversation = await _uow.PersonConversationStore.FindIncludeAsync<PersonConversation>("SenderUser,User", x => x.Id == id, x => x);
            var conversationItem = conversation.ToNewEntity<PersonConversation, ConversationItem>();

            if (conversation.SenderUserId == requestingUserId)
            {
                conversationItem.ConversationTitle = AccountUtils.GetUserFullName(conversation.User);
            }
            else if (conversation.UserId == requestingUserId)
            {
                conversationItem.ConversationTitle = AccountUtils.GetUserFullName(conversation.SenderUser);
            }

            return conversationItem;
        }

        /// <inheritdoc/>
        public async Task<ConversationItem> GetCommunityConversationAsync(Guid id)
        {
            var conversation = await _uow.CommunityConversationStore.FindIncludeAsync<CommunityConversation>("Community", x => x.Id == id, x => x);
            var conversationItem = conversation.ToNewEntity<CommunityConversation, ConversationItem>();
            conversationItem.ConversationTitle = conversation.Community.Name;
            return conversationItem;
        }

        /// <inheritdoc/>
        public DefaultSearchResults<ConversationItem> GetGroupConversationListPageAsync(int pageIndex, int pageSize, Dictionary<string, string> filters, Guid requestingUserId)
        {
            var rows = new List<ConversationItem>();
            var membershipRequest = _uow.MembershipStore.GetQuery();
            membershipRequest = _uow.MembershipStore.FilterQuery(membershipRequest, x => x.UserId == requestingUserId);
            var groupIds = membershipRequest.Select(x => x.GroupId).ToList();
            var groupRequest = _uow.GroupConversationStore.GetQuery("Group");
            groupRequest = _uow.GroupConversationStore.FilterQuery(groupRequest, x => groupIds.Contains(x.GroupId) && x.Status == GroupConversationStatus.Active);
            var groupConversations = (pageIndex == -1) ? groupRequest.OrderByDescending(x => x.CreationTime).ToList() : groupRequest.OrderByDescending(x => x.CreationTime).Skip(pageIndex * pageSize).Take(pageSize).ToList();

            foreach (var conversation in groupConversations)
            {
                var lastMessage = _uow.GroupMessageStore.GetQuery("SenderUser").Where(x => x.GroupConversationId == conversation.Id).OrderByDescending(x => x.CreationTime).FirstOrDefault();
                var lastSenderUserName = string.Empty;
                var lastContent = string.Empty;

                if (lastMessage != default(GroupMessage))
                {
                    lastSenderUserName = (lastMessage.SenderUserId == requestingUserId) ? "Vous" : AccountUtils.GetUserFullName(lastMessage.SenderUser);
                    lastContent = lastMessage.Content;
                }

                rows.Add(new ConversationItem
                {
                    Id = conversation.Id,
                    UserId = conversation.UserId,
                    GroupId = conversation.GroupId,
                    LastSenderUserName = lastSenderUserName,
                    LastContent = lastContent,
                    ConversationTitle = conversation.Group.Name,
                    CreationTime = conversation.CreationTime
                });
            }

            return new DefaultSearchResults<ConversationItem>
            {
                Page = pageIndex,
                CountPerPage = pageSize,
                TotalCount = groupRequest.Count(),
                Results = rows
            };
        }

        /// <inheritdoc/>
        public DefaultSearchResults<ConversationItem> GetPersonConversationListPageAsync(int pageIndex, int pageSize, Dictionary<string, string> filters, Guid requestingUserId)
        {
            var rows = new List<ConversationItem>();
            var userRequest = _uow.PersonConversationStore.GetQuery("SenderUser,User");
            userRequest = _uow.PersonConversationStore.FilterQuery(userRequest, x => (x.SenderUserId == requestingUserId || x.UserId == requestingUserId) && x.Status == PersonConversationStatus.Active);
            var userConversations = (pageIndex == -1) ? userRequest.OrderByDescending(x => x.CreationTime).ToList() : userRequest.OrderByDescending(x => x.CreationTime).Skip(pageIndex * pageSize).Take(pageSize).ToList();

            foreach (var conversation in userConversations)
            {
                var lastMessage = _uow.UserMessageStore.GetQuery("SenderUser").Where(x => x.PersonConversationId == conversation.Id).OrderByDescending(x => x.CreationTime).FirstOrDefault();
                var lastSenderUserName = string.Empty;
                var lastContent = string.Empty;

                if (lastMessage != default(UserMessage))
                {
                    lastSenderUserName = (lastMessage.SenderUserId == requestingUserId) ? "Vous" : AccountUtils.GetUserFullName(lastMessage.SenderUser);
                    lastContent = lastMessage.Content;
                }

                if (conversation.SenderUserId == requestingUserId)
                {
                    rows.Add(new ConversationItem
                    {
                        Id = conversation.Id,
                        UserId = requestingUserId,
                        PersonUserId = conversation.UserId,
                        PersonId = conversation.PersonId,
                        LastSenderUserName = lastSenderUserName,
                        LastContent = lastContent,
                        ConversationTitle = AccountUtils.GetUserFullName(conversation.User),
                        CreationTime = conversation.CreationTime
                    });
                }
                else if (conversation.UserId == requestingUserId)
                {
                    rows.Add(new ConversationItem
                    {
                        Id = conversation.Id,
                        UserId = requestingUserId,
                        PersonUserId = conversation.SenderUserId,
                        PersonId = conversation.SenderPersonId,
                        LastSenderUserName = lastSenderUserName,
                        LastContent = lastContent,
                        ConversationTitle = AccountUtils.GetUserFullName(conversation.SenderUser),
                        CreationTime = conversation.CreationTime
                    });
                }
            }

            return new DefaultSearchResults<ConversationItem>
            {
                Page = pageIndex,
                CountPerPage = pageSize,
                TotalCount = userRequest.Count(),
                Results = rows
            };
        }

        /// <inheritdoc/>
        public DefaultSearchResults<ConversationItem> GetCommunityConversationListPageAsync(int pageIndex, int pageSize, Dictionary<string, string> filters, Guid requestingUserId)
        {
            var rows = new List<ConversationItem>();
            var communityRequest = _uow.CommunityConversationStore.GetQuery("Community");
            communityRequest = _uow.CommunityConversationStore.FilterQuery(communityRequest, x => x.UserId == requestingUserId && x.Status == CommunityConversationStatus.Active);
            var communityConversations = (pageIndex == -1) ? communityRequest.OrderByDescending(x => x.CreationTime).ToList() : communityRequest.OrderByDescending(x => x.CreationTime).Skip(pageIndex * pageSize).Take(pageSize).ToList();

            foreach (var conversation in communityConversations)
            {
                var lastMessage = _uow.CommunityMessageStore.GetQuery("SenderUser").Where(x => x.CommunityConversationId == conversation.Id).OrderByDescending(x => x.CreationTime).FirstOrDefault();
                var lastSenderUserName = string.Empty;
                var lastContent = string.Empty;

                if (lastMessage != default(CommunityMessage))
                {
                    lastSenderUserName = (lastMessage.SenderUserId == requestingUserId) ? "Vous" : AccountUtils.GetUserFullName(lastMessage.SenderUser);
                    lastContent = lastMessage.Content;
                }

                rows.Add(new ConversationItem
                {
                    Id = conversation.Id,
                    UserId = conversation.UserId,
                    CommunityId = conversation.CommunityId,
                    LastSenderUserName = lastSenderUserName,
                    LastContent = lastContent,
                    ConversationTitle = conversation.Community.Name,
                    CreationTime = conversation.CreationTime
                });
            }

            return new DefaultSearchResults<ConversationItem>
            {
                Page = pageIndex,
                CountPerPage = pageSize,
                TotalCount = communityRequest.Count(),
                Results = rows
            };
        }

        /// <inheritdoc/>
        public DefaultSearchResults<MessageItem> GetMessageListPageAsync(int pageIndex, int pageSize, Dictionary<string, string> filters, MessageType type, Guid requestingUserId)
        {
            var rows = new List<MessageItem>();
            int count = 0;

            if (type == MessageType.Group)
            {
                var groupConversationId = filters["groupConversationId"];

                if (!string.IsNullOrEmpty(groupConversationId))
                {
                    var request = _uow.GroupMessageStore.GetQuery("SenderUser");

                    var groupConversationIdGuid = new Guid(groupConversationId);
                    request = _uow.GroupMessageStore.FilterQuery(request, x => x.GroupConversationId == groupConversationIdGuid);
                    var messages = (pageIndex == -1) ? request.OrderByDescending(x => x.CreationTime).ToList() : request.OrderByDescending(x => x.CreationTime).Skip(pageIndex * pageSize).Take(pageSize).ToList();

                    for (int i = messages.Count; i > 0; i--)
                    {
                        var message = messages[i - 1];
                        rows.Add(new MessageItem
                        {
                            Id = message.Id,
                            SenderUserId = message.SenderUserId,
                            GroupConversationId = message.GroupConversationId,
                            Content = message.Content,
                            SenderUserName = AccountUtils.GetUserFullName(message.SenderUser),
                            StatusName = EnumUtils.GetNameOfMessageStatus(message.Status),
                            CreationTime = message.CreationTime
                        });
                    }
                    count = request.Count();
                }
                else
                {
                    throw new MissingParameterException();
                }
            }
            else if (type == MessageType.Person)
            {
                var personConversationId = filters["personConversationId"];

                if (!string.IsNullOrEmpty(personConversationId))
                {
                    var request = _uow.UserMessageStore.GetQuery("SenderUser");

                    var personConversationIdGuid = new Guid(personConversationId);
                    request = _uow.UserMessageStore.FilterQuery(request, x => x.PersonConversationId == personConversationIdGuid);
                    var messages = (pageIndex == -1) ? request.OrderByDescending(x => x.CreationTime).ToList() : request.OrderByDescending(x => x.CreationTime).Skip(pageIndex * pageSize).Take(pageSize).ToList();

                    for (int i = messages.Count; i > 0; i--)
                    {
                        var message = messages[i - 1];
                        rows.Add(new MessageItem
                        {
                            Id = message.Id,
                            SenderUserId = message.SenderUserId,
                            PersonConversationId = message.PersonConversationId,
                            Content = message.Content,
                            SenderUserName = AccountUtils.GetUserFullName(message.SenderUser),
                            StatusName = EnumUtils.GetNameOfMessageStatus(message.Status),
                            CreationTime = message.CreationTime
                        });
                    }
                    count = request.Count();
                }
                else
                {
                    throw new MissingParameterException();
                }

            }
            else if (type == MessageType.Community)
            {
                var communityConversationId = filters["communityConversationId"];

                if (!string.IsNullOrEmpty(communityConversationId))
                {
                    var request = _uow.CommunityMessageStore.GetQuery("SenderUser");

                    var communityConversationIdGuid = new Guid(communityConversationId);
                    request = _uow.CommunityMessageStore.FilterQuery(request, x => x.CommunityConversationId == communityConversationIdGuid);
                    var messages = (pageIndex == -1) ? request.OrderByDescending(x => x.CreationTime).ToList() : request.OrderByDescending(x => x.CreationTime).Skip(pageIndex * pageSize).Take(pageSize).ToList();

                    for (int i = messages.Count; i > 0; i--)
                    {
                        var message = messages[i - 1];
                        rows.Add(new MessageItem
                        {
                            Id = message.Id,
                            SenderUserId = message.SenderUserId,
                            CommunityConversationId = message.CommunityConversationId,
                            Content = message.Content,
                            SenderUserName = AccountUtils.GetUserFullName(message.SenderUser),
                            StatusName = EnumUtils.GetNameOfMessageStatus(message.Status),
                            CreationTime = message.CreationTime
                        });
                    }
                    count = request.Count();
                }
                else
                {
                    throw new MissingParameterException();
                }
            }

            return new DefaultSearchResults<MessageItem>
            {
                Page = pageIndex,
                CountPerPage = pageSize,
                TotalCount = count,
                Results = rows
            };
        }
    }
}
