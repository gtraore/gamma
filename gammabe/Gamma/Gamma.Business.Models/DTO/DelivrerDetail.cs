using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using Gamma.Data.Entities.Enums;

namespace Gamma.Business.Models.DTO
{
    /// <summary>
    /// Représente un livreur dans l'espace de travail.
    /// </summary>
    /// <remarks>
    /// Version 1.0: Ajout de l'objet reference.
    /// </remarks>
    public class DelivrerDetail
    {
        public DelivrerDetail()
        {
            DeliveredCommands = new List<CommandItem>();
        }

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

        public List<CommandItem> DeliveredCommands { get; }
    }
}
