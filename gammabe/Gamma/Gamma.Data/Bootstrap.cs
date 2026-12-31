using Gamma.Data.Contracts;
using log4net;
using Microsoft.Extensions.DependencyInjection;

namespace Gamma.Data
{
    public static class Bootstrap
    {
        private static readonly ILog Logger = LogManager.GetLogger(typeof(Bootstrap));

        /// <summary>
        /// Inject 'Data Access Layer' Objects.
        /// </summary>
        /// <param name="services">The services.</param>
        public static void InjectDataAccessLayer(this IServiceCollection services)
        {

        }
    }
}
