
using System;
using System.Runtime.InteropServices;

namespace MissionToMarsCommon;

[StructLayout(LayoutKind.Sequential, Pack = 1)]
public record struct TeamInfo(
    AllTeams team1Playing,
    AllTeams team2Playing
) : INetworkable {

    public static byte __networkableId { get; set; }

    public readonly static TeamInfo NO_MATCH_PLAYING = new TeamInfo(AllTeams.MERCURY, AllTeams.MERCURY);
    
    // functions

    public ReadOnlySpan<byte> asBytes() => MemoryMarshal.AsBytes(MemoryMarshal.CreateReadOnlySpan(ref this, 1));
    
}