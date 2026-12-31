using Gamma.Business.Models;
using Gamma.Business.Models.Requests;
using Gamma.Data.Entities;
using Gamma.Data.Entities.Enums;
using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Threading.Tasks;
using Gamma.Business.Models.DTO;

namespace Gamma.Business.Contracts
{
    /// <summary>
    /// Interface de IPersonManager.
    /// </summary>
    public interface IPersonManager
    {
        /// <summary>
        /// Crée une personne.
        /// </summary>
        /// <param name="person">La personne.</param>
        /// <param name="password">Le mot de passe.</param>
        /// <returns>La personne créée.</returns>
        Task<PersonDetail> CreateAsync(PersonDetail person, string password);

        /// <summary>
        /// Modifie une personne.
        /// </summary>
        /// <param name="person">La personne.</param>
        /// <returns>La personne modifiée.</returns>
        Task<PersonDetail> UpdateAsync(PersonDetail person);

        /// <summary>
        /// Supprime une personne.
        /// </summary>
        /// <param name="personId">L'Id de la personne.</param>
        /// <returns>La personne supprimée.</returns>
        Task<Person> DeleteAsync(Guid personId);

        /// <summary>
        /// Vérifie l'existance d'une personne.
        /// </summary>
        /// <param name="whereExpression">Les critères de recherche.</param>
        /// <returns>La liste des caractéristiques possibles.</returns>
        Task<bool> ExistsAsync(Expression<Func<Person, bool>> whereExpression);

        /// <summary>
        /// Obtient une personne.
        /// </summary>
        /// <param name="id">L'Id de la personne.</param>
        /// <param name="requestingUserId">L'Id de l'utilisateur demandant la recherche.</param>
        /// <returns>La personne voulue.</returns>
        Task<PersonDetail> FindAsync(Guid id, Guid requestingUserId);

        /// <summary>
        /// Obtient une personne.
        /// </summary>
        /// <param name="whereExpression">Les critères de recherche.</param>
        /// <param name="requestingUserId">L'Id de l'utilisateur demandant la recherche.</param>
        /// <returns>La personne voulue.</returns>
        Task<PersonDetail> FindAsync(Expression<Func<Person, bool>> whereExpression, Guid requestingUserId);

        /// <summary>
        /// Obtient la liste des personnes.
        /// </summary>
        /// <param name="pageIndex">L'index de la page.</param>
        /// <param name="pageSize">La taille des pages.</param>
        /// <param name="filters">Les filtres de recherche.</param>
        /// <returns>La liste des personnes.</returns>
        DefaultSearchResults<PersonItem> GetPersonListAsync(int pageIndex, int pageSize, Dictionary<string, string> filters);

        /// <summary>
        /// Obtient la liste des personnes ayant envoyé une demande.
        /// </summary>
        /// <param name="requestingUserId">L'id de l'utilisateur demandeur.</param>
        /// <param name="pageIndex">L'index de la page.</param>
        /// <param name="pageSize">La taille des pages.</param>
        /// <param name="filters">Les filtres de recherche.</param>
        /// <returns>La liste des personnes.</returns>
        DefaultSearchResults<PersonItem> GetCircleRequestList(Guid requestingUserId, int pageIndex, int pageSize, Dictionary<string, string> filters);

        /// <summary>
        /// Obtient la liste des personnes suggérées.
        /// </summary>
        /// <param name="requestingUserId">L'id de l'utilisateur demandeur.</param>
        /// <param name="pageIndex">L'index de la page.</param>
        /// <param name="pageSize">La taille des pages.</param>
        /// <param name="filters">Les filtres de recherche.</param>
        /// <returns>La liste des personnes.</returns>
        DefaultSearchResults<PersonItem> GetCircleSuggestionList(Guid requestingUserId, int pageIndex, int pageSize, Dictionary<string, string> filters);

        /// <summary>
        /// Obtient la liste des personnes liées.
        /// </summary>
        /// <param name="requestingUserId">L'id de l'utilisateur demandeur.</param>
        /// <param name="pageIndex">L'index de la page.</param>
        /// <param name="pageSize">La taille des pages.</param>
        /// <param name="filters">Les filtres de recherche.</param>
        /// <returns>La liste des personnes.</returns>
        DefaultSearchResults<PersonItem> GetNetworkList(Guid requestingUserId, int pageIndex, int pageSize, Dictionary<string, string> filters);

        /// <summary>
        /// Enregistre une personne.
        /// </summary>
        /// <param name="registerPersonInfo">Les informations d'enregistrement.</param>
        /// <returns>L'employé enregistré.</returns>
        Task<PersonDetail> RegisterAsync(RegisterPersonRequest registerPersonInfo);

        /// <summary>
        /// Demande un lien entre personnes.
        /// </summary>
        /// <param name="id">L'Id de la personne initiatrice.</param>
        /// <param name="linkedId">L'Id de la personne liée.</param>
        /// <returns>Le lien demandé.</returns>
        Task<Circle> RequestCircleAsync(Guid id, Guid linkedId);

        /// <summary>
        /// Confirme un lien entre personnes.
        /// </summary>
        /// <param name="id">L'Id de la personne initiatrice.</param>
        /// <param name="linkedId">L'Id de la personne liée.</param>
        /// <returns>Le lien confirmé.</returns>
        Task<Circle> ConfirmCircleAsync(Guid id, Guid linkedId);

        /// <summary>
        /// Annule un lien entre personnes.
        /// </summary>
        /// <param name="id">L'Id de la personne initiatrice.</param>
        /// <param name="linkedId">L'Id de la personne liée.</param>
        /// <returns>Le lien annulé.</returns>
        Task<Circle> CancelCircleAsync(Guid id, Guid linkedId);

        /// <summary>
        /// Supprime un lien entre personnes.
        /// </summary>
        /// <param name="id">L'Id de la personne initiatrice.</param>
        /// <param name="linkedId">L'Id de la personne liée.</param>
        /// <returns>Le lien supprimé.</returns>
        Task<Circle> DeleteCircleAsync(Guid id, Guid linkedId);
    }
}
