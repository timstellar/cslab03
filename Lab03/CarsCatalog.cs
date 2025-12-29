using System.Collections.Generic;

public class CarsCatalog
{
    private List<Car> cars = new List<Car>();

    public void Add(Car car) => cars.Add(car);

    public string this[int index]
    {
        get
        {
            if (index < 0 || index >= cars.Count) return null;
            var car = cars[index];
            return $"{car.Name} ({car.Engine})";
        }
    }
}
