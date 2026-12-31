using System.Collections.Generic;
using Gamma.Data.Entities;

namespace Gamma.Business.Models.DTO
{
    public class DishSelection
    {
        public DishSelection()
        {
            SelectedDishes = new List<DishIngredientSelection>();
        }

        public DishCategory Category { get; set; }

        public List<DishIngredientSelection> SelectedDishes { get; }
    }
}
