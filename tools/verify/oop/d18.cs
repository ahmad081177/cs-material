// d18.cs - self-check for lesson D18 (site/lessons/ds/d18-inheritance.html)
//          and its homework sheet (site/homework/d18-homework.html).
// Run:  pwsh tools/verify/run.ps1 tools/verify/oop/d18.cs
// Every class is copied from the slide/sheet into its own namespace (same names appear in different versions).
// Expected strings are the outputs AS STATED on the slide/sheet (not recomputed).
using System;
using System.IO;

// ======================================================================
// Slide 5 (run) - classes: Vehicle + Car from slide 4, Garage from slide 6,
// Truck: slide 5 only describes it in prose; its full code is on slide 16 (copied from there).
// ======================================================================
namespace D18_S05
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
        public int GetSeats() { return seats; }
    }
    class Truck : Vehicle
    {
        private double load;
        public Truck(string plate, double load) : base(plate, 6)
        {
            this.load = load;
        }
        public double GetLoad() { return load; }
        public bool IsHeavy() { return wheels > 4 && load > 10; }
    }
    // slide 6 (containment) - compile-only
    class Garage
    {
        private Vehicle[] arr;
        private int count;
    }
    static class Ex
    {
        public static void Run()
        {
            Car c = new Car("11-222-33", 5);
            Truck t = new Truck("44-555-66", 20);
            Console.WriteLine(c.GetPlate() + " " + c.GetSeats());
            Console.WriteLine(t.GetPlate() + " " + t.GetWheels());
        }
    }
}

// ======================================================================
// Slide 9 - Car from slide 4 + Info() from slide 9 (plate is protected, as on slide 4).
// The object c is the one from slide 5: new Car("11-222-33", 5).
// ======================================================================
namespace D18_S09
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
        public int GetSeats() { return seats; }
        // in Car (slide 9)
        public string Info()
        {
            return plate + " seats=" + seats;
        }
    }
    static class Ex
    {
        public static void Run()
        {
            Car c = new Car("11-222-33", 5);
            Console.WriteLine(c.Info());
        }
    }
}

// ======================================================================
// Slides 12-13 - class bodies from slide 4, constructors replaced by the printing ones of slide 12.
// Truck from slide 16 (slide 12 says: no print in Truck's body).
// ======================================================================
namespace D18_S12
{
    class Vehicle
    {
        protected string plate;
        protected int wheels;
        public Vehicle(string plate, int wheels)
        {
            this.plate = plate;
            this.wheels = wheels;
            Console.WriteLine("Vehicle: " + plate);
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
            Console.WriteLine("Car: " + seats);
        }
        public int GetSeats() { return seats; }
    }
    class Truck : Vehicle
    {
        private double load;
        public Truck(string plate, double load) : base(plate, 6)
        {
            this.load = load;
        }
        public double GetLoad() { return load; }
        public bool IsHeavy() { return wheels > 4 && load > 10; }
    }
    static class Ex
    {
        public static void RunCar()
        {
            Car c = new Car("11-222-33", 5);
        }
        public static void RunTruck()
        {
            new Truck("44-555-66", 20);
        }
        // slide 13 trace table: the printed lines + the final field values (printed by a TEST helper line)
        public static void RunTrace()
        {
            Car c = new Car("11-222-33", 5);
            // TEST helper: print the final row of the trace table (plate, wheels, seats)
            Console.WriteLine("plate=" + c.GetPlate() + " wheels=" + c.GetWheels() + " seats=" + c.GetSeats());
        }
    }
}

// ======================================================================
// Slide 14 - Vehicle from slide 4 + Vehicle() from slide 14; Car from slide 4 + Car(int) from slide 14.
// ======================================================================
namespace D18_S14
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
        // in Vehicle (slide 14)
        public Vehicle()
        {
            plate = "none";
            wheels = 4;
            Console.WriteLine("Vehicle()");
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
        // in Car: no base(...) (slide 14)
        public Car(int seats)
        {
            this.seats = seats;
            Console.WriteLine("Car: " + seats);
        }
        public int GetSeats() { return seats; }
    }
    static class Ex
    {
        public static void Run()
        {
            Car c = new Car(7);
            Console.WriteLine(c.GetPlate());
        }
    }
}

// ======================================================================
// Slide 16 - Vehicle from slide 4, Truck from slide 16.
// ======================================================================
namespace D18_S16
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
        public string GetPlate() { return plate; }
        public int GetWheels() { return wheels; }
    }
    class Truck : Vehicle
    {
        private double load;
        public Truck(string plate, double load) : base(plate, 6)
        {
            this.load = load;
        }
        public double GetLoad() { return load; }
        public bool IsHeavy() { return wheels > 4 && load > 10; }
    }
    static class Ex
    {
        public static void Run()
        {
            Truck t = new Truck("44-555-66", 20);
            Console.WriteLine(t.GetPlate());
            Console.WriteLine(t.GetLoad());
            Console.WriteLine(t.IsHeavy());
        }
    }
}

// ======================================================================
// Slide 17 - multi-level A <- B <- C
// ======================================================================
namespace D18_S17
{
    class A
    {
        public A() { Console.WriteLine("A"); }
    }
    class B : A
    {
        public B() { Console.WriteLine("B"); }
    }
    class C : B
    {
        public C() { Console.WriteLine("C"); }
    }
    static class Ex
    {
        public static void RunC() { new C(); }
        public static void RunB() { new B(); }
    }
}

// ======================================================================
// Slide 19 quiz - option 2 is claimed to compile (Vehicle has ONLY Vehicle(string, int)). Compile-only.
// ======================================================================
namespace D18_S19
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
        public string GetPlate() { return plate; }
        public int GetWheels() { return wheels; }
    }
    class Car : Vehicle
    {
        private int seats;
        public Car(int s) : base("none", 4) { seats = s; }
    }
}

// ======================================================================
// Slide 20 (exam 1) - class descriptions + solution constructors.
// Describe()/CarInfo() bodies are written from the slide's text: "Describe() returns plate + "," + wheels",
// "CarInfo() returns Describe() + "," + seats".
// ======================================================================
namespace D18_S20
{
    class Vehicle
    {
        protected string plate;
        protected int wheels;
        // in Vehicle (solution)
        public Vehicle() : this("none", 4) { }
        public Vehicle(string plate, int wheels)
        {
            this.plate = plate;
            this.wheels = wheels;
        }
        public string Describe() { return plate + "," + wheels; }
    }
    class Car : Vehicle
    {
        private int seats;
        // in Car (solution)
        public Car(string plate, int seats) : base(plate, 4)
        {
            this.seats = seats;
        }
        public Car(int seats) : base() { this.seats = seats; }
        public string CarInfo() { return Describe() + "," + seats; }
    }
    static class Ex
    {
        public static void Run()
        {
            Vehicle v = new Vehicle();
            Console.WriteLine(v.Describe());
            Car c1 = new Car("33-444-55", 5);
            Console.WriteLine(c1.CarInfo());
            Car c2 = new Car(2);
            Console.WriteLine(c2.CarInfo());
        }
    }
}

// ======================================================================
// Slide 21 (exam 2) - First / Second / Third
// ======================================================================
namespace D18_S21
{
    class First
    {
        protected int x;
        public First(int x) { this.x = x; Console.WriteLine("First " + x); }
    }
    class Second : First
    {
        public Second(int x) : base(x * 2) { Console.WriteLine("Second " + x); }
    }
    class Third : Second
    {
        public Third() : base(5) { Console.WriteLine("Third " + x); }
    }
    static class Ex
    {
        public static void RunThird() { new Third(); }
        public static void RunSecond() { new Second(1); }
    }
}

// ======================================================================
// Slide 22 (exam 3) - solution headers + fields. Compile-only.
// ======================================================================
namespace D18_S22
{
    class Person
    {
        protected string name;
        protected string id;
    }
    class Student : Person
    {
        private int grade;
    }
    class Teacher : Person
    {
        private string subject;
    }
    class School
    {
        private Person[] arr;
        private int count;
    }
}

// ======================================================================
// Slide 25 (lesson homework solutions) (1) Bus - with Vehicle from slide 4. Compile-only.
// ======================================================================
namespace D18_HWS1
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
        public string GetPlate() { return plate; }
        public int GetWheels() { return wheels; }
    }
    class Bus : Vehicle
    {
        private int passengers;
        public Bus(string plate, int passengers) : base(plate, 6)
        {
            this.passengers = passengers;
        }
        public int GetPassengers() { return passengers; }
    }
}

// ======================================================================
// Slide 25 (3) - printing Vehicle of slide 12; Truck of slide 16 with the line
// Console.WriteLine("Truck: " + load); added at the end of its body (as the homework says).
// ======================================================================
namespace D18_HWS3
{
    class Vehicle
    {
        protected string plate;
        protected int wheels;
        public Vehicle(string plate, int wheels)
        {
            this.plate = plate;
            this.wheels = wheels;
            Console.WriteLine("Vehicle: " + plate);
        }
        public string GetPlate() { return plate; }
        public int GetWheels() { return wheels; }
    }
    class Truck : Vehicle
    {
        private double load;
        public Truck(string plate, double load) : base(plate, 6)
        {
            this.load = load;
            Console.WriteLine("Truck: " + load);
        }
        public double GetLoad() { return load; }
        public bool IsHeavy() { return wheels > 4 && load > 10; }
    }
    static class Ex
    {
        public static void Run() { new Truck("12-121-12", 30); }
    }
}

// ======================================================================
// Slide 25 (5) - printing Vehicle + Car of slide 12; Taxi written from the homework text:
// "Taxi : Car with private int num and Taxi(string plate, int seats, int num) : base(plate, seats)
//  that sets num and then prints "Taxi: " + num".
// ======================================================================
namespace D18_HWS5
{
    class Vehicle
    {
        protected string plate;
        protected int wheels;
        public Vehicle(string plate, int wheels)
        {
            this.plate = plate;
            this.wheels = wheels;
            Console.WriteLine("Vehicle: " + plate);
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
            Console.WriteLine("Car: " + seats);
        }
        public int GetSeats() { return seats; }
    }
    class Taxi : Car
    {
        private int num;
        public Taxi(string plate, int seats, int num) : base(plate, seats)
        {
            this.num = num;
            Console.WriteLine("Taxi: " + num);
        }
    }
    static class Ex
    {
        public static void Run() { new Taxi("10-200-30", 3, 77); }
    }
}

// ======================================================================
// Homework sheet Q2 - Vehicle / Van
// ======================================================================
namespace D18_HW02
{
    class Vehicle
    {
        protected string plate;
        protected int wheels;
        public Vehicle(string plate, int wheels)
        {
            this.plate = plate;
            this.wheels = wheels;
            Console.WriteLine("Vehicle " + plate + " " + wheels);
        }
    }
    class Van : Vehicle
    {
        private int doors;
        public Van(string plate, int doors) : base(plate, 4)
        {
            this.doors = doors;
            Console.WriteLine("Van " + doors);
        }
    }
    static class Ex
    {
        public static void RunVan() { Van a = new Van("VN-5", 3); }
        public static void RunVehicle() { Vehicle b = new Vehicle("AB-1", 2); }
    }
}

// ======================================================================
// Homework sheet Q4 - items (B) and (D) are claimed to compile. Compile-only.
// Vehicle written from the text: protected plate, wheels; ONLY Vehicle(string plate, int wheels).
// ======================================================================
namespace D18_HW04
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
    }
    class Tractor : Vehicle
    {
        private int power;
        // (B) in Tractor: both constructors together
        public Tractor(string plate, int power) : base(plate, 4)
        {
            this.power = power;
        }
        public Tractor(string plate) : this(plate, 50) { }
        // (D) in Tractor
        public bool IsStrong() { return power > 100 && wheels == 4; }
    }
}

// ======================================================================
// Homework sheet Q5 - solution classes (b)+(c). Compile-only.
// ======================================================================
namespace D18_HW05
{
    class Member
    {
        protected string name;
        protected int age;
        public Member(string name, int age)
        {
            this.name = name;
            this.age = age;
        }
    }
    class Player : Member
    {
        private int number;
        public Player(string name, int age, int number) : base(name, age)
        {
            this.number = number;
        }
    }
    // FIXED in the sheet (27 Dec 2026): Coach now has a constructor calling base(name, age).
    class Coach : Member
    {
        private int years;
        public Coach(string name, int age, int years) : base(name, age)
        {
            this.years = years;
        }
    }
    class Team
    {
        private Player[] players;
        private int count;
        private Coach coach;
    }
}

// ======================================================================
// Homework sheet Q6 - three levels A / B / C
// ======================================================================
namespace D18_HW06
{
    class A
    {
        protected int x;
        public A()
        {
            x = 1;
            Console.WriteLine("A " + x);
        }
        public A(int x)
        {
            this.x = x;
            Console.WriteLine("A(int) " + x);
        }
    }
    class B : A
    {
        protected int y;
        public B() : base(5)
        {
            y = x + 1;
            Console.WriteLine("B " + y);
        }
        public B(int y)
        {
            this.y = y;
            x = x + y;
            Console.WriteLine("B(int) " + x);
        }
    }
    class C : B
    {
        public C() : base(10)
        {
            x = x * 2;
            Console.WriteLine("C " + x + " " + y);
        }
    }
    // TEST helper (not on the sheet): exposes the final x, y of a C object for the trace table.
    // new Probe() runs exactly C() (implicit : base()), so it prints the same lines as new C().
    class Probe : C
    {
        public string State() { return "x=" + x + " y=" + y; }
    }
    static class Ex
    {
        public static void RunB() { new B(); }
        public static void RunC()
        {
            Probe p = new Probe();          // same as new C();
            Console.WriteLine(p.State());   // TEST helper: last row of the trace table
        }
    }
}

// ======================================================================
// Homework sheet Q7 - skeleton + solution constructors
// ======================================================================
namespace D18_HW07
{
    class Vehicle
    {
        protected string plate;
        protected int wheels;
        // (a) in Vehicle
        public Vehicle() : this("new", 4) { }
        public Vehicle(string plate, int wheels)
        {
            this.plate = plate;
            this.wheels = wheels;
        }
        public string Info()
        {
            return plate + "/" + wheels;
        }
    }
    class Truck : Vehicle
    {
        private double load;
        // (b) in Truck
        public Truck(string plate, double load) : base(plate, 6)
        {
            this.load = load;
        }
        public Truck(double load) : this("new", load) { }
        public Truck() : this(5) { }
        public string TruckInfo()
        {
            return Info() + "/" + load;
        }
    }
    static class Ex
    {
        public static void Run()
        {
            Vehicle v = new Vehicle();
            Console.WriteLine(v.Info());
            Truck t1 = new Truck("TR-1", 12);
            Console.WriteLine(t1.TruckInfo());
            Truck t2 = new Truck(8);
            Console.WriteLine(t2.TruckInfo());
            Truck t3 = new Truck();
            Console.WriteLine(t3.TruckInfo());
        }
    }
}

// ======================================================================
// Homework sheet Q8 - Box / ColorBox
// ======================================================================
namespace D18_HW08
{
    class Box
    {
        protected int w;
        protected int h;
        public Box(int w, int h)
        {
            this.w = w;
            this.h = h;
            Console.WriteLine("Box " + w + "x" + h);
        }
        public Box(int side) : this(side, side)
        {
            Console.WriteLine("square");
        }
        public int Area() { return w * h; }
    }
    class ColorBox : Box
    {
        private string color;
        public ColorBox(string color, int side) : base(side + 1)
        {
            this.color = color;
            w = w - 2;
            Console.WriteLine(color + " " + w + "x" + h);
        }
        public ColorBox(string color) : this(color, 3)
        {
            Console.WriteLine("default");
        }
    }
    static class Ex
    {
        public static void RunA()
        {
            ColorBox a = new ColorBox("red");
            Console.WriteLine(a.Area());
        }
        public static void RunB() { new ColorBox("blue", 1); }
    }
}

// ======================================================================
// Homework sheet Q9 - Engine / Vehicle / Car / SportsCar
// ======================================================================
namespace D18_HW09
{
    class Engine
    {
        private int hp;
        public Engine(int hp)
        {
            this.hp = hp;
            Console.WriteLine("Engine " + hp);
        }
    }
    class Vehicle
    {
        protected string plate;
        public Vehicle(string plate)
        {
            this.plate = plate;
            Console.WriteLine("Vehicle " + plate);
        }
    }
    class Car : Vehicle
    {
        private Engine engine;
        public Car(string plate, int hp) : base(plate)
        {
            engine = new Engine(hp);
            Console.WriteLine("Car " + plate);
        }
    }
    class SportsCar : Car
    {
        public SportsCar(string plate) : base(plate, 300)
        {
            Console.WriteLine("Sports");
        }
    }
    static class Ex
    {
        public static void Run() { new SportsCar("S-1"); }
    }
}

// ======================================================================
// Homework sheet Q10 - P / Q / R
// ======================================================================
namespace D18_HW10
{
    class P
    {
        protected int a;
        public P() : this(1)
        {
            Console.WriteLine("P()");
        }
        public P(int a)
        {
            this.a = a;
            Console.WriteLine("P " + a);
        }
    }
    class Q : P
    {
        public Q(int k) : base(k * 2)
        {
            Console.WriteLine("Q " + k);
        }
        public Q()
        {
            a = a + 5;
            Console.WriteLine("Q() " + a);
        }
    }
    class R : Q
    {
        public R(int k) : base(k + 1)
        {
            Console.WriteLine("R " + a);
        }
        public R() : this(0)
        {
            Console.WriteLine("R()");
        }
    }
    static class Ex
    {
        public static void Run1() { new Q(); }
        public static void Run2() { new R(3); }
        public static void Run3() { new R(); }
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
            // ---------- lesson D18 ----------
            T.Expect("D18 slide 5 inherited GetPlate/GetWheels", () => D18_S05.Ex.Run(),
                "11-222-33 5\n44-555-66 6");
            T.Expect("D18 slide 9 c.Info() with protected plate", () => D18_S09.Ex.Run(),
                "11-222-33 seats=5");
            T.Expect("D18 slide 12 new Car order of prints", () => D18_S12.Ex.RunCar(),
                "Vehicle: 11-222-33\nCar: 5");
            T.Expect("D18 slide 12 new Truck (no print in Truck)", () => D18_S12.Ex.RunTruck(),
                "Vehicle: 44-555-66");
            T.Expect("D18 slide 13 trace table (prints + final plate/wheels/seats)", () => D18_S12.Ex.RunTrace(),
                "Vehicle: 11-222-33\nCar: 5\nplate=11-222-33 wheels=4 seats=5");
            T.Expect("D18 slide 14 omitted base(...) -> Vehicle()", () => D18_S14.Ex.Run(),
                "Vehicle()\nCar: 7\nnone");
            T.Expect("D18 slide 16 Truck GetLoad/IsHeavy", () => D18_S16.Ex.Run(),
                "44-555-66\n20\nTrue");
            T.Expect("D18 slide 17 new C()", () => D18_S17.Ex.RunC(),
                "A\nB\nC");
            T.Expect("D18 slide 17 new B()", () => D18_S17.Ex.RunB(),
                "A\nB");
            T.Expect("D18 slide 20 exam 1 constructors", () => D18_S20.Ex.Run(),
                "none,4\n33-444-55,4,5\nnone,4,2");
            T.Expect("D18 slide 21 exam 2 (a) new Third()", () => D18_S21.Ex.RunThird(),
                "First 10\nSecond 5\nThird 10");
            T.Expect("D18 slide 21 exam 2 (b) new Second(1)", () => D18_S21.Ex.RunSecond(),
                "First 2\nSecond 1");
            T.Expect("D18 slide 25 HW (3) Truck with print", () => D18_HWS3.Ex.Run(),
                "Vehicle: 12-121-12\nTruck: 30");
            T.Expect("D18 slide 25 HW (5) Taxi", () => D18_HWS5.Ex.Run(),
                "Vehicle: 10-200-30\nCar: 3\nTaxi: 77");

            // ---------- homework sheet D18 ----------
            T.Expect("D18 HW Q2 new Van", () => D18_HW02.Ex.RunVan(),
                "Vehicle VN-5 4\nVan 3");
            T.Expect("D18 HW Q2 new Vehicle", () => D18_HW02.Ex.RunVehicle(),
                "Vehicle AB-1 2");
            T.Expect("D18 HW Q6 (a) new B()", () => D18_HW06.Ex.RunB(),
                "A(int) 5\nB 6");
            T.Expect("D18 HW Q6 (b) new C() trace (+ final x, y)", () => D18_HW06.Ex.RunC(),
                "A 1\nB(int) 11\nC 22 10\nx=22 y=10");
            T.Expect("D18 HW Q7 constructors by output", () => D18_HW07.Ex.Run(),
                "new/4\nTR-1/6/12\nnew/6/8\nnew/6/5");
            T.Expect("D18 HW Q8 (a) ColorBox(\"red\") + Area", () => D18_HW08.Ex.RunA(),
                "Box 4x4\nsquare\nred 2x4\ndefault\n8");
            T.Expect("D18 HW Q8 (b) ColorBox(\"blue\", 1)", () => D18_HW08.Ex.RunB(),
                "Box 2x2\nsquare\nblue 0x2");
            T.Expect("D18 HW Q9 (a) new SportsCar", () => D18_HW09.Ex.Run(),
                "Vehicle S-1\nEngine 300\nCar S-1\nSports");
            T.Expect("D18 HW Q10 output 1 = new Q()", () => D18_HW10.Ex.Run1(),
                "P 1\nP()\nQ() 6");
            T.Expect("D18 HW Q10 output 2 = new R(3)", () => D18_HW10.Ex.Run2(),
                "P 8\nQ 4\nR 8");
            T.Expect("D18 HW Q10 output 3 = new R()", () => D18_HW10.Ex.Run3(),
                "P 2\nQ 1\nR 2\nR()");
        }
    }
}

// ======================================================================
// COMPILE-ERROR CLAIMS (check manually) - these lines are NOT in the build:
// COMPILE-ERROR CLAIMS (check manually): slide 9   Car.Info() { return plate + ...; } with plate PRIVATE in Vehicle — plate not accessible (private)
// COMPILE-ERROR CLAIMS (check manually): slide 10  c.plate (from Main, even if protected) — not accessible outside the hierarchy
// COMPILE-ERROR CLAIMS (check manually): slide 15  public Car(int seats) { this.seats = seats; } (Vehicle has ONLY Vehicle(string,int)) — no Vehicle() for the implicit base()
// COMPILE-ERROR CLAIMS (check manually): slide 15  Car with NO constructor at all (same Vehicle) — implicit ctor calls base() too
// COMPILE-ERROR CLAIMS (check manually): slide 16  Vehicle v = new Vehicle("77-888-99", 2); v.GetLoad(); — Vehicle has no GetLoad
// COMPILE-ERROR CLAIMS (check manually): slide 18  class Car extends Vehicle — Java syntax, not C#
// COMPILE-ERROR CLAIMS (check manually): slide 18  base(plate, 4); written INSIDE the constructor body — must be after the header
// COMPILE-ERROR CLAIMS (check manually): slide 18  forgetting : base(...) when Vehicle has no parameterless ctor — no Vehicle() (same as slide 15)
// COMPILE-ERROR CLAIMS (check manually): slide 18  private base field used in derived class — not accessible (same as slide 9)
// COMPILE-ERROR CLAIMS (check manually): slide 19  public Car(int s) { seats = s; } — implicit base() but no Vehicle()
// COMPILE-ERROR CLAIMS (check manually): slide 19  public Car(int s) { base("none", 4); seats = s; } — base(...) cannot be written inside the body
// COMPILE-ERROR CLAIMS (check manually): slide 21  (c) Third() without : base(5) — no Second() without parameters
// COMPILE-ERROR CLAIMS (check manually): slide 25  HW (4) public Car(int seats) { this.seats = seats; } — implicit base(), no Vehicle()
// COMPILE-ERROR CLAIMS (check manually): HW Q3 (b) inside Car: km = km + 10; — km is private in Vehicle
// COMPILE-ERROR CLAIMS (check manually): HW Q3 (d) in Main: Console.WriteLine(c.plate); — protected is closed to Main
// COMPILE-ERROR CLAIMS (check manually): HW Q4 (A) public Tractor(int power) { this.power = power; } — implicit base(), no Vehicle()
// COMPILE-ERROR CLAIMS (check manually): HW Q4 (C) public Tractor(string plate) { base(plate, 4); power = 50; } — base(...) inside the body
// COMPILE-ERROR CLAIMS (check manually): HW Q4 (E) Vehicle v = new Vehicle("AB-1", 4); v.GetPower(); — Vehicle has no GetPower
//
// SKIPPED slide 2: hook classes Car/Truck (no output claimed).
// SKIPPED slide 25 HW (6): Book : Item solution is a header sketch (class lines with comments, no Item constructor) - cannot compile as shown.
// SKIPPED HW Q3 (a),(c),(e): classes shown as "constructor omitted" / "class Car : Vehicle { ... }" - no runnable code and no output claimed.
// SKIPPED HW Q5 runtime: no output claimed (Member/Player are compiled above as a compile-only check).
// (FIXED 27 Dec 2026 — the sheet now has the Coach constructor; kept for history)
// SHEET-SOLUTION COMPILE PROBLEM (not claimed as an error by the sheet): HW Q5 solution class Coach : Member { private int years; }
//   has no constructor, and Member has only Member(string name, int age) -> implicit base() fails (CS7036).
//   Coach and Team are commented out above. Fix idea: add public Coach(string name, int age, int years) : base(name, age) { ... }
//   or say in the solution "constructors of Coach omitted".
// ======================================================================
