using System;
using System.Collections.Generic;
using System.Text;

namespace Gamma.Data.Entities
{
    using System.Collections.Generic;

    /// <summary>
    /// Cette classe fournit les propriétés nécessaires au résultat d'une recherche de données
    /// pouvant être paginées. Cette classe est abstraite.
    /// </summary>
    /// <typeparam name="T"></typeparam>
    public abstract class BaseSearchResults<T>
    {
        /// <summary>
        /// Obtient ou définit le résultat de la recherche.
        /// </summary>
        public IEnumerable<T> Results { get; set; }

        /// <summary>
        /// Obtient le nombre de résultat de la recherche.
        /// </summary>
        /// <returns>Nombre de résultat</returns>
        public int ResultsCount()
        {
            if (Results == null)
            {
                return 0;
            }

            int i = 0;
            IEnumerator<T> enumerator = Results.GetEnumerator();
            while (enumerator.MoveNext())
            {
                i++;
            }

            return i;
        }

        /// <summary>
        /// Obtient ou définit le total de la recherche.
        /// </summary>
        public int TotalCount { get; set; }

        /// <summary>
        /// Obtient ou définit le nombre d'éléments par page de la recherche.
        /// </summary>
        public int CountPerPage { get; set; }

        /// <summary>
        /// Obtient ou définit la page de la recherche auquel correspond <see name="Results"/>.
        /// </summary>
        public int Page { get; set; }
    }
}
