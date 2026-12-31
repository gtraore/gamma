using System.ComponentModel;

namespace Gamma.Data.Entities.Enums
{
    public enum IngredientType
    {
        [Description("Meat")]
        Meat = 1,
        [Description("Fruit")]
        Fruit = 2,
        [Description("Vegetable")]
        Vegetable = 3,
        [Description("Cheese")]
        Cheese = 4,
        [Description("Sauce")]
        Sauce = 5,
        [Description("Spice")]
        Spice = 6,
        [Description("PizzaBase")]
        PizzaBase = 7
    }
}
