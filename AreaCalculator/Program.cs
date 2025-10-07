namespace AreaCalculator;
using AreaCalculator.Classes;
using AreaCalculator.Interfaces;
using AreaCalculator.Services;

internal class Program
{
    static void Main(string[] args)
    {
        Square square = new Square(4);
        Circle circle = new Circle(5);
        Cube cube = new Cube(2);
        Sphere sphere = new Sphere(5);

        FigurePresenter presenter = new FigurePresenter();
        presenter.ShowName(square);
        presenter.ShowArea(square);
        presenter.ShowName(circle);
        presenter.ShowArea(circle);
        presenter.ShowName(cube);
        presenter.ShowArea(cube);
        presenter.ShowVolume(cube);
        presenter.ShowName(sphere);
        presenter.ShowArea(sphere);
        presenter.ShowVolume(sphere);


    }
}
