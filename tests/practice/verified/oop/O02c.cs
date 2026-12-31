using System;
public class BaseItem
{
    protected int value;
    public BaseItem(int v) { value = v; }
    public virtual int Score() { return value; }
}
public class BonusItem : BaseItem
{
    private int bonus;
    public BonusItem(int v, int b) : base(v) { bonus = b; }
    public int Score() { return base.Score() + bonus; }
}
public class P
{
    static void Main()
    {
        BaseItem x = new BonusItem(4, 3);
        BonusItem z = new BonusItem(4, 3);
        Console.WriteLine(x.Score());
        Console.WriteLine(z.Score());
    }
}
