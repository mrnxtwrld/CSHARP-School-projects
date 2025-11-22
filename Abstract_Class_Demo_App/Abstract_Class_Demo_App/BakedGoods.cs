using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Abstract_Class_Demo_App
{
    
    abstract class BakedGoods
    {
        //3 METHODS
        //( 1 method concrete (implementation)
        // 2 methods abstract in behaviour (has no method body)

        //concrete method - a shared method 
        //all baked goods preheat the oven the same way

        public void PreheatOven()
        {
            Console.WriteLine("Preheating oven to 180 degree...");
        }

        //abstract methods - each version of this method  will have unique implementation
        //every baked good has its own way of mixing and baking
        public abstract void MixIngredients();
        public abstract void Bake();
    }
}
