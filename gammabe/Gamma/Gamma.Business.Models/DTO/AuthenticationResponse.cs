using Gamma.Data.Entities;
using System;

namespace Gamma.Business.Models.DTO
{
    /// <summary>
    /// Représente une réponse d'authentification dans l'espace de travail.
    /// </summary>
    /// <remarks>
    /// Version 1.0: Ajout de l'objet reference.
    /// </remarks>
    public class AuthenticationResponse
    {

        /// <summary>
        /// Obtient ou définit l'id de l'utilisateur.
        /// </summary>
        public Guid Id { get; set; }

        /// <summary>
        /// Obtient ou définit l'id de la référence de l'utilisateur.
        /// </summary>
        public Guid? ReferenceId { get; set; }

        /// <summary>
        /// Obtient ou définit le nom de l'utilisateur.
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// Obtient ou définit le prénom de l'utilisateur.
        /// </summary>
        public string FirstName { get; set; }

        /// <summary>
        /// Obtient ou définit l'identifiant de l'utilisateur.
        /// </summary>
        public string Identifier { get; set; }

        /// <summary>
        /// Obtient ou définit le type de l'utilisateur.
        /// </summary>
        public string Type { get; set; }

        /// <summary>
        /// Obtient ou définit l'accès de l'utilisateur.
        /// </summary>
        public string Access { get; set; }

        /// <summary>
        /// Obtient ou définit le token de l'utilisateur.
        /// </summary>
        public string Token { get; set; }

        /// <summary>
        /// Obtient ou définit la date d'expiration du token.
        /// </summary>
        public string ExpirationTime { get; set; }

        public AuthenticationResponse(User user, string token, string expirationTime, Guid? referenceId)
        {
            Id = user.Id;
            ReferenceId = referenceId;
            FirstName = user.FirstName;
            Name = user.Name;
            Identifier = user.Email;
            Type = (user.Type == Data.Entities.Enums.UserType.Employee) ? "employee" : ((user.Type == Data.Entities.Enums.UserType.Delivrer) ? "delivrer" : ((user.Type == Data.Entities.Enums.UserType.Provider) ? "provider" : "person"));
            Access = "administrateur";
            Token = token;
            ExpirationTime = expirationTime;
        }
    }
}
