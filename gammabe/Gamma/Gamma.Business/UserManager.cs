using Gamma.Business.Contracts;
using Gamma.Business.Helpers;
using Gamma.Business.Models;
using Gamma.Data.Contracts;
using Gamma.Data.Entities;
using Gamma.Data.Entities.Enums;
using log4net;
using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Threading.Tasks;

namespace Gamma.Business
{
    /// <summary>
    /// Représente les services d'un espace de travail.
    /// </summary>
    public class UserManager : IUserManager
    {
        private static readonly ILog Logger = LogManager.GetLogger(typeof(UserManager));

        private readonly IApplicationUnitOfWork _uow;

        /// <summary>
        /// Initialise une nouvelle instance de la classe <see cref="UserManager"/>.
        /// </summary>
        /// <param name="uow">Unité de travail de l'application.</param>
        public UserManager(IApplicationUnitOfWork uow)
        {
            _uow = uow;
        }

        /// <inheritdoc/>
        public async Task<User> CreateAsync(User entity, string password)
        {
            PasswordHashSalt passwordHashSalt = PasswordUtils.EncryptPassword(password);

            entity.PasswordHash = passwordHashSalt.Hash;
            entity.PasswordSalt = passwordHashSalt.Salt;
            entity.Status = UserStatus.Active;
            entity.CreationTime = DateTime.UtcNow;

            return await _uow.UserStore.CreateAsync(entity);
        }

        /// <inheritdoc/>
        public async Task<User> UpdatePassword(User user, string newPassword)
        {
            PasswordHashSalt passwordHashSalt = PasswordUtils.EncryptPassword(newPassword);

            user.PasswordHash = passwordHashSalt.Hash;
            user.PasswordSalt = passwordHashSalt.Salt;

            return await _uow.UserStore.UpdateAsync(user);
        }

        /// <inheritdoc/>
        public async Task<User> UpdateIdentifier(User user, string newEmail, string newPhone)
        {
            bool checkEmail = user.Email != newEmail && !string.IsNullOrEmpty(newEmail);
            bool checkPhone = user.Phone != newPhone && !string.IsNullOrEmpty(newPhone);
            if (await _uow.UserStore.ExistsAsync(x => (checkEmail && x.Email == newEmail) || (checkPhone && x.Phone == newPhone)))
            {
                return null;
            }

            user.Email = string.IsNullOrEmpty(newEmail) ? null : newEmail;
            user.Phone = string.IsNullOrEmpty(newPhone) ? null : newPhone;
            return await _uow.UserStore.UpdateAsync(user);
        }

        /// <inheritdoc/>
        public async Task<User> UpdateAsync(User entity)
        {
            return await _uow.UserStore.UpdateAsync(entity);
        }

        /// <inheritdoc/>
        public async Task<User> DeleteAsync(Guid id)
        {
            return await _uow.UserStore.DeleteAsync(id);
        }

        /// <inheritdoc/>
        public async Task<bool> ExistsAsync(Expression<Func<User, bool>> whereExpression)
        {
            return await _uow.UserStore.ExistsAsync(whereExpression);
        }

        /// <inheritdoc/>
        public async Task<User> FindAsync(Guid id)
        {
            return await _uow.UserStore.FindAsync(id);
        }

        /// <inheritdoc/>
        public async Task<User> FindAsync(Expression<Func<User, bool>> whereExpression)
        {
            return await _uow.UserStore.FindAsync(whereExpression);
        }
    }
}
