using System.Buffers.Binary;
using Bloodborne.Formats;

namespace UnrestrictedSummon.Events;

/// <summary>
/// The event instructions the mod writes or checks, numbered as in the game's <c>event/common.emedf.dcx</c>. Each layout
/// is copied from an instruction of the game, cited on its method (<c>EventCodeTests</c> holds the game's bytes):
/// arguments are aligned to their size and the whole is padded to 4 bytes.
/// </summary>
internal static class EventCode
{
    /// <summary>The player's entity.</summary>
    public const int Player = 10000;

    /// <summary>Item type of goods for the item instructions.</summary>
    public const byte Goods = 3;

    /// <summary>The condition group an event waits on.</summary>
    public const sbyte Main = 0;

    /// <summary>Instructions that end an event: nothing may follow one in a line appended to event 0.</summary>
    public static readonly IReadOnlySet<(int Bank, int Id)> Ends = new HashSet<(int, int)>
    {
        (1000, 2), (1000, 4), (1000, 6), (1000, 8), (1003, 2), (1003, 4), (1003, 6), (1003, 8), (1003, 10), (1003, 13),
        (1003, 16), (1005, 2),
    };

    /// <summary>
    /// 2000:0 — starts <paramref name="eventId"/> in <paramref name="slot"/> with <paramref name="arguments"/>, which its
    /// parameters copy into its instructions. An event without parameters gets one 0 (m27 event 0 starts 12700909 so).
    /// </summary>
    public static EmevdInstruction Start(int slot, long eventId, params int[] arguments) =>
        new(2000, 0, Args.Of(w =>
        {
            w.Int(slot).Int(checked((int)eventId));
            foreach (var argument in arguments)
            {
                w.Int(argument);
            }
        }));

    /// <summary>0:0 — registers in <paramref name="group"/>: <paramref name="target"/> is in <paramref name="state"/> (m27 event 12704401).</summary>
    public static EmevdInstruction IfGroup(sbyte group, bool state, sbyte target) =>
        new(0, 0, Args.Of(w => w.Byte(group).Byte(state ? 1 : 0).Byte(target)));

    /// <summary>
    /// 3:0 — registers in <paramref name="group"/>: <paramref name="flag"/> is in <paramref name="state"/> (m27 event
    /// 12704401). A negative group is an OR group.
    /// </summary>
    public static EmevdInstruction IfFlag(sbyte group, bool state, int flag) =>
        new(3, 0, Args.Of(w => w.Byte(group).Byte(state ? 1 : 0).Byte(0).Int(flag)));

    /// <summary>3:4 — registers in <paramref name="group"/>: the player owns goods <paramref name="item"/> (m27 event 12704401).</summary>
    public static EmevdInstruction IfOwnsGoods(sbyte group, int item) =>
        new(3, 4, Args.Of(w => w.Byte(group).Byte(Goods).Int(item).Byte(1)));

    /// <summary>3:6 — registers in <paramref name="group"/>: the game's multiplayer state is <paramref name="state"/> (m27 event 12704401).</summary>
    public static EmevdInstruction IfMultiplayerState(sbyte group, byte state) =>
        new(3, 6, Args.Of(w => w.Byte(group).Byte(state)));

    /// <summary>
    /// 3:24 — registers in <paramref name="group"/>: the player uses the prompt <paramref name="actionButton"/>
    /// (ActionButtonParam) in its area around <paramref name="entity"/> (m27 event 12704410, slot 1).
    /// </summary>
    public static EmevdInstruction IfActionButtonInArea(sbyte group, int actionButton, int entity) =>
        new(3, 24, Args.Of(w => w.Byte(group).Int(actionButton).Int(entity)));

    /// <summary>1000:4 — ends the event and starts it over (m27 event 12704401).</summary>
    public static EmevdInstruction Restart() => new(1000, 4, Args.Of(w => w.Byte(1)));

    /// <summary>1001:0 — waits <paramref name="seconds"/> seconds (m27 event 12704410, after the summon).</summary>
    public static EmevdInstruction WaitSeconds(float seconds) => new(1001, 0, Args.Of(w => w.Float(seconds)));

    /// <summary>1001:1 — waits <paramref name="frames"/> frames (common event 9350).</summary>
    public static EmevdInstruction WaitFrames(int frames) => new(1001, 1, Args.Of(w => w.Int(frames)));

    /// <summary>
    /// 1003:1 — skips the next <paramref name="count"/> instructions when <paramref name="flag"/> is in
    /// <paramref name="state"/> (m27 event 12704410, slot 1: skips 3 while Madaras is dismissed).
    /// </summary>
    public static EmevdInstruction SkipIfFlag(byte count, bool state, int flag) =>
        new(1003, 1, Args.Of(w => w.Byte(count).Byte(state ? 1 : 0).Byte(0).Int(flag)));

    /// <summary>1003:101 — jumps to label <paramref name="label"/> when <paramref name="flag"/> is in <paramref name="state"/> (m27 event 12704401).</summary>
    public static EmevdInstruction GotoIfFlag(byte label, bool state, int flag) =>
        new(1003, 101, Args.Of(w => w.Byte(label).Byte(state ? 1 : 0).Byte(0).Int(flag)));

    /// <summary>1014:<paramref name="label"/> — a label, the target of a jump (m27 event 12704401).</summary>
    public static EmevdInstruction Label(int label) => new(1014, label);

    /// <summary>2003:2 — sets one flag (m27 event 12704401).</summary>
    public static EmevdInstruction SetFlag(int flag, bool state) => new(2003, 2, Args.Of(w => w.Int(flag).Byte(state ? 1 : 0)));

    /// <summary>
    /// 2003:8 with state 0 — stops the event <paramref name="eventId"/> running in <paramref name="slot"/>, as the game
    /// stops a rival event once one of the two fired (m22 event 12205000 stops 12205001). The game guards against its
    /// return on the next map load: a stop is not saved.
    /// </summary>
    public static EmevdInstruction StopEvent(long eventId, int slot) =>
        new(2003, 8, Args.Of(w => w.Int(checked((int)eventId)).Int(slot).Byte(0)));

    /// <summary>
    /// 2003:51 — summons the NPC <paramref name="npc"/> as a phantom of <paramref name="summonType"/> at
    /// <paramref name="point"/>, the engine then keeping <paramref name="summonedFlag"/> and <paramref name="dismissedFlag"/>
    /// (m27 event 12704410, slot 1).
    /// </summary>
    public static EmevdInstruction SummonNpc(int summonType, int npc, int point, int summonedFlag, int dismissedFlag) =>
        new(2003, 51, Args.Of(w => w.Int(summonType).Int(npc).Int(point).Int(summonedFlag).Int(dismissedFlag)));

    /// <summary>2006:2 — shows the effect a map places at <paramref name="entity"/> (m27 event 12704401).</summary>
    public static EmevdInstruction ShowMapSfx(int entity) => new(2006, 2, Args.Of(w => w.Int(entity)));

    /// <summary>2006:1 — removes the effect a map places at <paramref name="entity"/>, its root only as the game does (m27 event 12704401).</summary>
    public static EmevdInstruction HideMapSfx(int entity) => new(2006, 1, Args.Of(w => w.Int(entity).Byte(1)));

    /// <summary>Little-endian argument bytes, each aligned to its own size, the whole padded to 4 bytes.</summary>
    private sealed class Args
    {
        private readonly List<byte> _bytes = [];

        public static byte[] Of(Action<Args> write)
        {
            var args = new Args();
            write(args);
            args.Align(4);
            return [.. args._bytes];
        }

        public Args Byte(int value)
        {
            ArgumentOutOfRangeException.ThrowIfLessThan(value, sbyte.MinValue);
            ArgumentOutOfRangeException.ThrowIfGreaterThan(value, byte.MaxValue);
            _bytes.Add(unchecked((byte)value));
            return this;
        }

        public Args Int(int value)
        {
            Align(4);
            Span<byte> buffer = stackalloc byte[4];
            BinaryPrimitives.WriteInt32LittleEndian(buffer, value);
            _bytes.AddRange(buffer);
            return this;
        }

        public Args Float(float value) => Int(BitConverter.SingleToInt32Bits(value));

        private void Align(int size)
        {
            while (_bytes.Count % size != 0)
            {
                _bytes.Add(0);
            }
        }
    }
}
