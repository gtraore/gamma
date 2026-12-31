using Gamma.Data.Entities.Enums;
using System;
using System.Text.Json.Serialization;

namespace Gamma.Business.Models.DTO
{
    /// <summary>
    /// Représente un employé dans l'espace de travail.
    /// </summary>
    /// <remarks>
    /// Version 1.0: Ajout de l'objet reference.
    /// </remarks>
    public class EmployeeDetail
    {
        /// <summary>
        /// Obtient ou définit l'Id de l'employé.
        /// </summary>
        public Guid Id { get; set; }

        /// <summary>
        /// Obtient ou définit l'accès de l'employé.
        /// </summary>
        public EmployeeAccess Access { get; set; }

        /// <summary>
        /// Obtient ou définit l'Id de l'utilisateur associé à l'employé.
        /// </summary>
        public Guid UserId { get; set; }

        /// <summary>
        /// Obtient ou définit le nom de famille de l'utilisateur.
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// Obtient ou définit le prénom de l'utilisateur.
        /// </summary>
        public string FirstName { get; set; }

        /// <summary>
        /// Obtient ou définit le type d'utilisateur.
        /// </summary>
        public UserType UserType { get; set; }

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
        public DateTime UserCreationTime { get; set; }

        /// <summary>
        /// Obtient ou définit la date de création de la donnée.
        /// </summary>
        public DateTime CreationTime { get; set; }
    }
}
