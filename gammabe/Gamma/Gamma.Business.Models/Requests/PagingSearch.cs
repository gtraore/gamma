using Gamma.Data.Entities.Enums;
using System.Collections.Generic;

namespace Gamma.Business.Models.Requests
{
    public class PagingSearch
    {
        public int PageIndex { get; set; }

        public int PageSize { get; set; }

        public Dictionary<string, string> Filters { get; set; }

        public Sort Sort { get; set; }

        public MessageType MessageType { get; set; }

        public PublicationType PublicationType { get; set; }

        public InteractionReferenceType InteractionReferenceType { get; set; }
    }
}
