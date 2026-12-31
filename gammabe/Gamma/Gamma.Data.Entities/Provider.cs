using System;

namespace Gamma.Data.Entities
{
    /// <summary>
    /// Représente un fournisseur dans l'espace de travail.
    /// </summary>
    /// <remarks>
    /// Version 1.0: Ajout de l'objet reference.
    /// </remarks>
    public class Provider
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
        /// Obtient ou définit les coordonnées du fournisseur.
        /// </summary>
        public string Coordinate { get; set; }

        /// <summary>
        /// Obtient ou définit l'adresse du fournisseur.
        /// </summary>
        public string Address { get; set; }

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
        /// Obtient ou définit la date de création de la donnée.
        /// </summary>
        public DateTime CreationTime { get; set; }

        /// <summary>
        /// Obtient ou définit l'utilisateur associé au fournisseur.
        /// </summary>
        public User User { get; set; }
    }
}
