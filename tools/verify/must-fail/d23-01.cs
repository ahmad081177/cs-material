// CLAIM: d23 slide 12 — private int num in AAA, but BBB uses num by name: private member not accessible in the derived class
using System;

public class AAA
{
    private int num;
    public AAA() { num = 0; }
}

public class BBB : AAA
{
    public int Twice()
    {
        return num * 2;   // the claimed error
    }
}

class Program
{
    static void Main()
    {
        BBB b = new BBB();
        Console.WriteLine(b.Twice());
    }
}
