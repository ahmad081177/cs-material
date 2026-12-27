// CLAIM: d22 HW Q8 (b) note — res[k] = products[i] without a cast: no implicit conversion from Product to Cake
using System;

class Product
{
    protected string name; protected double price;
    public Product(string name, double price) { this.name = name; this.price = price; }
    public double GetPrice() { return price; }
    public string GetName() { return name; }
}
class Cake : Product
{
    private int layers; private bool hasCream;
    public Cake(string name, double price, bool hasCream) : base(name, price) { this.hasCream = hasCream; }
    public bool GetHasCream() { return hasCream; }
}

class Program
{
    static void Main()
    {
        Product[] products = { new Cake("c", 50, true) };
        int count = 1;
        Cake[] res = new Cake[1];
        int k = 0;
        for (int i = 0; i < count; i++)
        {
            if (products[i] is Cake && ((Cake)products[i]).GetHasCream())
            {
                res[k] = products[i];
                k++;
            }
        }
        Console.WriteLine(k);
    }
}
