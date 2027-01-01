using Godot;
using MissionToMarsCommon;
using System;

namespace ScoreBroad;

public partial class MusicPlaylistPlayer : AudioStreamPlayer {
    // exports

    [Export] public MusicPlaylist playlist = null;

    [Export] public int currentTrack {
        get;

        set {
            field = value % playlist.tracks.Count;
            updateTrack();
            playTrack();
        }
    }

    // godot functions

    public override void _Ready() {
        updateTrack();

        if (Autoplay) {
            playTrack();
        }

        Finished += () => currentTrack++;;
    }

    // functions
    
    private void updateTrack() {
        if (playlist == null) { return; }

        Stream = playlist.tracks[currentTrack];
    }

    private void playTrack() {
        Debugger.print($"Now playing: '{Stream.ResourcePath.GetFile()}' (Index: {currentTrack})...");
        Play();
    }
}
