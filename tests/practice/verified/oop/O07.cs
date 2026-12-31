using System;
public class Date
{
    private int day, month, year;
    public Date(int day, int month, int year) { this.day = day; this.month = month; this.year = year; }
}
public class Service
{
    private string name;
    private int basePrice;
    public Service(string name, int basePrice) { this.name = name; this.basePrice = basePrice; }
    public int GetBasePrice() { return basePrice; }
    public virtual int Price() { return basePrice; }
}
public class HomeService : Service
{
    private int km;
    public HomeService(string name, int basePrice, int km) : base(name, basePrice) { this.km = km; }
    public override int Price() { return base.Price() + 2 * km; }
}
public class RemoteService : Service
{
    private int minutes;
    public RemoteService(string name, int basePrice, int minutes) : base(name, basePrice) { this.minutes = minutes; }
    public override int Price() { return base.Price() + minutes; }
}
public class Booking
{
    private Date date;
    private Service[] services;
    public Booking(Date date, Service[] services) { this.date = date; this.services = services; }
    public int TotalPrice()
    {
        int sum = 0;
        for (int i = 0; i < services.Length; i++)
            sum = sum + services[i].Price();
        return sum;
    }
}
public class P
{
    static void Main()
    {
        Service[] s = { new Service("Check", 50), new HomeService("Fix", 100, 5), new RemoteService("Chat", 30, 20) };
        Booking b = new Booking(new Date(1, 2, 2026), s);
        Console.WriteLine(s[0].Price() + " " + s[1].Price() + " " + s[2].Price());
        Console.WriteLine(b.TotalPrice());
    }
}
