//// See https://aka.ms/new-console-template for more information
//using System;

//class Animal
//{
//    public void Eat()
//    {
//        Console.WriteLine("Animal is eating");
//    }
//}

//class Dog : Animal
//{
//    public void Bark()
//    {
//        Console.WriteLine("Dog is barking");
//    }
//}

//class Program
//{
//    static void Main()
//    {
//        Dog d = new Dog();

//        d.Eat();   // Inherited from Animal
//        d.Bark();  // Dog's own method
//        Console.ReadLine();
//    }
//}


// inheritance
//using System;
//class Animal
//{
//    public void Eat()
//    {
//        Console.WriteLine("Animal is eating");
//        Console.ReadLine();
//    }
//}
//class Dog : Animal
//{
//    public void Bark()
//    {
//        Console.WriteLine("Dog is Barking");
//        Console.ReadLine();
//    }
//}
//class Program
//{
//    static void Main()
//    {
//        Dog d = new Dog();
//        d.Eat();
//        d.Bark();
//    }
   
//}

using System;
class person
{
    public void name()
    {
        Console.WriteLine("name:Ishpreet");
        Console.ReadLine();
    }
}
 class Student : person
{
    public void ShowRollNo()
    {
        Console.WriteLine("Roll No: 23");
        Console.ReadLine();
    }
}

class Program
{
    static void Main()
    {
        Student s = new Student();

        s.name();  
        s.ShowRollNo();   
    }
}
