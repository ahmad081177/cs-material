using System;
public class Activity
{
    private string name;
    public Activity(string name) { this.name = name; }
}
public class Outdoor : Activity
{
    private bool needsField;
    public Outdoor(string name, bool needsField) : base(name) { this.needsField = needsField; }
    public bool GetNeedsField() { return needsField; }
}
public class Indoor : Activity
{
    private int hall;
    public Indoor(string name, int hall) : base(name) { this.hall = hall; }
}
public class Participant
{
    private string name;
    private Activity activity;
    public Participant(string name, Activity activity) { this.name = name; this.activity = activity; }
    public Activity GetActivity() { return activity; }
}
public class Center
{
    private Participant[] people;
    private int count;
    public Center(int size) { people = new Participant[size]; count = 0; }
    public int CountFieldUsers()
    {
        int n = 0;
        for (int i = 0; i < count; i++)
        {
            Activity a = people[i].GetActivity();
            if (a is Outdoor && ((Outdoor)a).GetNeedsField())
                n++;
        }
        return n;
    }
    public bool Add(Participant p)
    {
        if (count == people.Length) return false;
        people[count] = p;
        count++;
        return true;
    }
}
public class P
{
    static void Main()
    {
        Center c = new Center(3);
        Activity run = new Outdoor("Run", false), soccer = new Outdoor("Soccer", true), yoga = new Indoor("Yoga", 4);
        Console.WriteLine(c.Add(new Participant("A", soccer)) + " " + c.Add(new Participant("B", yoga)) + " " + c.Add(new Participant("C", soccer)));
        Console.WriteLine(c.Add(new Participant("D", run)));
        Console.WriteLine(c.CountFieldUsers());
    }
}
