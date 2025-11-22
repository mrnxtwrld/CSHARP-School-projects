using System.Linq.Expressions;

namespace Smart_Device_App
{
   public class SmartDevice
    {
        //encaulate the name prop
        private string name;

        //public prop to access the name field 
        public string Name { get { return name; } }

        //constructor to set device name
        public SmartDevice(string name)
        {
            this.name = name;
        }

        //Virtual method to activate the device 
        //this method will be overrriden by subclass
        public virtual void Activate()
        {
            Console.WriteLine($"{Name} is now active");
        }
            
    }
    
    //Light [attribute: intensity, colour,isOn]
    public class Light: SmartDevice
    {
        //Child class constructor , is needed as the SmartDevice class has a constructor method 
         public  Light(string name): base(name) { }
        public int Intensity { get; set; }
        public string Colour { get; set; }
        public bool isOn { get; private set; }

        public override void Activate()
        {
            // base.Activate(); //calling the parent method & its set behaviour
            isOn = !isOn; //toggle the state
            //? used here is reffered to as a tenary operatorr
            //used as a shortcut
            Console.WriteLine(isOn ? $"{Name} is now ON." : $"{Name} is now OFF.");
        }

    }


    //Speaker [attribute: vol, base ,mode]

    public class Speaker : SmartDevice
    {
        public Speaker(string name) : base(name)
        {
        }
        public int Volume { get; set; }
        public int Bass { get; set; }
        public string Mode { get; set; }

        public override void Activate()
        {
            Console.WriteLine($"{Name} is now playing music in {Mode} mode");
        }

    }
    //Thermostat [attribute: temp ,condition, powersaving]
    public class Thermostat : SmartDevice
    {
        public Thermostat(string name) : base(name)
        {
        }

        
        public string Condition { get; set; }
        public bool PowerSaving { get; set; }
        public int Temperature { get; private set; }



        // H/W: ovverride Active Method with an If-Else statement ideal temp & a conditional statement(21-25 degrees)
        public override void Activate()
           
        {
            try 
            {
                Console.WriteLine("Enter the desired temperature: ");
                int temp = Convert.ToInt32(Console.ReadLine());
                if (temp > 21 || temp < 25)// || OR; validates the inputbased on the condition
                {
                    throw new ArgumentOutOfRangeException("Temperature must be between 21 & 25 degree");
                }

                Temperature = temp;
                Console.WriteLine($"{Name} set to {Temperature}C");
            }
            catch (FormatException)
            {
                Console.WriteLine("Invalid input. Please enter a number");
            }
            //Catch (ClassExcep objOfClass){message to user for the exception seen}
            catch (ArgumentOutOfRangeException ex)
            {
                Console.WriteLine($"Error:{ex.Message}");
            }
        }
    }

}
