using System;

namespace Gamma.Business.Models.Requests
{
    /// <summary>
    /// Représente une requête sur les communautés dans l'espace de travail.
    /// </summary>
    /// <remarks>
    /// Version 1.0: Ajout de l'objet reference.
    /// </remarks>
    public class CommunityRequest
    {
        /// <summary>
        /// Obtient ou définit l'id de la personne faisnat la requête.
        /// </summary>
        public Guid Id { get; set; }

        /// <summary>
        /// Obtient ou définit l'id de la communauté.
        /// </summary>
        public Guid CommunityId { get; set; }
    }
}
