using Godot;
using System;

namespace ScoreBroad;

[Tool] public partial class TeamIntroSide2Follow : VBoxContainer {

    [Export] public Control follow;


    public override void _Process(double delta) {
        if (!IsInstanceValid(follow) || follow.IsQueuedForDeletion()) { return; }

        Position = new Vector2(Position.X, 294.0f + (294.0f - follow.Position.Y));
    }

}
