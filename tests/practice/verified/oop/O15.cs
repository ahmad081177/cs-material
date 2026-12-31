using System;
public class Member
{
    private string name;
    private int points;
    public Member(string name, int points) { this.name = name; this.points = points; }
    public string GetName() { return name; }
    public int GetPoints() { return points; }
    public virtual int Points() { return points; }
}
public class Leader : Member
{
    private int bonus;
    public Leader(string name, int points, int bonus) : base(name, points) { this.bonus = bonus; }
    public override int Points() { return base.Points() + bonus; }
}
public class Team
{
    private Member[] members;
    private int count;
    public Team(int size) { members = new Member[size]; count = 0; }
    public void Add(Member m) { members[count++] = m; }
    public int TotalPoints()
    {
        int sum = 0;
        for (int i = 0; i < count; i++)
            sum = sum + members[i].Points();
        return sum;
    }
    public int CountLeaders()
    {
        int n = 0;
        for (int i = 0; i < count; i++)
            if (members[i] is Leader) n++;
        return n;
    }
}
public class P
{
    static void Main()
    {
        Team t = new Team(6);
        t.Add(new Member("Dana", 10));
        t.Add(new Leader("Omar", 20, 5));
        t.Add(new Member("Lina", 0));
        t.Add(new Leader("Sami", 7, 0));
        Console.WriteLine(t.TotalPoints() + " " + t.CountLeaders());
        Console.WriteLine(new Team(3).TotalPoints() + " " + new Team(3).CountLeaders());
    }
}
