using System;
public class A { public virtual string Name() { return "A"; } public string Pick(A x) { return "base"; } }
public class B : A { public override string Name() { return "B"; } public string Pick(B x) { return "derived"; } }
public class P { static void Main() { A p = new B(); B r = p; } }
