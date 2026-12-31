using System;
using System.Globalization;
public class Ticket
{
    private string show;
    private int price;
    public Ticket(string show, int price) { this.show = show; this.price = price; }
    public string GetShow() { return show; }
    public int GetPrice() { return price; }
    public virtual double FinalPrice() { return price; }
}
public class ChildTicket : Ticket
{
    public ChildTicket(string show, int price) : base(show, price) { }
    public override double FinalPrice() { return GetPrice() / 2.0; }
}
public class VipTicket : Ticket
{
    private int serviceFee;
    public VipTicket(string show, int price, int serviceFee) : base(show, price) { this.serviceFee = serviceFee; }
    public override double FinalPrice() { return base.FinalPrice() + serviceFee; }
}
public class P
{
    static double SumFinal(Ticket[] arr)
    {
        double sum = 0;
        for (int i = 0; i < arr.Length; i++) sum = sum + arr[i].FinalPrice();
        return sum;
    }
    static int CountAbove(Ticket[] arr, double limit)
    {
        int n = 0;
        for (int i = 0; i < arr.Length; i++) if (arr[i].FinalPrice() > limit) n++;
        return n;
    }
    static void Main()
    {
        Ticket[] a = { new Ticket("Opera", 80), new ChildTicket("Opera", 75), new VipTicket("Opera", 80, 30), new ChildTicket("Circus", 40) };
        for (int i = 0; i < a.Length; i++) Console.WriteLine(a[i].FinalPrice().ToString(CultureInfo.InvariantCulture));
        Console.WriteLine(SumFinal(a).ToString(CultureInfo.InvariantCulture));
        Console.WriteLine(CountAbove(a, 50) + " " + CountAbove(a, 110) + " " + CountAbove(new Ticket[0], 0));
    }
}
