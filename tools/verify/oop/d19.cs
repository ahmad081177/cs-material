// d19.cs - self-check for lesson D19 (site/lessons/ds/d19-override.html)
//          and its homework sheet (site/homework/d19-homework.html).
// Run:  pwsh tools/verify/run.ps1 tools/verify/oop/d19.cs
// Every class is copied from the slide/sheet into its own namespace (same names appear in different versions).
// Classes with a static counter get their own namespace per test, so counters always start from 0.
// Expected strings are the outputs AS STATED on the slide/sheet (not recomputed).
using System;
using System.IO;

// ======================================================================
// Slide 2 - GLOBAL namespace on purpose: the slide claims Console.WriteLine(c) prints "Car"
// (and notes that inside a namespace it would print "MyApp.Car"). Vehicle = D18 slide-4 version (no ToString).
// Every other namespace in this file defines its own Vehicle/Car, which take precedence over these.
// ======================================================================
class Vehicle
{
    protected string plate;
    protected int wheels;
    public Vehicle(string plate, int wheels)
    {
        this.plate = plate;
        this.wheels = wheels;
    }
    public string GetPlate() { return plate; }
    public int GetWheels() { return wheels; }
}
class Car : Vehicle
{
    private int seats;
    public Car(string plate, int seats) : base(plate, 4)
    {
        this.seats = seats;
    }
}
static class D19_S02_Ex
{
    public static void Run()
    {
        Car c = new Car("CD-22", 5);
        Console.WriteLine(c);
    }
}

// ======================================================================
// Slides 5-7 - Vehicle (slide 5; constructor "from D18" added), Car (slide 6), Truck (slide 7, no Describe)
// ======================================================================
namespace D19_S05
{
    class Vehicle
    {
        protected string plate;
        protected int wheels;
        // constructor Vehicle(plate, wheels) from D18
        public Vehicle(string plate, int wheels)
        {
            this.plate = plate;
            this.wheels = wheels;
        }
        public virtual string Describe()
        {
            return "Vehicle " + plate;
        }
    }
    class Car : Vehicle
    {
        private int seats;
        public Car(string plate, int seats) : base(plate, 4)
        {
            this.seats = seats;
        }
        public override string Describe()
        {
            return "Car " + plate + ", " + seats + " seats";
        }
    }
    class Truck : Vehicle
    {
        private double load;
        public Truck(string plate, double load) : base(plate, 6)
        {
            this.load = load;
        }
        // no Describe() here
    }
    static class Ex
    {
        public static void RunS06()
        {
            Vehicle v = new Vehicle("AB-11", 2);
            Car c = new Car("CD-22", 5);
            Console.WriteLine(v.Describe());
            Console.WriteLine(c.Describe());
        }
        // slide 7 table: the "returns" column, printed one per line (TEST helper prints)
        public static void RunS07()
        {
            Console.WriteLine(new Vehicle("AB-11", 2).Describe());
            Console.WriteLine(new Car("CD-22", 5).Describe());
            Console.WriteLine(new Truck("TR-33", 8).Describe());
        }
    }
}

// ======================================================================
// Slide 8 - Vehicle (slide 5) + Truck (slide 7) with the base.Describe() override of slide 8
// ======================================================================
namespace D19_S08
{
    class Vehicle
    {
        protected string plate;
        protected int wheels;
        public Vehicle(string plate, int wheels)
        {
            this.plate = plate;
            this.wheels = wheels;
        }
        public virtual string Describe()
        {
            return "Vehicle " + plate;
        }
    }
    class Truck : Vehicle
    {
        private double load;
        public Truck(string plate, double load) : base(plate, 6)
        {
            this.load = load;
        }
        public override string Describe()
        {
            return base.Describe() + ", load " + load;
        }
    }
    static class Ex
    {
        public static void Run()
        {
            Truck t = new Truck("TR-33", 8);
            Console.WriteLine(t.Describe());
        }
    }
}

// ======================================================================
// Slide 9 quiz - Car (slide 6) with the quiz Describe instead of the old one
// ======================================================================
namespace D19_S09
{
    class Vehicle
    {
        protected string plate;
        protected int wheels;
        public Vehicle(string plate, int wheels)
        {
            this.plate = plate;
            this.wheels = wheels;
        }
        public virtual string Describe()
        {
            return "Vehicle " + plate;
        }
    }
    class Car : Vehicle
    {
        private int seats;
        public Car(string plate, int seats) : base(plate, 4)
        {
            this.seats = seats;
        }
        // in class Car, instead of the old Describe:
        public override string Describe()
        {
            return base.Describe() + " (" + seats + ")";
        }
    }
    static class Ex
    {
        public static void Run()
        {
            Car c = new Car("CD-22", 5);
            Console.WriteLine(c.Describe());
        }
    }
}

// ======================================================================
// Slide 11 - Vehicle (slide 5) + ToString (slide 11)
// ======================================================================
namespace D19_S11
{
    class Vehicle
    {
        protected string plate;
        protected int wheels;
        public Vehicle(string plate, int wheels)
        {
            this.plate = plate;
            this.wheels = wheels;
        }
        public virtual string Describe()
        {
            return "Vehicle " + plate;
        }
        public override string ToString()
        {
            return plate + " (" + wheels + " wheels)";
        }
    }
    static class Ex
    {
        public static void Run()
        {
            Vehicle v = new Vehicle("AB-11", 2);
            Console.WriteLine(v);
            Console.WriteLine("My: " + v);
            string s = v.ToString();
            Console.WriteLine(s);
        }
    }
}

// ======================================================================
// Slides 12-13 (+ lesson HW 2) - Vehicle (slides 5+11), Car (slide 6 + ToString slide 12),
// Truck (slide 7 + ToString slide 12)
// ======================================================================
namespace D19_S12
{
    class Vehicle
    {
        protected string plate;
        protected int wheels;
        public Vehicle(string plate, int wheels)
        {
            this.plate = plate;
            this.wheels = wheels;
        }
        public virtual string Describe()
        {
            return "Vehicle " + plate;
        }
        public override string ToString()
        {
            return plate + " (" + wheels + " wheels)";
        }
    }
    class Car : Vehicle
    {
        private int seats;
        public Car(string plate, int seats) : base(plate, 4)
        {
            this.seats = seats;
        }
        public override string Describe()
        {
            return "Car " + plate + ", " + seats + " seats";
        }
        // in class Car
        public override string ToString()
        {
            return base.ToString() + ", " + seats + " seats";
        }
    }
    class Truck : Vehicle
    {
        private double load;
        public Truck(string plate, double load) : base(plate, 6)
        {
            this.load = load;
        }
        // in class Truck
        public override string ToString()
        {
            return base.ToString() + ", load " + load;
        }
    }
    static class Ex
    {
        public static void RunS12()
        {
            Car c = new Car("CD-22", 5);
            Truck t = new Truck("TR-33", 8);
            Console.WriteLine(c);
            Console.WriteLine(t);
        }
        public static void RunS13()
        {
            Vehicle v = new Car("CD-22", 5);
            Console.WriteLine(v);
        }
        public static void RunHW2()
        {
            Console.WriteLine(new Truck("TR-9", 3));
        }
    }
}

// ======================================================================
// Slides 16-17 - Vehicle with static counter (slide 16) + ToString (slide 11, needed by Car.ToString);
// Car and Truck as on slide 12.
// ======================================================================
namespace D19_S16
{
    class Vehicle
    {
        private static int count = 0;
        protected string plate;
        protected int wheels;
        public Vehicle(string plate, int wheels)
        {
            this.plate = plate;
            this.wheels = wheels;
            count++;
        }
        public static int GetCount() { return count; }
        public override string ToString()
        {
            return plate + " (" + wheels + " wheels)";
        }
    }
    class Car : Vehicle
    {
        private int seats;
        public Car(string plate, int seats) : base(plate, 4)
        {
            this.seats = seats;
        }
        public override string ToString()
        {
            return base.ToString() + ", " + seats + " seats";
        }
    }
    class Truck : Vehicle
    {
        private double load;
        public Truck(string plate, double load) : base(plate, 6)
        {
            this.load = load;
        }
        public override string ToString()
        {
            return base.ToString() + ", load " + load;
        }
    }
    static class Ex
    {
        public static void Run()
        {
            Vehicle a = new Vehicle("AB-11", 2);
            Console.WriteLine(Vehicle.GetCount());
            Car b = new Car("CD-22", 5);
            Truck c = new Truck("TR-33", 8);
            Car d = new Car("EF-44", 7);
            Console.WriteLine(Vehicle.GetCount());
            Console.WriteLine(d);
        }
    }
}

// ======================================================================
// Slide 20 small example - Vehicle (slides 5+11), Car (slide 12) + Car(string plate) : this(plate, 5)
// ======================================================================
namespace D19_S20
{
    class Vehicle
    {
        protected string plate;
        protected int wheels;
        public Vehicle(string plate, int wheels)
        {
            this.plate = plate;
            this.wheels = wheels;
        }
        public override string ToString()
        {
            return plate + " (" + wheels + " wheels)";
        }
    }
    class Car : Vehicle
    {
        private int seats;
        public Car(string plate, int seats) : base(plate, 4)
        {
            this.seats = seats;
        }
        public Car(string plate) : this(plate, 5) { }
        public override string ToString()
        {
            return base.ToString() + ", " + seats + " seats";
        }
    }
    static class Ex
    {
        public static void Run() { Console.WriteLine(new Car("GH-55")); }
    }
}

// ======================================================================
// Slide 21 (exam 1) - skeleton + solution
// ======================================================================
namespace D19_S21
{
    class Ticket
    {
        private static int sold = 0;
        protected int price;
        public Ticket() : this(20) { }
        public Ticket(int price) { this.price = price; sold++; }
        public override string ToString()
        { return "sold=" + sold + ", price=" + price; }
    }
    class VipTicket : Ticket
    {
        private int seat;
        public VipTicket(int price, int seat) : base(price) { this.seat = seat; }
        public VipTicket(int seat) : this(100, seat) { }
        public override string ToString()
        { return base.ToString() + ", seat=" + seat; }
    }
    static class Ex
    {
        public static void Run()
        {
            Ticket t1 = new Ticket();         Console.WriteLine(t1);
            Ticket t2 = new Ticket(35);       Console.WriteLine(t2);
            VipTicket t3 = new VipTicket(50, 7); Console.WriteLine(t3);
            VipTicket t4 = new VipTicket(12);  Console.WriteLine(t4);
        }
    }
}

// ======================================================================
// Slide 22 (exam 2) - P / Q
// ======================================================================
namespace D19_S22
{
    class P
    {
        private static int n = 0;
        protected int id;
        public P()
        {
            n++;
            id = n * 10;
        }
        public override string ToString() { return "id=" + id + " n=" + n; }
    }
    class Q : P
    {
        public Q() : base()
        {
            id = id + 1;
        }
        public override string ToString() { return "Q:" + base.ToString(); }
    }
    static class Ex
    {
        public static void Run()
        {
            P a = new P();
            Console.WriteLine(a);
            Q b = new Q();
            Q c = new Q();
            Console.WriteLine(a);
            Console.WriteLine(b);
            Console.WriteLine(c);
        }
    }
}

// ======================================================================
// Slide 23 (exam 3) - CORRECTED Bike as the solution describes it: line 7 (count++) deleted,
// Tostring/WriteLine replaced by the solution's ToString. Vehicle = slide 16 (+ ToString of slide 11).
// ======================================================================
namespace D19_S23
{
    class Vehicle
    {
        private static int count = 0;
        protected string plate;
        protected int wheels;
        public Vehicle(string plate, int wheels)
        {
            this.plate = plate;
            this.wheels = wheels;
            count++;
        }
        public static int GetCount() { return count; }
        public override string ToString()
        {
            return plate + " (" + wheels + " wheels)";
        }
    }
    class Bike : Vehicle
    {
        private bool electric;
        public Bike(string plate, bool electric) : base(plate, 2)
        {
            this.electric = electric;
        }
        public override string ToString()
        {
            return base.ToString() + " e=" + electric;
        }
    }
    static class Ex
    {
        public static void Run() { Console.WriteLine(new Bike("BK-1", true)); }
    }
}

// ======================================================================
// Slide 24 quiz - fresh copy of the slide-16 classes (counter starts at 0)
// ======================================================================
namespace D19_S24
{
    class Vehicle
    {
        private static int count = 0;
        protected string plate;
        protected int wheels;
        public Vehicle(string plate, int wheels)
        {
            this.plate = plate;
            this.wheels = wheels;
            count++;
        }
        public static int GetCount() { return count; }
    }
    class Car : Vehicle
    {
        private int seats;
        public Car(string plate, int seats) : base(plate, 4)
        {
            this.seats = seats;
        }
    }
    class Truck : Vehicle
    {
        private double load;
        public Truck(string plate, double load) : base(plate, 6)
        {
            this.load = load;
        }
    }
    static class Ex
    {
        public static void Run()
        {
            // count starts at 0 (Vehicle from slide 16)
            Car x = new Car("A1", 4);
            Truck y = new Truck("B2", 3);
            Console.WriteLine(Vehicle.GetCount());
        }
    }
}

// ======================================================================
// Lesson HW (1) - Truck overrides Describe: "Truck " + plate + ", load " + load (Vehicle of slide 5)
// ======================================================================
namespace D19_HWS1
{
    class Vehicle
    {
        protected string plate;
        protected int wheels;
        public Vehicle(string plate, int wheels)
        {
            this.plate = plate;
            this.wheels = wheels;
        }
        public virtual string Describe()
        {
            return "Vehicle " + plate;
        }
    }
    class Truck : Vehicle
    {
        private double load;
        public Truck(string plate, double load) : base(plate, 6)
        {
            this.load = load;
        }
        public override string Describe()
        {
            return "Truck " + plate + ", load " + load;
        }
    }
    static class Ex
    {
        public static void Run() { Console.WriteLine(new Truck("TR-9", 3).Describe()); }
    }
}

// ======================================================================
// Lesson HW (3) - Bus assembled from the solution fragments ": base(plate, 6)" and
// "return base.ToString() + ", " + passengers + " passengers";" (field/ctor body as in Car). Vehicle of slide 11.
// ======================================================================
namespace D19_HWS3
{
    class Vehicle
    {
        protected string plate;
        protected int wheels;
        public Vehicle(string plate, int wheels)
        {
            this.plate = plate;
            this.wheels = wheels;
        }
        public override string ToString()
        {
            return plate + " (" + wheels + " wheels)";
        }
    }
    class Bus : Vehicle
    {
        private int passengers;
        public Bus(string plate, int passengers) : base(plate, 6)
        {
            this.passengers = passengers;
        }
        public override string ToString()
        {
            return base.ToString() + ", " + passengers + " passengers";
        }
    }
    static class Ex
    {
        public static void Run() { Console.WriteLine(new Bus("BS-7", 40)); }
    }
}

// ======================================================================
// Lesson HW (4) - fresh copy of the slide-16 classes
// ======================================================================
namespace D19_HWS4
{
    class Vehicle
    {
        private static int count = 0;
        protected string plate;
        protected int wheels;
        public Vehicle(string plate, int wheels)
        {
            this.plate = plate;
            this.wheels = wheels;
            count++;
        }
        public static int GetCount() { return count; }
        public override string ToString()
        {
            return plate + " (" + wheels + " wheels)";
        }
    }
    class Car : Vehicle
    {
        private int seats;
        public Car(string plate, int seats) : base(plate, 4)
        {
            this.seats = seats;
        }
        public override string ToString()
        {
            return base.ToString() + ", " + seats + " seats";
        }
    }
    class Truck : Vehicle
    {
        private double load;
        public Truck(string plate, double load) : base(plate, 6)
        {
            this.load = load;
        }
        public override string ToString()
        {
            return base.ToString() + ", load " + load;
        }
    }
    static class Ex
    {
        public static void Run()
        {
            Car a = new Car("A1", 5); Truck b = new Truck("B2", 4);
            Console.WriteLine(Vehicle.GetCount() + " " + a);
            new Vehicle("C3", 2);
            Console.WriteLine(Vehicle.GetCount());
        }
    }
}

// ======================================================================
// Lesson HW (5) - Lamp / SmartLamp: fields + ToString from the task text, constructors/ToString from the solution
// ======================================================================
namespace D19_HWS5
{
    class Lamp
    {
        private static int made = 0;
        protected int watt;
        public Lamp() : this(60) { }
        public Lamp(int watt) { this.watt = watt; made++; }
        public override string ToString()
        {
            return "made=" + made + ", watt=" + watt;
        }
    }
    class SmartLamp : Lamp
    {
        private string room;
        public SmartLamp(int watt, string room) : base(watt) { this.room = room; }
        public SmartLamp(string room) : this(12, room) { }
        public override string ToString()
        { return base.ToString() + ", room=" + room; }
    }
    static class Ex
    {
        public static void Run()
        {
            Console.WriteLine(new Lamp());
            Console.WriteLine(new SmartLamp(9, "kitchen"));
            Console.WriteLine(new SmartLamp("hall"));
        }
    }
}

// ======================================================================
// Lesson HW (6) - slide-16 classes + the solution fragments in Car:
// "private static int cars = 0;", "cars++;" in its constructor, "public static int GetCars()".
// ======================================================================
namespace D19_HWS6
{
    class Vehicle
    {
        private static int count = 0;
        protected string plate;
        protected int wheels;
        public Vehicle(string plate, int wheels)
        {
            this.plate = plate;
            this.wheels = wheels;
            count++;
        }
        public static int GetCount() { return count; }
    }
    class Car : Vehicle
    {
        private static int cars = 0;
        private int seats;
        public Car(string plate, int seats) : base(plate, 4)
        {
            this.seats = seats;
            cars++;
        }
        public static int GetCars() { return cars; }
    }
    class Truck : Vehicle
    {
        private double load;
        public Truck(string plate, double load) : base(plate, 6)
        {
            this.load = load;
        }
    }
    static class Ex
    {
        public static void Run()
        {
            // "after two cars and a truck" (plates/values are not given on the slide - any values)
            new Car("A1", 5);
            new Car("A2", 4);
            new Truck("B1", 3);
            Console.WriteLine(Vehicle.GetCount() + " " + Car.GetCars());
        }
    }
}

// ======================================================================
// Homework sheet Q1 - Horn (constructors and fields not shown -> default constructors)
// ======================================================================
namespace D19_HW01
{
    class Vehicle
    {
        public virtual string Horn()
        {
            return "beep";
        }
    }
    class Car : Vehicle
    {
        public override string Horn()
        {
            return "honk";
        }
    }
    class Truck : Vehicle
    {
        public override string Horn()
        {
            return base.Horn() + "-" + base.Horn();
        }
    }
    class Bus : Vehicle
    {
        // no Horn here
    }
    static class Ex
    {
        // the table's "returns" column, one line per object (TEST helper prints)
        public static void Run()
        {
            Console.WriteLine(new Vehicle().Horn());
            Console.WriteLine(new Car().Horn());
            Console.WriteLine(new Truck().Horn());
            Console.WriteLine(new Bus().Horn());
        }
    }
}

// ======================================================================
// Homework sheet Q2 - ToString from the sheet; fields/constructors as in the lesson
// (Vehicle(plate, wheels); Car : Vehicle with base(plate, 4); Truck with base(plate, 6) and double load).
// ======================================================================
namespace D19_HW02
{
    class Vehicle
    {
        protected string plate;
        protected int wheels;
        public Vehicle(string plate, int wheels)
        {
            this.plate = plate;
            this.wheels = wheels;
        }
        // in Vehicle
        public override string ToString()
        {
            return plate + "[" + wheels + "]";
        }
    }
    class Car : Vehicle
    {
        private int seats;
        public Car(string plate, int seats) : base(plate, 4)
        {
            this.seats = seats;
        }
        // in Car (Car : Vehicle, base(plate, 4))
        public override string ToString()
        {
            return "Car " + base.ToString() + " s=" + seats;
        }
    }
    class Truck : Vehicle
    {
        private double load;
        public Truck(string plate, double load) : base(plate, 6)
        {
            this.load = load;
        }
        // (b) solution
        public override string ToString()
        {
            return "Truck " + base.ToString() + " load=" + load;
        }
    }
    static class Ex
    {
        public static void RunA()
        {
            Vehicle v = new Vehicle("V-1", 3);
            Car c = new Car("CR-8", 4);
            Console.WriteLine(v);
            Console.WriteLine(c);
            string s = "<" + c + ">";
            Console.WriteLine(s);
        }
        public static void RunB() { Console.WriteLine(new Truck("TR-2", 7)); }
    }
}

// ======================================================================
// Homework sheet Q3 - Counter
// ======================================================================
namespace D19_HW03
{
    class Counter
    {
        private static int total = 0;
        private int mine = 0;
        public Counter()
        {
            total++;
            mine++;
        }
        public string Show()
        {
            return mine + "/" + total;
        }
    }
    static class Ex
    {
        public static void Run()
        {
            Counter a = new Counter();         // 1
            Counter b = new Counter();         // 2
            Console.WriteLine(a.Show());       // 3
            Counter c = new Counter();         // 4
            Console.WriteLine(a.Show() + " " + c.Show());   // 5
        }
    }
}

// ======================================================================
// Homework sheet Q4 - (C) claimed OK -> compile-only. (F) claimed to compile -> compile-only;
// it is NOT run: the claimed StackOverflowException cannot be caught in .NET (it would kill the test process).
// ======================================================================
namespace D19_HW04
{
    // (C) a class with no base class written
    class Point
    {
        private int x;
        public override string ToString() { return "P" + x; }
    }
    // (F)
    class Shape
    {
        public virtual string Info() { return "shape"; }
    }
    class Circle : Shape
    {
        public override string Info() { return Info() + "!"; }
    }
}

// ======================================================================
// Homework sheet Q5 - Item / Book
// ======================================================================
namespace D19_HW05
{
    class Item
    {
        private static int made = 0;
        protected int code;
        public Item()
        {
            made++;
            code = 100 + made;
        }
        public static int GetMade() { return made; }
        public override string ToString()
        {
            return "#" + code;
        }
    }
    class Book : Item
    {
        private static int books = 0;
        public Book()
        {
            books++;
            code = code + 50;
        }
        public static int GetBooks() { return books; }
        public override string ToString()
        {
            return "Book" + base.ToString();
        }
    }
    static class Ex
    {
        public static void Run()
        {
            Item a = new Item();
            Book b = new Book();
            Book c = new Book();
            Item d = new Item();
            Console.WriteLine(Item.GetMade() + " " + Book.GetBooks());
            Console.WriteLine(a + " " + b + " " + c + " " + d);
        }
    }
}

// ======================================================================
// Homework sheet Q6 - Plant / Tree: skeleton + solution
// ======================================================================
namespace D19_HW06
{
    class Plant
    {
        private static int planted = 0;
        protected string name;
        protected int height;
        // (a) in Plant
        public Plant() : this("mint") { }
        public Plant(string name) : this(name, 10) { }
        public Plant(string name, int height)
        {
            this.name = name;
            this.height = height;
            planted++;
        }
        public override string ToString()
        {
            return planted + ":" + name + "(" + height + ")";
        }
    }
    class Tree : Plant
    {
        private int age;
        // (b) in Tree
        public Tree(string name, int height, int age) : base(name, height)
        {
            this.age = age;
        }
        public Tree(int age) : this("olive", 100, age) { }
        // (c) in Tree
        public override string ToString()
        {
            return base.ToString() + " age=" + age;
        }
    }
    static class Ex
    {
        public static void Run()
        {
            Plant p1 = new Plant();
            Console.WriteLine(p1);
            Plant p2 = new Plant("rose");
            Console.WriteLine(p2);
            Tree t1 = new Tree("oak", 300, 40);
            Console.WriteLine(t1);
            Tree t2 = new Tree(5);
            Console.WriteLine(t2);
            Console.WriteLine(p1);
        }
    }
}

// ======================================================================
// Homework sheet Q7 - A / B / C Name() chain
// ======================================================================
namespace D19_HW07
{
    class A
    {
        public virtual string Name()
        {
            return "A";
        }
        public string Full()
        {
            return "[" + Name() + "]";
        }
    }
    class B : A
    {
        public override string Name()
        {
            return "B" + base.Name();
        }
    }
    class C : B
    {
        public override string Name()
        {
            return base.Name() + "C";
        }
    }
    static class Ex
    {
        public static void Run()
        {
            A a = new A();
            B b = new B();
            C c = new C();
            Console.WriteLine(a.Full());
            Console.WriteLine(b.Full());
            Console.WriteLine(c.Full());
            Console.WriteLine(c.Name() + b.Name());
        }
    }
}

// ======================================================================
// Homework sheet Q8 - Ticket / HalfTicket / GoldTicket
// ======================================================================
namespace D19_HW08
{
    class Ticket
    {
        private static int next = 1;
        protected int num;
        protected int price;
        public Ticket(int price)
        {
            num = next;
            next = next + 1;
            this.price = price;
        }
        public virtual int Cost()
        {
            return price;
        }
        public override string ToString()
        {
            return "T" + num + ":" + Cost();
        }
    }
    class HalfTicket : Ticket
    {
        public HalfTicket(int price) : base(price) { }
        public override int Cost()
        {
            return price / 2;
        }
    }
    class GoldTicket : Ticket
    {
        private int extra;
        public GoldTicket(int price, int extra) : base(price)
        {
            this.extra = extra;
        }
        public override int Cost()
        {
            return base.Cost() + extra;
        }
        public override string ToString()
        {
            return base.ToString() + "*";
        }
    }
    static class Ex
    {
        public static void Run()
        {
            Ticket t1 = new Ticket(40);
            HalfTicket t2 = new HalfTicket(30);
            GoldTicket t3 = new GoldTicket(50, 15);
            HalfTicket t4 = new HalfTicket(25);
            Console.WriteLine(t1);
            Console.WriteLine(t2);
            Console.WriteLine(t3);
            Console.WriteLine(t4);
            Console.WriteLine(t2.Cost() + t3.Cost());
        }
        // (a) table: Cost() column (TEST helper prints) - fresh objects would change num, so only Cost is printed
        public static void RunCosts()
        {
            Console.WriteLine(new Ticket(40).Cost());
            Console.WriteLine(new HalfTicket(30).Cost());
            Console.WriteLine(new GoldTicket(50, 15).Cost());
            Console.WriteLine(new HalfTicket(25).Cost());
        }
    }
}

// ======================================================================
// Homework sheet Q9 - Vehicle from the sheet + solution Car / ElectricCar
// ======================================================================
namespace D19_HW09
{
    class Vehicle
    {
        protected string plate;
        protected int wheels;
        public Vehicle(string plate, int wheels)
        {
            this.plate = plate;
            this.wheels = wheels;
        }
        public virtual int Toll()
        {
            return 10;
        }
        public override string ToString()
        {
            return plate + " toll=" + Toll();
        }
    }
    class Car : Vehicle
    {
        private int seats;
        public Car(string plate, int seats) : base(plate, 4)
        {
            this.seats = seats;
        }
        public override int Toll()
        {
            return base.Toll() + seats;
        }
    }
    class ElectricCar : Car
    {
        private int battery;
        public ElectricCar(string plate, int seats, int battery) : base(plate, seats)
        {
            this.battery = battery;
        }
        public override int Toll()
        {
            return base.Toll() / 2;
        }
        public override string ToString()
        {
            return base.ToString() + " EV" + battery + "%";
        }
    }
    static class Ex
    {
        public static void Run()
        {
            Console.WriteLine(new Car("C-1", 5));
            Console.WriteLine(new ElectricCar("E-2", 4, 80));
        }
    }
}

// ======================================================================
// Homework sheet Q10 - solution classes
// ======================================================================
namespace D19_HW10
{
    class Vehicle
    {
        private static int count = 0;
        private static int plain = 0;
        protected string id;
        public Vehicle()
        {
            count++;
            plain++;
            id = "V" + plain;
        }
        public Vehicle(string prefix)
        {
            count++;
            id = prefix;
        }
        public static int GetCount() { return count; }
        public override string ToString()
        {
            return id;
        }
    }
    class Car : Vehicle
    {
        private static int cars = 0;
        public Car() : base("C")
        {
            cars++;
            id = id + cars;
        }
    }
    class Truck : Vehicle
    {
        private static int trucks = 0;
        public Truck() : base("T")
        {
            trucks++;
            id = id + trucks;
        }
    }
    static class Ex
    {
        public static void Run()
        {
            Vehicle a = new Vehicle();
            Car b = new Car();
            Truck c = new Truck();
            Car d = new Car();
            Vehicle e = new Vehicle();
            Console.WriteLine(a + " " + b + " " + c + " " + d + " " + e);
            Console.WriteLine(Vehicle.GetCount());
        }
    }
}

// ======================================================================
// Test harness
// ======================================================================
namespace OopCheck
{
    static class T
    {
        public static void Expect(string label, Action run, string expected)
        {
            TextWriter old = Console.Out;
            StringWriter sw = new StringWriter();
            Console.SetOut(sw);
            try
            {
                run();
            }
            catch (Exception e)
            {
                Console.WriteLine("EXCEPTION " + e.GetType().Name);
            }
            finally
            {
                Console.SetOut(old);
            }
            string actual = Norm(sw.ToString());
            string exp = Norm(expected);
            if (actual == exp)
                Console.WriteLine("PASS " + label);
            else
                Console.WriteLine("FAIL " + label + "\n  expected: " + Show(exp) + "\n  actual:   " + Show(actual));
        }
        static string Norm(string s) { return s.Replace("\r\n", "\n").TrimEnd(); }
        static string Show(string s) { return s.Replace("\n", "⏎"); }
    }

    class Program
    {
        static void Main()
        {
            // ---------- lesson D19 ----------
            T.Expect("D19 slide 2 WriteLine(c) without ToString", () => D19_S02_Ex.Run(),
                "Car");
            T.Expect("D19 slide 6 Describe virtual/override", () => D19_S05.Ex.RunS06(),
                "Vehicle AB-11\nCar CD-22, 5 seats");
            T.Expect("D19 slide 7 table (Truck inherits Describe)", () => D19_S05.Ex.RunS07(),
                "Vehicle AB-11\nCar CD-22, 5 seats\nVehicle TR-33");
            T.Expect("D19 slide 8 base.Describe()", () => D19_S08.Ex.Run(),
                "Vehicle TR-33, load 8");
            T.Expect("D19 slide 9 quiz base.Describe() + seats", () => D19_S09.Ex.Run(),
                "Vehicle CD-22 (5)");
            T.Expect("D19 slide 11 ToString auto-call", () => D19_S11.Ex.Run(),
                "AB-11 (2 wheels)\nMy: AB-11 (2 wheels)\nAB-11 (2 wheels)");
            T.Expect("D19 slide 12 ToString in hierarchy", () => D19_S12.Ex.RunS12(),
                "CD-22 (4 wheels), 5 seats\nTR-33 (6 wheels), load 8");
            T.Expect("D19 slide 13 Vehicle v = new Car", () => D19_S12.Ex.RunS13(),
                "CD-22 (4 wheels), 5 seats");
            T.Expect("D19 slide 17 static counter trace", () => D19_S16.Ex.Run(),
                "1\n4\nEF-44 (4 wheels), 7 seats");
            T.Expect("D19 slide 20 Car(string) : this(plate, 5)", () => D19_S20.Ex.Run(),
                "GH-55 (4 wheels), 5 seats");
            T.Expect("D19 slide 21 exam 1 Ticket/VipTicket", () => D19_S21.Ex.Run(),
                "sold=1, price=20\nsold=2, price=35\nsold=3, price=50, seat=7\nsold=4, price=100, seat=12");
            T.Expect("D19 slide 22 exam 2 P/Q trace", () => D19_S22.Ex.Run(),
                "id=10 n=1\nid=10 n=3\nQ:id=21 n=3\nQ:id=31 n=3");
            T.Expect("D19 slide 23 exam 3 corrected Bike", () => D19_S23.Ex.Run(),
                "BK-1 (2 wheels) e=True");
            T.Expect("D19 slide 24 quiz GetCount after Car+Truck", () => D19_S24.Ex.Run(),
                "2");
            T.Expect("D19 slide 26 HW (1) Truck Describe", () => D19_HWS1.Ex.Run(),
                "Truck TR-9, load 3");
            T.Expect("D19 slide 26 HW (2) Truck ToString", () => D19_S12.Ex.RunHW2(),
                "TR-9 (6 wheels), load 3");
            T.Expect("D19 slide 26 HW (3) Bus ToString", () => D19_HWS3.Ex.Run(),
                "BS-7 (6 wheels), 40 passengers");
            T.Expect("D19 slide 26 HW (4) counter trace", () => D19_HWS4.Ex.Run(),
                "2 A1 (4 wheels), 5 seats\n3");
            T.Expect("D19 slide 26 HW (5) Lamp/SmartLamp", () => D19_HWS5.Ex.Run(),
                "made=1, watt=60\nmade=2, watt=9, room=kitchen\nmade=3, watt=12, room=hall");
            T.Expect("D19 slide 26 HW (6) two counters", () => D19_HWS6.Ex.Run(),
                "3 2");

            // ---------- homework sheet D19 ----------
            T.Expect("D19 HW Q1 (a) Horn table", () => D19_HW01.Ex.Run(),
                "beep\nhonk\nbeep-beep\nbeep");
            T.Expect("D19 HW Q2 (a) ToString output", () => D19_HW02.Ex.RunA(),
                "V-1[3]\nCar CR-8[4] s=4\n<Car CR-8[4] s=4>");
            T.Expect("D19 HW Q2 (b) Truck ToString", () => D19_HW02.Ex.RunB(),
                "Truck TR-2[6] load=7");
            T.Expect("D19 HW Q3 static vs instance trace", () => D19_HW03.Ex.Run(),
                "1/2\n1/3 1/3");
            T.Expect("D19 HW Q5 two counters trace", () => D19_HW05.Ex.Run(),
                "4 2\n#101 Book#152 Book#153 #104");
            T.Expect("D19 HW Q6 Plant/Tree by output", () => D19_HW06.Ex.Run(),
                "1:mint(10)\n2:rose(10)\n3:oak(300) age=40\n4:olive(100) age=5\n4:mint(10)");
            T.Expect("D19 HW Q7 base.Name() chain", () => D19_HW07.Ex.Run(),
                "[A]\n[BA]\n[BAC]\nBACBA");
            T.Expect("D19 HW Q8 (b) tickets output", () => D19_HW08.Ex.Run(),
                "T1:40\nT2:15\nT3:65*\nT4:12\n80");
            T.Expect("D19 HW Q8 (a) Cost() column", () => D19_HW08.Ex.RunCosts(),
                "40\n15\n65\n12");
            T.Expect("D19 HW Q9 (c) Car / ElectricCar", () => D19_HW09.Ex.Run(),
                "C-1 toll=15\nE-2 toll=7 EV80%");
            T.Expect("D19 HW Q10 serial numbers", () => D19_HW10.Ex.Run(),
                "V1 C1 T1 C2 V2\n5");
        }
    }
}

// ======================================================================
// COMPILE-ERROR CLAIMS (check manually) - these lines are NOT in the build:
// COMPILE-ERROR CLAIMS (check manually): slide 5/18  override in Car when Vehicle.Describe is NOT virtual — cannot override a non-virtual method
// COMPILE-ERROR CLAIMS (check manually): slide 18  public override string Tostring() — no suitable method to override
// COMPILE-ERROR CLAIMS (check manually): slide 18  public override string Describe(int x) — no suitable method to override
// COMPILE-ERROR CLAIMS (check manually): slide 19  public override string ToString() { Console.WriteLine(plate + " (" + wheels + " wheels)"); } — not all code paths return a value
// COMPILE-ERROR CLAIMS (check manually): slide 23  line 7 count++; inside Bike — count is private in Vehicle
// COMPILE-ERROR CLAIMS (check manually): slide 23  line 9 public override string Tostring() — no Tostring in the base to override
// COMPILE-ERROR CLAIMS (check manually): slide 23  line 11 Console.WriteLine(...) instead of return — method must return a string
// COMPILE-ERROR CLAIMS (check manually): HW Q1 (b) remove virtual from Vehicle.Horn — override in Car and Truck no longer compiles
// COMPILE-ERROR CLAIMS (check manually): HW Q4 (A) Shape: public string Info(); Circle: public override string Info() — base method not virtual
// COMPILE-ERROR CLAIMS (check manually): HW Q4 (B) Circle: public override string Info(int r) — different signature, nothing to override
// COMPILE-ERROR CLAIMS (check manually): HW Q4 (D) public override void ToString() { Console.WriteLine("circle"); } — ToString returns string, not void
// COMPILE-ERROR CLAIMS (check manually): HW Q4 (E) in Circle's constructor: count++; (private static in Shape) — count is private
//
// SKIPPED slide 8 warning / slide 18 row 4 / HW Q4 (F): "Describe()/Info() without base. -> StackOverflowException" -
//         a StackOverflowException cannot be caught in .NET (it would kill this test run). HW Q4 (F) is compiled (compile-only) but not run.
// SKIPPED slide 18 row 3: "public string ToString() without override -> warning, prints the class name" - no complete example code
//         (and the printed name would include this file's namespace prefix).
// SKIPPED slide 18 row 5: "counter without static is always 1" - no example code given.
// ======================================================================
