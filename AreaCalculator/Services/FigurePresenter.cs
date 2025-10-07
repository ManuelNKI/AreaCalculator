using AreaCalculator.Interfaces;

namespace AreaCalculator.Services;

public class FigurePresenter
{
    public void ShowName(IGetName figure) => Console.WriteLine($"{figure.FigureName}");
    public void ShowArea(ICalculateArea figure) => Console.WriteLine($"Área: {figure.CalculateArea()}");
    public void ShowVolume(ICalculateVolume figure) => Console.WriteLine($"Volumen: {figure.CalculateVolume()}");

}
