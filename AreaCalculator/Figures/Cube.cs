using AreaCalculator.Interfaces;
using AreaCalculator.Enums;
namespace AreaCalculator.Classes;

public class Cube : ICalculateArea, ICalculateVolume, IGetName
{
    private double _side { get; set; }

    public Cube(double side)
    {
        _side = side;
    }
    public FigureName FigureName => FigureName.Cubo;
    public double CalculateArea() => 6 * Math.Pow(_side, 2);
    public double CalculateVolume() => Math.Pow(_side, 3);
}
