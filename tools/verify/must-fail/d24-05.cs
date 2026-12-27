// CLAIM: d24 slide 11 — Derived d = b: downcast without explicit cast is a compile error, even if the object is a Derived
using System;

class Base { }
class Derived : Base { }

class Program
{
    static void Main()
    {
        Base b = new Derived();
        Derived d = b;
        Console.WriteLine(d);
    }
}
