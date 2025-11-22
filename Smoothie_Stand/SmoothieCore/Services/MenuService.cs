using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SmoothieCore.Models;

namespace SmoothieCore.Services
{
    public class MenuService
    {
        public IReadOnlyList<Ingredients> Ingredients { get; }
        public IReadOnlyList<Recipe> Recipes { get; }
        public MenuService()
        {
Ingredients = new[]
            {
            new Ingredients("Banana", 0.40,89),
            new Ingredients("Strawberry", 0.90,33),
            new Ingredients("BlueBerry", 1.20,57),
            new Ingredients("Oat Milk", 0.50,23),
            new Ingredients("Greek Yoguhrt", 0.80,70),
            new Ingredients("Spinch", 0.30,45),
            new Ingredients("Banana", 1.40,384),
            };
            var banana = Ingredients.First(i => i.Name == "Banana");
            var strawb = Ingredients.First(i => i.Name == "Strawberry");
            var blueb = Ingredients.First(i => i.Name == "Blueberry");
            var oatmilk = Ingredients.First(i => i.Name == "Oat Milk");
            var yoguhrt = Ingredients.First(i => i.Name == "Greek Yoghurt");
            var honey = Ingredients.First(i => i.Name == "Honey");
            var spinach = Ingredients.First(i => i.Name == "Spinach");

            Recipes = new[]
            {
                new Recipe("Berry Blast", new[]
            {
                new RecipeItem(strawb, 80),
                new RecipeItem(blueb, 70),
                new RecipeItem(yoguhrt, 60),
                new RecipeItem(oatmilk, 60),

            }),
                   new Recipe("Green power", new[]
            {
                new RecipeItem(banana, 50),
                new RecipeItem(spinach, 70),
                new RecipeItem(honey, 20),
                new RecipeItem(oatmilk, 60),

            })

            };
        }

    }
}
