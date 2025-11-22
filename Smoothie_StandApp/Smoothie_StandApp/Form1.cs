using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.ComponentModel.Design;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Smoothie_StandApp
{
    public partial class Form1: Form
    {//provide the available recipes and ingredients
        //will be readonly as we create it only once
        private readonly MenuService menu = new();

        //the recipe currently selected in the combo box; nullable operator in case there is no selection
        private Recipe? _selectedRecipe;
        
        //shows he list of items in the UI
        //observableCollection: ensures the UI refreshes when we add / reset
        private readonly ObservableCollection<RecipeItem

        public Form1()
        {
            InitializeComponent();
        }

        private void AddBananabtn_Click(object sender, EventArgs e)
        {// adds 30g of banana to the selected recipe
         //look-up the banana ingredient by name
            var banana = menu.Ingredients.First(i => i.Name == "Banana");
            var existing = _liveItems.FirstOrDefault(x => x.Ingredient.Name == "banana");
            if (banana != null)
            {
                // add 30g to the recipe
                banana.Grams += 30;
                // update the list view
                UpdateListView();
            }
        }

        private void MenuRESETbtn_Click(object sender, EventArgs e)
        {

        }
    }
}
