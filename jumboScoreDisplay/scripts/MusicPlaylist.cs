using Godot;
using System;

namespace ScoreBroad;

[GlobalClass] public partial class MusicPlaylist : Resource {
    [Export] public Godot.Collections.Array<AudioStream> tracks = new();
}

