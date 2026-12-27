// CLAIM: d22 HW Q3 (a) — string p1 = x.GetPainter(): reference type Exhibit has no GetPainter
using System;

class Exhibit
{
    protected string code; protected int year;
    public Exhibit(string code) { this.code = code; }
    public string GetCode() { return code; }
}
class Painting : Exhibit
{
    private string painter;
    public Painting(string code, string painter) : base(code) { this.painter = painter; }
    public string GetPainter() { return painter; }
}

class Program
{
    static void Main()
    {
        Exhibit[] items = new Exhibit[10];
        items[0] = new Painting("P1", "Monet");
        Exhibit x = items[0];
        string p1 = x.GetPainter();
        Console.WriteLine(p1);
    }
}
