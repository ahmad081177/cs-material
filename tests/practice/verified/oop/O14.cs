using System;
using System.Globalization;
public class Subscription
{
    private string name;
    private int monthly;
    public Subscription(string name, int monthly) { this.name = name; this.monthly = monthly; }
    public string GetName() { return name; }
    public int GetMonthly() { return monthly; }
    public virtual double Payment() { return monthly; }
}
public class StudentSub : Subscription
{
    private int discount;
    public StudentSub(string name, int monthly, int discount) : base(name, monthly) { this.discount = discount; }
    public override double Payment() { return GetMonthly() * (100 - discount) / 100.0; }
}
public class FamilySub : Subscription
{
    private int members;
    public FamilySub(string name, int monthly, int members) : base(name, monthly) { this.members = members; }
    public override double Payment() { return base.Payment() * members; }
}
public class P
{
    static double MaxPayment(Subscription[] arr)
    {
        if (arr.Length == 0) return 0;
        double max = arr[0].Payment();
        for (int i = 1; i < arr.Length; i++)
            if (arr[i].Payment() > max) max = arr[i].Payment();
        return max;
    }
    static void Main()
    {
        Subscription[] a = { new Subscription("A", 100), new StudentSub("B", 100, 25), new FamilySub("C", 40, 3) };
        Console.WriteLine(a[0].Payment() + " " + a[1].Payment() + " " + a[2].Payment());
        Console.WriteLine(MaxPayment(a));
        Console.WriteLine(MaxPayment(new Subscription[0]));
        Console.WriteLine(new StudentSub("D", 90, 15).Payment().ToString(CultureInfo.InvariantCulture));
    }
}
