using System;

namespace Gamma.Data.Entities
{
    /// <summary>
    /// Représente une personne dans l'espace de travail.
    /// </summary>
    /// <remarks>
    /// Version 1.0: Ajout de l'objet reference.
    /// </remarks>
    public class Person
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

        /// <summary>
        /// Obtient ou définit l'utilisateur associé à la personne.
        /// </summary>
        public User User { get; set; }
    }
}
