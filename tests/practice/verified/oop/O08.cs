using System;
public class Counter
{
    private int n;
    public Counter(int n) { this.n = n; }
    public void Add(int k) { n = n + k; }
    public int GetValue() { return n; }
}
public class P
{
    static void Main()
    {
        Counter a = new Counter(3);
        Counter b = new Counter(8);
        Counter[] arr = { a, b, a };
        arr[2].Add(4);
        Console.WriteLine(a.GetValue() + " " + b.GetValue() + " " + arr[0].GetValue() + " " + arr[1].GetValue() + " " + arr[2].GetValue());
        arr[1] = arr[0];
        arr[1].Add(2);
        Console.WriteLine(a.GetValue() + " " + b.GetValue() + " " + arr[0].GetValue() + " " + arr[1].GetValue() + " " + arr[2].GetValue());
        Counter c = new Counter(a.GetValue());
        c.Add(1);
        Console.WriteLine(a.GetValue() + " " + c.GetValue());
    }
}
