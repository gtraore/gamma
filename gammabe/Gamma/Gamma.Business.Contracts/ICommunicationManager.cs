using Gamma.Business.Models.Requests;
using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Threading.Tasks;

namespace Gamma.Business.Contracts
{
    /// <summary>
    /// Interface de ICommunicationManager.
    /// </summary>
    public interface ICommunicationManager
    {
        /// <summary>
        /// Crée une communication.
        /// </summary>
        /// <param name="communication">La communication.</param>
        Task<List<Data.Entities.Communication>> CreateAsync(Data.Entities.Communication communication, SendCommunicationMode mode, Dictionary<string, string> messageParams);

        /// <summary>
        /// Modifie une communication.
        /// </summary>
        /// <param name="communication">La communication.</param>
        /// <returns>La communication modifiée.</returns>
        Task<Data.Entities.Communication> UpdateAsync(Data.Entities.Communication communication);

        /// <summary>
        /// Supprime une communication.
        /// </summary>
        /// <param name="communicationId">L'Id de la communication.</param>
        /// <returns>La communication supprimé.</returns>
        Task<Data.Entities.Communication> DeleteAsync(Guid communicationId);

        /// <summary>
        /// Obtient la liste des communications.
        /// </summary>
        /// <returns>La liste des communications.</returns>
        Task<IEnumerable<Data.Entities.Communication>> GetCommunicationListAsync();

        /// <summary>
        /// Vérifie l'existance d'une communication.
        /// </summary>
        /// <param name="whereExpression">Les critères de recherche.</param>
        /// <returns>La liste des caractéristiques possibles.</returns>
        Task<bool> ExistsAsync(Expression<Func<Data.Entities.Communication, bool>> whereExpression);

        /// <summary>
        /// Obtient une communication.
        /// </summary>
        /// <param name="id">L'Id de la communication.</param>
        /// <returns>La communication voulue.</returns>
        Task<Data.Entities.Communication> FindAsync(Guid id);

        /// <summary>
        /// Crée une liste de communications.
        /// </summary>
        /// <param name="senderUserId">L'Id de l'émétteur.</param>
        /// <param name="templateCode">Le code du template.</param>
        /// <param name="mode">Le mode de communication.</param>
        /// <param name="userIds">La liste des ids des récepteurs.</param>
        /// <param name="saveTemplate">L'indicateur d'enregistrement du template.</param>
        Task CreateManyAsync(Guid senderUserId, string templateCode, SendCommunicationMode mode, List<Guid> userIds, bool saveTemplate);
    }
}
