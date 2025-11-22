using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SmoothieCore.Models;

namespace SmoothieCore.Services
{
    public static class PricingService
        //cost per 100g calculation
    {
        public static double GetCost(Recipe recipe) => recipe.Items.Sum(i => i.Ingredients.CostPer100g * (i.Grams / 100));
    }
}
