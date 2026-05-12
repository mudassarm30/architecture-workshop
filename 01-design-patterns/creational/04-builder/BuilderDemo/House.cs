namespace BuilderDemo;

public class House
{
    public string Foundation { get; set; } = string.Empty;
    public string Walls { get; set; } = string.Empty;
    public string Roof { get; set; } = string.Empty;
    public bool HasGarage { get; set; }
    public bool HasSwimmingPool { get; set; }
    public bool HasGarden { get; set; }
    public int NumberOfRooms { get; set; }

    public override string ToString()
    {
        var features = new List<string>();
        if (HasGarage) features.Add("Garage");
        if (HasSwimmingPool) features.Add("Swimming Pool");
        if (HasGarden) features.Add("Garden");

        var extras = features.Count > 0
            ? $"Extras: {string.Join(", ", features)}"
            : "No extras";

        return $"""
                === House ===
                Foundation : {Foundation}
                Walls      : {Walls}
                Roof       : {Roof}
                Rooms      : {NumberOfRooms}
                {extras}
                """;
    }
}