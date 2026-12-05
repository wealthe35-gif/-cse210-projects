using System;

class Program
{
    static void Main(string[] args)
    {
        List<Shapes> shapes = new List<Shapes>();

        Square s1 = new Square("Red", 5.0);
        shapes.Add(s1);

        Circle c1 = new Circle("Blue", 3.0);
        shapes.Add(c1);

        Rectangle r1 = new Rectangle("Green", 4.0, 6.0);
        shapes.Add(r1);

        foreach (Shapes shape in shapes)
        {
            Console.WriteLine($"Shape: {shape.GetType().Name}, Color: {shape.GetColor()}, Area: {shape.GetArea()}");
        }
    }

}