using System;
using System.Globalization;
public interface IPayment { double Amount(); }
public class CashPayment : IPayment
{
    private double sum;
    public CashPayment(double sum) { this.sum = sum; }
    public double Amount() { return sum; }
}
public class AppPayment : IPayment
{
    private double sum;
    private double fee;
    public AppPayment(double sum, double fee) { this.sum = sum; this.fee = fee; }
    public double Amount() { return sum + fee; }
}
public class GiftCardPayment : IPayment
{
    private double value;
    public GiftCardPayment(double value) { this.value = value; }
    public double Amount() { return value; }
}
public class P
{
    static double Total(IPayment[] pay)
    {
        double sum = 0;
        for (int i = 0; i < pay.Length; i++)
            sum = sum + pay[i].Amount();
        return sum;
    }
    static void Main()
    {
        IPayment[] pay = { new CashPayment(100), new AppPayment(50, 2.5), new GiftCardPayment(20) };
        Console.WriteLine(Total(pay).ToString(CultureInfo.InvariantCulture));
        Console.WriteLine(Total(new IPayment[0]));
    }
}
