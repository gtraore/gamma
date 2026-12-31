using Gamma.Data.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Threading.Tasks;

namespace Gamma.Data.Contracts
{
    /// <summary>
    /// Représente les services génériques d'accès aux données.
    /// </summary>
    public interface IGenericStore<Entity> where Entity : class
    {
        /// <summary>
        /// Crée une nouvelle entité.
        /// </summary>
        /// <param name="entity">L'entité à créer.</param>
        /// <returns>L'entité créée.</returns>
        Task<Entity> CreateAsync(Entity entity);

        /// <summary>
        /// Modifie une entité.
        /// </summary>
        /// <param name="entity">L'entité à modifier.</param>
        /// <returns>L'entité modifiée.</returns>
        Task<Entity> UpdateAsync(Entity entity);

        /// <summary>
        /// Supprime une entité.
        /// </summary>
        /// <param name="entityId">L'Id de l'entité à supprimer.</param>
        /// <returns>L'entité supprimée.</returns>
        Task<Entity> DeleteAsync(Guid entityId);

        /// <summary>
        /// Supprime une entité.
        /// </summary>
        /// <param name="entity">L'entité à supprimer.</param>
        /// <returns>L'entité supprimée.</returns>

        Task<Entity> DeleteAsync(Entity entity);

        /// <summary>
        /// Supprime un ensemble d'entités.
        /// </summary>
        /// <param name="whereExpression">Les critères de recherche.</param>
        /// <returns>Le résultat de l'exécution.</returns>
        Task<bool> DeleteAsync(Expression<Func<Entity, bool>> whereExpression);

        /// <summary>
        /// Obtient la liste des entités.
        /// </summary>
        /// <returns>La liste des entités.</returns>
        Task<IEnumerable<Entity>> AllAsync();

        /// <summary>
        /// Obtient la liste des entités pa pagination.
        /// </summary>
        /// <param name="pageIndex">L'index de la page.</param>
        /// <param name="pageSize">La taille des pages.</param>
        /// <returns>La liste des entités.</returns>
        Task<DefaultSearchResults<Entity>> AllPageAsync(int pageIndex, int pageSize);

        /// <summary>
        /// Vérifie l'existance d'entité.
        /// </summary>
        /// <param name="whereExpression">Les critères de recherche.</param>
        /// <returns>L'existance d'entité.</returns>
        Task<bool> ExistsAsync(Expression<Func<Entity, bool>> whereExpression);

        /// <summary>
        /// Obtient une entité.
        /// </summary>
        /// <param name="id">Le Id de l'entité.</param>
        /// <returns>L'entité voulue.</returns>
        Task<Entity> FindAsync(Guid id);

        /// <summary>
        /// Obtient une entité.
        /// </summary>
        /// <param name="whereExpression">Les critères de recherche.</param>
        /// <returns>L'entité voulue.</returns>
        Task<Entity> FindAsync(Expression<Func<Entity, bool>> whereExpression);

        /// <summary>
        /// Obtient une liste d'entités.
        /// </summary>
        /// <param name="whereExpression">Les critères de recherche.</param>
        /// <returns>La liste des entités.</returns>
        Task<IEnumerable<Entity>> FindAllAsync(Expression<Func<Entity, bool>> whereExpression);

        /// <summary>
        /// Obtient une liste d'entités par pagination.
        /// </summary>
        /// <param name="whereExpression">Les critères de recherche.</param>
        /// <param name="pageIndex">L'index de la page.</param>
        /// <param name="pageSize">La taille des pages.</param>
        /// <returns>La liste des entités.</returns>
        Task<DefaultSearchResults<Entity>> FindAllPageAsync(int pageIndex, int pageSize, Expression<Func<Entity, bool>> whereExpression);

        /// <summary>
        /// Obtient la liste des entités.
        /// </summary>
        /// <returns>La liste des entités.</returns>
        Task<Class> FindSelectAsync<Class>(Expression<Func<Entity, bool>> whereExpression, Expression<Func<Entity, object>> selectExpression) where Class : class;

        /// <summary>
        /// Obtient la liste des entités.
        /// </summary>
        /// <returns>La liste des entités.</returns>
        Task<IEnumerable<Class>> FindAllSelectAsync<Class>(Expression<Func<Entity, bool>> whereExpression, Expression<Func<Entity, object>> selectExpression) where Class : class;

        /// <summary>
        /// Obtient la liste des entités.
        /// </summary>
        /// <returns>La liste des entités.</returns>
        Task<IEnumerable<Class>> FindAllIncludeAsync<Class>(string linkedElements, Expression<Func<Entity, bool>> whereExpression, Expression<Func<Entity, object>> selectExpression) where Class : class;

        Task<IEnumerable<Class>> FindAllIncludeAsync<Class>(string linkedElements, Expression<Func<Entity, bool>> whereExpression) where Class : class;
        /// <summary>
        /// Obtient la liste des entités.
        /// </summary>
        /// <returns>La liste des entités.</returns>
        Task<Class> FindIncludeAsync<Class>(string linkedElements, Expression<Func<Entity, bool>> whereExpression, Expression<Func<Entity, object>> selectExpression) where Class : class;
        IQueryable<Entity> GetQuery();
        IQueryable<Entity> FilterQuery(IQueryable<Entity> query, Expression<Func<Entity, bool>> whereExpression);
        IQueryable<Entity> FilterQuery(IQueryable<Entity> query, string linkedElements, Expression<Func<Entity, bool>> whereExpression);
        IQueryable<Entity> GetQuery(string linkedElements);
        Task<int> CountAsync(Expression<Func<Entity, bool>> whereExpression);
        Task<int> CountIncludeAsync<Class>(string linkedElements, Expression<Func<Entity, bool>> whereExpression) where Class : class;
        Task<DefaultSearchResults<Entity>> AllPageAsync(IQueryable<Entity> query, int pageIndex, int pageSize);
        Task<IEnumerable<Class>> AllIncludeAsync<Class>(string linkedElements) where Class : class;
        IOrderedQueryable<Entity> OrderQuery<T>(IQueryable<Entity> query, Expression<Func<Entity, T>> keySelector, bool IsAscending = true);
        IOrderedQueryable<Entity> OrderQuery<T>(IOrderedQueryable<Entity> query, Expression<Func<Entity, T>> keySelector, bool IsAscending = true);
        Task<bool> ExistsIncludeAsync(string linkedElements, Expression<Func<Entity, bool>> whereExpression);
    }
}
