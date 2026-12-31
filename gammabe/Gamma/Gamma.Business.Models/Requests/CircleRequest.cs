using System;

namespace Gamma.Business.Models.Requests
{
    /// <summary>
    /// Représente une requête de liens entre personnes dans l'espace de travail.
    /// </summary>
    /// <remarks>
    /// Version 1.0: Ajout de l'objet reference.
    /// </remarks>
    public class CircleRequest
    {
        /// <summary>
        /// Obtient ou définit l'id de la personne initiatrice.
        /// </summary>
        public Guid Id { get; set; }

        /// <summary>
        /// Obtient ou définit l'id de la personne liée.
        /// </summary>
        public Guid LinkedId { get; set; }
    }
}
