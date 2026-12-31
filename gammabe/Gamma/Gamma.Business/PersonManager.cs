using log4net;
using Gamma.Business.Contracts;
using Gamma.Business.Extensions;
using Gamma.Business.Helpers;
using Gamma.Business.Models;
using Gamma.Data.Entities;
using Gamma.Data.Entities.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Threading.Tasks;
using Gamma.Business.Models.Exceptions;
using Gamma.Business.Models.Requests;
using Gamma.Business.Models.DTO;

namespace Gamma.Business
{
    /// <summary>
    /// Représente les services d'un espace de travail.
    /// </summary>
    public class PersonManager : IPersonManager
    {
        private static readonly ILog Logger = LogManager.GetLogger(typeof(PersonManager));

        private readonly Data.Contracts.IApplicationUnitOfWork _uow;

        /// <summary>
        /// Initialise une nouvelle instance de la classe <see cref="PersonManager"/>.
        /// </summary>
        /// <param name="uow">Unité de travail de l'application.</param>
        public PersonManager(Data.Contracts.IApplicationUnitOfWork uow)
        {
            _uow = uow;
        }

        /// <inheritdoc/>
        public async Task<PersonDetail> CreateAsync(PersonDetail entity, string password)
        {
            if (await AccountUtils.AccountExists(entity.Email, entity.Phone, _uow))
            {
                throw new ExistingAccountException("Account already exists");
            }

            var user = entity.ToNewEntity<PersonDetail, User>();
            PasswordHashSalt passwordHashSalt = PasswordUtils.EncryptPassword(password);
            user.PasswordHash = passwordHashSalt.Hash;
            user.PasswordSalt = passwordHashSalt.Salt;
            user.Status = UserStatus.Active;
            user = await _uow.UserStore.CreateAsync(user);

            var person = entity.ToNewEntity<PersonDetail, Person>();
            person.UserId = user.Id;
            person = await _uow.PersonStore.CreateAsync(person);

            await _uow.BasketStore.CreateAsync(new Basket
            {
                UserId = entity.UserId,
                Status = BasketStatus.Empty,
                CreationTime = DateTime.UtcNow
            });

            var personDetail = person.ToDetail<Person, PersonDetail>();
            personDetail = personDetail.PatchEntity(user);

            return personDetail;
        }

        /// <inheritdoc/>
        public async Task<PersonDetail> UpdateAsync(PersonDetail entity)
        {
            var person = await _uow.PersonStore.FindIncludeAsync<Person>("User", x => x.Id == entity.Id, x => x);
            person.User.FirstName = entity.FirstName;
            person.User.Name = entity.Name;
            person.User.Email = entity.Email;
            person.User.Phone = entity.Phone;
            person.User.Status = entity.Status;

            person.Address = entity.Address;
            person.BirthDate = entity.BirthDate;
            person.Civility = entity.Civility;
            person.Coordinate = entity.Coordinate;

            await _uow.PersonStore.UpdateAsync(person);
            await _uow.UserStore.UpdateAsync(person.User);

            return entity;
        }

        /// <inheritdoc/>
        public async Task<Person> DeleteAsync(Guid id)
        {
            var person = await _uow.PersonStore.FindIncludeAsync<Person>("User", x => x.Id == id, x => x);
            person.User.Status =  UserStatus.Deleted;
            await _uow.UserStore.UpdateAsync(person.User);
            return person;
        }

        /// <inheritdoc/>
        public async Task<bool> ExistsAsync(Expression<Func<Person, bool>> whereExpression)
        {
            return await _uow.PersonStore.ExistsAsync(whereExpression);
        }

        /// <inheritdoc/>
        public async Task<PersonDetail> FindAsync(Guid id, Guid requestingUserId)
        {
            var person = await _uow.PersonStore.FindIncludeAsync<Person>("User", x => x.Id == id || x.UserId == id, x => x);
            var personDetail = person.ToNewEntity<Person, PersonDetail>();
            personDetail = personDetail.PatchEntity(person.User);

            personDetail.IsNetworkUser = await _uow.CircleStore.ExistsAsync(x => ((x.UserId == person.UserId && x.LinkedUserId == requestingUserId) || (x.LinkedUserId == person.UserId && x.UserId == requestingUserId)) && x.Status == CircleStatus.Active);
            personDetail.IsRequestedUser = await _uow.CircleStore.ExistsAsync(x => x.LinkedUserId == person.UserId && x.UserId == requestingUserId && x.Status == CircleStatus.Requested);
            personDetail.IsAwaitingUser = await _uow.CircleStore.ExistsAsync(x => x.UserId == person.UserId && x.LinkedUserId == requestingUserId && x.Status == CircleStatus.Requested);
            personDetail.IsDeletedUser = await _uow.CircleStore.ExistsAsync(x => ((x.UserId == person.UserId && x.LinkedUserId == requestingUserId) || (x.LinkedUserId == person.UserId && x.UserId == requestingUserId)) && x.Status == CircleStatus.Inactive);

            var circles = await _uow.CircleStore.FindAllAsync(x => x.PersonId == person.Id || x.LinkedPersonId == person.Id);

            foreach (Circle c in circles)
            {
                var p = await _uow.PersonStore.FindAsync(c.PersonId);
                var pesonItem = p.ToNewEntity<Person, PersonItem>();

                if (c.Status == CircleStatus.Requested && c.UserId == requestingUserId)
                {
                    personDetail.RequestedCircle.Add(pesonItem);
                }
                else if (c.Status == CircleStatus.Requested && c.LinkedUserId == requestingUserId)
                {
                    personDetail.AwaitingCircle.Add(pesonItem);
                }
                else if (c.Status == CircleStatus.Active)
                {
                    personDetail.ConfirmedCircle.Add(pesonItem);
                }
                else if (c.Status == CircleStatus.Inactive)
                {
                    personDetail.DeletedCircle.Add(pesonItem);
                }
            }

            var photos = await _uow.PhotoStore.FindAllAsync(x => x.ReferenceId == person.Id && x.ReferenceType == PhotoReferenceType.Person);

            foreach (Photo p in photos)
            {
                var photoItem = p.ToNewEntity<Photo, PhotoItem>();
                personDetail.Photos.Add(photoItem);
            }

            var videos = await _uow.VideoStore.FindAllAsync(x => x.ReferenceId == person.Id && x.ReferenceType == VideoReferenceType.Person);

            foreach (Video v in videos)
            {
                var videoItem = v.ToNewEntity<Video, VideoItem>();
                personDetail.Videos.Add(videoItem);
            }

            var commands = await _uow.CommandStore.FindAllAsync(x => x.PersonId == person.Id);

            foreach (Command c in commands)
            {
                var commandItem = c.ToNewEntity<Command, CommandItem>();
                personDetail.OrderedCommands.Add(commandItem);
            }

            return personDetail;
        }

        /// <inheritdoc/>
        public async Task<PersonDetail> FindAsync(Expression<Func<Person, bool>> whereExpression, Guid requestingUserId)
        {
            var person = await _uow.PersonStore.FindAsync(whereExpression);

            if (person != null)
            {
                return await FindAsync(person.Id, requestingUserId);
            }

            return null;
        }

        /// <inheritdoc/>
        public DefaultSearchResults<PersonItem> GetPersonListAsync(int pageIndex, int pageSize, Dictionary<string, string> filters)
        {
            var filteredRequest = GetFilteredPersonQuery(filters);
            var filteredPersons = (pageIndex == -1) ? filteredRequest.ToList() : filteredRequest.Skip(pageIndex * pageSize).Take(pageSize).ToList();

            var rows = new List<PersonItem>();
            foreach (Person person in filteredPersons)
            {
                rows.Add(new PersonItem
                {
                    Id = person.Id,
                    UserId = person.UserId,
                    Name = person.User.Name,
                    FirstName = person.User.FirstName,
                    Email = person.User.Email,
                    Phone = person.User.Phone,
                    BirthDate = person.BirthDate,
                    Civility = person.Civility,
                    StatusName = EnumUtils.GetNameOfUserStatus(person.User.Status)
                });
            }

            return new DefaultSearchResults<PersonItem>
            {
                Page = pageIndex,
                CountPerPage = pageSize,
                TotalCount = filteredRequest.Count(),
                Results = rows
            };
        }

        /// <inheritdoc/>
        public DefaultSearchResults<PersonItem> GetCircleRequestList(Guid requestingUserId, int pageIndex, int pageSize, Dictionary<string, string> filters)
        {
            var filteredRequest = GetFilteredPersonQuery(filters);

            IQueryable<Circle> circleQuery = _uow.CircleStore.GetQuery();
            var personIdList = circleQuery.Where(x => x.LinkedUserId == requestingUserId && x.Status == CircleStatus.Requested).Select(o => o.PersonId).ToList();
            filteredRequest = filteredRequest.Where(x => personIdList.Contains(x.Id) && x.UserId != requestingUserId);

            var filteredPersons = (pageIndex == -1) ? filteredRequest.ToList() : filteredRequest.Skip(pageIndex * pageSize).Take(pageSize).ToList();

            var rows = new List<PersonItem>();
            foreach (Person person in filteredPersons)
            {
                var circleStatus = circleQuery.Where(x => (x.UserId == requestingUserId && x.LinkedPersonId == person.Id) || (x.PersonId == person.Id && x.LinkedUserId == requestingUserId)).ToList().FirstOrDefault();

                CircleStatus? test = circleStatus != default(Circle) ? circleStatus.Status : CircleStatus.Active;

                var personItem = new PersonItem
                {
                    Id = person.Id,
                    UserId = person.UserId,
                    Name = person.User.Name,
                    FirstName = person.User.FirstName,
                    Email = person.User.Email,
                    Phone = person.User.Phone,
                    BirthDate = person.BirthDate,
                    Civility = person.Civility,
                    StatusName = EnumUtils.GetNameOfUserStatus(person.User.Status)
                };

                if (circleStatus != default(Circle)) {
                    personItem.CircleStatus = circleStatus.Status;
                }

                rows.Add(personItem);
            }

            return new DefaultSearchResults<PersonItem>
            {
                Page = pageIndex,
                CountPerPage = pageSize,
                TotalCount = filteredRequest.Count(),
                Results = rows
            };
        }

        /// <inheritdoc/>
        public DefaultSearchResults<PersonItem> GetCircleSuggestionList(Guid requestingUserId, int pageIndex, int pageSize, Dictionary<string, string> filters)
        {
            var filteredRequest = GetFilteredPersonQuery(filters);

            IQueryable<Circle> circleQuery = _uow.CircleStore.GetQuery();
            var personList = circleQuery.Where(x => (x.UserId == requestingUserId && x.Status == CircleStatus.Active) || (x.LinkedUserId == requestingUserId && x.Status == CircleStatus.Active) || (x.UserId == requestingUserId && x.Status == CircleStatus.Inactive) || (x.LinkedUserId == requestingUserId && x.Status == CircleStatus.Inactive) || (x.LinkedUserId == requestingUserId && x.Status == CircleStatus.Requested));
            var personIdList = personList.Select(o => o.PersonId).Union(personList.Select(o => o.LinkedPersonId)).ToList();
            filteredRequest = filteredRequest.Where(x => !personIdList.Contains(x.Id) && x.UserId != requestingUserId);

            var filteredPersons = (pageIndex == -1) ? filteredRequest.ToList() : filteredRequest.Skip(pageIndex * pageSize).Take(pageSize).ToList();

            var rows = new List<PersonItem>();
            foreach (Person person in filteredPersons)
            {
                var circleStatus = circleQuery.Where(x => (x.UserId == requestingUserId && x.LinkedPersonId == person.Id) || (x.PersonId == person.Id && x.LinkedUserId == requestingUserId)).ToList().FirstOrDefault();

                CircleStatus? test = circleStatus != default(Circle) ? circleStatus.Status : CircleStatus.Active;

                var personItem = new PersonItem
                {
                    Id = person.Id,
                    UserId = person.UserId,
                    Name = person.User.Name,
                    FirstName = person.User.FirstName,
                    Email = person.User.Email,
                    Phone = person.User.Phone,
                    BirthDate = person.BirthDate,
                    Civility = person.Civility,
                    StatusName = EnumUtils.GetNameOfUserStatus(person.User.Status)
                };

                if (circleStatus != default(Circle))
                {
                    personItem.CircleStatus = circleStatus.Status;
                }

                rows.Add(personItem);
            }

            return new DefaultSearchResults<PersonItem>
            {
                Page = pageIndex,
                CountPerPage = pageSize,
                TotalCount = filteredRequest.Count(),
                Results = rows
            };
        }

        /// <inheritdoc/>
        public DefaultSearchResults<PersonItem> GetNetworkList(Guid requestingUserId, int pageIndex, int pageSize, Dictionary<string, string> filters)
        {
            var filteredRequest = GetFilteredPersonQuery(filters);

            IQueryable<Circle> circleQuery = _uow.CircleStore.GetQuery();
            var personList = circleQuery.Where(x => (x.UserId == requestingUserId && x.Status == CircleStatus.Active) || (x.LinkedUserId == requestingUserId && x.Status == CircleStatus.Active));
            var personIdList = personList.Select(o => o.PersonId).Union(personList.Select(o => o.LinkedPersonId)).ToList();
            filteredRequest = filteredRequest.Where(x => personIdList.Contains(x.Id) && x.UserId != requestingUserId);

            if (filters.ContainsKey("excludeCommunityId") && !string.IsNullOrEmpty(filters["excludeCommunityId"]))
            {
                IQueryable<Jonction> jonctionQuery = _uow.JonctionStore.GetQuery();
                var excludeCommunityId = new Guid(filters["excludeCommunityId"]);
                var userToExcludeList = jonctionQuery.Where(x => x.CommunityId == excludeCommunityId);
                var userToExcludeIdList = userToExcludeList.Select(o => o.UserId);
                filteredRequest = filteredRequest.Where(x => !userToExcludeIdList.Contains(x.UserId));
            }

            var filteredPersons = (pageIndex == -1) ? filteredRequest.ToList() : filteredRequest.Skip(pageIndex * pageSize).Take(pageSize).ToList();

            var rows = new List<PersonItem>();
            foreach (Person person in filteredPersons)
            {
                var circleStatus = circleQuery.Where(x => (x.UserId == requestingUserId && x.LinkedPersonId == person.Id) || (x.PersonId == person.Id && x.LinkedUserId == requestingUserId)).ToList().FirstOrDefault();

                CircleStatus? test = circleStatus != default(Circle) ? circleStatus.Status : CircleStatus.Active;

                var personItem = new PersonItem
                {
                    Id = person.Id,
                    UserId = person.UserId,
                    Name = person.User.Name,
                    FirstName = person.User.FirstName,
                    Email = person.User.Email,
                    Phone = person.User.Phone,
                    BirthDate = person.BirthDate,
                    Civility = person.Civility,
                    StatusName = EnumUtils.GetNameOfUserStatus(person.User.Status)
                };

                if (circleStatus != default(Circle))
                {
                    personItem.CircleStatus = circleStatus.Status;
                }

                rows.Add(personItem);
            }

            return new DefaultSearchResults<PersonItem>
            {
                Page = pageIndex,
                CountPerPage = pageSize,
                TotalCount = filteredRequest.Count(),
                Results = rows
            };
        }

        /// <inheritdoc/>
        public async Task<PersonDetail> RegisterAsync(RegisterPersonRequest registerPersonInfo)
        {
            if (await AccountUtils.AccountExists(registerPersonInfo.Person.User.Email, registerPersonInfo.Person.User.Phone, _uow))
            {
                throw new ExistingAccountException("Account already exists");
            }

            var person = registerPersonInfo.Person;
            var user = person.User;
            PasswordHashSalt passwordHashSalt = PasswordUtils.EncryptPassword(registerPersonInfo.Password);
            user.PasswordHash = passwordHashSalt.Hash;
            user.PasswordSalt = passwordHashSalt.Salt;
            user.Status = UserStatus.Active;
            person.User.Type = UserType.Person;
            user = await _uow.UserStore.CreateAsync(user);

            person.UserId = user.Id;
            person = await _uow.PersonStore.CreateAsync(person);

            await _uow.BasketStore.CreateAsync(new Basket
            {
                UserId = person.UserId,
                Status = BasketStatus.Empty,
                CreationTime = DateTime.UtcNow
            });

            var personDetail = person.ToDetail<Person, PersonDetail>();
            personDetail = personDetail.PatchEntity(user);

            return personDetail;
        }

        /// <inheritdoc/>
        public async Task<Circle> RequestCircleAsync(Guid id, Guid linkedId)
        {
            Circle circle = null;

            if (!await _uow.CircleStore.ExistsAsync(x => x.PersonId == id && x.LinkedPersonId == linkedId))
            {
                var person = await _uow.PersonStore.FindAsync(x => x.Id == id);
                var linkedPerson = await _uow.PersonStore.FindAsync(x => x.Id == linkedId);

                circle = await _uow.CircleStore.CreateAsync(new Circle
                {
                    UserId = person.UserId,
                    PersonId = person.Id,
                    LinkedUserId = linkedPerson.UserId,
                    LinkedPersonId = linkedPerson.Id,
                    Status = CircleStatus.Requested
                });
            }

            return circle;
        }

        /// <inheritdoc/>
        public async Task<Circle> ConfirmCircleAsync(Guid id, Guid linkedId)
        {
            Circle circle = await _uow.CircleStore.FindAsync(x => x.PersonId == id && x.LinkedPersonId == linkedId);

            if (circle != null)
            {
                circle.Status = CircleStatus.Active;
                circle = await _uow.CircleStore.UpdateAsync(circle);
            }

            return circle;
        }

        /// <inheritdoc/>
        public async Task<Circle> CancelCircleAsync(Guid id, Guid linkedId)
        {
            Circle circle = await _uow.CircleStore.FindAsync(x => x.PersonId == id && x.LinkedPersonId == linkedId);

            if (circle == null)
            {
                circle = await _uow.CircleStore.FindAsync(x => x.PersonId == linkedId && x.LinkedPersonId == id);
            }

            if (circle != null)
            {
                circle.Status = CircleStatus.Inactive;
                circle = await _uow.CircleStore.UpdateAsync(circle);
            }

            return circle;
        }

        /// <inheritdoc/>
        public async Task<Circle> DeleteCircleAsync(Guid id, Guid linkedId)
        {
            Circle circle = await _uow.CircleStore.FindAsync(x => x.PersonId == id && x.LinkedPersonId == linkedId);

            if (circle == null)
            {
                circle = await _uow.CircleStore.FindAsync(x => x.PersonId == linkedId && x.LinkedPersonId == id);
            }

            if (circle != null)
            {
                circle = await _uow.CircleStore.DeleteAsync(circle.Id);
            }

            return circle;
        }

        private IQueryable<Person> GetFilteredPersonQuery(Dictionary<string, string> filters)
        {
            IQueryable<Person> personQuery = _uow.PersonStore.GetQuery("User");

            foreach (string key in filters.Keys)
            {
                if (string.IsNullOrEmpty(filters[key])) continue;

                switch (key)
                {
                    case "phone":
                        personQuery = _uow.PersonStore.FilterQuery(personQuery, x => x.User.Phone.StartsWith(filters[key]));
                        break;

                    case "email":
                        personQuery = _uow.PersonStore.FilterQuery(personQuery, x => x.User.Email.StartsWith(filters[key]));
                        break;

                    case "firstName":
                        personQuery = _uow.PersonStore.FilterQuery(personQuery, x => x.User.FirstName.StartsWith(filters[key]));
                        break;

                    case "name":
                        personQuery = _uow.PersonStore.FilterQuery(personQuery, x => x.User.Name.StartsWith(filters[key]));
                        break;

                    case "status":
                        personQuery = _uow.PersonStore.FilterQuery(personQuery, x => x.User.Status == (UserStatus)int.Parse(filters[key]));
                        break;
                }
            }

            return personQuery;
        }
    }
}
