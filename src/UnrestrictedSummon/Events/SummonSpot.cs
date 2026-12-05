namespace UnrestrictedSummon.Events;

/// <summary>A flag in a given state.</summary>
internal readonly record struct FlagCondition(int Flag, bool State);

/// <summary>
/// A place where the game offers an NPC hunter's summon, as its map's event 0 sets it up with two of the map's events:
/// the <b>mark</b> event (<see cref="MarkEvent"/>) shows the mark and raises <see cref="MarkFlag"/> while the game's
/// conditions hold, and the <b>summon</b> event brings the hunter in when the player rings the Old Hunter Bell at the mark
/// while that flag is on.
/// </summary>
/// <param name="Hunter">The hunter, as the game names them, for messages.</param>
/// <param name="MarkEvent">The game's mark event, started in slot <see cref="GameIds.MarkSlot"/>.</param>
/// <param name="MarkFlag">On while the summon is offered: the summon event waits for it.</param>
/// <param name="MarkSfx">The map's effect entity that draws the mark.</param>
/// <param name="SummonedFlag">On while the hunter is summoned (set by the engine's summon).</param>
/// <param name="DismissedFlag">On once the summoned hunter is gone: dead, dismissed, or the boss beaten.</param>
/// <param name="BossDefeatedFlag">On once the boss the hunter helps against is dead.</param>
/// <param name="ExclusiveFlag">The game hides the mark while this flag is on (another summon, or 6001: never).</param>
/// <param name="SummonSlot">The slot the game's event 0 starts the map's summon event in for this hunter.</param>
/// <param name="SummonType">The phantom type the summon event gives the hunter (2003:51).</param>
/// <param name="Npc">The hunter's entity in the map.</param>
/// <param name="SummonPoint">Where the hunter appears.</param>
/// <param name="ActionButton">ActionButtonParam of the bell's prompt at the mark.</param>
/// <param name="ShownWhile">
/// For a hunter of whom the game has two versions at one place (Valtr: both entities stand at the same position), the
/// state that picks this version, so that one of them is always offered and never both. <see langword="null"/> for every
/// other mark.
/// </param>
internal sealed record SummonSpot(
    string Hunter,
    int MarkEvent,
    int MarkFlag,
    int MarkSfx,
    int SummonedFlag,
    int DismissedFlag,
    int BossDefeatedFlag,
    int ExclusiveFlag,
    int SummonSlot,
    int SummonType,
    int Npc,
    int SummonPoint,
    int ActionButton,
    FlagCondition? ShownWhile = null);
