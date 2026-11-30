# Developer Notes

## Scope

DoW IV Counter Trainer is a read-only practice tool for Dawn of War IV.
It shows counter units for the selected faction and enemy unit, runs a build
order timer and keeps the resource cost of each step in one place.
The trainer never reads game memory, never touches game files and never talks
to the game client.

## Counter data

The counter matrix is based on faction deep dives and community testing.
Each entry lists a recommended counter unit, its requisition and power cost,
and a short explanation of the trade.
The default entries cover a few common matchups, for example:

- Orks into Meganobz: Deff Dread.
- Space Marines into Doomstalker: Predator.
- Necrons into Waaagh!: Monolith Turtle.

Entries are stored in `CounterDatabase`. Unknown units return a clear fallback
message instead of a guess.

## Build orders

`BuildTimer.GetBuildOrder(name)` returns the steps of a build order.
The first release ships two orders:

- Ork Waaagh! Rush: Boyz Hut, Mek Shop, 'Ere We Go!, Waaagh!
- Space Marine Fast Tech: Barracks, Armoury, Vehicle Bay, Predator

`StartTimer` runs a one second countdown and raises `StepReached` when a step
time is reached. The window writes each reached step into the step log.

## Updating after a patch

1. Read the current patch notes and the faction deep dives for the changed units.
2. Update the cost and the explanation in `CounterDatabase`.
3. Update the step times in `BuildTimer` when a build order changes.
4. Add the change to `CHANGELOG.md`.
5. Keep the fallback message in place so a missing entry is visible.

## Limitations

Balance can change with any patch, and a counter that works today may become a
poor trade later. Timings in the build timer are reference values, not frame
perfect benchmarks. The trainer is a practice tool and a reference, not an
official source.

## Data policy

The repository ships no API keys, no account data and no personal data.
The trainer does not connect to a wallet, a game service or a third party API.
