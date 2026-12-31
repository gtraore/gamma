using System;
using System.Collections.Generic;
using Gamma.Data.Entities;

namespace Gamma.Business.Models.Requests
{
    public class UpdateDishIngredientsRequest
    {
        public Guid Id { get; set; }
        public List<DishIngredient> Ingredients { get; set; }
    }
}
