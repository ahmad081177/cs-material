using System;
public class Media
{
    private string code;
    private int price;
    public Media(string code, int price) { this.code = code; this.price = price; }
    public string GetCode() { return code; }
    public int GetPrice() { return price; }
    public virtual string Describe() { return code + " price=" + price; }
}
public class Book : Media
{
    private int pages;
    public Book(string code, int price, int pages) : base(code, price) { this.pages = pages; }
    public int GetPages() { return pages; }
    public override string Describe() { return base.Describe() + " pages=" + pages; }
}
public class Recording : Media
{
    private int seconds;
    public Recording(string code, int price, int seconds) : base(code, price) { this.seconds = seconds; }
    public int GetSeconds() { return seconds; }
    public override string Describe() { return base.Describe() + " seconds=" + seconds; }
}
public class Library
{
    private Media[] items;
    private int count;
    public Library(int size) { items = new Media[size]; count = 0; }
    public bool Add(Media m) { if (count == items.Length) return false; items[count++] = m; return true; }
    public double AverageBookPrice()
    {
        int sum = 0, n = 0;
        for (int i = 0; i < count; i++)
            if (items[i] is Book) { sum = sum + items[i].GetPrice(); n++; }
        if (n == 0) return 0.0;
        return (double)sum / n;
    }
    public void PrintAll()
    {
        for (int i = 0; i < count; i++)
            Console.WriteLine(items[i].Describe());
    }
}
public class P
{
    static void Main()
    {
        Library lib = new Library(5);
        lib.Add(new Book("B1", 40, 300));
        lib.Add(new Recording("R1", 25, 3600));
        lib.Add(new Book("B2", 51, 120));
        System.Globalization.CultureInfo.DefaultThreadCurrentCulture = System.Globalization.CultureInfo.InvariantCulture;
        Console.WriteLine(lib.AverageBookPrice().ToString(System.Globalization.CultureInfo.InvariantCulture));
        lib.PrintAll();
        Console.WriteLine(new Library(2).AverageBookPrice());
    }
}
