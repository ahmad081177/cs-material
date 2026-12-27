// CLAIM: moop-1 Q10c diagram (3) — Y y1 = new Z(); with Z : X : W and Y : W, Z is not a Y (no conversion), so diagram 3 is impossible
using System;
using System.IO;

namespace MOOP1_MF3
{
public class W { }
public class X : W { }
public class Y : W { }
public class Z : X { }

    public static class Program
    {
        public static void Main(string[] args)
        {
            X x1 = new Z();
            W w1 = new X();
            Y y1 = new Z();
        }
    }
}
