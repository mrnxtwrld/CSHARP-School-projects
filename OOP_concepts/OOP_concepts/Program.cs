namespace OOP_concepts
{
    //access specificier class ClassName
    //{
    // attributes
    // methods()
    //} 

    public class Person
    { //attributes - characteristic
        public string name;
        public int age;

        //methods - things the class can do 
        public void Greet()
        {
            Console.WriteLine($"Hello, my name is {name} and I am {age} years");
        }
      //In  Java : chiLdClassName inherits parentClassName{}
      ////In C#: childClass : parentClassName{}
      public class Student : Person
        {
            //unique to the child as an attribute
             public string Grade { get; set; }
            public override void Greet()
            {
                Console.WriteLine($"Hello, my name is {Name} and I am  {Age} years and I am in grade {Grade}.")
            }
        }
    }
     class Program
    {
        static void Main(string[] args)
        {
            //ClassName objName = new Classerson();
            Person person1 = new Person();//created an object called 'person1'
            //set the attributes values for the object created above
            //objName.attribute = assigned value;
            person1.name = "Alice";
            person1.age = 20;

            //call a method that is associated to the object through the class blueprint
            person1.Greet();

            //create  a child object
            Student student1 = new Student();
            student1.Name = "Charlie";
            student1.Age = 4;
            student1.Grade = "000";

        }
    }
}
