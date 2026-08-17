namespace Demo05.Coping
{
    internal class Person : ICloneable
    {

        public string Name;
        public int Age;
        public Address HomeAddress;

        public static int PersonCount;          // static field: shared by every Person, not per-instance
        public static string DefaultCity;

        public decimal Salary;

        //  Used to perform one-time initialization
        static Person()
        {
            // Static Constructor: Runs automatically only once,
            // before the first static member or instance of Person is used.
            DefaultCity = "Cairo";     // Initializes static fields/properties.

            // Salary = 11000; // Invalid: Salary is an instance member, not a static member.
            Console.WriteLine("Static Constructor");
        }


        // Static Method : 
        // Belongs to the class, not to a specific object.
        // Can be called directly using the class name.
        public static Person CreateGuest()
        {
            // Create and return a new Person object with default Guest information.
            return new Person("Guest", 0, new Address(DefaultCity));
        }



        #region Constructors 
        public Person(string name, int age, Address homeAddress)
        {
            Name = name;
            Age = age;
            HomeAddress = homeAddress;
            PersonCount++;
        }

        // Needed by System.Text.Json when deep-copying via serialization.
        public Person()
        {
            PersonCount++;

        }

        // Copy Constructor
        public Person(Person other)
        {
            Name = other.Name;
            Age = other.Age;
            HomeAddress = new Address(other.HomeAddress.City); // new object, not shared
            PersonCount++;

        }
        #endregion

        public Person DeepCopy()
        {
            Person person = (Person)MemberwiseClone();
            person.HomeAddress = new Address(HomeAddress.City);
            return person;
        }

        public object Clone()
        {
            //return new Person(this.Name, this.Age, this.HomeAddress);
            return MemberwiseClone();
        }


        public override string ToString()
        {
            return $"{Name}, {Age}, {HomeAddress.City}";
        }
        // Shallow Copy Using MemberwiseClone From Object 
        public Person ShallowCopy()
        {
            return (Person)MemberwiseClone();
        }


    }
}
