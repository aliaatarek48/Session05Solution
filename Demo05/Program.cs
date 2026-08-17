namespace Demo05
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Object Copying
            //int age1 = 30;
            //int age2 = age1;
            //age2 = 40;
            //Console.WriteLine($"age1: {age1}, age2: {age2}");

            //Person person1 = new Person("Ahmed", 30, new Address("Cairo"));
            //Person person2 = person1;
            //person2.Name = "Mohamed";
            //Console.WriteLine(person1);
            //Console.WriteLine(person2);
            #endregion

            #region Shallow Copy 
            //Person person1 = new Person("Ahmed", 30, new Address("Cairo"));
            ////Person person2;// = person1.Clone(); 

            //// Manual 
            ////Person person2 = new Person(person1.Name, person1.Age, person1.HomeAddress); // Shallow Copy

            //// Shallow Copy Using MemberwiseClone
            ////Person person2 = person1.ShallowCopy();
            ////Console.WriteLine($"Person 01 : {person1}");
            ////Console.WriteLine($"Person 02 : {person2}");
            ////person2.Age = 99;
            ////Console.WriteLine("After Changing Age");
            ////Console.WriteLine($"Person 01 : {person1}");
            ////Console.WriteLine($"Person 02 : {person2}");
            ////person2.HomeAddress.City = "Giza";
            ////Console.WriteLine("After Changing City");
            ////Console.WriteLine($"Person 01 : {person1}");
            ////Console.WriteLine($"Person 02 : {person2}");

            //// Shallow Copy Using Clone ICloneable Implementation
            //Person person2 = (Person)person1.Clone(); 
            #endregion

            #region Deep Copy 

            //Person person1 = new Person("Ahmed", 30, new Address("Cairo"));
            //// Example 1: Deep copy via our DeepCopy() method

            //Person person2 = person1.DeepCopy();
            //Console.WriteLine($"Person 01 : {person1}");
            //Console.WriteLine($"Person 02 : {person2}");
            //person2.Age = 99;
            //Console.WriteLine("After Changing Age");
            //Console.WriteLine($"Person 01 : {person1}");
            //Console.WriteLine($"Person 02 : {person2}");
            //person2.HomeAddress.City = "Giza";
            //Console.WriteLine("After Changing City");
            //Console.WriteLine($"Person 01 : {person1}");
            //Console.WriteLine($"Person 02 : {person2}");


            //// Example 2: Deep copy via the copy constructor.
            //Person person2 = new Person(person1);


            //// Example 3: Deep copy via serialization
            //Person person2 = PersonHelper.DeepCopy(person1);

            #endregion

            #region Static 

            //Person person = new Person();

            #region Static Field
            ////Console.WriteLine(person.PersonCount); // Can Not Access Static Member through Object 
            ////// The only Way To Access It Through Class Name 
            //Console.WriteLine(Person.PersonCount); // 1
            //Person newPerson = new Person();
            //Console.WriteLine(Person.PersonCount); // 2
            //Person person1 = new Person("Ahmed", 25, new Address("Cairo"));
            //Console.WriteLine(Person.PersonCount); // 3 
            #endregion

            //Person Guest01 = Person.CreateGuest();
            //Console.WriteLine(Guest01);


            #endregion

            #region Partial 

            //Report report = new Report("R01");
            //report.Generate(); 
            #endregion

            #region Extension Methods 
            //Person person = new Person("Karim", 20, new Address("Cairo"));
            //// These methods aren't defined in Person itself - they come from PersonExtensions.
            //Console.WriteLine(person.GetDisplayName());
            //Console.WriteLine($"IsAdult: {person.IsAdult()}");
            #endregion
        }
    }
}
