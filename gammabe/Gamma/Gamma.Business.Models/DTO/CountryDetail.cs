using Gamma.Data.Entities.Enums;
using System;
using System.Collections.Generic;

namespace Gamma.Business.Models.DTO
{
    public class CountryDetail
    {
        public CountryDetail()
        {
            Citizens = new List<CitizenItem>();
        }

        public Guid Id { get; set; }
        public string Name { get; set; }
        public string Guidline { get; set; }
        public CountryStatus Status { get; set; }
        public List<CitizenItem> Citizens { get; }
    }
}
