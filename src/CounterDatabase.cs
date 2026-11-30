using System;
using System.Collections.Generic;

namespace DoW4CounterTrainer;

/// <summary>
/// Counter matrix for the trainer.
/// Maps a player faction and an enemy unit to the recommended counter unit.
/// </summary>
public class CounterDatabase
{
    private readonly Dictionary<Faction, Dictionary<string, CounterResult>> _counters;

    public CounterDatabase()
    {
        _counters = new Dictionary<Faction, Dictionary<string, CounterResult>>();

        Dictionary<string, CounterResult> spaceMarines = new Dictionary<string, CounterResult>(StringComparer.OrdinalIgnoreCase);
        spaceMarines["Doomstalker"] = Make("Predator", 260, 70, "The Predator lascannon outranges the Doomstalker and punishes its long setup time. Keep the tank behind the infantry line.");
        spaceMarines["Meganobz"] = Make("Terminator Squad", 300, 80, "Terminator armour absorbs the Meganob charge and the power fists win the melee trade.");
        spaceMarines["Waaagh!"] = Make("Devastator Squad", 220, 50, "Spread the squad, focus the Waaagh! banner, and fall back toward the turret line.");
        // TODO: expand counter database
        _counters[Faction.SpaceMarines] = spaceMarines;

        Dictionary<string, CounterResult> orks = new Dictionary<string, CounterResult>(StringComparer.OrdinalIgnoreCase);
        orks["Meganobz"] = Make("Deff Dread", 220, 45, "The Deff Dread brings anti-armour melee and can tie the Meganobz down while Boyz flank.");
        orks["Doomstalker"] = Make("Tankbustas", 180, 35, "Tankbustas close the distance behind cover and break the Doomstalker before it sets up.");
        orks["Predator"] = Make("Lootas", 170, 40, "Lootas use long-range fire from cover to strip the Predator before it reaches the Boyz.");
        // TODO: expand counter database
        _counters[Faction.Orks] = orks;

        Dictionary<string, CounterResult> necrons = new Dictionary<string, CounterResult>(StringComparer.OrdinalIgnoreCase);
        necrons["Waaagh!"] = Make("Monolith Turtle", 350, 100, "The Monolith anchors the line, its armour absorbs the rush, and the portal redeploys warriors while the Waaagh! window closes.");
        necrons["Meganobz"] = Make("Lychguard", 240, 60, "Lychguard with warscythes trade well into Meganobz and hold the line until reinforcement.");
        necrons["Predator"] = Make("Doomstalker", 260, 70, "The Doomstalker outranges the Predator and punishes it during the approach.");
        // TODO: expand counter database
        _counters[Faction.Necrons] = necrons;

        Dictionary<string, CounterResult> mechanicus = new Dictionary<string, CounterResult>(StringComparer.OrdinalIgnoreCase);
        mechanicus["Meganobz"] = Make("Kastelan War Walkers", 280, 70, "Kastelan War Walkers with fists hold the charge and free the Skitarii to keep firing.");
        mechanicus["Doomstalker"] = Make("Onager Dunecrawler", 240, 60, "The Dunecrawler neutron laser matches the Doomstalker range and wins the duel with cover.");
        mechanicus["Waaagh!"] = Make("Kataphron Breachers", 200, 50, "Breachers block the rush in a narrow lane and let the back line focus the banner.");
        // TODO: expand counter database
        _counters[Faction.AdeptusMechanicus] = mechanicus;
    }

    /// <summary>
    /// Returns the counter for the enemy unit from the selected faction.
    /// </summary>
    public CounterResult GetCounter(Faction playerFaction, string enemyUnit)
    {
        if (string.IsNullOrWhiteSpace(enemyUnit))
        {
            return CreateFallback(enemyUnit);
        }

        if (_counters.TryGetValue(playerFaction, out Dictionary<string, CounterResult> factionCounters))
        {
            if (factionCounters.TryGetValue(enemyUnit.Trim(), out CounterResult stored))
            {
                return new CounterResult
                {
                    UnitName = stored.UnitName,
                    Requisition = stored.Requisition,
                    Power = stored.Power,
                    Explanation = stored.Explanation
                };
            }
        }

        return CreateFallback(enemyUnit);
    }

    /// <summary>
    /// Returns the enemy unit names that have a counter entry for the faction.
    /// </summary>
    public List<string> GetKnownEnemyUnits(Faction playerFaction)
    {
        if (_counters.TryGetValue(playerFaction, out Dictionary<string, CounterResult> factionCounters))
        {
            return new List<string>(factionCounters.Keys);
        }

        return new List<string>();
    }

    private static CounterResult Make(string unitName, int requisition, int power, string explanation)
    {
        return new CounterResult
        {
            UnitName = unitName,
            Requisition = requisition,
            Power = power,
            Explanation = explanation
        };
    }

    private static CounterResult CreateFallback(string enemyUnit)
    {
        string name = string.IsNullOrWhiteSpace(enemyUnit) ? "the selected unit" : enemyUnit.Trim();

        return new CounterResult
        {
            UnitName = "No counter on file",
            Requisition = 0,
            Power = 0,
            Explanation = "No counter entry for " + name + " yet. Add one to CounterDatabase and rebuild the practice tool."
        };
    }
}
