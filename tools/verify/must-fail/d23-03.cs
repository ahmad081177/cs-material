// CLAIM: d23 slide 12 — public int Size(int k) used in the return of a bool method: no implicit int -> bool conversion
using System;

public class AAA
{
    public AAA() { }
    public int Size(int k) { return k; }
}

public class BBB : AAA
{
    public bool IsBig()
    {
        return Size(3);   // the claimed error
    }
}

class Program
{
    static void Main()
    {
        BBB b = new BBB();
        Console.WriteLine(b.IsBig());
    }
}
