using Godot;
using MissionToMarsCommon;
using System;

namespace ScoreBroad;

public partial class TeamIntroduction : Control {

    // nodes

    private Panel side1Panel;
    private Panel side2Panel;

    private Label team1NameLabel;
    private Label team2NameLabel;

    private AnimationPlayer anim;
    private Control animRoot;

    // godot functions

    public override void _Ready() {

        side1Panel = GetNode<Panel>("%side1");
        side2Panel = GetNode<Panel>("%side2");
        
        team1NameLabel = GetNode<Control>("%side1Info").GetNode<Label>("name");
        team2NameLabel = GetNode<Control>("%side2Info").GetNode<Label>("name");

        anim = GetNode<AnimationPlayer>("anim");
        animRoot = GetNode<Control>("animRoot");

        GetViewport().SizeChanged += updateLayout;
        updateLayout();
    }

    public override void _ExitTree() {
        GetViewport().SizeChanged -= updateLayout;
    }

    // api

    public void reset() {
        if (!IsInsideTree()) { return; }

        anim.Play("RESET");
    }

    public void play(AllTeams team1Playing, AllTeams team2Playing) {
        if (!IsInsideTree()) { return; }

        side1Panel.Theme = TeamUtil.getThemeForTeam(team1Playing);
        side2Panel.Theme = TeamUtil.getThemeForTeam(team2Playing);

        team1NameLabel.Text = team1Playing.ToString();
        team2NameLabel.Text = team2Playing.ToString();

        anim.Play("intro");
    }

    public void pause() {
        if (!IsInsideTree()) { return; }

        anim.Pause();
    }

    public void stop() {
        if (!IsInsideTree()) { return; }

        anim.Stop();
    }

    // functions

    private void updateLayout() {
        Vector2 viewportSize = GetViewportRect().Size;
        Vector2 referenceSize = new Vector2(1152, 648);

        float scale = Mathf.Min(
            viewportSize.X / referenceSize.X,
            viewportSize.Y / referenceSize.Y
        );

        Vector2 scaledSize = referenceSize * scale;
        Vector2 position = (viewportSize - scaledSize) / 2;

        animRoot.SetAnchorsAndOffsetsPreset(LayoutPreset.TopLeft);
        animRoot.PivotOffset = Vector2.Zero;

        animRoot.OffsetLeft = position.X;
        animRoot.OffsetTop = position.Y;
        animRoot.OffsetRight = position.X + referenceSize.X;
        animRoot.OffsetBottom = position.Y + referenceSize.Y;

        animRoot.Scale = Vector2.One * scale;
    }
}
