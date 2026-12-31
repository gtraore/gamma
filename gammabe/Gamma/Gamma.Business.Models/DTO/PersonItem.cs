using Gamma.Data.Entities.Enums;
using System;

namespace Gamma.Business.Models.DTO
{
    /// <summary>
    /// Représente une personne dans l'espace de travail.
    /// </summary>
    /// <remarks>
    /// Version 1.0: Ajout de l'objet reference.
    /// </remarks>
    public class PersonItem
    {
        /// <summary>
        /// Obtient ou définit l'Id de la personne.
        /// </summary>
        public Guid Id { get; set; }

        /// <summary>
        /// Obtient ou définit l'Id de l'utilisateur associé à la personne.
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
        /// Obtient ou définit la civilité de la personne.
        /// </summary>
        public string Civility { get; set; }

        /// <summary>
        /// Obtient ou définit la date de naissance de la personne.
        /// </summary>
        public DateTime BirthDate { get; set; }

        /// <summary>
        /// Obtient ou définit le statut de lien avec l'utilisateur.
        /// </summary>
        public CircleStatus? CircleStatus { get; set; }

        /// <summary>
        /// Obtient ou définit le nom du statut de l'utilisateur.
        /// </summary>
        public string StatusName { get; set; }
    }
}
