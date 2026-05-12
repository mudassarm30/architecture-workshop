namespace BuilderDemo;

public interface IHouseBuilder
{
    IHouseBuilder SetFoundation(string type);
    IHouseBuilder SetWalls(string material);
    IHouseBuilder SetRoof(string type);
    IHouseBuilder SetNumberOfRooms(int count);
    IHouseBuilder AddGarage();
    IHouseBuilder AddSwimmingPool();
    IHouseBuilder AddGarden();
    House Build();
}