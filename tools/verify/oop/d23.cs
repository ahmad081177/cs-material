// Self-check for D23 (lessons/ds/d23-reverse-engineering.html) + homework/d23-homework.html
// Compile & run:  pwsh tools/verify/run.ps1 tools/verify/oop/d23.cs
// "Infer the base class" items: derived class exactly as given + base class from the SOLUTION.
//   Solution bodies written as {...} are replaced by minimal bodies (marked). Compiling is the test;
//   each such namespace also runs a trivial construction that must print "".
// "Write constructors + ToString" items: given skeleton with "..." filled by the solution, and the
//   claimed output is checked. Static counters persist, so every output check has its own namespace.
using System;
using System.IO;

namespace OopCheck
{
    public static class T
    {
        public static void Expect(string label, Action run, string expected)
        {
            TextWriter old = Console.Out;
            StringWriter sw = new StringWriter();
            Console.SetOut(sw);
            try { run(); }
            catch (Exception e) { Console.WriteLine("EXCEPTION " + e.GetType().Name); }
            finally { Console.SetOut(old); }
            string actual = Norm(sw.ToString());
            string exp = Norm(expected);
            if (actual == exp) Console.WriteLine("PASS " + label);
            else Console.WriteLine("FAIL " + label + "\n  expected: " + exp.Replace("\n", "\\n") + "\n  actual: " + actual.Replace("\n", "\\n"));
        }
        static string Norm(string s)
        {
            s = s.Replace("\r\n", "\n");
            string[] lines = s.Split('\n');
            for (int i = 0; i < lines.Length; i++) lines[i] = lines[i].TrimEnd();
            return string.Join("\n", lines).TrimEnd();
        }
    }

    public static class Program
    {
        public static void Main()
        {
            D23_S02.Tests.All();
            D23_S04.Tests.All();
            D23_S05.Tests.All();
            D23_S06.Tests.All();
            D23_EX1.Tests.All();
            D23_EX2.Tests.All();
            D23_EX3.Tests.All();
            D23_EX3ALT.Tests.All();
            D23_EX4.Tests.All();
            D23_EX4ALT.Tests.All();
            D23_EX4TRAP.Tests.All();
            D23_EXAM1.Tests.All();
            D23_EXAM2.Tests.All();
            D23_EXAM3FIX.Tests.All();
            D23_LHW1.Tests.All();
            D23_LHW3.Tests.All();
            D23_LHW4.Tests.All();
            D23_LHW5.Tests.All();
            D23_HW01.Tests.All();
            D23_HW02.Tests.All();
            D23_HW03.Tests.All();
            D23_HW04.Tests.All();
            D23_HW05.Tests.All();
            D23_HW05ALT.Tests.All();
            D23_HW06.Tests.All();
            D23_HW07FIX.Tests.All();
            D23_HW08.Tests.All();
            D23_HW09.Tests.All();
            D23_HW09C.Tests.All();
            D23_HW10.Tests.All();
            D23_HW10B.Tests.All();
            D23_HW10C.Tests.All();
            D23_HW10TRAP.Tests.All();
        }
    }
}

// ===== Slide 2: Cat : Pet (Pet built from the three revealed bullets) =====
namespace D23_S02
{
    using OopCheck;
    public class Pet
    {
        protected int age;
        public Pet(string n) { }                         // body added for compilation
        public virtual string Sound() { return ""; }     // body added for compilation
    }
    public class Cat : Pet
    {
        public Cat(string n) : base(n)
        {
        }
        public override string Sound()
        {
            return "Meow " + age;
        }
    }
    static class Tests
    {
        public static void All() { T.Expect("D23_S02 Cat : Pet compiles", () => { new Cat("x"); }, ""); }
    }
}

// ===== Slide 4: constructors check =====
namespace D23_S04
{
    using OopCheck;
    public class AAA
    {
        public AAA(string a, double b) { }   // from slide text; body added for compilation
        public AAA() { }                     // from slide text; body added for compilation
    }
    public class BBB : AAA
    {
        private string s;
        public BBB(double d, string s) : base(s, d * 2)
        {
            this.s = s;
        }
        public BBB()
        {
            s = "";
        }
    }
    static class Tests
    {
        public static void All() { T.Expect("D23_S04 BBB : AAA compiles", () => { new BBB(); new BBB(1, "a"); }, ""); }
    }
}

// ===== Slide 5: fields check =====
namespace D23_S05
{
    using OopCheck;
    public class AAA
    {
        protected int num;
        protected static int c;
        public string GetName() { return ""; }   // body added for compilation
    }
    public class BBB : AAA
    {
        // inside class BBB : AAA
        public int Next()
        {
            return num + 1;
        }
        public int Twice()
        {
            return AAA.c * 2;
        }
        public string Who()
        {
            return GetName();
        }
    }
    static class Tests
    {
        public static void All() { T.Expect("D23_S05 BBB : AAA compiles", () => { new BBB(); }, ""); }
    }
}

// ===== Slide 6: methods check =====
namespace D23_S06
{
    using OopCheck;
    public class AAA
    {
        public virtual int Calc(int v) { return 0; }   // body added for compilation
        public bool Size(int k) { return false; }      // body added for compilation
    }
    public class BBB : AAA
    {
        // inside class BBB : AAA
        public override int Calc(int v)
        {
            return base.Calc(v) * 2;
        }
        public int Size()
        {
            return 5;
        }
        public bool IsOk()
        {
            return this.Size(3);
        }
    }
    static class Tests
    {
        public static void All() { T.Expect("D23_S06 BBB : AAA compiles", () => { new BBB(); }, ""); }
    }
}

// ===== Example 1 (slides 8-9): QQQ : PPP =====
namespace D23_EX1
{
    using OopCheck;
    public class PPP
    {
        protected int a;
        protected static int max;
        public PPP() { }                         // {...} -> body added for compilation
        public PPP(int x) { }                    // {...} -> body added for compilation
        public virtual int Calc() { return 0; }  // {...} -> body added for compilation
    }
    public class QQQ : PPP
    {
        private int k;
        public QQQ(int x, int k) : base(x)
        {
            this.k = k;
        }
        public QQQ() { k = 1; }
        public override int Calc()
        {
            return base.Calc() * k + a;
        }
        public int Gap() { return PPP.max - k; }
    }
    static class Tests
    {
        public static void All() { T.Expect("D23_EX1 QQQ : PPP compiles", () => { new QQQ(); new QQQ(1, 2); }, ""); }
    }
}

// ===== Example 2 (slides 10-11): YYY : XXX =====
namespace D23_EX2
{
    using OopCheck;
    public class XXX
    {
        protected string name;
        private int id;          // optional
        public XXX(string name, int id) { }          // {...} -> body added for compilation
        public virtual void Show(int n) { }          // {...} -> body added for compilation
        public int GetId() { return 0; }             // {...} -> body added for compilation
        public static int Total() { return 0; }      // {...} -> body added for compilation
        public bool Price(int x) { return false; }   // {...} -> body added for compilation
    }
    public class YYY : XXX
    {
        private double rate;
        public YYY(string s, double rate) : base(s, 0)
        {
            this.rate = rate;
        }
        public YYY(double rate) : this("none", rate) { }
        public override void Show(int n)
        {
            base.Show(n + 1);
            if (name.Length > GetId())
                Console.WriteLine(rate);
        }
        public double Price()
        {
            int t = XXX.Total();
            if (this.Price(t)) return rate * t;
            return 0;
        }
    }
    static class Tests
    {
        public static void All() { T.Expect("D23_EX2 YYY : XXX compiles", () => { new YYY(1.5); new YYY("a", 2); }, ""); }
    }
}

// ===== Example 3 (slides 14-16): Box / GiftBox =====
namespace D23_EX3
{
    using OopCheck;
    public class Box
    {
        private static int count = 0;
        protected int size;
        public Box() : this(10)
        {
        }
        public Box(int size)
        {
            this.size = size;
            count++;
        }
        public override string ToString()
        { return "#" + count + " size=" + size; }
    }
    public class GiftBox : Box
    {
        private string color;
        public GiftBox(int size, string color) : base(size)
        {
            this.color = color;
        }
        public GiftBox(string color) : this(10, color)
        {
        }
        public override string ToString()
        {
            return base.ToString() + " color=" + color;
        }
    }
    static class Tests
    {
        public static void All()
        {
            T.Expect("D23_EX3 Box/GiftBox output", () =>
            {
                Box b1 = new Box();
                Console.WriteLine(b1);
                Box b2 = new Box(4);
                Console.WriteLine(b2);
                Box b3 = new GiftBox(6, "red");
                Console.WriteLine(b3);
                Box b4 = new GiftBox("blue");
                Console.WriteLine(b4);
                Console.WriteLine(b1);
            }, "#1 size=10\n#2 size=4\n#3 size=6 color=red\n#4 size=10 color=blue\n#4 size=10");
        }
    }
}

// ===== Example 3, slide 16 "another correct solution": Box() { size = 10; count++; } =====
namespace D23_EX3ALT
{
    using OopCheck;
    public class Box
    {
        private static int count = 0;
        protected int size;
        public Box() { size = 10; count++; }
        public Box(int size)
        {
            this.size = size;
            count++;
        }
        public override string ToString()
        { return "#" + count + " size=" + size; }
    }
    public class GiftBox : Box
    {
        private string color;
        public GiftBox(int size, string color) : base(size)
        {
            this.color = color;
        }
        public GiftBox(string color) : this(10, color)
        {
        }
        public override string ToString()
        {
            return base.ToString() + " color=" + color;
        }
    }
    static class Tests
    {
        public static void All()
        {
            T.Expect("D23_EX3ALT alternative Box() gives the same output", () =>
            {
                Box b1 = new Box();
                Console.WriteLine(b1);
                Box b2 = new Box(4);
                Console.WriteLine(b2);
                Box b3 = new GiftBox(6, "red");
                Console.WriteLine(b3);
                Box b4 = new GiftBox("blue");
                Console.WriteLine(b4);
                Console.WriteLine(b1);
            }, "#1 size=10\n#2 size=4\n#3 size=6 color=red\n#4 size=10 color=blue\n#4 size=10");
        }
    }
}

// ===== Example 4 (slides 17-19): Player / Captain =====
namespace D23_EX4
{
    using OopCheck;
    public class Player
    {
        private static int total = 0;
        protected int goals;
        public Player() : this(0)
        {
            total++;
        }
        public Player(int goals)
        {
            this.goals = goals;
        }
        public override string ToString()
        { return "total=" + total + " goals=" + goals; }
    }
    public class Captain : Player
    {
        private char team;
        public Captain(int goals, char team) : base(goals)
        {
            this.team = team;
        }
        public Captain(char team) : base()
        {
            this.team = team;
        }
        public override string ToString()
        {
            return base.ToString() + " team=" + team;
        }
    }
    static class Tests
    {
        public static void All()
        {
            T.Expect("D23_EX4 Player/Captain output", () =>
            {
                Player p1 = new Player(5);
                Console.WriteLine(p1);
                Player p2 = new Player();
                Console.WriteLine(p2);
                Player p3 = new Captain(8, 'B');
                Console.WriteLine(p3);
                Player p4 = new Captain('C');
                Console.WriteLine(p4);
            }, "total=0 goals=5\ntotal=1 goals=0\ntotal=1 goals=8 team=B\ntotal=2 goals=0 team=C");
        }
    }
}

// ===== Example 4, slide 19 alternative: Player() { goals = 0; total++; } =====
namespace D23_EX4ALT
{
    using OopCheck;
    public class Player
    {
        private static int total = 0;
        protected int goals;
        public Player() { goals = 0; total++; }
        public Player(int goals)
        {
            this.goals = goals;
        }
        public override string ToString()
        { return "total=" + total + " goals=" + goals; }
    }
    public class Captain : Player
    {
        private char team;
        public Captain(int goals, char team) : base(goals)
        {
            this.team = team;
        }
        public Captain(char team) : base()
        {
            this.team = team;
        }
        public override string ToString()
        {
            return base.ToString() + " team=" + team;
        }
    }
    static class Tests
    {
        public static void All()
        {
            T.Expect("D23_EX4ALT alternative Player() gives the same output", () =>
            {
                Player p1 = new Player(5);
                Console.WriteLine(p1);
                Player p2 = new Player();
                Console.WriteLine(p2);
                Player p3 = new Captain(8, 'B');
                Console.WriteLine(p3);
                Player p4 = new Captain('C');
                Console.WriteLine(p4);
            }, "total=0 goals=5\ntotal=1 goals=0\ntotal=1 goals=8 team=B\ntotal=2 goals=0 team=C");
        }
    }
}

// ===== Example 4 trap (slide 18) = lesson homework 2: Captain(char team) : this(0, team) =====
namespace D23_EX4TRAP
{
    using OopCheck;
    public class Player
    {
        private static int total = 0;
        protected int goals;
        public Player() : this(0)
        {
            total++;
        }
        public Player(int goals)
        {
            this.goals = goals;
        }
        public override string ToString()
        { return "total=" + total + " goals=" + goals; }
    }
    public class Captain : Player
    {
        private char team;
        public Captain(int goals, char team) : base(goals)
        {
            this.team = team;
        }
        public Captain(char team) : this(0, team)
        {
        }
        public override string ToString()
        {
            return base.ToString() + " team=" + team;
        }
    }
    static class Tests
    {
        public static void All()
        {
            T.Expect("D23_EX4TRAP / lesson HW2: 4th line with this(0, team)", () =>
            {
                Player p1 = new Player(5);
                Player p2 = new Player();
                Player p3 = new Captain(8, 'B');
                Player p4 = new Captain('C');
                Console.WriteLine(p4);   // only the 4th line is claimed
            }, "total=1 goals=0 team=C");
        }
    }
}

// ===== Exam-style 1 (slide 21): KKK : JJJ =====
namespace D23_EXAM1
{
    using OopCheck;
    public class JJJ
    {
        protected int level;
        protected static int limit;
        public JJJ() { }                                  // {...} -> body added for compilation
        public JJJ(int n) { }                             // {...} -> body added for compilation
        public virtual string Info(char c) { return ""; } // {...} -> body added for compilation
        public bool Ok(string s) { return false; }        // {...} -> body added for compilation
        public int Sum(int k) { return 0; }               // {...} -> body added for compilation
    }
    public class KKK : JJJ
    {
        private string tag;
        public KKK(string tag) : base(tag.Length)
        {
            this.tag = tag;
        }
        public KKK() { tag = ""; }
        public override string Info(char c)
        {
            return base.Info(c) + tag + level;
        }
        public bool Ok()
        {
            return JJJ.limit > level && this.Ok(tag);
        }
        public int Half() { return Sum(3) / 2; }
    }
    static class Tests
    {
        public static void All() { T.Expect("D23_EXAM1 KKK : JJJ compiles", () => { new KKK(); new KKK("ab"); }, ""); }
    }
}

// ===== Exam-style 2 (slide 22): Ticket / Vip =====
namespace D23_EXAM2
{
    using OopCheck;
    public class Ticket
    {
        private static int sold = 0;
        protected int price;
        public Ticket() : this(20) { }
        public Ticket(int price)
        { this.price = price; sold++; }
        public override string ToString()
        { return sold + ": " + price; }
    }
    public class Vip : Ticket
    {
        private int seat;
        public Vip(int price, int seat) : base(price)
        { this.seat = seat; }
        public Vip(int seat) : this(100, seat) { }
        public override string ToString()
        { return "VIP " + base.ToString() + " seat " + seat; }
    }
    static class Tests
    {
        public static void All()
        {
            T.Expect("D23_EXAM2 Ticket/Vip output", () =>
            {
                Ticket t1 = new Ticket();
                Console.WriteLine(t1);   // 1: 20
                Ticket t2 = new Vip(50, 7);
                Console.WriteLine(t2);   // VIP 2: 50 seat 7
                Ticket t3 = new Vip(3);
                Console.WriteLine(t3);   // VIP 3: 100 seat 3
                Ticket t4 = new Ticket(35);
                Console.WriteLine(t4);   // 4: 35
                Console.WriteLine(t1);   // 4: 20
            }, "1: 20\nVIP 2: 50 seat 7\nVIP 3: 100 seat 3\n4: 35\n4: 20");
        }
    }
}

// ===== Exam-style 3 (slide 23): NNN : MMM with the CORRECTED MMM (the 5 fixes of the solution) =====
namespace D23_EXAM3FIX
{
    using OopCheck;
    public class MMM
    {
        protected int x;                          // fix 1
        protected static int y;                   // fix 2
        public MMM() { }                          // fix 3; body added for compilation
        public MMM(int a, int b) { }              // {...} -> body added for compilation
        public virtual int F() { return 0; }      // fix 4; body added for compilation
        public int G(int k) { return 0; }         // fix 5; body added for compilation
    }
    public class NNN : MMM
    {
        public NNN(int a) : base(a, a) { }
        public NNN() { }
        public override int F()
        { return base.F() + x + MMM.y; }
        public bool G() { return this.G(1) > 0; }
    }
    static class Tests
    {
        public static void All() { T.Expect("D23_EXAM3FIX NNN : corrected MMM compiles", () => { new NNN(); new NNN(1); }, ""); }
    }
}

// ===== Lesson homework 1 (slide 26): TTT : SSS =====
namespace D23_LHW1
{
    using OopCheck;
    public class SSS
    {
        protected int n;
        protected static int k;
        public SSS(int x, string s) { }                 // body added for compilation
        public virtual bool Check() { return false; }   // body added for compilation
    }
    public class TTT : SSS
    {
        public TTT() : base(1, "a") { }
        public override bool Check()
        { return base.Check() || n > 0; }
        public int Twice() { return 2 * SSS.k; }
    }
    static class Tests
    {
        public static void All() { T.Expect("D23_LHW1 TTT : SSS compiles", () => { new TTT(); }, ""); }
    }
}

// ===== Lesson homework 3: example 3 + new GiftBox(2, "green") then WriteLine(b2) =====
namespace D23_LHW3
{
    using OopCheck;
    public class Box
    {
        private static int count = 0;
        protected int size;
        public Box() : this(10)
        {
        }
        public Box(int size)
        {
            this.size = size;
            count++;
        }
        public override string ToString()
        { return "#" + count + " size=" + size; }
    }
    public class GiftBox : Box
    {
        private string color;
        public GiftBox(int size, string color) : base(size)
        {
            this.color = color;
        }
        public GiftBox(string color) : this(10, color)
        {
        }
        public override string ToString()
        {
            return base.ToString() + " color=" + color;
        }
    }
    static class Tests
    {
        public static void All()
        {
            T.Expect("D23_LHW3 after new GiftBox(2, \"green\"): WriteLine(b2)", () =>
            {
                Box b1 = new Box();
                Box b2 = new Box(4);
                Box b3 = new GiftBox(6, "red");
                Box b4 = new GiftBox("blue");
                new GiftBox(2, "green");
                Console.WriteLine(b2);   // only this line is claimed
            }, "#5 size=4");
        }
    }
}

// ===== Lesson homework 4: example 2 without : this("none", rate) -> XXX needs XXX() =====
namespace D23_LHW4
{
    using OopCheck;
    public class XXX
    {
        protected string name;
        private int id;          // optional
        public XXX() { }                             // the answer of homework 4; body added for compilation
        public XXX(string name, int id) { }          // body added for compilation
        public virtual void Show(int n) { }          // body added for compilation
        public int GetId() { return 0; }             // body added for compilation
        public static int Total() { return 0; }      // body added for compilation
        public bool Price(int x) { return false; }   // body added for compilation
    }
    public class YYY : XXX
    {
        private double rate;
        public YYY(string s, double rate) : base(s, 0)
        {
            this.rate = rate;
        }
        public YYY(double rate) { }
        public override void Show(int n)
        {
            base.Show(n + 1);
            if (name.Length > GetId())
                Console.WriteLine(rate);
        }
        public double Price()
        {
            int t = XXX.Total();
            if (this.Price(t)) return rate * t;
            return 0;
        }
    }
    static class Tests
    {
        public static void All() { T.Expect("D23_LHW4 YYY(double) without this(...) + XXX() compiles", () => { new YYY(1.5); }, ""); }
    }
}

// ===== Lesson homework 5: Z : W (one possible answer) + the required W =====
namespace D23_LHW5
{
    using OopCheck;
    public class W
    {
        protected double w;
        protected static int n;
        public W(double w) { this.w = w; }               // body added for compilation
        public virtual int Speed() { return 0; }         // body added for compilation
        public bool Speed(int k) { return false; }       // body added for compilation
    }
    // (5) one possible answer
    public class Z : W
    {
        public Z(double w) : base(w) { }
        public override int Speed()
        { return base.Speed() + W.n; }
        public bool Fast()
        { return w > 10 && this.Speed(3); }
    }
    static class Tests
    {
        public static void All() { T.Expect("D23_LHW5 Z : W compiles", () => { new Z(1.0); }, ""); }
    }
}

// ===== Homework sheet Q1: Lamp : Device =====
namespace D23_HW01
{
    using OopCheck;
    public class Device
    {
        protected string room;
        public Device(string brand) { }                 // {...} -> body added for compilation
        public virtual string Info() { return ""; }     // {...} -> body added for compilation
    }
    public class Lamp : Device
    {
        private int watts;
        public Lamp(string brand, int watts) : base(brand)
        {
            this.watts = watts;
        }
        public override string Info()
        {
            return base.Info() + " " + watts + "W in " + room;
        }
    }
    static class Tests
    {
        public static void All() { T.Expect("D23_HW01 Lamp : Device compiles", () => { new Lamp("b", 60); }, ""); }
    }
}

// ===== Homework sheet Q2: Seed / Bulb trace =====
namespace D23_HW02
{
    using OopCheck;
    public class Seed
    {
        private static int planted = 0;
        protected int size;
        public Seed() : this(1)
        {
        }
        public Seed(int size)
        {
            this.size = size;
            planted++;
        }
        public override string ToString()
        {
            return "seed#" + planted + " size " + size;
        }
    }
    public class Bulb : Seed
    {
        private string color;
        public Bulb(string color) : base(5)
        {
            this.color = color;
        }
        public Bulb() : this("white")
        {
        }
        public override string ToString()
        {
            return base.ToString() + " " + color;
        }
    }
    static class Tests
    {
        public static void All()
        {
            T.Expect("D23_HW02 Seed/Bulb output", () =>
            {
                Seed a = new Seed();
                Console.WriteLine(a);
                Seed b = new Bulb("red");
                Console.WriteLine(b);
                Seed c = new Bulb();
                Console.WriteLine(c);
                Seed d = new Seed(3);
                Console.WriteLine(d);
                Console.WriteLine(a);
            }, "seed#1 size 1\nseed#2 size 5 red\nseed#3 size 5 white\nseed#4 size 3\nseed#4 size 1");
        }
    }
}

// ===== Homework sheet Q3: the items claimed LEGAL (a), (d), (e) =====
namespace D23_HW03
{
    using OopCheck;
    public class Account
    {
        private double balance;
        protected string owner;
        private static int opened = 0;
        public Account(string owner) { this.owner = owner; }   // {...} -> body added for compilation
        public double GetBalance() { return balance; }         // {...} -> body added for compilation
        public virtual string Describe() { return ""; }        // {...} -> body added for compilation
    }
    public class Saving : Account
    {
        public Saving(string o) : base(o) { }                                  // (a)
        public double Twice() { return GetBalance() * 2; }                     // (d)
        public override string Describe() { return "S " + owner; }             // (e)
    }
    static class Tests
    {
        public static void All() { T.Expect("D23_HW03 legal items (a)(d)(e) compile", () => { new Saving("o"); }, ""); }
    }
}

// ===== Homework sheet Q4: SSS : RRR =====
namespace D23_HW04
{
    using OopCheck;
    public class RRR
    {
        protected int points;
        public RRR(int a, double b) { }                     // {...} -> body added for compilation
        public virtual bool Pass(int bar) { return false; } // {...} -> body added for compilation
        public static int Rounds() { return 0; }            // {...} -> body added for compilation
        public string Title(char c) { return ""; }          // {...} -> body added for compilation
    }
    public class SSS : RRR
    {
        private char grade;
        public SSS(char g, int n) : base(n, n * 1.5)
        {
            this.grade = g;
        }
        public SSS(char g) : this(g, 0)
        {
        }
        public override bool Pass(int bar)
        {
            return base.Pass(bar) || grade == 'A';
        }
        public string Label()
        {
            if (RRR.Rounds() > points)
                return "low";
            return Title(grade);
        }
    }
    static class Tests
    {
        public static void All() { T.Expect("D23_HW04 SSS : RRR compiles", () => { new SSS('A'); new SSS('B', 2); }, ""); }
    }
}

// ===== Homework sheet Q5: Lesson / SoloLesson =====
namespace D23_HW05
{
    using OopCheck;
    public class Lesson
    {
        private static int booked = 0;
        protected int minutes;
        public Lesson() : this(45)
        {
        }
        public Lesson(int minutes)
        {
            this.minutes = minutes;
            booked++;
        }
        public override string ToString()
        {
            return booked + ") " + minutes + "min";
        }
    }
    public class SoloLesson : Lesson
    {
        private string teacher;
        public SoloLesson(int minutes, string teacher) : base(minutes)
        {
            this.teacher = teacher;
        }
        public SoloLesson(string teacher) : this(45, teacher)
        {
        }
        public override string ToString()
        {
            return base.ToString() + " with " + teacher;
        }
    }
    static class Tests
    {
        public static void All()
        {
            T.Expect("D23_HW05 Lesson/SoloLesson output", () =>
            {
                Lesson x1 = new Lesson(60);
                Console.WriteLine(x1);  // 1) 60min
                Lesson x2 = new SoloLesson("Rana");
                Console.WriteLine(x2);  // 2) 45min with Rana
                Lesson x3 = new Lesson();
                Console.WriteLine(x3);  // 3) 45min
                Lesson x4 = new SoloLesson(90, "Adam");
                Console.WriteLine(x4);  // 4) 90min with Adam
                Console.WriteLine(x2);  // 4) 45min with Rana
            }, "1) 60min\n2) 45min with Rana\n3) 45min\n4) 90min with Adam\n4) 45min with Rana");
        }
    }
}

// ===== Homework sheet Q5 alternative: SoloLesson(string teacher) : base() =====
namespace D23_HW05ALT
{
    using OopCheck;
    public class Lesson
    {
        private static int booked = 0;
        protected int minutes;
        public Lesson() : this(45)
        {
        }
        public Lesson(int minutes)
        {
            this.minutes = minutes;
            booked++;
        }
        public override string ToString()
        {
            return booked + ") " + minutes + "min";
        }
    }
    public class SoloLesson : Lesson
    {
        private string teacher;
        public SoloLesson(int minutes, string teacher) : base(minutes)
        {
            this.teacher = teacher;
        }
        public SoloLesson(string teacher) : base()
        {
            this.teacher = teacher;
        }
        public override string ToString()
        {
            return base.ToString() + " with " + teacher;
        }
    }
    static class Tests
    {
        public static void All()
        {
            T.Expect("D23_HW05ALT alternative SoloLesson(string) : base() gives the same output", () =>
            {
                Lesson x1 = new Lesson(60);
                Console.WriteLine(x1);
                Lesson x2 = new SoloLesson("Rana");
                Console.WriteLine(x2);
                Lesson x3 = new Lesson();
                Console.WriteLine(x3);
                Lesson x4 = new SoloLesson(90, "Adam");
                Console.WriteLine(x4);
                Console.WriteLine(x2);
            }, "1) 60min\n2) 45min with Rana\n3) 45min\n4) 90min with Adam\n4) 45min with Rana");
        }
    }
}

// ===== Homework sheet Q6: constructor order Top / Mid / Low =====
namespace D23_HW06
{
    using OopCheck;
    public class Top
    {
        public Top() : this(0)
        {
            Console.WriteLine("Top()");
        }
        public Top(int k)
        {
            Console.WriteLine("Top(" + k + ")");
        }
    }
    public class Mid : Top
    {
        public Mid()
        {
            Console.WriteLine("Mid()");
        }
        public Mid(int k) : base(k * 2)
        {
            Console.WriteLine("Mid(" + k + ")");
        }
    }
    public class Low : Mid
    {
        public Low() : base(3)
        {
            Console.WriteLine("Low()");
        }
        public Low(int k) : this()
        {
            Console.WriteLine("Low(" + k + ")");
        }
    }
    static class Tests
    {
        public static void All()
        {
            T.Expect("D23_HW06 line 1 new Mid()", () => { Mid m1 = new Mid(); }, "Top(0)\nTop()\nMid()");
            T.Expect("D23_HW06 line 2 new Low()", () => { Low w1 = new Low(); }, "Top(6)\nMid(3)\nLow()");
            T.Expect("D23_HW06 line 3 new Low(7)", () => { Low w2 = new Low(7); }, "Top(6)\nMid(3)\nLow()\nLow(7)");
            T.Expect("D23_HW06 line 4 new Mid(5)", () => { Top t1 = new Mid(5); }, "Top(10)\nMid(5)");
        }
    }
}

// ===== Homework sheet Q7: Drone : Gadget with the CORRECTED Gadget =====
namespace D23_HW07FIX
{
    using OopCheck;
    public class Gadget
    {
        protected int battery;                              // fix 1
        protected static int windLimit;                     // fix 2
        public Gadget() { }                                 // superfluous (not an error); body added for compilation
        public Gadget(string kind, double speed) { }        // fix 3; body added for compilation
        public virtual int Range(int h) { return 0; }       // fix 4; body added for compilation
        public bool Check() { return false; }               // fix 5; body added for compilation
    }
    public class Drone : Gadget
    {
        public Drone(double speed) : base("drone", speed)
        {
        }
        public override int Range(int h)
        {
            return base.Range(h) + battery;
        }
        public bool CanFly()
        {
            return Gadget.windLimit > 20 && Check();
        }
    }
    static class Tests
    {
        public static void All() { T.Expect("D23_HW07FIX Drone : corrected Gadget compiles", () => { new Drone(3.5); }, ""); }
    }
}

// ===== Homework sheet Q8: Room / Suite =====
namespace D23_HW08
{
    using OopCheck;
    public class Room
    {
        private static int total = 0;
        protected int beds;
        public Room() : this(2)
        {
            total++;
        }
        public Room(int beds)
        {
            this.beds = beds;
        }
        public override string ToString()
        {
            return "[" + total + "] beds=" + beds;
        }
    }
    public class Suite : Room
    {
        private static int suites = 0;
        private bool view;
        public Suite(int beds, bool view) : base()
        {
            this.beds = beds;
            this.view = view;
            suites++;
        }
        public Suite(bool view) : base(2)
        {
            this.view = view;
            suites++;
        }
        public override string ToString()
        {
            return base.ToString() + " suite " + suites + " view=" + view;
        }
    }
    static class Tests
    {
        public static void All()
        {
            T.Expect("D23_HW08 Room/Suite output", () =>
            {
                Room r1 = new Room();
                Console.WriteLine(r1);
                // [1] beds=2
                Room r2 = new Room(4);
                Console.WriteLine(r2);
                // [1] beds=4
                Room r3 = new Suite(3, true);
                Console.WriteLine(r3);
                // [2] beds=3 suite 1 view=True
                Room r4 = new Suite(false);
                Console.WriteLine(r4);
                // [2] beds=2 suite 2 view=False
                Console.WriteLine(r2);
                // [2] beds=4
            }, "[1] beds=2\n[1] beds=4\n[2] beds=3 suite 1 view=True\n[2] beds=2 suite 2 view=False\n[2] beds=4");
        }
    }
}

// ===== Homework sheet Q9 (a): CCC : BBB : AAA =====
namespace D23_HW09
{
    using OopCheck;
    public class AAA
    {
        protected int id;
        protected static string prefix;
        public AAA(int a, string s) { }                 // {...} -> body added for compilation
        public virtual int Score() { return 0; }        // {...} -> body added for compilation
        public string Tag(int n) { return ""; }         // {...} -> body added for compilation
        public bool Extra(double r) { return false; }   // {...} -> body added for compilation
    }
    public class BBB : AAA
    {
        protected double rate;
        public BBB(int x) : base(x, "b")
        {
            rate = 1;
        }
    }
    public class CCC : BBB
    {
        public CCC() : base(4)
        {
        }
        public override int Score()
        {
            return base.Score() + id + (int)rate;
        }
        public string Show()
        {
            string t = Tag(AAA.prefix.Length);
            if (Extra(rate))
                return t;
            return "";
        }
    }
    static class Tests
    {
        public static void All() { T.Expect("D23_HW09 CCC : BBB : AAA compiles", () => { new CCC(); }, ""); }
    }
}

// ===== Homework sheet Q9 (c): BBB gets public BBB() { rate = 0; } -> AAA needs AAA() =====
namespace D23_HW09C
{
    using OopCheck;
    public class AAA
    {
        protected int id;
        protected static string prefix;
        public AAA() { }                                // answer of (c); body added for compilation
        public AAA(int a, string s) { }                 // body added for compilation
        public virtual int Score() { return 0; }        // body added for compilation
        public string Tag(int n) { return ""; }         // body added for compilation
        public bool Extra(double r) { return false; }   // body added for compilation
    }
    public class BBB : AAA
    {
        protected double rate;
        public BBB(int x) : base(x, "b")
        {
            rate = 1;
        }
        public BBB() { rate = 0; }
    }
    public class CCC : BBB
    {
        public CCC() : base(4)
        {
        }
        public override int Score()
        {
            return base.Score() + id + (int)rate;
        }
        public string Show()
        {
            string t = Tag(AAA.prefix.Length);
            if (Extra(rate))
                return t;
            return "";
        }
    }
    static class Tests
    {
        public static void All() { T.Expect("D23_HW09C BBB() + AAA() compiles", () => { new CCC(); new BBB(); }, ""); }
    }
}

// ===== Homework sheet Q10 (a): Coin / Gold =====
namespace D23_HW10
{
    using OopCheck;
    public class Coin
    {
        private static int minted = 0;
        protected int worth;
        public Coin() : this(1)
        {
            minted++;
        }
        public Coin(int worth)
        {
            this.worth = worth;
            minted++;
        }
        public override string ToString()
        {
            return minted + ":" + worth;
        }
    }
    public class Gold : Coin
    {
        public Gold() : base()
        {
        }
        public Gold(int worth) : base(worth)
        {
        }
        public override string ToString()
        {
            return "G" + base.ToString();
        }
    }
    static class Tests
    {
        public static void All()
        {
            T.Expect("D23_HW10 (a) Coin/Gold output", () =>
            {
                Coin c1 = new Coin(5);
                Console.WriteLine(c1);   // 1:5
                Coin c2 = new Coin();
                Console.WriteLine(c2);   // 3:1
                Coin c3 = new Gold(7);
                Console.WriteLine(c3);   // G4:7
                Coin c4 = new Gold();
                Console.WriteLine(c4);   // G6:1
            }, "1:5\n3:1\nG4:7\nG6:1");
        }
    }
}

// ===== Homework sheet Q10 (b): then Console.WriteLine(c1) =====
namespace D23_HW10B
{
    using OopCheck;
    public class Coin
    {
        private static int minted = 0;
        protected int worth;
        public Coin() : this(1)
        {
            minted++;
        }
        public Coin(int worth)
        {
            this.worth = worth;
            minted++;
        }
        public override string ToString()
        {
            return minted + ":" + worth;
        }
    }
    public class Gold : Coin
    {
        public Gold() : base()
        {
        }
        public Gold(int worth) : base(worth)
        {
        }
        public override string ToString()
        {
            return "G" + base.ToString();
        }
    }
    static class Tests
    {
        public static void All()
        {
            T.Expect("D23_HW10 (b) then WriteLine(c1)", () =>
            {
                Coin c1 = new Coin(5);
                Coin c2 = new Coin();
                Coin c3 = new Gold(7);
                Coin c4 = new Gold();
                Console.WriteLine(c1);
            }, "6:5");
        }
    }
}

// ===== Homework sheet Q10 (c): in our solution new Gold(3) prints G7:3 =====
namespace D23_HW10C
{
    using OopCheck;
    public class Coin
    {
        private static int minted = 0;
        protected int worth;
        public Coin() : this(1)
        {
            minted++;
        }
        public Coin(int worth)
        {
            this.worth = worth;
            minted++;
        }
        public override string ToString()
        {
            return minted + ":" + worth;
        }
    }
    public class Gold : Coin
    {
        public Gold() : base()
        {
        }
        public Gold(int worth) : base(worth)
        {
        }
        public override string ToString()
        {
            return "G" + base.ToString();
        }
    }
    static class Tests
    {
        public static void All()
        {
            T.Expect("D23_HW10 (c) Coin c5 = new Gold(3) in our solution", () =>
            {
                Coin c1 = new Coin(5);
                Coin c2 = new Coin();
                Coin c3 = new Gold(7);
                Coin c4 = new Gold();
                Coin c5 = new Gold(3);
                Console.WriteLine(c5);
            }, "G7:3");
        }
    }
}

// ===== Homework sheet Q10 note: Gold() : this(1) would print G5:1 on line 4 =====
namespace D23_HW10TRAP
{
    using OopCheck;
    public class Coin
    {
        private static int minted = 0;
        protected int worth;
        public Coin() : this(1)
        {
            minted++;
        }
        public Coin(int worth)
        {
            this.worth = worth;
            minted++;
        }
        public override string ToString()
        {
            return minted + ":" + worth;
        }
    }
    public class Gold : Coin
    {
        public Gold() : this(1)
        {
        }
        public Gold(int worth) : base(worth)
        {
        }
        public override string ToString()
        {
            return "G" + base.ToString();
        }
    }
    static class Tests
    {
        public static void All()
        {
            T.Expect("D23_HW10 trap Gold() : this(1) -> line 4", () =>
            {
                Coin c1 = new Coin(5);
                Coin c2 = new Coin();
                Coin c3 = new Gold(7);
                Coin c4 = new Gold();
                Console.WriteLine(c4);   // only line 4 is claimed
            }, "G5:1");
        }
    }
}

// COMPILE-ERROR CLAIMS (check manually):
//  - D23 slide 12 (common mistakes): private num used by name; missing AAA(); int Size(int) returned from a bool method;
//    non-static c used as AAA.c; missing virtual / protected virtual vs public override.
//  - D23 slide 20: count++ in the derived constructor (count is private in the base).
//  - D23 slide 23 (exam 3): the student's MMM for NNN (private x, non-static y, no MMM(), non-virtual F, bool G(int)).
//    The corrected MMM is compiled above as D23_EXAM3FIX.
//  - D23 slide 24 quiz: AAA has only AAA(int n) and BBB has `public BBB() { }`.
//  - D23 homework Q3: (b) Saving() { } (no Account()), (c) balance * 2 (private), (f) override of non-virtual GetBalance(),
//    (g) Account.opened++ (private static).
//  - D23 homework Q7: the student's Gadget (private battery, non-static windLimit, (double,string) order,
//    non-virtual Range, int Check()). The corrected Gadget is compiled above as D23_HW07FIX.
//  - D23 homework Q9 (d): rate private in BBB while CCC uses rate.
//
// SKIPPED D23 homework Q8 note "Suite(bool) : this(2, view) would raise total to 3": prose-only variant, no full output claimed.
// SKIPPED D23 slide 20 "count++ in both Box() and Box(int) with this(10)": prose-only, no output line claimed.
