using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SmoothieCore.Models;

namespace SmoothieCore.Services
{
    public static class NutritionService
    {
        public static double GetCost(Recipe recipe) => recipe.Items.Sum(i => i.Ingredients.CaloriesPer100g * (i.Grams / 100));
    }
}
