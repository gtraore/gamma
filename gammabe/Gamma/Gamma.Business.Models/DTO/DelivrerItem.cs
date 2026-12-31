using System;
using Gamma.Data.Entities.Enums;

namespace Gamma.Business.Models.DTO
{
    /// <summary>
    /// Représente un livreur dans l'espace de travail.
    /// </summary>
    /// <remarks>
    /// Version 1.0: Ajout de l'objet reference.
    /// </remarks>
    public class DelivrerItem
    {
        /// <summary>
        /// Obtient ou définit l'Id du livreur.
        /// </summary>
        public Guid Id { get; set; }

        /// <summary>
        /// Obtient ou définit l'Id de l'utilisateur associé au livreur.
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
        /// Obtient ou définit la civilité du livreur.
        /// </summary>
        public string Civility { get; set; }

        /// <summary>
        /// Obtient ou définit la date de naissance du livreur.
        /// </summary>
        public DateTime BirthDate { get; set; }
		
        /// <summary>
        /// Obtient ou définit le nombre de notes positives du livreur.
        /// </summary>
        public int PositiveCount { get; set; }
		
        /// <summary>
        /// Obtient ou définit le nombre de notes négatives du livreur.
        /// </summary>
        public int NegativeCount { get; set; }

        /// <summary>
        /// Obtient ou définit le nom du type de livreur.
        /// </summary>
        public string TypeName { get; set; }

        /// <summary>
        /// Obtient ou définit le nom du statut de l'utilisateur.
        /// </summary>
        public string StatusName { get; set; }
    }
}
