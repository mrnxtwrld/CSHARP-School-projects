namespace Abstract_Class_Demo_App
{
     class Program
    {
        static void Main(string[] args)
        {
            //create an object for each of the child class
            //syntax: abstractClassName objectName = new  childClassConstructormethod();
            //invoke the methods associated to the class

            //baking the bread
            BakedGoods bread = new Bread();
            bread.PreheatOven();//this will call the method from the abstract class
            bread.MixIngredients(); //this will call the unique method implementation froom the child
            bread.Bake();// this will call the unique method implemnetation from the child class

            Console.WriteLine();
            
        }
    }
}
