using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using Gamma.Data.Entities.Enums;

namespace Gamma.Business.Models.DTO
{
    /// <summary>
    /// Représente une personne dans l'espace de travail.
    /// </summary>
    /// <remarks>
    /// Version 1.0: Ajout de l'objet reference.
    /// </remarks>
    public class PersonDetail
    {
        public PersonDetail()
        {
            RequestedCircle = new List<PersonItem>();
            ConfirmedCircle = new List<PersonItem>();
            DeletedCircle = new List<PersonItem>();
            AwaitingCircle = new List<PersonItem>();
            Photos = new List<PhotoItem>();
            Videos = new List<VideoItem>();
            OrderedCommands = new List<CommandItem>();
        }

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
        /// Obtient ou définit le statut de lien avec l'utilisateur.
        /// </summary>
        public CircleStatus? CircleStatus { get; set; }

        /// <summary>
        /// Obtient ou définit la date de création de la donnée.
        /// </summary>
        public DateTime UserCreationTime { get; set; }

        /// <summary>
        /// Obtient ou définit la civilité de la personne.
        /// </summary>
        public string Civility { get; set; }

        /// <summary>
        /// Obtient ou définit la date de naissance de la personne.
        /// </summary>
        public DateTime BirthDate { get; set; }

        /// <summary>
        /// Obtient ou définit les coordonnées de la personne.
        /// </summary>
        public string Coordinate { get; set; }

        /// <summary>
        /// Obtient ou définit l'adresse de la personne.
        /// </summary>
        public string Address { get; set; }

        /// <summary>
        /// Obtient ou définit la date de création de la donnée.
        /// </summary>
        public DateTime CreationTime { get; set; }

        public bool IsNetworkUser { get; set; }

        public bool IsDeletedUser { get; set; }

        public bool IsRequestedUser { get; set; }

        public bool IsAwaitingUser { get; set; }

        public BasketDetail Basket { get; set; }

        public List<PersonItem>  RequestedCircle { get; }

        public List<PersonItem> ConfirmedCircle { get; }

        public List<PersonItem> DeletedCircle { get; }

        public List<PersonItem> AwaitingCircle { get; }

        public List<PhotoItem> Photos { get; }

        public List<VideoItem> Videos { get; }

        public List<CommandItem> OrderedCommands { get; }
    }
}
