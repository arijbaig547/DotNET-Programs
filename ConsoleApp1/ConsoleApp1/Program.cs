class Animal
{
    public void Eat()
    {
        Console.WriteLine("This Animal Eats");
    }
}
class Dog : Animal
{
    public void Bark()
    {
        Console.WriteLine("The Dog Barks");
    }
}

class Program
{
    static void Main()
    {
        Dog mydog = new Dog();
        mydog.Eat();
        mydog.Bark();
    }
}