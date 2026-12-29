
using System;
using System.Runtime.InteropServices;

namespace MissionToMarsCommon;

[StructLayout(LayoutKind.Sequential, Pack = 1)]
public record struct MatchWinnerInfo(
    MatchWinner winner
) : INetworkable {

    public static byte __networkableId { get; set; }
    
    // functions

    public ReadOnlySpan<byte> asBytes() => MemoryMarshal.AsBytes(MemoryMarshal.CreateReadOnlySpan(ref this, 1));
    
}

public enum MatchWinner {
    TEAM_1 = 1,
    TEAM_2 = 2,
    TIE = 3
}