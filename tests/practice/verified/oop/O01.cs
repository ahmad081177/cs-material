using System;
public class Device
{
    private string name;
    public Device(string name) { this.name = name; }
    public string GetName() { return name; }
    public virtual string Describe() { return name; }
}
public class BatteryDevice : Device
{
    private int batteries;
    public BatteryDevice(string name, int batteries) : base(name) { this.batteries = batteries; }
    public override string Describe() { return base.Describe() + ", batteries: " + batteries; }
}
public class SolarDevice : Device
{
    private int panelArea;
    public SolarDevice(string name, int panelArea) : base(name) { this.panelArea = panelArea; }
    public override string Describe() { return base.Describe() + ", panel: " + panelArea + " cm2"; }
}
public class P
{
    static void PrintAll(Device[] arr)
    {
        for (int i = 0; i < arr.Length; i++)
            Console.WriteLine(arr[i].Describe());
    }
    static void Main()
    {
        Device[] arr = { new BatteryDevice("Torch", 2), new SolarDevice("Lamp", 150), new Device("Plug") };
        PrintAll(arr);
    }
}
