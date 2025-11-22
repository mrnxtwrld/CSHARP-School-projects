using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Abstract_Class_Demo_App
{
    class Cake : BakedGoods
    {
        public override void Bake()
        {
            
        }
        public override void MixIngredients()
        {
            throw new NotImplementedException();
        }
    }
}
