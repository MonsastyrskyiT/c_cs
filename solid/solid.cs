using System;
using System.Globalization;

//Завдання 1

public interface IShape
{
    void Draw();
}

public class Circle : IShape
{
    public void Draw()
    {
        Console.WriteLine("Drawing a circle");
    }
}

public class Rectangle : IShape
{
    public void Draw()
    {
        Console.WriteLine("Drawing a rectangle");
    }
}

public abstract class ShapeFactory
{
    public abstract IShape CreateShape();
}

public class CircleFactory : ShapeFactory
{
    public override IShape CreateShape()
    {
        return new Circle();
    }
}

public class RectangleFactory : ShapeFactory
{
    public override IShape CreateShape()
    {
        return new Rectangle();
    }
}

//Завдання 2

public interface ICoordinatesService
{
    (double Latitude, double Longitude) GetCoordinates();
}

// Це сторонній клас він повертаe координати рядком
public class GeoLocation
{
    public string GetCoordinates()
    {
        return "37.7749, -122.4194";
    }
}

public class GeoLocationAdapter : ICoordinatesService
{
    private readonly GeoLocation _geoLocation;

    public GeoLocationAdapter(GeoLocation geoLocation)
    {
        _geoLocation = geoLocation;
    }

    public (double Latitude, double Longitude) GetCoordinates()
    {
        string coordinatesText = _geoLocation.GetCoordinates();
        string[] parts = coordinatesText.Split(',');

        if (parts.Length != 2 ||
            !double.TryParse(parts[0], NumberStyles.Float,
                CultureInfo.InvariantCulture, out double latitude) ||
            !double.TryParse(parts[1], NumberStyles.Float,
                CultureInfo.InvariantCulture, out double longitude))
        {
            throw new FormatException(
                $"Неправильний формат координат: {coordinatesText}");
        }

        return (latitude, longitude);
    }
}

public class Program
{
    public static void Main()
    {
        // Завдання 1: створюємо фігури через відповідні фабрики.
        ShapeFactory circleFactory = new CircleFactory();
        IShape circle = circleFactory.CreateShape();
        circle.Draw();

        ShapeFactory rectangleFactory = new RectangleFactory();
        IShape rectangle = rectangleFactory.CreateShape();
        rectangle.Draw();

        // Завдання 2: адаптер перетворює string у пару double.
        GeoLocation geoLocation = new GeoLocation();
        ICoordinatesService coordinatesService = new GeoLocationAdapter(geoLocation);
        var coordinates = coordinatesService.GetCoordinates();

        Console.WriteLine(
            $"Latitude: {coordinates.Latitude}, Longitude: {coordinates.Longitude}");
    }
}
