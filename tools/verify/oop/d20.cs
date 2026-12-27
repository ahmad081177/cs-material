// d20.cs - self-check for lesson D20 (site/lessons/ds/d20-reference-types.html)
//          and its homework sheet (site/homework/d20-homework.html).
// Run:  pwsh tools/verify/run.ps1 tools/verify/oop/d20.cs
// The lesson's Vehicle/Car/Truck/Garage live in namespace D20_L. Examples that add a different version of a
// method (Garage.Seats A-E, Car.Equals, ...) get their own namespace; those that only need the lesson's
// Vehicle/Car/Truck import them with "using D20_L;" and define their own Garage (local types win over imported ones).
// Expected strings are the outputs AS STATED on the slide/sheet (not recomputed).
using System;
using System.IO;

// ======================================================================
// Lesson classes - slide 4 (Vehicle, Car). Truck is described in prose on slide 4
// ("like Car: double load, base(plate, 6), GetLoad(), ToString returns base.ToString() + ", load " + load")
// and written here in the same pattern as Car (same code as D19 slides 7+12).
// Garage: slide 4 says it contains Vehicle[] arr and int count; TotalSeats from slide 14, MaxLoad from slide 15.
// ======================================================================
namespace D20_L
{
    class Vehicle
    {
        protected string plate;
        protected int wheels;
        private static int count = 0;
        public Vehicle(string plate, int wheels)
        {
            this.plate = plate;
            this.wheels = wheels;
            count++;
        }
        public string GetPlate() { return plate; }
        public override string ToString() { return plate + " (" + wheels + " wheels)"; }
    }
    class Car : Vehicle
    {
        private int seats;
        public Car(string plate, int seats) : base(plate, 4)
        {
            this.seats = seats;
        }
        public int GetSeats() { return seats; }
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
        public double GetLoad() { return load; }
        public override string ToString()
        {
            return base.ToString() + ", load " + load;
        }
    }
    class Garage
    {
        private Vehicle[] arr;
        private int count;
        // TEST-ONLY constructor (the lesson never shows how the garage is filled)
        public Garage(Vehicle[] arr, int count) { this.arr = arr; this.count = count; }
        // in class Garage (slide 14)
        public int TotalSeats()
        {
            int sum = 0;
            for (int i = 0; i < count; i++)
            {
                if (arr[i] is Car)
                    sum += ((Car)arr[i]).GetSeats();
            }
            return sum;
        }
        // slide 15 solution
        public double MaxLoad()
        {
            double max = 0;
            for (int i = 0; i < count; i++)
            {
                if (arr[i] is Truck)
                {
                    double l = ((Truck)arr[i]).GetLoad();
                    if (l > max)
                        max = l;
                }
            }
            return max;
        }
    }

    static class Ex
    {
        // slide 2 (line 3 removed, as the slide says)
        public static void RunS02()
        {
            Vehicle v = new Car("C1", 5);
            Console.WriteLine(v);
        }
        // slide 6 (line 4 removed)
        public static void RunS06()
        {
            Vehicle v = new Car("C1", 5);
            Console.WriteLine(v.GetPlate());
            Console.WriteLine(v);
        }
        // slide 7 (line 2 removed)
        public static void RunS07()
        {
            Vehicle v = new Car("C1", 5);
            Car c2 = (Car)v;     // OK
            Console.WriteLine(c2.GetSeats());
            Console.WriteLine(((Car)v).GetSeats());
        }
        // slide 8
        public static void RunS08()
        {
            Vehicle v = new Truck("T1", 10);
            Car c = (Car)v;          // compiles
            Console.WriteLine(c.GetSeats());
        }
        // slide 8 callout + slide 11 quiz
        public static void RunVehicleToCar()
        {
            Vehicle v = new Vehicle("V1", 2);
            Car c = (Car)v;
        }
        // slide 10 table - each row checked alone after the common setup line
        public static void RunS10Row1()
        {
            Vehicle v1 = new Car("C1", 5);   Vehicle v2 = new Truck("T1", 10);   Car c1 = new Car("C2", 4);
            Vehicle v3 = c1;
        }
        public static void RunS10Row3()
        {
            Vehicle v1 = new Car("C1", 5);   Vehicle v2 = new Truck("T1", 10);   Car c1 = new Car("C2", 4);
            Car c3 = (Car)v1;
        }
        public static void RunS10Row4()
        {
            Vehicle v1 = new Car("C1", 5);   Vehicle v2 = new Truck("T1", 10);   Car c1 = new Car("C2", 4);
            Car c4 = (Car)v2;
        }
        public static void RunS10Row6()
        {
            Vehicle v1 = new Car("C1", 5);   Vehicle v2 = new Truck("T1", 10);   Car c1 = new Car("C2", 4);
            Console.WriteLine(v2);
        }
        public static void RunS10Row8()
        {
            Vehicle v1 = new Car("C1", 5);   Vehicle v2 = new Truck("T1", 10);   Car c1 = new Car("C2", 4);
            Console.WriteLine(((Car)v1).GetSeats());
        }
        // slide 12
        public static void RunS12()
        {
            Vehicle v1 = new Car("C1", 5);
            Vehicle v2 = new Truck("T1", 10);
            Vehicle v3 = null;
            Console.WriteLine(v1 is Car);
            Console.WriteLine(v1 is Vehicle);
            Console.WriteLine(v2 is Car);
            Console.WriteLine(v3 is Vehicle);
        }
        // slide 13
        static void Show(Vehicle v)
        {
            if (v is Car)
            {
                Car c = (Car)v;
                Console.WriteLine(c.GetPlate() + ": " + c.GetSeats() + " seats");
            }
            else
                Console.WriteLine(v.GetPlate() + ": not a car");
        }
        public static void RunS13()
        {
            Show(new Car("C1", 5));
            Show(new Truck("T1", 10));
        }
        // slide 14 garage: Car C1 (5 seats), Truck T1, Car C2 (4 seats), Vehicle V1, null, null; count = 4.
        // T1's load = 10 (slide 15 (b) and slides 5/10); V1's wheels are not given -> 2 (any value; not used).
        static Garage LessonGarage()
        {
            Vehicle[] arr = { new Car("C1", 5), new Truck("T1", 10), new Car("C2", 4), new Vehicle("V1", 2), null, null };
            return new Garage(arr, 4);
        }
        public static void RunS14() { Console.WriteLine(LessonGarage().TotalSeats()); }
        public static void RunS15() { Console.WriteLine(LessonGarage().MaxLoad()); }
        // slide 23 quiz: the three lines claimed to compile; "v is Truck gives False" (TEST helper prints b)
        public static void RunS23()
        {
            Vehicle v = new Car("C1", 5);
            Console.WriteLine(v.GetPlate());
            Car c = (Car)v;
            bool b = v is Truck;
            Console.WriteLine(b);   // TEST helper
        }
        // slide 26 (lesson HW solutions) (1): common setup, each line alone
        public static void RunHWS1b()
        {
            Vehicle v = new Truck("T2", 8); Car c = new Car("C5", 2);
            Truck t = (Truck)v;
        }
        public static void RunHWS1c()
        {
            Vehicle v = new Truck("T2", 8); Car c = new Car("C5", 2);
            Car c2 = (Car)v;
        }
        public static void RunHWS1d()
        {
            Vehicle v = new Truck("T2", 8); Car c = new Car("C5", 2);
            Vehicle w = c;
        }
        public static void RunHWS1e()
        {
            Vehicle v = new Truck("T2", 8); Car c = new Car("C5", 2);
            Console.WriteLine(v);
        }

        // ---------- homework sheet (same classes) ----------
        // Q1 table: object type + field values of every reference (TEST helper prints), and v1 is the same object as c
        public static void RunHW01Table()
        {
            Car c = new Car("C7", 5);
            Vehicle v1 = c;
            Vehicle v2 = new Truck("T3", 12);
            Vehicle v3 = new Vehicle("V9", 2);
            Console.WriteLine(c.GetType().Name + " " + c);
            Console.WriteLine(v1.GetType().Name + " " + v1);
            Console.WriteLine(v2.GetType().Name + " " + v2);
            Console.WriteLine(v3.GetType().Name + " " + v3);
            Console.WriteLine(object.ReferenceEquals(v1, c));
        }
        public static void RunHW01c()
        {
            Car c = new Car("C7", 5);
            Vehicle v1 = c;
            Vehicle v2 = new Truck("T3", 12);
            Vehicle v3 = new Vehicle("V9", 2);
            Console.WriteLine(v1);
        }
        // Q2 (a)-(f), one line each (TEST helper prints)
        public static void RunHW02()
        {
            Vehicle v1 = new Car("C1", 5);
            Vehicle v2 = new Truck("T1", 10);
            Vehicle v3 = new Vehicle("V1", 2);
            Vehicle v4 = null;
            Console.WriteLine(v1 is Car);
            Console.WriteLine(v1 is Truck);
            Console.WriteLine(v2 is Vehicle);
            Console.WriteLine(v3 is Car);
            Console.WriteLine(v3 is Vehicle);
            Console.WriteLine(v4 is Vehicle);
        }
        // Q3 (a), (c)
        public static void RunHW03a()
        {
            Vehicle v = new Car("C1", 5); Truck t = new Truck("T1", 9);
            Vehicle w = t;
        }
        public static void RunHW03c()
        {
            Vehicle v = new Car("C1", 5); Truck t = new Truck("T1", 9);
            Console.WriteLine(v.GetPlate());
        }
        // Q4 rows 1,2,3,4,7 (each alone after the setup)
        public static void RunHW04Row1()
        {
            Vehicle a = new Truck("T5", 7); Vehicle b = new Car("C3", 2); Car c = new Car("C8", 6);
            Truck t = (Truck)a; Console.WriteLine(t.GetLoad());
        }
        public static void RunHW04Row2()
        {
            Vehicle a = new Truck("T5", 7); Vehicle b = new Car("C3", 2); Car c = new Car("C8", 6);
            Car x = (Car)a;
        }
        public static void RunHW04Row3()
        {
            Vehicle a = new Truck("T5", 7); Vehicle b = new Car("C3", 2); Car c = new Car("C8", 6);
            Console.WriteLine(b);
        }
        public static void RunHW04Row4()
        {
            Vehicle a = new Truck("T5", 7); Vehicle b = new Car("C3", 2); Car c = new Car("C8", 6);
            Console.WriteLine(((Car)b).GetSeats() + c.GetSeats());
        }
        public static void RunHW04Row7()
        {
            Vehicle a = new Truck("T5", 7); Vehicle b = new Car("C3", 2); Car c = new Car("C8", 6);
            Console.WriteLine((Vehicle)c);
        }
    }
}

// ======================================================================
// Slides 17-18 - hierarchy deduction. Lines: A a1 = new B(); B b1 = new C(); A a2 = new D();  (+ B b2 = (B)a2;)
// Each diagram claimed POSSIBLE is built and the lines are run (expected: no output, no exception).
// ======================================================================
namespace D20_S17_D1   // diagram (1): B->A, D->A, C->B
{
    class A { }
    class B : A { }
    class D : A { }
    class C : B { }
    static class Ex
    {
        public static void Run() { A a1 = new B(); B b1 = new C(); A a2 = new D(); }
        public static void RunCast() { A a1 = new B(); B b1 = new C(); A a2 = new D(); B b2 = (B)a2; }
    }
}
namespace D20_S17_D4   // diagram (4): B->A, C->B, D->C
{
    class A { }
    class B : A { }
    class C : B { }
    class D : C { }
    static class Ex
    {
        public static void Run() { A a1 = new B(); B b1 = new C(); A a2 = new D(); }
        public static void RunCast() { A a1 = new B(); B b1 = new C(); A a2 = new D(); B b2 = (B)a2; }
    }
}

// ======================================================================
// Slide 19 (exam 2). Lines: C c1 = new A(); B b1 = new D(); C c2 = new B();  (b) + B b2 = (B)c1;
// ======================================================================
namespace D20_S19_D1   // diagram (1): A->C, B->C, D->B
{
    class C { }
    class A : C { }
    class B : C { }
    class D : B { }
    static class Ex
    {
        public static void Run() { C c1 = new A(); B b1 = new D(); C c2 = new B(); }
        public static void RunCast() { C c1 = new A(); B b1 = new D(); C c2 = new B(); B b2 = (B)c1; }
    }
}
namespace D20_S19_D2   // diagram (2): B->C, A->B, D->B
{
    class C { }
    class B : C { }
    class A : B { }
    class D : B { }
    static class Ex
    {
        public static void Run() { C c1 = new A(); B b1 = new D(); C c2 = new B(); }
        public static void RunCast() { C c1 = new A(); B b1 = new D(); C c2 = new B(); B b2 = (B)c1; }
    }
}

// ======================================================================
// Slide 20 (exam 3). Lines: A a1 = new C(); A a2 = new D(); C c1 = new D(); B b1 = (B)a1;
// The two diagrams of the solution.
// ======================================================================
namespace D20_S20_X   // A <- B <- C <- D
{
    class A { }
    class B : A { }
    class C : B { }
    class D : C { }
    static class Ex
    {
        public static void Run() { A a1 = new C(); A a2 = new D(); C c1 = new D(); B b1 = (B)a1; }
    }
}
namespace D20_S20_Y   // B <- A <- C <- D
{
    class B { }
    class A : B { }
    class C : A { }
    class D : C { }
    static class Ex
    {
        public static void Run() { A a1 = new C(); A a2 = new D(); C c1 = new D(); B b1 = (B)a1; }
    }
}

// ======================================================================
// Slide 21 - Equals(object) in Vehicle (long form). Vehicle/Car of slide 4.
// ======================================================================
namespace D20_S21
{
    class Vehicle
    {
        protected string plate;
        protected int wheels;
        private static int count = 0;
        public Vehicle(string plate, int wheels)
        {
            this.plate = plate;
            this.wheels = wheels;
            count++;
        }
        public string GetPlate() { return plate; }
        public override string ToString() { return plate + " (" + wheels + " wheels)"; }
        // in class Vehicle
        public override bool Equals(object other)
        {
            if (!(other is Vehicle))
                return false;
            Vehicle v = (Vehicle)other;
            return plate == v.plate;
        }
    }
    class Car : Vehicle
    {
        private int seats;
        public Car(string plate, int seats) : base(plate, 4)
        {
            this.seats = seats;
        }
        public int GetSeats() { return seats; }
        public override string ToString()
        {
            return base.ToString() + ", " + seats + " seats";
        }
    }
    static class Ex
    {
        public static void Run()
        {
            Vehicle a = new Car("C1", 5);
            Car c = new Car("C1", 4);
            Console.WriteLine(a.Equals(c));
            Console.WriteLine(a == c);
            Console.WriteLine(a.Equals("C1"));
        }
    }
}

// Slide 21 - same, with the short form of Equals ("appeared in the 2025 exam")
namespace D20_S21B
{
    class Vehicle
    {
        protected string plate;
        protected int wheels;
        private static int count = 0;
        public Vehicle(string plate, int wheels)
        {
            this.plate = plate;
            this.wheels = wheels;
            count++;
        }
        public string GetPlate() { return plate; }
        public override string ToString() { return plate + " (" + wheels + " wheels)"; }
        public override bool Equals(object other)
        {
            return other is Vehicle && plate == ((Vehicle)other).plate;
        }
    }
    class Car : Vehicle
    {
        private int seats;
        public Car(string plate, int seats) : base(plate, 4)
        {
            this.seats = seats;
        }
        public int GetSeats() { return seats; }
        public override string ToString()
        {
            return base.ToString() + ", " + seats + " seats";
        }
    }
    static class Ex
    {
        public static void Run()
        {
            Vehicle a = new Car("C1", 5);
            Car c = new Car("C1", 4);
            Console.WriteLine(a.Equals(c));
            Console.WriteLine(a == c);
            Console.WriteLine(a.Equals("C1"));
        }
    }
}

// ======================================================================
// Slide 26 (lesson HW solutions) (3) BiggestCar - compile-only (no output claimed)
// ======================================================================
namespace D20_HWS3
{
    using D20_L;
    class Garage
    {
        private Vehicle[] arr;
        private int count;
        // (3) in Garage
        public Car BiggestCar()
        {
            Car best = null;
            for (int i = 0; i < count; i++)
            {
                if (arr[i] is Car)
                {
                    Car c = (Car)arr[i];
                    if (best == null || c.GetSeats() > best.GetSeats())
                        best = c;
                }
            }
            return best;
        }
    }
}

// Slide 26 (4): B and C inherit from A; A a2 = new C(); B b = (B)a2;
namespace D20_HWS4
{
    class A { }
    class B : A { }
    class C : A { }
    static class Ex
    {
        public static void Run() { A a2 = new C(); B b = (B)a2; }
    }
}

// Slide 26 (5): B b1 = new A(); C c1 = new B(); D d1 = new A();  - the three claimed diagrams
namespace D20_HWS5_1   // A->B->C->D
{
    class D { }
    class C : D { }
    class B : C { }
    class A : B { }
    static class Ex { public static void Run() { B b1 = new A(); C c1 = new B(); D d1 = new A(); } }
}
namespace D20_HWS5_2   // A->B->D->C
{
    class C { }
    class D : C { }
    class B : D { }
    class A : B { }
    static class Ex { public static void Run() { B b1 = new A(); C c1 = new B(); D d1 = new A(); } }
}
namespace D20_HWS5_3   // A->D->B->C
{
    class C { }
    class B : C { }
    class D : B { }
    class A : D { }
    static class Ex { public static void Run() { B b1 = new A(); C c1 = new B(); D d1 = new A(); } }
}

// Slide 26 (6) Car.Equals - compile-only (no output claimed). Car = slide 4 Car + the solution's Equals.
namespace D20_HWS6
{
    using D20_L;
    class Car : Vehicle
    {
        private int seats;
        public Car(string plate, int seats) : base(plate, 4)
        {
            this.seats = seats;
        }
        public int GetSeats() { return seats; }
        // (6) in Car
        public override bool Equals(object other)
        {
            if (!(other is Car))
                return false;
            Car c = (Car)other;
            return plate == c.plate && seats == c.seats;
        }
    }
}

// ======================================================================
// Homework sheet Q5 - GetTrucks (solution). Garage C1, T1, V1, T2.
// The loads / seats / wheels are not given on the sheet -> any values (they do not affect the result).
// ======================================================================
namespace D20_HW05
{
    using D20_L;
    class Garage
    {
        private Vehicle[] arr;
        private int count;
        // TEST-ONLY constructor
        public Garage(Vehicle[] arr, int count) { this.arr = arr; this.count = count; }
        public Truck[] GetTrucks()
        {
            int n = 0;
            for (int i = 0; i < count; i++)
            {
                if (arr[i] is Truck)
                {
                    n++;
                }
            }
            Truck[] res = new Truck[n];
            int k = 0;
            for (int i = 0; i < count; i++)
            {
                if (arr[i] is Truck)
                {
                    res[k] = (Truck)arr[i];
                    k++;
                }
            }
            return res;
        }
    }
    static class Ex
    {
        public static void Run()
        {
            Vehicle[] arr = { new Car("C1", 5), new Truck("T1", 10), new Vehicle("V1", 2), new Truck("T2", 10) };
            Garage g = new Garage(arr, 4);
            Truck[] res = g.GetTrucks();
            // TEST helper: print "length [plates]" (the solution states: array of length 2: [T1, T2])
            string s = res.Length + " [";
            for (int i = 0; i < res.Length; i++)
            {
                if (i > 0) s += ", ";
                s += res[i].GetPlate();
            }
            Console.WriteLine(s + "]");
        }
    }
}

// ======================================================================
// Homework sheet Q6. Lines: B b1 = new D(); A a1 = new B(); A a2 = new C();  (b) + C c1 = (C)a1;
// ======================================================================
namespace D20_HW06_D1   // (1) B->A, C->A, D->B
{
    class A { }
    class B : A { }
    class C : A { }
    class D : B { }
    static class Ex
    {
        public static void Run() { B b1 = new D(); A a1 = new B(); A a2 = new C(); }
        public static void RunCast() { B b1 = new D(); A a1 = new B(); A a2 = new C(); C c1 = (C)a1; }
    }
}
namespace D20_HW06_D4   // (4) B->A, C->B, D->C
{
    class A { }
    class B : A { }
    class C : B { }
    class D : C { }
    static class Ex
    {
        public static void Run() { B b1 = new D(); A a1 = new B(); A a2 = new C(); }
        public static void RunCast() { B b1 = new D(); A a1 = new B(); A a2 = new C(); C c1 = (C)a1; }
    }
}
namespace D20_HW06_D5   // (5) C->A, B->C, D->B
{
    class A { }
    class C : A { }
    class B : C { }
    class D : B { }
    static class Ex
    {
        public static void Run() { B b1 = new D(); A a1 = new B(); A a2 = new C(); }
        public static void RunCast() { B b1 = new D(); A a1 = new B(); A a2 = new C(); C c1 = (C)a1; }
    }
}

// ======================================================================
// Homework sheet Q7 - Mystery. Garage (count = 5): Car C1 5, Truck T1 8, Vehicle V1 2, Car C2 3, Truck T2 15.
// ======================================================================
namespace D20_HW07
{
    using D20_L;
    class Garage
    {
        private Vehicle[] arr;
        private int count;
        // TEST-ONLY constructor
        public Garage(Vehicle[] arr, int count) { this.arr = arr; this.count = count; }
        // in class Garage
        public string Mystery()
        {
            string s = "";
            int total = 0;
            for (int i = 0; i < count; i++)
            {
                if (arr[i] is Car)
                {
                    total += ((Car)arr[i]).GetSeats();
                }
                else if (arr[i] is Truck)
                {
                    if (((Truck)arr[i]).GetLoad() > 10)
                    {
                        s += arr[i].GetPlate() + " ";
                    }
                }
                else
                {
                    total = total - 1;
                }
            }
            return s + total;
        }
    }
    static class Ex
    {
        public static void Run()
        {
            Vehicle[] arr = { new Car("C1", 5), new Truck("T1", 8), new Vehicle("V1", 2), new Car("C2", 3), new Truck("T2", 15) };
            Console.WriteLine(new Garage(arr, 5).Mystery());
        }
    }
}

// ======================================================================
// Homework sheet Q8 - the single claimed diagram D -> B -> C -> A.
// Lines: B b1 = new D(); A a1 = new C(); A a2 = new B(); C c1 = (C)a2;   (c)(1) D d1 = (D)a1;  (c)(2) C c2 = b1;
// ======================================================================
namespace D20_HW08
{
    class A { }
    class C : A { }
    class B : C { }
    class D : B { }
    static class Ex
    {
        public static void Run() { B b1 = new D(); A a1 = new C(); A a2 = new B(); C c1 = (C)a2; }
        public static void RunC1() { B b1 = new D(); A a1 = new C(); A a2 = new B(); C c1 = (C)a2; D d1 = (D)a1; }
        public static void RunC2() { B b1 = new D(); A a1 = new C(); A a2 = new B(); C c1 = (C)a2; C c2 = b1; }
    }
}

// ======================================================================
// Homework sheet Q9 - versions (B), (D), (E) of int Seats() (A and C are claimed compile errors).
// arr length 5, count = 3: Car C1 5, Truck T1 8, Car C2 4, null, null.
// Body of every version: int sum = 0; <loop>; return sum;
// ======================================================================
namespace D20_HW09B
{
    using D20_L;
    class Garage
    {
        private Vehicle[] arr;
        private int count;
        // TEST-ONLY constructor
        public Garage(Vehicle[] arr, int count) { this.arr = arr; this.count = count; }
        public int Seats()
        {
            int sum = 0;
            // (B)
            for (int i = 0; i < count; i++)
            {
                sum += ((Car)arr[i]).GetSeats();
            }
            return sum;
        }
    }
    static class Ex
    {
        public static void Run()
        {
            Vehicle[] arr = { new Car("C1", 5), new Truck("T1", 8), new Car("C2", 4), null, null };
            Console.WriteLine(new Garage(arr, 3).Seats());
        }
    }
}
namespace D20_HW09D
{
    using D20_L;
    class Garage
    {
        private Vehicle[] arr;
        private int count;
        // TEST-ONLY constructor
        public Garage(Vehicle[] arr, int count) { this.arr = arr; this.count = count; }
        public int Seats()
        {
            int sum = 0;
            // (D)
            for (int i = 0; i < arr.Length; i++)
            {
                if (arr[i] is Car)
                    sum += ((Car)arr[i]).GetSeats();
            }
            return sum;
        }
    }
    static class Ex
    {
        public static void Run()
        {
            Vehicle[] arr = { new Car("C1", 5), new Truck("T1", 8), new Car("C2", 4), null, null };
            Console.WriteLine(new Garage(arr, 3).Seats());
        }
    }
}
namespace D20_HW09E
{
    using D20_L;
    class Garage
    {
        private Vehicle[] arr;
        private int count;
        // TEST-ONLY constructor
        public Garage(Vehicle[] arr, int count) { this.arr = arr; this.count = count; }
        public int Seats()
        {
            int sum = 0;
            // (E)
            for (int i = 0; i < arr.Length; i++)
            {
                if (!(arr[i] is Truck))
                    sum += ((Car)arr[i]).GetSeats();
            }
            return sum;
        }
    }
    static class Ex
    {
        public static void Run()
        {
            Vehicle[] arr = { new Car("C1", 5), new Truck("T1", 8), new Car("C2", 4), null, null };
            Console.WriteLine(new Garage(arr, 3).Seats());
        }
    }
}

// ======================================================================
// Homework sheet Q10 (b) - real diagram B->A, C->A, D->C; the solution's lines and their stated output
// ======================================================================
namespace D20_HW10
{
    class A { }
    class B : A { }
    class C : A { }
    class D : C { }
    static class Ex
    {
        public static void Run()
        {
            A a1 = new B();
            A a2 = new C();
            C c1 = new D();
            Console.WriteLine(a1 is C);   // False
            Console.WriteLine(a2 is B);   // False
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
            // ---------- lesson D20 ----------
            T.Expect("D20 slide 2 WriteLine(v) (line 3 removed)", () => D20_L.Ex.RunS02(),
                "C1 (4 wheels), 5 seats");
            T.Expect("D20 slide 6 calls through Vehicle reference (line 4 removed)", () => D20_L.Ex.RunS06(),
                "C1\nC1 (4 wheels), 5 seats");
            T.Expect("D20 slide 7 explicit cast (line 2 removed)", () => D20_L.Ex.RunS07(),
                "5\n5");
            T.Expect("D20 slide 8 (Car) on a Truck", () => D20_L.Ex.RunS08(),
                "EXCEPTION InvalidCastException");
            T.Expect("D20 slide 8 callout (Car) on a plain Vehicle", () => D20_L.Ex.RunVehicleToCar(),
                "EXCEPTION InvalidCastException");
            T.Expect("D20 slide 10 row 1 Vehicle v3 = c1 (works)", () => D20_L.Ex.RunS10Row1(),
                "");
            T.Expect("D20 slide 10 row 3 (Car)v1 (works)", () => D20_L.Ex.RunS10Row3(),
                "");
            T.Expect("D20 slide 10 row 4 (Car)v2", () => D20_L.Ex.RunS10Row4(),
                "EXCEPTION InvalidCastException");
            T.Expect("D20 slide 10 row 6 WriteLine(v2)", () => D20_L.Ex.RunS10Row6(),
                "T1 (6 wheels), load 10");
            T.Expect("D20 slide 10 row 8 ((Car)v1).GetSeats()", () => D20_L.Ex.RunS10Row8(),
                "5");
            T.Expect("D20 slide 11 quiz (Car) on a plain Vehicle", () => D20_L.Ex.RunVehicleToCar(),
                "EXCEPTION InvalidCastException");
            T.Expect("D20 slide 12 is operator", () => D20_L.Ex.RunS12(),
                "True\nTrue\nFalse\nFalse");
            T.Expect("D20 slide 13 Show (is + cast)", () => D20_L.Ex.RunS13(),
                "C1: 5 seats\nT1: not a car");
            T.Expect("D20 slide 14 TotalSeats trace", () => D20_L.Ex.RunS14(),
                "9");
            T.Expect("D20 slide 15 exam 1 (b) MaxLoad", () => D20_L.Ex.RunS15(),
                "10");
            T.Expect("D20 slide 17 diagram (1) possible", () => D20_S17_D1.Ex.Run(), "");
            T.Expect("D20 slide 17 diagram (4) possible", () => D20_S17_D4.Ex.Run(), "");
            T.Expect("D20 slide 18 diagram (1) + (B)a2 becomes impossible", () => D20_S17_D1.Ex.RunCast(),
                "EXCEPTION InvalidCastException");
            T.Expect("D20 slide 18 diagram (4) + (B)a2 still possible", () => D20_S17_D4.Ex.RunCast(), "");
            T.Expect("D20 slide 19 exam 2 diagram (1) possible", () => D20_S19_D1.Ex.Run(), "");
            T.Expect("D20 slide 19 exam 2 diagram (2) possible", () => D20_S19_D2.Ex.Run(), "");
            T.Expect("D20 slide 19 exam 2 (b) diagram (1) + (B)c1 becomes impossible", () => D20_S19_D1.Ex.RunCast(),
                "EXCEPTION InvalidCastException");
            T.Expect("D20 slide 19 exam 2 (b) diagram (2) + (B)c1 still possible", () => D20_S19_D2.Ex.RunCast(), "");
            T.Expect("D20 slide 20 exam 3 solution diagram A<-B<-C<-D", () => D20_S20_X.Ex.Run(), "");
            T.Expect("D20 slide 20 exam 3 solution diagram B<-A<-C<-D", () => D20_S20_Y.Ex.Run(), "");
            T.Expect("D20 slide 21 Equals (long form)", () => D20_S21.Ex.Run(),
                "True\nFalse\nFalse");
            T.Expect("D20 slide 21 Equals (short form)", () => D20_S21B.Ex.Run(),
                "True\nFalse\nFalse");
            T.Expect("D20 slide 23 quiz: other options compile, v is Truck = False", () => D20_L.Ex.RunS23(),
                "C1\nFalse");
            T.Expect("D20 slide 26 HW (1b) (Truck)v", () => D20_L.Ex.RunHWS1b(), "");
            T.Expect("D20 slide 26 HW (1c) (Car)v", () => D20_L.Ex.RunHWS1c(),
                "EXCEPTION InvalidCastException");
            T.Expect("D20 slide 26 HW (1d) Vehicle w = c", () => D20_L.Ex.RunHWS1d(), "");
            T.Expect("D20 slide 26 HW (1e) WriteLine(v)", () => D20_L.Ex.RunHWS1e(),
                "T2 (6 wheels), load 8");
            T.Expect("D20 slide 26 HW (4) (B)a2 with a C object", () => D20_HWS4.Ex.Run(),
                "EXCEPTION InvalidCastException");
            T.Expect("D20 slide 26 HW (5) diagram A->B->C->D", () => D20_HWS5_1.Ex.Run(), "");
            T.Expect("D20 slide 26 HW (5) diagram A->B->D->C", () => D20_HWS5_2.Ex.Run(), "");
            T.Expect("D20 slide 26 HW (5) diagram A->D->B->C", () => D20_HWS5_3.Ex.Run(), "");

            // ---------- homework sheet D20 ----------
            T.Expect("D20 HW Q1 (a) table: object types + field values, v1 same object as c", () => D20_L.Ex.RunHW01Table(),
                "Car C7 (4 wheels), 5 seats\nCar C7 (4 wheels), 5 seats\nTruck T3 (6 wheels), load 12\nVehicle V9 (2 wheels)\nTrue");
            T.Expect("D20 HW Q1 (c) WriteLine(v1)", () => D20_L.Ex.RunHW01c(),
                "C7 (4 wheels), 5 seats");
            T.Expect("D20 HW Q2 is (a)-(f)", () => D20_L.Ex.RunHW02(),
                "True\nFalse\nTrue\nFalse\nTrue\nFalse");
            T.Expect("D20 HW Q3 (a) Vehicle w = t", () => D20_L.Ex.RunHW03a(), "");
            T.Expect("D20 HW Q3 (c) v.GetPlate()", () => D20_L.Ex.RunHW03c(), "C1");
            T.Expect("D20 HW Q4 row 1", () => D20_L.Ex.RunHW04Row1(), "7");
            T.Expect("D20 HW Q4 row 2", () => D20_L.Ex.RunHW04Row2(), "EXCEPTION InvalidCastException");
            T.Expect("D20 HW Q4 row 3", () => D20_L.Ex.RunHW04Row3(), "C3 (4 wheels), 2 seats");
            T.Expect("D20 HW Q4 row 4", () => D20_L.Ex.RunHW04Row4(), "8");
            T.Expect("D20 HW Q4 row 7", () => D20_L.Ex.RunHW04Row7(), "C8 (4 wheels), 6 seats");
            T.Expect("D20 HW Q5 (c) GetTrucks -> length 2 [T1, T2]", () => D20_HW05.Ex.Run(),
                "2 [T1, T2]");
            T.Expect("D20 HW Q6 (a) diagram (1) possible", () => D20_HW06_D1.Ex.Run(), "");
            T.Expect("D20 HW Q6 (a) diagram (4) possible", () => D20_HW06_D4.Ex.Run(), "");
            T.Expect("D20 HW Q6 (a) diagram (5) possible", () => D20_HW06_D5.Ex.Run(), "");
            T.Expect("D20 HW Q6 (b) diagram (1) + (C)a1 becomes impossible", () => D20_HW06_D1.Ex.RunCast(),
                "EXCEPTION InvalidCastException");
            T.Expect("D20 HW Q6 (b) diagram (4) + (C)a1 becomes impossible", () => D20_HW06_D4.Ex.RunCast(),
                "EXCEPTION InvalidCastException");
            T.Expect("D20 HW Q6 (b) diagram (5) + (C)a1 still possible", () => D20_HW06_D5.Ex.RunCast(), "");
            T.Expect("D20 HW Q7 (b) Mystery", () => D20_HW07.Ex.Run(),
                "T2 7");
            T.Expect("D20 HW Q8 (b) diagram D->B->C->A runs", () => D20_HW08.Ex.Run(), "");
            T.Expect("D20 HW Q8 (c)(1) D d1 = (D)a1", () => D20_HW08.Ex.RunC1(),
                "EXCEPTION InvalidCastException");
            T.Expect("D20 HW Q8 (c)(2) C c2 = b1", () => D20_HW08.Ex.RunC2(), "");
            T.Expect("D20 HW Q9 (B)", () => D20_HW09B.Ex.Run(), "EXCEPTION InvalidCastException");
            T.Expect("D20 HW Q9 (D)", () => D20_HW09D.Ex.Run(), "9");
            T.Expect("D20 HW Q9 (E)", () => D20_HW09E.Ex.Run(), "EXCEPTION NullReferenceException");
            T.Expect("D20 HW Q10 (b) is lines", () => D20_HW10.Ex.Run(),
                "False\nFalse");
        }
    }
}

// ======================================================================
// COMPILE-ERROR CLAIMS (check manually) - these lines are NOT in the build:
// COMPILE-ERROR CLAIMS (check manually): slide 2   Console.WriteLine(v.GetSeats());  (v is Vehicle) — Vehicle has no GetSeats
// COMPILE-ERROR CLAIMS (check manually): slide 6   Console.WriteLine(v.GetSeats());   // error — Vehicle has no GetSeats
// COMPILE-ERROR CLAIMS (check manually): slide 7   Car c1 = v;  (v is Vehicle) — no implicit Vehicle -> Car conversion (cast missing)
// COMPILE-ERROR CLAIMS (check manually): slide 9   Truck t = (Truck)c;  (c is Car) — no inheritance relation between Car and Truck
// COMPILE-ERROR CLAIMS (check manually): slide 9   (Garage)c — no inheritance relation
// COMPILE-ERROR CLAIMS (check manually): slide 10  row 2 Car c2 = v1; — explicit cast missing
// COMPILE-ERROR CLAIMS (check manually): slide 10  row 5 Truck t1 = (Truck)c1; — no inheritance relation
// COMPILE-ERROR CLAIMS (check manually): slide 10  row 7 Console.WriteLine(v1.GetSeats()); — not in Vehicle
// COMPILE-ERROR CLAIMS (check manually): slide 17  diagram (2) (B->A, C->A, D->B) with B b1 = new C(); — C does not inherit from B (line 2)
// COMPILE-ERROR CLAIMS (check manually): slide 17  diagram (3) (A->B, C->A, D->A) with A a1 = new B(); — B is above A (line 1)
// COMPILE-ERROR CLAIMS (check manually): slide 19  diagram (3) (B->C, D->C, A->D) with B b1 = new D(); — D does not reach B (line 2)
// COMPILE-ERROR CLAIMS (check manually): slide 19  diagram (4) (C->B, D->B, A->C) with C c2 = new B(); — B is above C (line 3)
// COMPILE-ERROR CLAIMS (check manually): slide 23  int s = v.GetSeats(); — GetSeats is not in Vehicle (reference type)
// COMPILE-ERROR CLAIMS (check manually): slide 26  HW (1a) Truck t = v; — explicit cast missing
// COMPILE-ERROR CLAIMS (check manually): HW Q3 (b) Truck t2 = v; — no implicit Vehicle -> Truck
// COMPILE-ERROR CLAIMS (check manually): HW Q3 (d) Console.WriteLine(t.GetSeats()); — Truck has no GetSeats
// COMPILE-ERROR CLAIMS (check manually): HW Q3 (e) Car c = (Car)t; — Car and Truck unrelated
// COMPILE-ERROR CLAIMS (check manually): HW Q4 row 5 Vehicle d = c; Console.WriteLine(d.GetSeats()); — reference type Vehicle has no GetSeats
// COMPILE-ERROR CLAIMS (check manually): HW Q4 row 6 Truck t = (Truck)c; — Car and Truck unrelated
// COMPILE-ERROR CLAIMS (check manually): HW Q5 (b) res[k] = arr[i]; — Vehicle reference cannot be assigned to a Truck cell without a cast
// COMPILE-ERROR CLAIMS (check manually): HW Q6 diagram (2) (B->A, D->A, C->B) with B b1 = new D(); — D does not reach B (line 1)
// COMPILE-ERROR CLAIMS (check manually): HW Q6 diagram (3) (A->B, C->B, D->A) with A a1 = new B(); — B is above A (line 2)
// COMPILE-ERROR CLAIMS (check manually): HW Q9 (A) Car c = arr[i]; — explicit cast missing
// COMPILE-ERROR CLAIMS (check manually): HW Q9 (C) sum += arr[i].GetSeats(); — reference type Vehicle has no GetSeats (is does not change it)
// (slide 22 "common mistakes" rows repeat claims already listed above.)
//
// SKIPPED slide 5: "only two objects were made, so count is 2" - Vehicle.count is private static with no getter in this lesson.
// SKIPPED HW Q1 (b): "three objects were made" - same reason (no getter for count).
// SKIPPED slide 26 HW (2): CountCars code is not given ("like TotalSeats with n++"), claimed 2 for the lesson garage.
// SKIPPED "no other diagram exists" claims (slide 20, slide 26 HW (5), HW Q8 (b), HW Q10 (a)/(b) uniqueness) -
//         a negative/uniqueness claim cannot be shown by running code; only the claimed diagrams/lines are run above.
// ======================================================================
