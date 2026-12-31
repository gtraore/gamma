using System;
using Gamma.Data.Entities.Enums;

namespace Gamma.Data.Entities
{
    /// <summary>
    /// Représente un livreur dans l'espace de travail.
    /// </summary>
    /// <remarks>
    /// Version 1.0: Ajout de l'objet reference.
    /// </remarks>
    public class Delivrer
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
        /// Obtient ou définit la civilité du livreur.
        /// </summary>
        public string Civility { get; set; }

        /// <summary>
        /// Obtient ou définit la date de naissance du livreur.
        /// </summary>
        public DateTime BirthDate { get; set; }
		
        /// <summary>
        /// Obtient ou définit le type de livreur.
        /// </summary>
        public DelivrerType Type { get; set; }
		
        /// <summary>
        /// Obtient ou définit l'option du taux du livreur.
        /// </summary>
        public DelivrerRateOption RateOption { get; set; }
		
        /// <summary>
        /// Obtient ou définit la valeur du taux du livreur.
        /// </summary>
        public decimal RateValue { get; set; }
		
        /// <summary>
        /// Obtient ou définit la devise du taux du livreur.
        /// </summary>
        public string RateCurrency { get; set; }
		
        /// <summary>
        /// Obtient ou définit le nombre de notes positives du livreur.
        /// </summary>
        public int PositiveCount { get; set; }
		
        /// <summary>
        /// Obtient ou définit le nombre de notes négatives du livreur.
        /// </summary>
        public int NegativeCount { get; set; }
		
        /// <summary>
        /// Obtient ou définit la date de création de la donnée.
        /// </summary>
        public DateTime CreationTime { get; set; }

        /// <summary>
        /// Obtient ou définit l'utilisateur associé au livreur.
        /// </summary>
        public User User { get; set; }
    }
}
