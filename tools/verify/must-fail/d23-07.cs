// CLAIM: d23 slide 20 — count++ in the derived (GiftBox) constructor: count is private static in Box
using System;

public class Box
{
    private static int count = 0;
    protected int size;
    public Box() : this(10)
    {
    }
    public Box(int size)
    {
        this.size = size;
        count++;
    }
    public override string ToString()
    { return "#" + count + " size=" + size; }
}

public class GiftBox : Box
{
    private string color;
    public GiftBox(int size, string color) : base(size)
    {
        this.color = color;
        count++;   // the claimed error
    }
    public GiftBox(string color) : this(10, color)
    {
    }
    public override string ToString()
    {
        return base.ToString() + " color=" + color;
    }
}

class Program
{
    static void Main()
    {
        Box b3 = new GiftBox(6, "red");
        Console.WriteLine(b3);
    }
}
