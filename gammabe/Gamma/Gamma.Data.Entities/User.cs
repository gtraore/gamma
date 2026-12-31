using Gamma.Data.Entities.Enums;
using SoftFluent.ComponentModel.DataAnnotations;
using System;
using System.Text.Json.Serialization;

namespace Gamma.Data.Entities
{
    /// <summary>
    /// Représente un utilisateur dans l'espace de travail.
    /// </summary>
    /// <remarks>
    /// Version 1.0: Ajout de l'objet reference.
    /// </remarks>
    public class User
    {
        /// <summary>
        /// Obtient ou définit l'Id de l'utilisateur.
        /// </summary>
        public Guid Id { get; set; }

        /// <summary>
        /// Obtient ou définit le nom de famille de l'utilisateur.
        /// </summary>
        [Encrypted]
        public string Name { get; set; }

        /// <summary>
        /// Obtient ou définit le prénom de l'utilisateur.
        /// </summary>
        [Encrypted]
        public string FirstName { get; set; }

        /// <summary>
        /// Obtient ou définit le type d'utilisateur.
        /// </summary>
        public UserType Type { get; set; }

        /// <summary>
        /// Obtient ou définit le courriel de l'utilisateur.
        /// </summary>
        public string Email { get; set; }

        /// <summary>
        /// Obtient ou définit le téléphone de l'utilisateur.
        /// </summary>
        public string Phone { get; set; }

        /// <summary>
        /// Obtient ou définit le mot de passe Hash de l'utilisateur.
        /// </summary>
        [JsonIgnore]
        public string PasswordHash { get; set; }

        /// <summary>
        /// Obtient ou définit le mot de passe Salt de l'utilisateur.
        /// </summary>
        [JsonIgnore]
        public string PasswordSalt { get; set; }

        /// <summary>
        /// Obtient ou définit le statut de l'utilisateur.
        /// </summary>
        public UserStatus Status { get; set; }

        /// <summary>
        /// Obtient ou définit la date de création de la donnée.
        /// </summary>
        public DateTime CreationTime { get; set; }
    }
}
