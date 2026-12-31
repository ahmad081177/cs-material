using System;
public class Address
{
    private string street;
    private int number;
    public Address(string street, int number) { this.street = street; this.number = number; }
    public string GetStreet() { return street; }
    public int GetNumber() { return number; }
    public void SetStreet(string s) { street = s; }
    public void SetNumber(int n) { number = n; }
}
public class Order
{
    private int id;
    private Address address;
    public Order(int id, Address address) { this.id = id; this.address = address; }
    public Order(Order other)
    {
        this.id = other.id;
        this.address = new Address(other.address.GetStreet(), other.address.GetNumber());
    }
    public int GetId() { return id; }
    public Address GetAddress() { return address; }
}
public class Order2
{
    private int id;
    private Address address;
    public Order2(int id, Address address) { this.id = id; this.address = address; }
    public Order2(Order2 other) { this.id = other.id; this.address = other.address; }
    public Address GetAddress() { return address; }
}
public class P
{
    static void Main()
    {
        Order o1 = new Order(1, new Address("Herzl", 5));
        Order o2 = new Order(o1);
        o2.GetAddress().SetStreet("Weizmann");
        Console.WriteLine(o1.GetAddress().GetStreet() + " " + o2.GetAddress().GetStreet());
        Order2 p1 = new Order2(1, new Address("Herzl", 5));
        Order2 p2 = new Order2(p1);
        p2.GetAddress().SetStreet("Weizmann");
        Console.WriteLine(p1.GetAddress().GetStreet() + " " + p2.GetAddress().GetStreet());
        Console.WriteLine(Object.ReferenceEquals(p1.GetAddress(), p2.GetAddress()) + " " + Object.ReferenceEquals(o1.GetAddress(), o2.GetAddress()));
    }
}
