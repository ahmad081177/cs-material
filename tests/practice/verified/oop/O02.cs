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
    public override int Score() { return base.Score() + bonus; }
}
public class P
{
    static void Main()
    {
        BaseItem x = new BonusItem(4, 3);
        BaseItem y = new BaseItem(2);
        Console.WriteLine(x.Score());
        Console.WriteLine(y.Score());
    }
}
