using AreaCalculator.Enums;
using AreaCalculator.Interfaces;

namespace AreaCalculator.Classes;

public class Circle : ICalculateArea, IGetName
{
    private double _radius { set; get; }

    public Circle(double radius)
    {
        _radius = radius;
    }
    public FigureName FigureName => FigureName.Círculo;
    public double CalculateArea() => Math.PI * Math.Pow(_radius, 2);
}
