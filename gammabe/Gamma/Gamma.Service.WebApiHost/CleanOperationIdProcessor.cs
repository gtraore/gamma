using NSwag.Generation.Processors.Contexts;
using NSwag.Generation.Processors;

namespace Gamma.Service.WebApiHost
{
    public class CleanOperationIdProcessor : IOperationProcessor
    {
        public bool Process(OperationProcessorContext context)
        {
            // On remplace l'OperationId généré (ex: "User_GetAll") 
            // par le nom simple de la méthode dans le code (ex: "GetAll")
            context.OperationDescription.Operation.OperationId = context.MethodInfo.Name;

            return true;
        }
    }
}
