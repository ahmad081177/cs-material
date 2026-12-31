public class Ticket { public static int Count = 0; public Ticket() { Count++; } }
public class P { static void Main() { Ticket a = new Ticket(); int k = a.Count; } }
