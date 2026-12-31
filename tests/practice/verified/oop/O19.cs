using System;
public class Computer { public Computer() { } }
public class Tablet : Computer { public void Touch() { Console.WriteLine("touch"); } }
public class Laptop : Computer { public void Open() { Console.WriteLine("open"); } }
public class P
{
    static void Main()
    {
        Computer c1 = new Tablet();
        Computer c2 = new Laptop();
        Tablet t = new Tablet();
        Computer x = t;
        Tablet y = (Tablet)c1;
        ((Tablet)c1).Touch();
        try { Tablet z = (Tablet)c2; } catch (InvalidCastException) { Console.WriteLine("InvalidCast"); }
        Console.WriteLine(c2 is Tablet);
        if (c1 is Tablet) ((Tablet)c1).Touch();
        if (c2 is Tablet) ((Tablet)c2).Touch(); else Console.WriteLine("no");
    }
}
