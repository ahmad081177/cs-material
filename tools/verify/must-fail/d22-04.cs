// CLAIM: d22 slide 21 (lesson HW 2) — if (items[i] is Disc) sum += items[i].GetMinutes(): missing cast, Item has no GetMinutes
using System;

class Item
{
    protected string title;
    protected int year;
    public Item(string title, int year) { this.title = title; this.year = year; }
}
class Disc : Item
{
    private int minutes;
    public Disc(string title, int minutes) : base(title, 2000) { this.minutes = minutes; }
    public int GetMinutes() { return minutes; }
}

class Program
{
    static void Main()
    {
        Item[] items = new Item[10];
        items[0] = new Disc("d", 40);
        int count = 1, sum = 0;
        // (the other error in the exercise, items.Length instead of count, is a run-time error; bound fixed here)
        for (int i = 0; i < count; i++) if (items[i] is Disc) sum += items[i].GetMinutes();
        Console.WriteLine(sum);
    }
}
