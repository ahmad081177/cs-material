// CLAIM: d22 slide 15 — items[i] is Book && items[i].GetPages() > n: "is" does not cast, reference type is still Item (no GetPages)
using System;

class Item
{
    protected string title;
    protected int year;
    public Item(string title, int year) { this.title = title; this.year = year; }
}
class Book : Item
{
    private int pages;
    public Book(string title, int pages) : base(title, 2000) { this.pages = pages; }
    public int GetPages() { return pages; }
}

class Program
{
    static void Main()
    {
        Item[] items = { new Book("b", 300) };
        int count = 1, n = 100, c = 0;
        for (int i = 0; i < count; i++)
        {
            if (items[i] is Book && items[i].GetPages() > n)
                c++;
        }
        Console.WriteLine(c);
    }
}
