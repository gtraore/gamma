using System;
using System.Collections.Generic;
using Gamma.Data.Entities.Enums;

namespace Gamma.Business.Models.DTO
{
    /// <summary>
    /// Représente une commande dans l'espace de travail.
    /// </summary>
    /// <remarks>
    /// Version 1.0: Ajout de l'objet reference.
    /// </remarks>
    public class CommandDetail
    {
        public CommandDetail()
        {
            SelectedDishes = new List<DishSelection>();
            SelectedProducts = new List<ProductSelection>();
            SelectedTools = new List<ToolSelection>();
        }

        /// <summary>
        /// Obtient ou définit l'Id de la commande.
        /// </summary>
        public Guid Id { get; set; }

        /// <summary>
        /// Obtient ou définit l'Id de l'utilisateur du bénéficiaire de la commande.
        /// </summary>
        public Guid PersonUserId { get; set; }

        /// <summary>
        /// Obtient ou définit l'Id de l'utilisateur du fournisseur de la commande.
        /// </summary>
        public Guid ProviderUserId { get; set; }

        /// <summary>
        /// Obtient ou définit l'Id de l'utilisateur du livreur de la commande.
        /// </summary>
        public Guid? DelivrerUserId { get; set; }

        /// <summary>
        /// Obtient ou définit l'Id du bénéficiaire de la commande.
        /// </summary>
        public Guid PersonId { get; set; }

        /// <summary>
        /// Obtient ou définit l'Id du fournisseur de la commande.
        /// </summary>
        public Guid ProviderId { get; set; }

        /// <summary>
        /// Obtient ou définit l'Id du livreur de la commande.
        /// </summary>
        public Guid? DelivrerId { get; set; }
		
        /// <summary>
        /// Obtient ou définit le numéro de la commande.
        /// </summary>
        public string Number { get; set; }

        /// <summary>
        /// Obtient ou définit les coordonnées de départ de la commande.
        /// </summary>
        public string SourceCoordinate { get; set; }

        /// <summary>
        /// Obtient ou définit les coordonnées de destination de la commande.
        /// </summary>
        public string DestinationCoordinate { get; set; }

        /// <summary>
        /// Obtient ou définit les instructions de la commande.
        /// </summary>
        public string Instruction { get; set; }

        /// <summary>
        /// Obtient ou définit l'option de traitement de la commande.
        /// </summary>
        public CommandProcessOption ProcessOption { get; set; }

        /// <summary>
        /// Obtient ou définit l'option du délai de livraison de la commande.
        /// </summary>
        public DeliveryTimeOption DeliveryTimeOption { get; set; }

        /// <summary>
        /// Obtient ou définit la date de livraison de la commande.
        /// </summary>
        public DateTime? DeliveryTimeValue { get; set; }
		
        /// <summary>
        /// Obtient ou définit le statut de la commande.
        /// </summary>
        public CommandStatus Status { get; set; }

        /// <summary>
        /// Obtient ou définit la date de création de la donnée.
        /// </summary>
        public DateTime CreationTime { get; set; }

        public PersonItem Person { get; set; }

        public ProviderItem Provider { get; set; }

        public DelivrerItem Delivrer { get; set; }

        public List<DishSelection> SelectedDishes { get; }

        public List<ProductSelection> SelectedProducts { get; }

        public List<ToolSelection> SelectedTools { get; }
    }
}
