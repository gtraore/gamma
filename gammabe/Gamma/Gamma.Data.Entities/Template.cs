using Gamma.Data.Entities.Enums;
using System;

namespace Gamma.Data.Entities
{
    /// <summary>
    /// Représente un template dans l'espace de travail.
    /// </summary>
    /// <remarks>
    /// Version 1.0: Ajout de l'objet reference.
    /// </remarks>
    public class Template
    {
        /// <summary>
        /// Obtient ou définit l'Id du template.
        /// </summary>
        public Guid Id { get; set; }

        /// <summary>
        /// Obtient ou définit le type du template.
        /// </summary>
        public TemplateType Type { get; set; }

        /// <summary>
        /// Obtient ou définit le code du template.
        /// </summary>
        public string Code { get; set; }

        /// <summary>
        /// Obtient ou définit le sujet du template.
        /// </summary>
        public string Subject { get; set; }

        /// <summary>
        /// Obtient ou définit le message du template.
        /// </summary>
        public string Message { get; set; }

        /// <summary>
        /// Obtient ou définit le statut du template.
        /// </summary>
        public TemplateStatus Status { get; set; }

        /// <summary>
        /// Obtient ou définit la date de création de la donnée.
        /// </summary>
        public DateTime CreationTime { get; set; }
    }
}
