// CLAIM: d19 HW Q4 (E) — count++ in Circle's constructor with private static count in Shape: count is private
using System;

class Shape
{
    private static int count = 0;
    public Shape() { count++; }
    public static int GetCount() { return count; }
}
class Circle : Shape
{
    public Circle()
    {
        count++;   // ERROR
    }
}
class Program
{
    static void Main()
    {
        Circle c = new Circle();
        Console.WriteLine(Shape.GetCount());
    }
}
