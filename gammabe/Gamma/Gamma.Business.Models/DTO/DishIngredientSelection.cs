using System.Collections.Generic;

namespace Gamma.Business.Models.DTO
{
    public class DishIngredientSelection
    {
        public DishIngredientSelection()
        {
            SelectedIngredients = new List<IngredientSelection>();
        }

        public DishItem Dish { get; set; }

        public List<IngredientSelection> SelectedIngredients { get; }
    }
}
