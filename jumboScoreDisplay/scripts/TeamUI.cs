using Godot;
using MissionToMarsCommon;
using System;

namespace ScoreBroad;

[GlobalClass] [Tool] public partial class TeamUI : PanelContainer {

    // exports


    // controls wether main content is display on the right or left mostly
    [Export] public TeamSide side {
        get;

        set {
            field = value;
            updateSide();
        }

    } = TeamSide.TEAM_1;

    [Export] public int score {
        get;

        set {
            field = value;
            updateScore();
        }
    }

    [Export] public string timerElapsedTimeExportedString {
        get => timeString;

        set {}
    }

    // vars

    public TimeSpan time => timer.Elapsed + netTimerOffset;
    public TimeSpan netTimerOffset = TimeSpan.Zero;
    public string timeString => $"{time.Minutes:D2}:{time.Seconds:D2}";

    // NOTE: Do not use timer.Elapsed as it does not include an offset for the network use timerElapsedTime instead
    private readonly System.Diagnostics.Stopwatch timer = new System.Diagnostics.Stopwatch();

    // nodes
    
    private HBoxContainer mainContent;

    private Label teamNameLabel;
    private Label scoreLabel;
    private Label timerLabel;

    private AnimationPlayer timerAnimations;

    
    // godot functions
    
    public override void _Ready() {

        mainContent = GetNode<HBoxContainer>("%content");

        teamNameLabel = GetNode<Label>("%teamName");
        scoreLabel = GetNode<Label>("%score");
        timerLabel = GetNode<Label>("%timerDisplay");

        timerAnimations = GetNode<Control>("%timerWrapper").GetNode<AnimationPlayer>("timerIcon/anim");

        updateName();
        updateSide();
        updateScore();
    }

    public override void _Notification(int what) {
        if (what == NotificationThemeChanged) {
            updateName();
        }
    }

    public override void _Process(double delta) {
        timerLabel.Text = timeString;
    }

    // api

    public void startTimer() {
        bool wasRunning = timer.IsRunning;
        timer.Restart();
        if (!wasRunning && IsInstanceValid(timerAnimations)) { timerAnimations.Play("timerStart"); }
    }

    public void stopTimer() {
        bool wasRunning = timer.IsRunning;
        timer.Stop();
        if (wasRunning && IsInstanceValid(timerAnimations)) { timerAnimations.Play("timerStop"); }
    }

    // functions

    private void updateName() {
        if (!IsInstanceValid(teamNameLabel)) { return; }

        AllTeams team = (AllTeams) GetThemeConstant("team_id", "TeamUI");

        if (team == AllTeams.MERCURY) {
            teamNameLabel.Text = "MERCURY";
        }
        else if (team == AllTeams.VENUS) {
            teamNameLabel.Text = "VENUS";
        }
        else if (team == AllTeams.JUPITER) {
            teamNameLabel.Text = "JUPITER";
        }
        else if (team == AllTeams.SATURN) {
            teamNameLabel.Text = "SATURN";
        }
        else {
            teamNameLabel.Text = "NAME";
        }
    }

    private void updateSide() {
        if (!IsInstanceValid(mainContent)) { return; }

        if (side != TeamSide.TEAM_1) {
            mainContent.LayoutDirection = LayoutDirectionEnum.Rtl;
        }
        else {
            mainContent.LayoutDirection = LayoutDirectionEnum.Ltr;
        }
    }

    private void updateScore() {
        if (!IsInstanceValid(scoreLabel)) { return; }

        scoreLabel.Text = score.ToString();
    }

    // HACK: This is a UI class that supports some networking operations
    // With public api for offsetting timer

    // networking

    private System.Diagnostics.Stopwatch _netSyncTimer = new();

    public void netStartOffsetTimer() {
        netTimerOffset = TimeSpan.Zero;
        _netSyncTimer.Restart();
    }

    public void netStopOffsetTimer(TimeSpan pTimeAtSent) {
        _netSyncTimer.Stop();
        TimeSpan delay = _netSyncTimer.Elapsed;
        netTimerOffset = pTimeAtSent + delay / 2 - timer.Elapsed;
    }
}
