using Gamma.Data.Entities.Enums;
using System;
using System.Collections.Generic;

namespace Gamma.Business.Models.DTO
{
    public class CitizenDetail
    {
        public CitizenDetail()
        {
            Countries = new List<CountryItem>();
        }

        public Guid Id { get; set; }
        public Guid UserId { get; set; }
        public Guid PersonId { get; set; }
        public CitizenStatus Status { get; set; }
        public List<CountryItem> Countries { get; }
    }
}
