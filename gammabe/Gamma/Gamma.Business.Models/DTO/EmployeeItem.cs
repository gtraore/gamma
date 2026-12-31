using System;

namespace Gamma.Business.Models.DTO
{
    /// <summary>
    /// Représente un employé dans l'espace de travail.
    /// </summary>
    /// <remarks>
    /// Version 1.0: Ajout de l'objet reference.
    /// </remarks>
    public class EmployeeItem
    {
        /// <summary>
        /// Obtient ou définit l'Id de l'employé.
        /// </summary>
        public Guid Id { get; set; }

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
        /// Obtient ou définit le courriel de l'utilisateur.
        /// </summary>
        public string Email { get; set; }

        /// <summary>
        /// Obtient ou définit le téléphone de l'utilisateur.
        /// </summary>
        public string Phone { get; set; }

        /// <summary>
        /// Obtient ou définit le nom de l'accès de l'employé.
        /// </summary>
        public string AccessName { get; set; }

        /// <summary>
        /// Obtient ou définit le nom du statut de l'utilisateur.
        /// </summary>
        public string StatusName { get; set; }
    }
}
