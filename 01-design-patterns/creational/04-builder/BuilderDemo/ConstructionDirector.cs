namespace BuilderDemo;

// The Director knows construction recipes (what steps to run and in what order).
// It is completely decoupled from the material the builder uses.
public class ConstructionDirector
{
    private readonly IHouseBuilder _builder;

    public ConstructionDirector(IHouseBuilder builder)
    {
        _builder = builder;
    }

    // Recipe 1: minimal starter home
    public House BuildStarterHome() =>
        _builder
            .SetFoundation("standard slab")
            .SetWalls("economy grade")
            .SetRoof("gable")
            .SetNumberOfRooms(3)
            .AddGarden()
            .Build();

    // Recipe 2: full luxury home
    public House BuildLuxuryHome() =>
        _builder
            .SetFoundation("deep strip")
            .SetWalls("premium grade")
            .SetRoof("hip")
            .SetNumberOfRooms(6)
            .AddGarage()
            .AddSwimmingPool()
            .AddGarden()
            .Build();
}
