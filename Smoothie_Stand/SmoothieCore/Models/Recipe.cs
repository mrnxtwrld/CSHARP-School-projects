using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmoothieCore.Models
{
    public class Recipe
    {
        public string Name { get; set; }
        public List<RecipeItem> Items { get; } = new();
        public Recipe(string name, IEnumerable<RecipeItem> items)
        {
            Name = name;
            Items.AddRange(items);
        }
    }
}
