// CLAIM: d24 slide 8/16 (T1) — items[i].GetIsMonthly(): reference type Item does not know GetIsMonthly()
using System;

public class Item
{
    protected string title;
    protected int year;
}
public class Magazine : Item
{
    private int issue;
    private bool isMonthly;
    public Magazine(bool isMonthly) { this.isMonthly = isMonthly; }
    public bool GetIsMonthly() { return isMonthly; }
}

class Program
{
    static void Main()
    {
        Item[] items = { new Magazine(true) };
        int count = 1, c = 0;
        for (int i = 0; i < count; i++)
        {
            if (items[i] is Magazine && items[i].GetIsMonthly())
                c++;
        }
        Console.WriteLine(c);
    }
}
