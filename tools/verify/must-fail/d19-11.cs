// CLAIM: d19 HW Q4 (D) — public override void ToString() in Circle: ToString returns string, not void
using System;

class Shape
{
    public virtual string Info() { return "shape"; }
}
class Circle : Shape
{
    public override void ToString()   // ERROR: return type must be string
    {
        Console.WriteLine("circle");
    }
}
class Program
{
    static void Main()
    {
        Console.WriteLine(new Circle().Info());
    }
}
