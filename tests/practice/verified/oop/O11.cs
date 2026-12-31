using System;
public class Box
{
    private int width;
    public Box(int width) { this.width = width; }
    public int GetWidth() { return width; }
    public void SetWidth(int w) { width = w; }
}
public class ColorBox : Box
{
    private string color;
    public ColorBox(int width, string color) : base(width) { this.color = color; }
    public ColorBox(string color) : this(1, color) { }
    public string GetColor() { return color; }
}
public class P
{
    static void Main()
    {
        Box[] boxes = new Box[2];
        boxes[0] = new Box(4);
        boxes[1] = new ColorBox(6, "red");
        ColorBox c = new ColorBox("blue");
        Console.WriteLine(boxes[0].GetWidth() + " " + boxes[1].GetWidth() + " " + c.GetWidth() + " " + c.GetColor());
        Console.WriteLine(((ColorBox)boxes[1]).GetColor());
    }
}
