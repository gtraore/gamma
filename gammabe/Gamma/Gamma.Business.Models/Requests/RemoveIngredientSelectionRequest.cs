using System;

namespace Gamma.Business.Models.Requests
{
    public class RemoveIngredientSelectionRequest
    {
        public Guid UserId { get; set; }
        public Guid DishId { get; set; }
        public Guid IngredientId { get; set; }
    }
}
