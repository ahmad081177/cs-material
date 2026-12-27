// CLAIM: d22 slide 10 — it.GetPages(): reference type Item has no GetPages (compile error)
using System;

class Item
{
    protected string title;
    protected int year;
    public Item(string title, int year) { this.title = title; this.year = year; }
    public string GetTitle() { return title; }
}
class Book : Item
{
    private int pages;
    public Book(string title, int pages) : base(title, 2000) { this.pages = pages; }
    public int GetPages() { return pages; }
}
class Magazine : Item
{
    private int issue;
    public Magazine(string title, int issue) : base(title, 2000) { this.issue = issue; }
}

class Program
{
    static void Main()
    {
        Item[] items = new Item[10];
        items[3] = new Magazine("m", 5);
        Item it = items[3];               // a Magazine object
        int p1 = it.GetPages();           // compile error
        Console.WriteLine(p1);
    }
}
