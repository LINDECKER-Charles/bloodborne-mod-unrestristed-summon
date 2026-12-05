using System.Buffers.Binary;
using Bloodborne.Formats;

namespace UnrestrictedSummon.Events;

/// <summary>
/// Verifies, before anything is written, that the game is the one the mod was made for: in each map, the summon and
/// mark events started as <see cref="SummonMap"/> says, each mark event driving the mark the mod takes over, and each
/// summon answering the bell on the mark's flag alone (no summon count, no rival summon, nothing the mod does not
/// drive), then ending by itself soon after, so that the mod can start it again. Another version of the game, or a mod
/// that changed these events, is refused rather than guessed at.
/// </summary>
internal static class GameCheck
{
    /// <summary>Bytes of <c>2000:0</c> before the started event's own arguments: the slot and the event's ID.</summary>
    private const int StartHeaderSize = 8;

    /// <exception cref="ModException">Something differs; every difference is listed.</exception>
    public static void Check(GameInstall game)
    {
        ArgumentNullException.ThrowIfNull(game);
        var problems = SummonMap.All.SelectMany(map => Problems(map, ReadEvents(game, map.EventsPath))).ToList();
        if (problems.Count > 0)
        {
            throw new ModException(
                $"Le jeu ne correspond pas à celui pour lequel le mod est fait (Bloodborne 1.09), rien n'est écrit :{Environment.NewLine}  " +
                string.Join($"{Environment.NewLine}  ", problems));
        }
    }

    internal static Emevd ReadEvents(GameInstall game, string gamePath) =>
        Emevd.Read(Dcx.Decompress(File.ReadAllBytes(game.Resolve(gamePath))).Body);

    /// <summary>What differs, in a map's events, from what the mod expects of <paramref name="map"/>.</summary>
    internal static IReadOnlyList<string> Problems(SummonMap map, Emevd events)
    {
        ArgumentNullException.ThrowIfNull(map);
        ArgumentNullException.ThrowIfNull(events);
        var where = $"{map.Place} ({map.EventsPath})";
        if (events.Find(0) is not { } constructor)
        {
            return [$"{where} : pas d'événement 0."];
        }

        var problems = new List<string>();
        problems.AddRange(map.EventIds.Where(id => events.Find(id) is not null)
            .Select(id => $"{where} : l'événement {id} existe déjà (réservé au mod)."));

        var summon = events.Find(map.SummonEvent);
        if (summon is null)
        {
            problems.Add($"{where} : l'événement d'invocation {map.SummonEvent} n'existe plus.");
        }
        else if (summon.RestBehavior != map.RestBehavior)
        {
            problems.Add($"{where} : l'événement d'invocation {map.SummonEvent} ne se comporte plus de même au repos.");
        }

        foreach (var spot in map.Spots)
        {
            problems.AddRange(MarkProblems(map, spot, events, constructor).Select(p => $"{where}, {spot.Hunter} : {p}"));
            if (summon is not null)
            {
                problems.AddRange(SummonProblems(map, spot, summon, constructor).Select(p => $"{where}, {spot.Hunter} : {p}"));
            }
        }

        return problems;
    }

    /// <summary>
    /// The game's mark event of <paramref name="spot"/>, started in slot 0 with the spot's arguments: it must drive the
    /// spot's mark (its flag and its effect) on the summon flags and the boss the mod reads.
    /// </summary>
    private static IEnumerable<string> MarkProblems(SummonMap map, SummonSpot spot, Emevd events, EmevdEvent constructor)
    {
        var start = EventCode.Start(GameIds.MarkSlot, spot.MarkEvent, spot.MarkFlag, spot.MarkSfx, spot.SummonedFlag, spot.DismissedFlag,
            spot.BossDefeatedFlag, spot.ExclusiveFlag);
        if (!constructor.Instructions.Any(start.SameAs))
        {
            yield return $"l'événement 0 ne lance plus la marque ({start}).";
            yield break;
        }

        if (events.Find(spot.MarkEvent) is not { } mark)
        {
            yield return $"l'événement de marque {spot.MarkEvent} n'existe plus.";
            yield break;
        }

        if (mark.RestBehavior != map.RestBehavior)
        {
            yield return $"l'événement de marque {spot.MarkEvent} ne se comporte plus de même au repos.";
        }

        if (Started(mark, start.Arguments.Span[StartHeaderSize..]) is not { } instructions)
        {
            yield return $"les paramètres de l'événement de marque {spot.MarkEvent} ne correspondent plus à ses instructions.";
            yield break;
        }

        EmevdInstruction[] opening = [EventCode.GotoIfFlag(MarkEvent.Shown, true, spot.MarkFlag), EventCode.SetFlag(spot.MarkFlag, false),
            EventCode.HideMapSfx(spot.MarkSfx)];
        if (instructions.Count < opening.Length || !opening.Zip(instructions).All(pair => pair.First.SameAs(pair.Second)))
        {
            yield return $"l'événement de marque {spot.MarkEvent} ne commence plus par retirer la marque.";
        }

        EmevdInstruction[] drives =
        [
            EventCode.SetFlag(spot.MarkFlag, true), EventCode.ShowMapSfx(spot.MarkSfx), EventCode.IfFlag(MarkEvent.Show, false, spot.SummonedFlag),
            EventCode.IfFlag(MarkEvent.Show, false, spot.DismissedFlag), EventCode.IfFlag(MarkEvent.Show, false, spot.BossDefeatedFlag),
        ];
        foreach (var missing in drives.Where(expected => !instructions.Any(expected.SameAs)))
        {
            yield return $"l'événement de marque {spot.MarkEvent} n'a plus {missing}.";
        }
    }

    /// <summary>
    /// The map's summon event as started for <paramref name="spot"/>: it must wait for the bell rung at the mark on exactly
    /// the conditions the mod drives or keeps (bell, summon flags, mark, boss), summon the spot's hunter, then end by
    /// itself before <see cref="RearmEvent"/> starts it again.
    /// </summary>
    private static IEnumerable<string> SummonProblems(SummonMap map, SummonSpot spot, EmevdEvent summon, EmevdEvent constructor)
    {
        var start = map.SummonStart(spot);
        if (!constructor.Instructions.Any(start.SameAs))
        {
            yield return $"l'événement 0 ne lance plus l'invocation ({start}).";
            yield break;
        }

        if (Started(summon, start.Arguments.Span[StartHeaderSize..]) is not { } instructions)
        {
            yield return $"les paramètres de l'événement d'invocation {map.SummonEvent} ne correspondent plus à ses instructions.";
            yield break;
        }

        var waited = Registered(instructions, GameIds.SummonGroup).ToList();
        var expected = SummonConditions(spot).ToList();
        if (waited.Count != expected.Count || !expected.All(e => waited.Any(e.SameAs)))
        {
            yield return $"l'invocation n'attend plus seulement la cloche à la marque : {string.Join(", ", waited)}.";
        }

        var summons = instructions.Where(i => i.Is(2003, 51)).ToList();
        var hunter = EventCode.SummonNpc(spot.SummonType, spot.Npc, spot.SummonPoint, spot.SummonedFlag, spot.DismissedFlag);
        if (summons.Count != 1 || !summons[0].SameAs(hunter) ||
            !instructions.Any(EventCode.IfGroup(EventCode.Main, true, GameIds.SummonGroup).SameAs))
        {
            yield return $"l'invocation n'invoque plus {hunter} sur ces conditions.";
            yield break;
        }

        if (SecondsAfterSummon(instructions) is not { } seconds || seconds >= RearmEvent.SettleSeconds)
        {
            yield return $"l'invocation ne se termine plus d'elle-même dans les {RearmEvent.SettleSeconds} s qui suivent l'invocation.";
        }
    }

    /// <summary>
    /// How long the summon event waits after its summon (<c>2003:51</c>) before it ends; <see langword="null"/> when it
    /// does anything there but act and wait (a condition, a jump, a start over), and may still run when the mod starts it
    /// again.
    /// </summary>
    internal static float? SecondsAfterSummon(IEnumerable<EmevdInstruction> instructions)
    {
        var seconds = 0f;
        foreach (var instruction in instructions.SkipWhile(i => !i.Is(2003, 51)).Skip(1))
        {
            if (instruction.Is(1001, 0))
            {
                seconds += BinaryPrimitives.ReadSingleLittleEndian(instruction.Arguments.Span);
            }
            else if (instruction.Bank < 2000)
            {
                return null;
            }
        }

        return seconds;
    }

    /// <summary>What the game's summon event waits for, once started for <paramref name="spot"/>.</summary>
    internal static IEnumerable<EmevdInstruction> SummonConditions(SummonSpot spot) =>
    [
        EventCode.IfOwnsGoods(GameIds.SummonGroup, GameIds.OldHunterBell),
        EventCode.IfFlag(GameIds.SummonGroup, false, spot.SummonedFlag),
        EventCode.IfFlag(GameIds.SummonGroup, false, spot.DismissedFlag),
        EventCode.IfFlag(GameIds.SummonGroup, true, spot.MarkFlag),
        EventCode.IfFlag(GameIds.SummonGroup, false, spot.BossDefeatedFlag),
        EventCode.IfActionButtonInArea(GameIds.SummonGroup, spot.ActionButton, spot.Npc),
    ];

    /// <summary>The conditions an event registers in <paramref name="group"/>: the group is their first argument byte.</summary>
    internal static IEnumerable<EmevdInstruction> Registered(IEnumerable<EmevdInstruction> instructions, sbyte group) =>
        instructions.Where(i => i.Bank is >= 0 and < 1000 && i.Arguments.Length > 0 && unchecked((sbyte)i.Arguments.Span[0]) == group);

    /// <summary>
    /// The instructions of <paramref name="started"/> once its parameters copied <paramref name="arguments"/> into them;
    /// <see langword="null"/> when a parameter reaches outside of them.
    /// </summary>
    internal static IReadOnlyList<EmevdInstruction>? Started(EmevdEvent started, ReadOnlySpan<byte> arguments)
    {
        var bodies = started.Instructions.Select(i => i.Arguments.ToArray()).ToList();
        foreach (var parameter in started.Parameters)
        {
            if (parameter.InstructionIndex < 0 || parameter.InstructionIndex >= bodies.Count || parameter.ByteCount < 0 ||
                parameter.SourceStartByte < 0 || parameter.SourceStartByte + parameter.ByteCount > arguments.Length)
            {
                return null;
            }

            var body = bodies[(int)parameter.InstructionIndex];
            if (parameter.TargetStartByte < 0 || parameter.TargetStartByte + parameter.ByteCount > body.Length)
            {
                return null;
            }

            arguments.Slice((int)parameter.SourceStartByte, parameter.ByteCount).CopyTo(body.AsSpan((int)parameter.TargetStartByte));
        }

        return [.. started.Instructions.Select((instruction, index) => instruction with { Arguments = bodies[index] })];
    }
}
