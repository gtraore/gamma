using Gamma.Data.Entities.Enums;
using System;

namespace Gamma.Data.Entities
{
    /// <summary>
    /// Représente un employé dans l'espace de travail.
    /// </summary>
    /// <remarks>
    /// Version 1.0: Ajout de l'objet reference.
    /// </remarks>
    public class Employee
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
        /// Obtient ou définit l'utilisateur associé à l'employé.
        /// </summary>
        public User User { get; set; }

        /// <summary>
        /// Obtient ou définit la date de création de la donnée.
        /// </summary>
        public DateTime CreationTime { get; set; }
    }
}
