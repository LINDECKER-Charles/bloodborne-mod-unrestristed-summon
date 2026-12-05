namespace UnrestrictedSummon.Events;

/// <summary>
/// Identifiers of the game (1.09) the summons rely on, read in its event files. <see cref="GameCheck"/> verifies, before
/// anything is written, that the game still uses them this way.
/// </summary>
internal static class GameIds
{
    /// <summary>Old Hunter Bell (goods 4312): every summon event of the game waits for the player to own it.</summary>
    public const int OldHunterBell = 4312;

    /// <summary>
    /// On once the player became the League's master (the Master's Iron Helm taken in the Forbidden Woods). It tells which
    /// of Valtr's two versions stands at a place of the Hunter's Nightmare: the Master of the League while off, the Beast
    /// Eater once on.
    /// </summary>
    public const int LeagueMasterFlag = 6813;

    /// <summary>The slot every map's event 0 starts its mark events in.</summary>
    public const int MarkSlot = 0;

    /// <summary>
    /// The multiplayer state in which the game's mark events show the mark and take it away: the player's own world. A
    /// player visiting another world never touches its summons.
    /// </summary>
    public const byte OwnWorld = 0;

    /// <summary>The condition group the game's summon events wait on: the bell rung at the mark.</summary>
    public const sbyte SummonGroup = 2;
}
