// CLAIM: d23 slide 12 — forgetting public AAA(): a BBB constructor without base(...) implicitly calls AAA(), which does not exist
using System;

public class AAA
{
    protected int num;
    public AAA(int n) { num = n; }
}

public class BBB : AAA
{
    public BBB(int n) : base(n) { }
    public BBB() { }   // the claimed error: implicit base()
}

class Program
{
    static void Main()
    {
        BBB b = new BBB(3);
        Console.WriteLine(b != null);
    }
}
