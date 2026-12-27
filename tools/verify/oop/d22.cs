// Self-check for D22 (lessons/ds/d22-design-hierarchy.html) + homework/d22-homework.html
// Compile & run:  pwsh tools/verify/run.ps1 tools/verify/oop/d22.cs
// Class code copied from the slides / solutions. Lines marked "// added for compilation" are
// constructors / Get methods that the question only ASSUMES to exist. Lines marked
// "// added for verification" are helpers used only by the test harness.
// Expected strings = what the slide / solution claims (not recomputed).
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
            D22_S09.Tests.All();
            D22_LIB.Tests.All();
            D22_S17.Tests.All();
            D22_S18.Tests.All();
            D22_LHW3.Tests.All();
            D22_HW02.Tests.All();
            D22_HW03_05.Tests.All();
            D22_HW04.Tests.All();
            D22_HW06.Tests.All();
            D22_HW07.Tests.All();
            D22_HW08_09.Tests.All();
            D22_HW10.Tests.All();
        }
    }
}

// ===== Slides 8-9: class headers + fields (exactly as on the slides) =====
namespace D22_S09
{
    using OopCheck;
    class Item
    {
        protected string title;
        protected int year;
    }
    class Book : Item
    {
        private int pages;
    }
    class Magazine : Item
    {
        private int issue;
    }
    class Disc : Item
    {
        private int minutes;
    }
    class Reader
    {
        private string name;
        private Item borrowed;
    }
    class Library
    {
        private Item[] items;
        private int count;
    }
    static class Tests
    {
        public static void All()
        {
            T.Expect("D22_S09 headers compile", () => { Item a = new Book(); a = new Magazine(); a = new Disc(); new Reader(); new Library(); }, "");
        }
    }
}

// ===== Slides 10, 11, 12, 13, 16, 19: Library with CountLongBooks / Rank / Insert =====
namespace D22_LIB
{
    using OopCheck;
    class Item
    {
        protected string title;
        protected int year;
        public Item(string title, int year) { this.title = title; this.year = year; } // added for compilation
        public string GetTitle() { return title; } // added for compilation
    }
    class Book : Item
    {
        private int pages;
        public Book(string title, int pages) : base(title, 2000) { this.pages = pages; } // added for compilation
        public int GetPages() { return pages; } // added for compilation
    }
    class Magazine : Item
    {
        private int issue;
        public Magazine(string title, int issue) : base(title, 2000) { this.issue = issue; } // added for compilation
    }
    class Disc : Item
    {
        private int minutes;
        public Disc(string title, int minutes) : base(title, 2000) { this.minutes = minutes; } // added for compilation
        public int GetMinutes() { return minutes; } // added for compilation
    }
    class Library
    {
        private Item[] items;
        private int count;
        public Library(Item[] items, int count) { this.items = items; this.count = count; } // added for compilation
        public Item[] GetItems() { return items; } // added for compilation
        public int GetCount() { return count; } // added for compilation

        // slide 11
        public int CountLongBooks(int n)
        {
            int c = 0;
            for (int i = 0; i < count; i++)
            {
                if (items[i] is Book && ((Book)items[i]).GetPages() > n)
                    c++;
            }
            return c;
        }
        // slide 12
        private int Rank(Item it)
        {
            if (it is Book)
                return 0;
            if (it is Magazine)
                return 1;
            return 2;
        }
        // slide 13
        public bool Insert(Item it)
        {
            if (count == items.Length) return false;
            int pos = 0;
            while (pos < count && Rank(items[pos]) <= Rank(it))
                pos++;
            for (int i = count; i > pos; i--)
                items[i] = items[i - 1];
            items[pos] = it;
            count++;
            return true;
        }
    }
    static class Tests
    {
        // B412,B280,B350,M7,D55,null,null  count = 5
        static Library Make()
        {
            Item[] a = new Item[7];
            a[0] = new Book("B412", 412); a[1] = new Book("B280", 280); a[2] = new Book("B350", 350);
            a[3] = new Magazine("M7", 7); a[4] = new Disc("D55", 55);
            return new Library(a, 5);
        }
        static string Dump(Item[] a) // added for verification
        {
            string s = "";
            for (int i = 0; i < a.Length; i++) s += (i > 0 ? " " : "") + (a[i] == null ? "null" : a[i].GetTitle());
            return s;
        }
        public static void All()
        {
            // slide 10: items[3] is a Magazine
            T.Expect("D22_S10 ((Book)it).GetPages() -> runtime error", () =>
            {
                Item[] items = Make().GetItems();
                Item it = items[3];               // a Magazine object
                int p2 = ((Book)it).GetPages();   // runtime error
                Console.WriteLine(p2);
            }, "EXCEPTION InvalidCastException");
            T.Expect("D22_S10 is-check then cast: no cast happens", () =>
            {
                Item[] items = Make().GetItems();
                Item it = items[3];
                if (it is Book)
                {
                    int p3 = ((Book)it).GetPages();
                    Console.WriteLine(p3);
                }
            }, "");
            T.Expect("D22_S10 null is Book -> false", () => { Item x = null; Console.WriteLine(x is Book); }, "False");

            // slide 11
            T.Expect("D22_S11 CountLongBooks(300)", () => Console.WriteLine(Make().CountLongBooks(300)), "2");

            // slide 13: insert M8
            T.Expect("D22_S13 Insert(M8)", () =>
            {
                Library lib = Make();
                Console.WriteLine(lib.Insert(new Magazine("M8", 8)));
                Console.WriteLine(Dump(lib.GetItems()));
                Console.WriteLine("count=" + lib.GetCount());
            }, "True\nB412 B280 B350 M7 M8 D55 null\ncount=6");
            // slide 12 predictions
            T.Expect("D22_S12 new Book -> pos 3", () =>
            {
                Library lib = Make();
                lib.Insert(new Book("Bnew", 100));
                Console.WriteLine(Dump(lib.GetItems()));
            }, "B412 B280 B350 Bnew M7 D55 null");
            T.Expect("D22_S12 new Disc -> pos 5 (= count, no shift)", () =>
            {
                Library lib = Make();
                lib.Insert(new Disc("Dnew", 60));
                Console.WriteLine(Dump(lib.GetItems()));
            }, "B412 B280 B350 M7 D55 Dnew null");
            T.Expect("D22_S12 full array -> false", () =>
            {
                Item[] a = { new Book("B1", 1), new Disc("D1", 1) };
                Library lib = new Library(a, 2);
                Console.WriteLine(lib.Insert(new Magazine("M1", 1)));
            }, "False");

            // slide 16 mistakes
            T.Expect("D22_S16 append at end breaks order (magazine after discs)", () =>
            {
                Item[] items = Make().GetItems(); int count = 5; Item it = new Magazine("M8", 8);
                items[count] = it;
                count++;
                Console.WriteLine(Dump(items));
            }, "B412 B280 B350 M7 D55 M8 null");
            T.Expect("D22_S16 wrong shift direction copies items[pos] forward", () =>
            {
                Item[] items = Make().GetItems(); int count = 5; int pos = 3;
                for (int i = pos; i < count; i++)
                    items[i + 1] = items[i];
                Console.WriteLine(Dump(items));
            }, "B412 B280 B350 M7 M7 M7 null");
            T.Expect("D22_S16 loop to items.Length -> NullReferenceException at i = count", () =>
            {
                Item[] items = Make().GetItems();
                for (int i = 0; i < items.Length; i++)
                    Console.WriteLine(items[i].GetTitle());
            }, "B412\nB280\nB350\nM7\nD55\nEXCEPTION NullReferenceException");

            // slide 19 quiz (items[3] is a Magazine)
            T.Expect("D22_S19 quiz option 2 -> InvalidCastException", () =>
            {
                Item[] items = Make().GetItems();
                int p = ((Book)items[3]).GetPages();
                Console.WriteLine(p);
            }, "EXCEPTION InvalidCastException");
            T.Expect("D22_S19 quiz option 3 -> p stays 0", () =>
            {
                Item[] items = Make().GetItems();
                int p = 0; if (items[3] is Book) p = ((Book)items[3]).GetPages();
                Console.WriteLine(p);
            }, "0");
        }
    }
}

// ===== Slide 17: club headers (exact) =====
namespace D22_S17
{
    using OopCheck;
    class Club
    {
        private Member[] members;
        private int count;
    }
    class Member
    {
        protected string name;
        protected int age;
    }
    class Swimmer : Member
    {
        private int bestTime;
    }
    class Runner : Member
    {
        private double km;
    }
    class Player : Member
    {
        private string team;
    }
    static class Tests
    {
        public static void All()
        {
            T.Expect("D22_S17 headers compile", () => { Member m = new Swimmer(); m = new Runner(); m = new Player(); new Club(); }, "");
        }
    }
}

// ===== Slide 18: Club.Farthest, Rank, Insert =====
namespace D22_S18
{
    using OopCheck;
    class Member
    {
        protected string name;
        protected int age;
        public Member(string name) { this.name = name; } // added for compilation
    }
    class Swimmer : Member
    {
        private int bestTime;
        public Swimmer(string name) : base(name) { } // added for compilation
    }
    class Runner : Member
    {
        private double km;
        public Runner(string name, double km) : base(name) { this.km = km; } // added for compilation
        public double GetKm() { return km; } // added for compilation
    }
    class Player : Member
    {
        private string team;
        public Player(string name) : base(name) { } // added for compilation
    }
    class Club
    {
        private Member[] members;
        private int count;
        public Club(Member[] members, int count) { this.members = members; this.count = count; } // added for compilation
        public Member[] GetMembers() { return members; } // added for compilation
        public int GetCount() { return count; } // added for compilation

        public Runner Farthest()
        {
            Runner best = null;
            for (int i = 0; i < count; i++)
                if (members[i] is Runner)
                {
                    Runner r = (Runner)members[i];
                    if (best == null || r.GetKm() > best.GetKm())
                        best = r;
                }
            return best;
        }
        private int Rank(Member m)
        {
            if (m is Swimmer)
                return 0;
            if (m is Runner)
                return 1;
            return 2;
        }
        // "the same Insert as in the library" (slide 13), with Member instead of Item
        public bool Insert(Member it)
        {
            if (count == members.Length) return false;
            int pos = 0;
            while (pos < count && Rank(members[pos]) <= Rank(it))
                pos++;
            for (int i = count; i > pos; i--)
                members[i] = members[i - 1];
            members[pos] = it;
            count++;
            return true;
        }
    }
    static class Tests
    {
        static string Letters(Member[] a) // added for verification
        {
            string s = "";
            for (int i = 0; i < a.Length; i++)
                s += (i > 0 ? " " : "") + (a[i] == null ? "null" : a[i] is Swimmer ? "S" : a[i] is Runner ? "R" : "P");
            return s;
        }
        public static void All()
        {
            T.Expect("D22_S18 Insert(Runner) into S S R P P null", () =>
            {
                Member[] a = { new Swimmer("s1"), new Swimmer("s2"), new Runner("r1", 5), new Player("p1"), new Player("p2"), null };
                Club c = new Club(a, 5);
                c.Insert(new Runner("r2", 7));
                Console.WriteLine(Letters(c.GetMembers()));
                Console.WriteLine("count=" + c.GetCount());
            }, "S S R R P P\ncount=6");
            T.Expect("D22_S18 Farthest() with no runner -> null", () =>
            {
                Member[] a = { new Swimmer("s1"), new Player("p1"), null };
                Console.WriteLine(new Club(a, 2).Farthest() == null);
            }, "True");
        }
    }
}

// ===== Slide 21 (lesson homework) item 3: Nursery =====
namespace D22_LHW3
{
    using OopCheck;
    class Plant
    {
        protected string name;
        protected double price;
    }
    class Tree : Plant
    {
        private int height;
    }
    class Flower : Plant
    {
        private string color;
    }
    class Cactus : Plant
    {
        private bool hasThorns;
        public Cactus(bool hasThorns) { this.hasThorns = hasThorns; } // added for compilation
        public bool GetHasThorns() { return hasThorns; } // added for compilation
    }
    class Nursery
    {
        private Plant[] plants;
        private int count;
        public Nursery(Plant[] plants, int count) { this.plants = plants; this.count = count; } // added for compilation

        public int CountThorny()
        {
            int c = 0;
            for (int i = 0; i < count; i++)
                if (plants[i] is Cactus && ((Cactus)plants[i]).GetHasThorns())
                    c++;
            return c;
        }
        // (c) "like Insert in the library, with Rank: Tree 0, Flower 1, else 2" (written from the prose)
        private int Rank(Plant p)
        {
            if (p is Tree)
                return 0;
            if (p is Flower)
                return 1;
            return 2;
        }
        public bool Insert(Plant it)
        {
            if (count == plants.Length) return false;
            int pos = 0;
            while (pos < count && Rank(plants[pos]) <= Rank(it))
                pos++;
            for (int i = count; i > pos; i--)
                plants[i] = plants[i - 1];
            plants[pos] = it;
            count++;
            return true;
        }
    }
    static class Tests
    {
        public static void All()
        {
            // no result is claimed for given data: compiling is the test
            T.Expect("D22_LHW3 Nursery compiles", () => { new Nursery(new Plant[3], 0).Insert(new Tree()); }, "");
        }
    }
}

// ===== Homework sheet Q2: museum classes (table in the solution) =====
namespace D22_HW02
{
    using OopCheck;
    class Exhibit
    {
        protected string code; protected int year;
    }
    class Painting : Exhibit
    {
        private string painter;
    }
    class Statue : Exhibit
    {
        private double weight;
    }
    class Manuscript : Exhibit
    {
        private int pages; private string language;
    }
    class Hall
    {
        private string name; private Exhibit[] items; private int count;
    }
    class Guide
    {
        private string name; private Hall hall;
    }
    static class Tests
    {
        public static void All()
        {
            T.Expect("D22_HW02 classes compile", () => { Exhibit e = new Painting(); e = new Statue(); e = new Manuscript(); new Hall(); new Guide(); }, "");
        }
    }
}

// ===== Homework sheet Q3 (legal lines) + Q5 (Heaviest, CountByPainter) =====
namespace D22_HW03_05
{
    using OopCheck;
    class Exhibit
    {
        protected string code; protected int year;
        public Exhibit(string code) { this.code = code; } // added for compilation
        public string GetCode() { return code; } // added for compilation
    }
    class Painting : Exhibit
    {
        private string painter;
        public Painting(string code, string painter) : base(code) { this.painter = painter; } // added for compilation
        public string GetPainter() { return painter; } // added for compilation
    }
    class Statue : Exhibit
    {
        private double weight;
        public Statue(string code, double weight) : base(code) { this.weight = weight; } // added for compilation
        public double GetWeight() { return weight; } // added for compilation
    }
    class Manuscript : Exhibit
    {
        private int pages; private string language;
        public Manuscript(string code) : base(code) { } // added for compilation
    }
    class Hall
    {
        private string name; private Exhibit[] items; private int count;
        public Hall(Exhibit[] items, int count) { this.items = items; this.count = count; } // added for compilation
        public Exhibit[] GetItems() { return items; } // added for compilation
        public int GetCount() { return count; } // added for compilation

        public Statue Heaviest()
        {
            Statue best = null;
            for (int i = 0; i < count; i++)
            {
                if (items[i] is Statue)
                {
                    Statue s = (Statue)items[i];
                    if (best == null || s.GetWeight() > best.GetWeight())
                        best = s;
                }
            }
            return best;
        }
        public int CountByPainter(string p)
        {
            int c = 0;
            for (int i = 0; i < count; i++)
            {
                if (items[i] is Painting)
                {
                    Painting pt = (Painting)items[i];
                    if (pt.GetPainter() == p)
                        c++;
                }
            }
            return c;
        }
    }
    static class Tests
    {
        // items length 10, count = 4, items[0] is a Painting
        static Hall Make()
        {
            Exhibit[] a = new Exhibit[10];
            a[0] = new Painting("P1", "Sliman"); a[1] = new Statue("S1", 80); a[2] = new Manuscript("M1"); a[3] = new Painting("P2", "Nabil");
            return new Hall(a, 4);
        }
        public static void All()
        {
            T.Expect("D22_HW03 (b) ((Painting)x).GetPainter() is legal", () =>
            {
                Exhibit[] items = Make().GetItems();
                Exhibit x = items[0];
                string p2 = ((Painting)x).GetPainter();
                Console.WriteLine(p2);
            }, "Sliman");
            T.Expect("D22_HW03 (c) ((Statue)x) -> runtime InvalidCastException", () =>
            {
                Exhibit[] items = Make().GetItems();
                Exhibit x = items[0];
                double w1 = ((Statue)x).GetWeight();
                Console.WriteLine(w1);
            }, "EXCEPTION InvalidCastException");
            T.Expect("D22_HW03 (d) w2 stays 0", () =>
            {
                Exhibit[] items = Make().GetItems();
                Exhibit x = items[0];
                double w2 = 0;  if (x is Statue) w2 = ((Statue)x).GetWeight();
                Console.WriteLine(w2);
            }, "0");
            T.Expect("D22_HW03 (f) items[count] is Painting -> false, no error", () =>
            {
                Hall h = Make(); Exhibit[] items = h.GetItems(); int count = h.GetCount();
                bool k = items[count] is Painting;
                Console.WriteLine(k);
            }, "False");
            T.Expect("D22_HW03 note: items[count].GetCode() -> NullReferenceException", () =>
            {
                Hall h = Make(); Exhibit[] items = h.GetItems(); int count = h.GetCount();
                Console.WriteLine(items[count].GetCode());
            }, "EXCEPTION NullReferenceException");
            T.Expect("D22_HW05 Heaviest() with no statue -> null", () =>
            {
                Exhibit[] a = { new Painting("P1", "x"), null };
                Console.WriteLine(new Hall(a, 1).Heaviest() == null);
            }, "True");
        }
    }
}

// ===== Homework sheet Q4: animal shelter =====
namespace D22_HW04
{
    using OopCheck;
    class Animal
    {
        protected string name;
        protected int age;
        public Animal(string name) { this.name = name; } // added for compilation
    }
    class Dog : Animal
    {
        private string breed;
        public Dog(string name) : base(name) { } // added for compilation
    }
    class Cat : Animal
    {
        private bool indoor;
        public Cat(string name, bool indoor) : base(name) { this.indoor = indoor; } // added for compilation
        public bool GetIndoor() { return indoor; } // added for compilation
    }
    class Rabbit : Animal
    {
        private double earLength;
        public Rabbit(string name) : base(name) { } // added for compilation
    }
    class Shelter
    {
        private Animal[] animals;
        private int count;
        public Shelter(Animal[] animals, int count) { this.animals = animals; this.count = count; } // added for compilation
        public Animal[] GetAnimals() { return animals; } // added for compilation
        public int GetCount() { return count; } // added for compilation

        public int CountIndoorCats()
        {
            int c = 0;
            for (int i = 0; i < count; i++)
            {
                if (animals[i] is Cat && ((Cat)animals[i]).GetIndoor())
                    c++;
            }
            return c;
        }
        // (c) the lesson's Insert/Rank adapted to Dog, Cat, Rabbit (no code given on the sheet)
        private int Rank(Animal a)
        {
            if (a is Dog)
                return 0;
            if (a is Cat)
                return 1;
            return 2;
        }
        public bool Insert(Animal it)
        {
            if (count == animals.Length) return false;
            int pos = 0;
            while (pos < count && Rank(animals[pos]) <= Rank(it))
                pos++;
            for (int i = count; i > pos; i--)
                animals[i] = animals[i - 1];
            animals[pos] = it;
            count++;
            return true;
        }
    }
    class Volunteer
    {
        private string name;
        private Animal pet;
    }
    static class Tests
    {
        static string Letters(Animal[] a) // added for verification
        {
            string s = "";
            for (int i = 0; i < a.Length; i++)
                s += (i > 0 ? " " : "") + (a[i] == null ? "null" : a[i] is Dog ? "D" : a[i] is Cat ? "C" : "R");
            return s;
        }
        public static void All()
        {
            T.Expect("D22_HW04 (c) Insert(Dog) into D C C R null null", () =>
            {
                Animal[] a = { new Dog("d1"), new Cat("c1", true), new Cat("c2", false), new Rabbit("r1"), null, null };
                Shelter s = new Shelter(a, 4);
                s.Insert(new Dog("d2"));
                Console.WriteLine(Letters(s.GetAnimals()));
                Console.WriteLine("count=" + s.GetCount());
                Console.WriteLine(s.GetAnimals()[1] is Dog);
            }, "D D C C R null\ncount=5\nTrue");
            T.Expect("D22_HW04 Volunteer compiles", () => { new Volunteer(); }, "");
        }
    }
}

// ===== Homework sheet Q6: depot Insert trace =====
namespace D22_HW06
{
    using OopCheck;
    class Parcel
    {
        protected string code; protected double weight;
        public Parcel(string code) { this.code = code; } // added for compilation
        public string GetCode() { return code; } // added for compilation
    }
    class Pallet : Parcel { public Pallet(string code) : base(code) { } } // added for compilation
    class Box : Parcel { public Box(string code) : base(code) { } } // added for compilation
    class Envelope : Parcel { public Envelope(string code) : base(code) { } } // added for compilation
    class Depot
    {
        private Parcel[] parcels;
        private int count;
        public Depot(Parcel[] parcels, int count) { this.parcels = parcels; this.count = count; } // added for compilation
        public string Dump() // added for verification
        {
            string s = "";
            for (int i = 0; i < parcels.Length; i++) s += (i > 0 ? " " : "") + (parcels[i] == null ? "null" : parcels[i].GetCode());
            return s + "\ncount=" + count;
        }

        private int Rank(Parcel p)
        {
            if (p is Pallet)
                return 0;
            if (p is Box)
                return 1;
            return 2;
        }
        public bool Insert(Parcel p)
        {
            if (count == parcels.Length)
                return false;
            int pos = 0;
            while (pos < count && Rank(parcels[pos]) <= Rank(p))
                pos++;
            for (int i = count; i > pos; i--)
                parcels[i] = parcels[i - 1];
            parcels[pos] = p;
            count++;
            return true;
        }
    }
    static class Tests
    {
        static Depot Make()
        {
            Parcel[] a = new Parcel[7];
            a[0] = new Pallet("P1"); a[1] = new Box("B1"); a[2] = new Box("B2"); a[3] = new Envelope("E1"); a[4] = new Envelope("E2");
            return new Depot(a, 5);
        }
        public static void All()
        {
            T.Expect("D22_HW06 (a) Insert(B3)", () =>
            {
                Depot d = Make();
                Console.WriteLine(d.Insert(new Box("B3")));
                Console.WriteLine(d.Dump());
            }, "True\nP1 B1 B2 B3 E1 E2 null\ncount=6");
            T.Expect("D22_HW06 (b) then Insert(P2)", () =>
            {
                Depot d = Make();
                d.Insert(new Box("B3"));
                Console.WriteLine(d.Insert(new Pallet("P2")));
                Console.WriteLine(d.Dump());
            }, "True\nP1 P2 B1 B2 B3 E1 E2\ncount=7");
            T.Expect("D22_HW06 (c) then Insert(E3) -> false, array unchanged", () =>
            {
                Depot d = Make();
                d.Insert(new Box("B3"));
                d.Insert(new Pallet("P2"));
                Console.WriteLine(d.Insert(new Envelope("E3")));
                Console.WriteLine(d.Dump());
            }, "False\nP1 P2 B1 B2 B3 E1 E2\ncount=7");
        }
    }
}

// ===== Homework sheet Q7: Mystery =====
namespace D22_HW07
{
    using OopCheck;
    class Trip
    {
        protected string dest; protected int price;
        public Trip(string dest, int price) { this.dest = dest; this.price = price; } // added for compilation
        public int GetPrice() { return price; } // added for compilation
    }
    class Flight : Trip
    {
        private double hours;
        public Flight(string dest, int price, double hours) : base(dest, price) { this.hours = hours; } // added for compilation
    }
    class Cruise : Trip
    {
        private int nights;
        public Cruise(string dest, int price, int nights) : base(dest, price) { this.nights = nights; } // added for compilation
        public int GetNights() { return nights; } // added for compilation
    }
    class Tour : Trip
    {
        private string guide;
        public Tour(string dest, int price, string guide) : base(dest, price) { this.guide = guide; } // added for compilation
    }
    class Agency
    {
        private Trip[] trips;
        private int count;
        public Agency(Trip[] trips, int count) { this.trips = trips; this.count = count; } // added for compilation

        public int Mystery(int limit)
        {
            int r = 0;
            for (int i = 0; i < count; i++)
            {
                if (trips[i] is Cruise)
                {
                    Cruise c = (Cruise)trips[i];
                    if (c.GetNights() >= limit)
                        r = r + c.GetPrice();
                }
            }
            return r;
        }
        // (e) the same method with the loop bound changed to trips.Length (added for verification)
        public int MysteryToLength(int limit)
        {
            int r = 0;
            for (int i = 0; i < trips.Length; i++)
            {
                if (trips[i] is Cruise)
                {
                    Cruise c = (Cruise)trips[i];
                    if (c.GetNights() >= limit)
                        r = r + c.GetPrice();
                }
            }
            return r;
        }
    }
    static class Tests
    {
        static Agency Make()
        {
            Trip[] a = new Trip[7];
            a[0] = new Cruise("Rome", 900, 5); a[1] = new Flight("Paris", 400, 3.5); a[2] = new Cruise("Oslo", 1200, 7);
            a[3] = new Tour("Petra", 150, "Sami"); a[4] = new Cruise("Kos", 500, 3);
            return new Agency(a, 5);
        }
        public static void All()
        {
            T.Expect("D22_HW07 (a) Mystery(5)", () => Console.WriteLine(Make().Mystery(5)), "2100");
            T.Expect("D22_HW07 (b) Mystery(8)", () => Console.WriteLine(Make().Mystery(8)), "0");
            T.Expect("D22_HW07 (e) loop to trips.Length: no runtime error", () => Console.WriteLine(Make().MysteryToLength(5)), "2100");
        }
    }
}

// ===== Homework sheet Q8 (CreamCakes, AvgBreadPrice) + Q9 (Insert by type then price) =====
namespace D22_HW08_09
{
    using OopCheck;
    class Product
    {
        protected string name; protected double price;
        public Product(string name, double price) { this.name = name; this.price = price; } // added for compilation
        public double GetPrice() { return price; } // added for compilation
        public string GetName() { return name; } // added for compilation
    }
    class Bread : Product
    {
        private int weight;
        public Bread(string name, double price) : base(name, price) { } // added for compilation
    }
    class Cake : Product { private int layers; private bool hasCream;
        public Cake(string name, double price, bool hasCream) : base(name, price) { this.hasCream = hasCream; } // added for compilation
        public bool GetHasCream() { return hasCream; } // added for compilation
    }
    class Cookie : Product
    {
        private int pieces;
        public Cookie(string name, double price) : base(name, price) { } // added for compilation
    }
    class Bakery
    {
        private Product[] products;
        private int count;
        public Bakery(Product[] products, int count) { this.products = products; this.count = count; } // added for compilation
        public string Dump() // added for verification
        {
            string s = "";
            for (int i = 0; i < count; i++) s += (i > 0 ? " " : "") + products[i].GetName();
            return s;
        }

        // Q8 (b)
        public Cake[] CreamCakes()
        {
            int n = 0;
            for (int i = 0; i < count; i++)
                if (products[i] is Cake && ((Cake)products[i]).GetHasCream())
                    n++;
            Cake[] res = new Cake[n];
            int k = 0;
            for (int i = 0; i < count; i++)
            {
                if (products[i] is Cake && ((Cake)products[i]).GetHasCream())
                {
                    res[k] = (Cake)products[i];
                    k++;
                }
            }
            return res;
        }
        // Q8 (c)
        public double AvgBreadPrice()
        {
            double sum = 0;
            int n = 0;
            for (int i = 0; i < count; i++)
            {
                if (products[i] is Bread)
                {
                    sum = sum + products[i].GetPrice();
                    n++;
                }
            }
            if (n == 0)
                return 0;
            return sum / n;
        }
        // Q9
        private int Rank(Product p)
        {
            if (p is Bread)
                return 0;
            if (p is Cake)
                return 1;
            return 2;
        }
        private bool Before(Product a, Product b)   // should a stay before b?
        {
            if (Rank(a) != Rank(b))
                return Rank(a) < Rank(b);
            return a.GetPrice() <= b.GetPrice();
        }
        public bool Insert(Product p)
        {
            if (count == products.Length)
                return false;
            int pos = 0;
            while (pos < count && Before(products[pos], p))
                pos++;
            for (int i = count; i > pos; i--)
                products[i] = products[i - 1];
            products[pos] = p;
            count++;
            return true;
        }
    }
    static class Tests
    {
        // Bread(6) Bread(9) Cake(40) Cookie(12) null
        static Bakery Make()
        {
            Product[] a = { new Bread("B6", 6), new Bread("B9", 9), new Cake("C40", 40, true), new Cookie("K12", 12), null };
            return new Bakery(a, 4);
        }
        public static void All()
        {
            T.Expect("D22_HW08 (c) AvgBreadPrice() with no bread -> 0", () =>
            {
                Product[] a = { new Cake("C1", 10, true), new Cookie("K1", 5) };
                Console.WriteLine(new Bakery(a, 2).AvgBreadPrice());
            }, "0");
            T.Expect("D22_HW09 Insert(Cake(25)) -> pos 2", () =>
            {
                Bakery b = Make();
                Console.WriteLine(b.Insert(new Cake("C25", 25, false)));
                Console.WriteLine(b.Dump());
            }, "True\nB6 B9 C25 C40 K12");
            T.Expect("D22_HW09 Insert(Bread(9)) -> pos 2, after the existing B9", () =>
            {
                Bakery b = Make();
                Console.WriteLine(b.Insert(new Bread("B9*", 9)));
                Console.WriteLine(b.Dump());
            }, "True\nB6 B9 B9* C40 K12");
        }
    }
}

// ===== Homework sheet Q10: clinic, 3-level hierarchy =====
namespace D22_HW10
{
    using OopCheck;
    class Employee
    {
        protected string name; protected double salary;
        public Employee(string name) { this.name = name; } // added for compilation
    }
    class Doctor : Employee
    {
        protected string specialty;
        public Doctor(string name) : base(name) { } // added for compilation
    }
    class Surgeon : Doctor { private int operations;
        public Surgeon(string name) : base(name) { } // added for compilation
    }
    class Nurse : Employee
    {
        private char shift;
        public Nurse(string name) : base(name) { } // added for compilation
    }
    class Clinic
    {
        private Employee[] staff;
        private int count;
        public Clinic(Employee[] staff, int count) { this.staff = staff; this.count = count; } // added for compilation
        public int StudentRankOf(Employee e) { return RankStudent(e); } // added for verification
        public int RankOf(Employee e) { return Rank(e); } // added for verification

        // (b) the student's version (renamed RankStudent so both versions fit in one class)
        private int RankStudent(Employee e)
        {
            if (e is Doctor)
                return 1;
            if (e is Surgeon)
                return 0;
            return 2;
        }
        // (b) corrected
        private int Rank(Employee e)
        {
            if (e is Surgeon)
                return 0;
            if (e is Doctor)
                return 1;
            return 2;
        }
        // (c)
        public int CountPlainDoctors()
        {
            int c = 0;
            int i = 0;
            while (i < count && staff[i] is Doctor)
            {
                if (!(staff[i] is Surgeon))
                    c++;
                i++;
            }
            return c;
        }
    }
    static class Tests
    {
        public static void All()
        {
            Clinic cl = new Clinic(new Employee[3], 0);
            T.Expect("D22_HW10 (b) student's Rank(surgeon) returns 1", () => Console.WriteLine(cl.StudentRankOf(new Surgeon("s"))), "1");
            T.Expect("D22_HW10 (b) corrected Rank(surgeon) returns 0", () => Console.WriteLine(cl.RankOf(new Surgeon("s"))), "0");
            T.Expect("D22_HW10 (c) CountPlainDoctors compiles", () => { cl.CountPlainDoctors(); new Nurse("n"); }, "");
        }
    }
}

// COMPILE-ERROR CLAIMS (check manually):
//  - D22 slide 10: `int p1 = it.GetPages();` (reference type Item has no GetPages).
//  - D22 slide 15: `items[i] is Book && items[i].GetPages() > n` (is does not cast).
//  - D22 slide 19 quiz option 1: `int p = items[3].GetPages();`.
//  - D22 slide 21 lesson-homework 2: `... if (items[i] is Disc) sum += items[i].GetMinutes();` (missing cast).
//  - D22 homework Q3 (a): `string p1 = x.GetPainter();` with Exhibit x.
//  - D22 homework Q3 (e): `Painting p3 = x;` (no implicit Exhibit -> Painting conversion).
//  - D22 homework Q8 note: `res[k] = products[i];` without a cast.
//
// SKIPPED D22 slide 16 "forgetting the full check -> IndexOutOfRangeException": prose only, no code shown.
// SKIPPED D22 slide 21 lesson-homework 4 (Insert without Rank): prose-only solution, no code.
// SKIPPED D22 homework Q6 (b) "5 shifts" and the i-values in (a): not observable without instrumenting the given code; final arrays are checked instead.
// SKIPPED D22 homework Q1, Q2 table text, slide 15 design mistakes (class Reader : Item etc.): design judgements, they compile.
