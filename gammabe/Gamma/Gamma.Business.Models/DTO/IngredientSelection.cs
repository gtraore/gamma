using System;
using Gamma.Data.Entities;
using Gamma.Data.Entities.Enums;

namespace Gamma.Business.Models.DTO
{
    public class IngredientSelection
    {
        public Guid IngredientId { get; set; }

        public int Quantity { get; set; }

        public IncludeIngredientOption IncludeOption { get; set; }

        public decimal IncludePricing { get; set; }

        public Ingredient Ingredient { get; set; }
    }
}
