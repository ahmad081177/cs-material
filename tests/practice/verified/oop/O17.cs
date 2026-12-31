using System;
public class Item
{
    private string name;
    private int quantity;
    private int min;
    public Item(string name, int quantity, int min) { this.name = name; this.quantity = quantity; this.min = min; }
    public int GetQuantity() { return quantity; }
    public int GetMin() { return min; }
    public bool IsLow() { return quantity < min; }
    public virtual bool CanStore(double temperature) { return true; }
}
public class ColdItem : Item
{
    private double minTemp, maxTemp;
    public ColdItem(string name, int quantity, int min, double minTemp, double maxTemp) : base(name, quantity, min) { this.minTemp = minTemp; this.maxTemp = maxTemp; }
    public override bool CanStore(double temperature) { return temperature >= minTemp && temperature <= maxTemp; }
}
public class P
{
    static int CountRejecting(Item[] arr, double t)
    {
        int n = 0;
        for (int i = 0; i < arr.Length; i++) if (!arr[i].CanStore(t)) n++;
        return n;
    }
    static void Main()
    {
        Item[] a = { new Item("Rice", 3, 5), new ColdItem("Milk", 10, 4, 1.0, 6.0), new ColdItem("Ice", 2, 2, -20.0, -10.0) };
        Console.WriteLine(a[0].IsLow() + " " + a[1].IsLow() + " " + a[2].IsLow());
        Console.WriteLine(CountRejecting(a, 4.0) + " " + CountRejecting(a, -10.0) + " " + CountRejecting(a, 6.0) + " " + CountRejecting(a, 25));
    }
}
