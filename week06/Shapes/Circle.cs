using System;

public class Circle : Shape
{
    private double _radius;


    public Circle(double rad, string color) : base(color)
    {
        _radius = rad;
    }

    public override double GetArea()
    {
        return 3.14 * Math.Pow(_radius, 2);
    }
}