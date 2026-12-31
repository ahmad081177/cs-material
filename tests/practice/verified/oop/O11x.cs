public class Box { private int width; public Box(int w) { width = w; } }
public class ColorBox : Box { private string color; public ColorBox(int w, string c) : base(w) { color = c; } public string GetColor() { return color; } }
public class P { static void Main() { Box[] boxes = { new ColorBox(6, "red") }; string s = boxes[0].GetColor(); } }
