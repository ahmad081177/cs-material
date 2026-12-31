public class Animal { }
public class Dog : Animal { public void Bark() { } }
public class Cat : Animal { }
public class P { static void Main() { Animal b = new Cat(); Dog e = b; } }
