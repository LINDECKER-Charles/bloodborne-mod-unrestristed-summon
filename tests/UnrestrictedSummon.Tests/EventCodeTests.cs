using Bloodborne.Formats;
using UnrestrictedSummon.Events;

namespace UnrestrictedSummon.Tests;

/// <summary>
/// Each encoder reproduces an instruction of the game, cited by file and event (arguments in hexadecimal, as the game
/// runs them: a parameterised event once its start line copied its arguments in).
/// </summary>
public sealed class EventCodeTests
{
    public static TheoryData<string, string, string> GameInstructions => new()
    {
        { "m27 0: start 12700909", Hex(EventCode.Start(0, 12700909, 0)), "00000000edccc10000000000" },
        {
            "m27 0: start the mark event", Hex(EventCode.Start(0, 12704401, 12704441, 2703911, 12704421, 12704431, 12701800, 6001)),
            "0000000091dac100b9dac10027422900a5dac100afdac10068d0c10071170000"
        },
        { "m27 12704401: main waits on group 1", Hex(EventCode.IfGroup(EventCode.Main, true, 1)), "00010100" },
        { "m27 12704401: group 1 needs OR group -1", Hex(EventCode.IfGroup(1, true, -1)), "0101ff00" },
        { "m27 12704401: group 3 needs group 2 off", Hex(EventCode.IfGroup(3, false, 2)), "03000200" },
        { "m27 12704410: main waits on group 2", Hex(EventCode.IfGroup(EventCode.Main, true, 2)), "00010200" },
        { "m27 12704401: not the League's master", Hex(EventCode.IfFlag(1, false, 6813)), "010000009d1a0000" },
        { "m34 13404403: the League's master", Hex(EventCode.IfFlag(1, true, 6813)), "010100009d1a0000" },
        { "m27 12704401: OR group, flag off", Hex(EventCode.IfFlag(-1, false, 6001)), "ff00000071170000" },
        { "m27 12704410: the mark is on", Hex(EventCode.IfFlag(2, true, 12704441)), "02010000b9dac100" },
        { "m27 12704401: owns the Old Hunter Bell", Hex(EventCode.IfOwnsGoods(1, 4312)), "01030000d810000001000000" },
        { "m27 12704410: owns the Old Hunter Bell", Hex(EventCode.IfOwnsGoods(2, 4312)), "02030000d810000001000000" },
        { "m27 12704401: multiplayer state", Hex(EventCode.IfMultiplayerState(3, 0)), "03000000" },
        { "m27 12704410: the bell rung at Madaras", Hex(EventCode.IfActionButtonInArea(2, 10565, 2700921)), "020000004529000079362900" },
        { "m27 12704401: start over", Hex(EventCode.Restart()), "01000000" },
        { "m27 12704401: jump while the mark is on", Hex(EventCode.GotoIfFlag(0, true, 12704441)), "00010000b9dac100" },
        { "m27 12704401: mark on", Hex(EventCode.SetFlag(12704441, true)), "b9dac10001000000" },
        { "m27 12704401: mark off", Hex(EventCode.SetFlag(12704441, false)), "b9dac10000000000" },
        { "m27 12704401: show the mark", Hex(EventCode.ShowMapSfx(2703911)), "27422900" },
        { "m27 12704401: hide the mark", Hex(EventCode.HideMapSfx(2703911)), "2742290001000000" },
        { "m27 12704401: label 0", Hex(EventCode.Label(0)), "" },
        { "m22 12205000: stops 12205001", Hex(EventCode.StopEvent(12205001, 0)), "c93bba000000000000000000" },
        {
            "m27 12704410: summons Madaras", Hex(EventCode.SummonNpc(5, 2700921, 2702913, 12704421, 12704431)),
            "0500000079362900413e2900a5dac100afdac100"
        },
        { "common 9350: wait 10 frames", Hex(EventCode.WaitFrames(10)), "0a000000" },
        { "m27 12704410: wait 5 s after the summon", Hex(EventCode.WaitSeconds(5f)), "0000a040" },
        { "m27 12704410: skip 3 while Madaras is dismissed", Hex(EventCode.SkipIfFlag(3, true, 12704431)), "03010000afdac100" },
        { "m27 12704410: skip 1 while Henryk is summoned", Hex(EventCode.SkipIfFlag(1, true, 12704420)), "01010000a4dac100" },
    };

    [Theory]
    [MemberData(nameof(GameInstructions))]
    public void An_instruction_is_encoded_as_the_game_writes_it(string source, string actual, string expected)
    {
        Assert.False(string.IsNullOrEmpty(source));
        Assert.Equal(expected, actual);
    }

    [Fact]
    public void Instructions_carry_the_emedf_bank_and_id()
    {
        Assert.Equal((2000, 0), BankId(EventCode.Start(0, 1, 0)));
        Assert.Equal((0, 0), BankId(EventCode.IfGroup(0, true, 1)));
        Assert.Equal((3, 0), BankId(EventCode.IfFlag(1, true, 1)));
        Assert.Equal((3, 4), BankId(EventCode.IfOwnsGoods(1, 1)));
        Assert.Equal((3, 6), BankId(EventCode.IfMultiplayerState(1, 0)));
        Assert.Equal((3, 24), BankId(EventCode.IfActionButtonInArea(1, 1, 1)));
        Assert.Equal((1000, 4), BankId(EventCode.Restart()));
        Assert.Equal((1001, 0), BankId(EventCode.WaitSeconds(1f)));
        Assert.Equal((1001, 1), BankId(EventCode.WaitFrames(1)));
        Assert.Equal((1003, 1), BankId(EventCode.SkipIfFlag(1, true, 1)));
        Assert.Equal((1003, 101), BankId(EventCode.GotoIfFlag(0, true, 1)));
        Assert.Equal((1014, 3), BankId(EventCode.Label(3)));
        Assert.Equal((2003, 2), BankId(EventCode.SetFlag(1, true)));
        Assert.Equal((2003, 8), BankId(EventCode.StopEvent(1, 0)));
        Assert.Equal((2003, 51), BankId(EventCode.SummonNpc(0, 1, 1, 1, 1)));
        Assert.Equal((2006, 1), BankId(EventCode.HideMapSfx(1)));
        Assert.Equal((2006, 2), BankId(EventCode.ShowMapSfx(1)));
    }

    private static (int, int) BankId(EmevdInstruction instruction) => (instruction.Bank, instruction.Id);

    private static string Hex(EmevdInstruction instruction) => Convert.ToHexStringLower(instruction.Arguments.Span);
}
