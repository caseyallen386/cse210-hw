using System;

class Program
{
    static void Main(string[] args)
    {
        
        

        List<Shape> shapes = new List<Shape>
        {
            new Square(5, "blue"),
            new Rectangle(3, 4, "green"),
            new Circle(6, "red")
        };


        foreach(Shape shape in shapes)
        {
            Console.WriteLine($"Color: {shape.GetColor()}");
            Console.WriteLine($"Area: {shape.GetArea()}");
        }



    }
}