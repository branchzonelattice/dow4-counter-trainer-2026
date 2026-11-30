namespace DoW4CounterTrainer;

/// <summary>
/// Playable factions covered by the counter matrix.
/// </summary>
public enum Faction
{
    SpaceMarines,
    Orks,
    Necrons,
    AdeptusMechanicus
}

/// <summary>
/// Counter entry for one enemy unit.
/// </summary>
public class CounterResult
{
    public string UnitName { get; set; } = string.Empty;

    public int Requisition { get; set; }

    public int Power { get; set; }

    public string Explanation { get; set; } = string.Empty;
}

/// <summary>
/// One step of a build order.
/// </summary>
public class BuildStep
{
    public int TimeSeconds { get; set; }

    public string Action { get; set; } = string.Empty;

    public string Resources { get; set; } = string.Empty;
}
