using System;

namespace Gamma.Business.Models.DTO
{
    /// <summary>
    /// Représente un fournisseur dans l'espace de travail.
    /// </summary>
    /// <remarks>
    /// Version 1.0: Ajout de l'objet reference.
    /// </remarks>
    public class ProviderItem
    {
        /// <summary>
        /// Obtient ou définit l'Id du fournisseur.
        /// </summary>
        public Guid Id { get; set; }

        /// <summary>
        /// Obtient ou définit l'Id de l'utilisateur associé au fournisseur.
        /// </summary>
        public Guid UserId { get; set; }

        /// <summary>
        /// Obtient ou définit le nom du fournisseur.
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// Obtient ou définit le nom de famille de l'utilisateur.
        /// </summary>
        public string UserName { get; set; }

        /// <summary>
        /// Obtient ou définit le prénom de l'utilisateur.
        /// </summary>
        public string UserFirstName { get; set; }

        /// <summary>
        /// Obtient ou définit le courriel de l'utilisateur.
        /// </summary>
        public string Email { get; set; }

        /// <summary>
        /// Obtient ou définit le téléphone de l'utilisateur.
        /// </summary>
        public string Phone { get; set; }

        /// <summary>
        /// Obtient ou définit le chemin de la photo du fournisseur.
        /// </summary>
        public string PhotoPath { get; set; }

        /// <summary>
        /// Obtient ou définit le nombre de notes positives du fournisseur.
        /// </summary>
        public int PositiveCount { get; set; }
		
        /// <summary>
        /// Obtient ou définit le nombre de notes négatives du fournisseur.
        /// </summary>
        public int NegativeCount { get; set; }

        /// <summary>
        /// Obtient ou définit le nom du statut de l'utilisateur.
        /// </summary>
        public string StatusName { get; set; }
    }
}
