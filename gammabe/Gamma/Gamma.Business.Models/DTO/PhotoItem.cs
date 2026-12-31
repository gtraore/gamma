using Gamma.Data.Entities.Enums;
using System;

namespace Gamma.Business.Models.DTO
{
    public class PhotoItem
    {
        public Guid Id { get; set; }
        public Guid ReferenceId { get; set; }
        public PhotoReferenceType ReferenceType { get; set; }
        public string Title { get; set; }
        public string FilePath { get; set; }
        public string UserName { get; set; }
        public string StatusName { get; set; }
    }
}
