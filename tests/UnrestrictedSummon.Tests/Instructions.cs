using Bloodborne.Formats;

namespace UnrestrictedSummon.Tests;

/// <summary>Reading helpers over event instructions, for assertions.</summary>
internal static class Instructions
{
    public static readonly IEqualityComparer<EmevdInstruction> Same =
        EqualityComparer<EmevdInstruction>.Create((a, b) => a is not null && b is not null && a.SameAs(b), i => HashCode.Combine(i.Bank, i.Id));

    /// <summary>The conditions an event registers in <paramref name="group"/>: the group is their first argument byte.</summary>
    public static IEnumerable<EmevdInstruction> Registered(IEnumerable<EmevdInstruction> instructions, sbyte group) =>
        instructions.Where(i => i.Bank is >= 0 and < 1000 && i.Arguments.Length > 0 && unchecked((sbyte)i.Arguments.Span[0]) == group);

    /// <summary>The instruction as registered in group 0, to compare conditions across groups.</summary>
    public static EmevdInstruction Ungrouped(EmevdInstruction instruction)
    {
        var arguments = instruction.Arguments.ToArray();
        arguments[0] = 0;
        return instruction with { Arguments = arguments };
    }

    /// <summary>The instructions that change the game: actions (bank 2000 and above), the start of other events aside.</summary>
    public static IEnumerable<EmevdInstruction> Writes(IEnumerable<EmevdInstruction> instructions) =>
        instructions.Where(i => i.Bank >= 2000);

    public static void AssertSameEvent(EmevdEvent expected, EmevdEvent actual)
    {
        Assert.Equal(expected.Id, actual.Id);
        Assert.Equal(expected.RestBehavior, actual.RestBehavior);
        Assert.Empty(actual.Parameters);
        Assert.Equal(expected.Instructions.Count, actual.Instructions.Count);
        Assert.All(expected.Instructions.Zip(actual.Instructions), pair => Assert.True(pair.First.SameAs(pair.Second), pair.Second.ToString()));
    }
}
