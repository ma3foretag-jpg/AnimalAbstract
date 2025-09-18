namespace AnimalAbstract
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Dog dog = new Dog();
            Cat cat = new Cat();


            Console.WriteLine("==Dog==");

            dog.MakeSound(); //måste
            dog.Sleeper();//frivilligt
            dog.Eat();

            Console.WriteLine("==Cat==");
            cat.MakeSound();
            cat.Sleeper();
            cat.Eat();

        }
    }
}
