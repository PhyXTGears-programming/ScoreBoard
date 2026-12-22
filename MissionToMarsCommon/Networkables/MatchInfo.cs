
using System;
using System.Runtime.InteropServices;

namespace MissionToMarsCommon;

[StructLayout(LayoutKind.Sequential, Pack = 1)]
public record struct MatchInfo(
    bool isMatchActive,
    bool wasMatchInterrupted
) : INetworkable {

    public static byte __networkableId { get; set; }

    public static readonly MatchInfo NO_MATCH_PLAYING = new MatchInfo(false, wasMatchInterrupted:false);
    
    // functions

    public ReadOnlySpan<byte> asBytes() => MemoryMarshal.AsBytes(MemoryMarshal.CreateReadOnlySpan(ref this, 1));
    
}