using System;
public class Ticket
{
    public static int Count = 0;
    public Ticket() { Count++; }
}
public class SpecialTicket : Ticket
{
    public SpecialTicket() : base() { Count++; }
}
public class P
{
    static void Main()
    {
        Ticket a = new Ticket(); Console.WriteLine(Ticket.Count);
        Ticket b = new SpecialTicket(); Console.WriteLine(Ticket.Count);
        Ticket c = b; Console.WriteLine(Ticket.Count);
    }
}
