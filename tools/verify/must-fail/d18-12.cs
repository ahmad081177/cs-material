// CLAIM: d18 slide 21 (c) — Third() without : base(5): the implicit base() needs Second(), which does not exist
using System;

class First
{
    protected int x;
    public First(int x) { this.x = x; Console.WriteLine("First " + x); }
}
class Second : First
{
    public Second(int x) : base(x * 2) { Console.WriteLine("Second " + x); }
}
class Third : Second
{
    public Third() { Console.WriteLine("Third " + x); }   // INVALID: ": base(5)" removed -> no Second()
}
class Program
{
    static void Main()
    {
        new Third();
    }
}
