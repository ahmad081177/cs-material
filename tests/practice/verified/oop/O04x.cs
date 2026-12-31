public class Animal { }
public class Dog : Animal { public void Bark() { } }
public class P { static void Main() { Animal a = new Dog(); a.Bark(); } }
