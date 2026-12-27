// CLAIM: d23 slide 12 — protected int c (not static) but BBB writes AAA.c: a non-static field needs an object
using System;

public class AAA
{
    protected int c;
    public AAA() { }
}

public class BBB : AAA
{
    public int GetC()
    {
        return AAA.c;   // the claimed error
    }
}

class Program
{
    static void Main()
    {
        BBB b = new BBB();
        Console.WriteLine(b.GetC());
    }
}
