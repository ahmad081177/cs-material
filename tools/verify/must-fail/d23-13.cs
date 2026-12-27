// CLAIM: d23 slide 24 (quiz) — AAA has only AAA(int n); public BBB() { } implicitly calls AAA(), which does not exist
using System;

public class AAA
{
    protected int n;
    public AAA(int n) { this.n = n; }
}

public class BBB : AAA
{
    public BBB() { }   // the claimed error
}

class Program
{
    static void Main()
    {
        BBB b = new BBB();
        Console.WriteLine(b != null);
    }
}
