namespace BuilderDemo;

public class BrickHouseBuilder : IHouseBuilder
{
    private readonly House _house = new();

    public IHouseBuilder SetFoundation(string type)
    {
        _house.Foundation = $"Reinforced concrete ({type})";
        return this;
    }

    public IHouseBuilder SetWalls(string material)
    {
        _house.Walls = $"Double-layer brick ({material})";
        return this;
    }

    public IHouseBuilder SetRoof(string type)
    {
        _house.Roof = $"Clay tile roof ({type})";
        return this;
    }

    public IHouseBuilder SetNumberOfRooms(int count)
    {
        _house.NumberOfRooms = count;
        return this;
    }

    public IHouseBuilder AddGarage()
    {
        _house.HasGarage = true;
        return this;
    }

    public IHouseBuilder AddSwimmingPool()
    {
        _house.HasSwimmingPool = true;
        return this;
    }

    public IHouseBuilder AddGarden()
    {
        _house.HasGarden = true;
        return this;
    }

    public House Build() => _house;
}
