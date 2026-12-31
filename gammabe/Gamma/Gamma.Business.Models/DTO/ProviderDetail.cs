using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using Gamma.Data.Entities.Enums;

namespace Gamma.Business.Models.DTO
{
    /// <summary>
    /// Représente un fournisseur dans l'espace de travail.
    /// </summary>
    /// <remarks>
    /// Version 1.0: Ajout de l'objet reference.
    /// </remarks>
    public class ProviderDetail
    {
        public ProviderDetail()
        {
            Photos = new List<PhotoItem>();
            Videos = new List<VideoItem>();
            ProvidedCommands = new List<CommandItem>();
            ProvidedDishes = new List<DishItem>();
            ProvidedProducts = new List<ProductItem>();
            ProvidedTools = new List<ToolItem>();
        }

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

        public List<PhotoItem> Photos { get; }

        public List<VideoItem> Videos { get; }

        public List<CommandItem> ProvidedCommands { get; }

        public List<DishItem> ProvidedDishes { get; }

        public List<ProductItem> ProvidedProducts { get; }

        public List<ToolItem> ProvidedTools { get; }
    }
}
