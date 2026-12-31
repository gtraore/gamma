using Gamma.Data.Entities.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace Gamma.Data.Entities
{
    /// <summary>
    /// Représente l'entité de paiement.
    /// </summary>
    /// <remarks>
    /// Version 1.0: Ajout de l'objet reference.
    /// </remarks>
    public class Transaction
    {
        /// <summary>
        /// Obtient ou définit l'Id du paiement.
        /// </summary>
        public Guid Id { get; set; }
        /// <summary>
        /// Obtient ou définit l'Id de l'utilisateur associé au paiement.
        /// </summary>
        public Guid UserId { get; set; }
        /// <summary>
        /// Obtient ou définit l'utilisateur associé au paiement.
        /// </summary>
        public User User { get; set; }
        /// <summary>
        /// Obtient ou définit l'Id de la session du test.
        /// </summary>
        public Guid ServiceId { get; set; }
        /// <summary>
        /// Obtient ou définit la session du test.
        /// </summary>
        //public Service Service { get; set; }
        /// <summary>
        /// Obtient ou définit le mode du paiement (p.ex: Carte bancaire, Orange Money).
        /// </summary>
        public TransactionMode Mode { get; set; }
        /// <summary>
        /// Obtient ou définit le statut de la transaction.
        /// </summary>
        public TransactionStatus Status { get; set; }
        /// <summary>
        /// Obtient ou définit le montant de la transaction.
        /// </summary>
        public decimal Amount { get; set; }
        /// <summary>
        /// Obtient ou définit la currencie de la transaction.
        /// </summary>
        public string Currency { get; set; }
        /// <summary>
        /// Obtient ou définit notification token.
        /// </summary>
        public string NotificationToken { get; set; }
        /// <summary>
        /// Obtient ou définit l'heure de la transaction.
        /// </summary>
        public DateTime? TransactionTime { get; set; }
        /// <summary>
        /// Obtient ou définit id de la requete.
        /// </summary>
        public string OrderId { get; set; }
        /// <summary>
        /// Obtient ou définit id de la transaction.
        /// </summary>
        public string TransactionId { get; set; }
        /// <summary>
        /// Obtient ou définit la date de création de la donnée.
        /// </summary>
        public DateTime CreationTime { get; set; }
    }
}
