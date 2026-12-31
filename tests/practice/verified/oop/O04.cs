using System;
public class Animal { public virtual string Sound() { return "..."; } }
public class Dog : Animal { public void Bark() { Console.WriteLine("Woof"); } }
public class Cat : Animal { }
public class P
{
    static void Main()
    {
        Animal a = new Dog();
        Animal b = new Cat();
        Dog d = new Dog();
        ((Dog)a).Bark();
        try { ((Dog)b).Bark(); } catch (InvalidCastException) { Console.WriteLine("InvalidCast"); }
        Animal c = d;
        try { Cat k = (Cat)a; } catch (InvalidCastException) { Console.WriteLine("InvalidCast2"); }
        if (a is Dog) ((Dog)a).Bark();
        if (b is Dog) ((Dog)b).Bark(); else Console.WriteLine("not dog");
        Dog dd = b as Dog; Console.WriteLine(dd == null);
    }
}
