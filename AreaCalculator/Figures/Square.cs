using AreaCalculator.Enums;
using AreaCalculator.Interfaces;

namespace AreaCalculator.Classes;

public class Square : ICalculateArea, IGetName
{
    private double _side { set; get; }
    public Square(double side)
    {
        _side = side;
    }
    public FigureName FigureName => FigureName.Cuadrado;
    public double CalculateArea() => Math.Pow(_side, 2);
}
