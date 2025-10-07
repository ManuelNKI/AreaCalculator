using AreaCalculator.Enums;
using AreaCalculator.Interfaces;

namespace AreaCalculator.Classes;

public class Sphere : ICalculateArea, ICalculateVolume, IGetName
{
    private double _radius { set; get; }
    public Sphere(double radius)
    {
        _radius = radius;
    }
    public FigureName FigureName => FigureName.Esfera;
    public double CalculateArea() => 4 * Math.PI* Math.Pow(_radius, 2);
    public double CalculateVolume() => (4.0 / 3.0) * Math.PI * Math.Pow(_radius, 3);
}
