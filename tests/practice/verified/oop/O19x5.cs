public class Computer { }
public class Tablet : Computer { public void Touch() { } }
public class Laptop : Computer { public void Open() { } }
public class P { static void Main() { Computer c1 = new Tablet(); Tablet t = new Tablet(); Computer q = new Laptop(); q.Open(); } }
