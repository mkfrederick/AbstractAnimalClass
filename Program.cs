namespace AbstractAnimalClass
{
    abstract class Animal
    {
        // Property
        public abstract string Name { get; set; }
        // Methods
        public abstract string Describe();
        public string whatAmI()
        {
            return "I am an animal";
        }
    }
    class Cat : Animal
    {
        public override string Name { get; set; }
        public override string Describe()
        {
            return "My name is " + Name + ". I am a cat.";
        }
        public Cat()
        {
            Name = "Some Cat";
        }
        public Cat(string n)
        {
            Name = n;
        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            Cat cat1 = new Cat();
            cat1.whatAmI();
            Console.WriteLine(cat1.Describe());

            Cat cat2 = new Cat("Walter");
            cat2.whatAmI();
            Console.WriteLine(cat2.Describe());
        }
    }
}
