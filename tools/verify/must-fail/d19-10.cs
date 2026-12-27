// CLAIM: d19 HW Q4 (B) — Circle: public override string Info(int r): different signature, no suitable method to override
using System;

class Shape
{
    public virtual string Info() { return "shape"; }
}
class Circle : Shape
{
    public override string Info(int r) { return "circle " + r; }   // ERROR
}
class Program
{
    static void Main()
    {
        Console.WriteLine(new Circle().Info());
    }
}
