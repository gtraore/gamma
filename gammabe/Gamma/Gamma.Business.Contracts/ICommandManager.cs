using Gamma.Data.Entities;
using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Threading.Tasks;
using Gamma.Business.Models.DTO;

namespace Gamma.Business.Contracts
{
    /// <summary>
    /// Interface de ICommandManager.
    /// </summary>
    public interface ICommandManager
    {
        /// <summary>
        /// Crée une commande.
        /// </summary>
        /// <param name="command">La commande.</param>
        /// <returns>La commande créé.</returns>
        Task<CommandDetail> CreateAsync(CommandDetail command);
		
        /// <summary>
        /// Modifie une commande.
        /// </summary>
        /// <param name="command">La commande.</param>
        /// <returns>La commande modifié.</returns>
        Task<CommandDetail> UpdateAsync(CommandDetail command);

        /// <summary>
        /// Supprime une commande.
        /// </summary>
        /// <param name="commandId">L'Id de la commande.</param>
        /// <returns>La commande supprimé.</returns>
        Task<Command> DeleteAsync(Guid commandId);

        /// <summary>
        /// Vérifie l'existance d'une commande.
        /// </summary>
        /// <param name="whereExpression">Les critères de recherche.</param>
        /// <returns>L'existance de la commande.</returns>
        Task<bool> ExistsAsync(Expression<Func<Command, bool>> whereExpression);

        /// <summary>
        /// Obtient une commande.
        /// </summary>
        /// <param name="id">L'Id de la commande.</param>
        /// <returns>La commande voulu.</returns>
        Task<CommandDetail> FindAsync(Guid id);

        /// <summary>
        /// Obtient une commande.
        /// </summary>
        /// <param name="whereExpression">Les critères de recherche.</param>
        /// <returns>La commande voulu.</returns>
        Task<CommandDetail> FindAsync(Expression<Func<Command, bool>> whereExpression);
		
        /// <summary>
        /// Obtient la liste des commandes.
        /// </summary>
        /// <param name="pageIndex">L'index de la page.</param>
        /// <param name="pageSize">La taille des pages.</param>
        /// <param name="filters">Les filtres de recherche.</param>
        /// <returns>La liste des commandes.</returns>
        DefaultSearchResults<CommandItem> GetCommandListAsync(int pageIndex, int pageSize, Dictionary<string, string> filters);
    }
}
