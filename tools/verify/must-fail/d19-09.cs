// CLAIM: d19 HW Q4 (A) — Shape: public string Info(); Circle: public override string Info(): base method is not virtual
using System;

class Shape
{
    public string Info() { return "shape"; }
}
class Circle : Shape
{
    public override string Info() { return "circle"; }   // ERROR
}
class Program
{
    static void Main()
    {
        Console.WriteLine(new Circle().Info());
    }
}
