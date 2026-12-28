using Godot;
using MissionToMarsCommon;
using System;

namespace ScoreBroad;

[Tool] [GlobalClass] public partial class TeamWinnerBanner : Panel {

    // exports

    [Export] public Control follow;

    // nodes

    private Label textLabel;

    // godot functions

    public override void _Ready() {
        textLabel = GetNode<Label>("text");
    }

    public override void _Process(double delta) {
        if (!IsInstanceValid(follow) || follow.IsQueuedForDeletion()) { return; }

        Position = new Vector2(-follow.Position.X - 1152.0f, Position.Y);
    }

    public override void _Notification(int what) {
        if (what == NotificationThemeChanged) {
            updateText();
        }
    }

    // function

    private void updateText() {
        if (!IsInstanceValid(textLabel)) { return; }

        AllTeams team = (AllTeams) GetThemeConstant("team_id", "TeamUI");

        textLabel.Text = team.GetWinningBanner();
    }
}
