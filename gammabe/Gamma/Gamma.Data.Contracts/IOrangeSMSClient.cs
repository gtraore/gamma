using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Gamma.Data.Entities.Orange;

namespace Gamma.Data.Contracts
{
    /// <summary>
    /// Représente les services offerts par le client Orange.
    /// </summary>
    public interface IOrangeSMSClient
    {
        /// <summary>
        /// Envoi un SMS.
        /// </summary>
        /// <param name="receiver">Le numéro de destinataire.</param>
        /// <param name="message">Le contenu du message.</param>
        /// <returns>Le résultat de l'envoi.</returns>
        Task<SMSResult> SendSMS(string receiver, string message);
    }
}
