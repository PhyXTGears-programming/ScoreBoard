using Godot;
using MissionToMarsCommon;
using System;

namespace ScoreBroad;

[Tool] public partial class MatchWinnerAnimation : Control {

    // nodes

    private AnimationPlayer anim;
    private Control animRoot;

    private MatchWinnerInfoUI team1;
    private MatchWinnerInfoUI team2;

    private VideoStreamPlayer video1;
    private VideoStreamPlayer video2;

    // godot functions

    public override void _Ready() {
        team1 = GetNode<MatchWinnerInfoUI>("%team1");
        team2 = GetNode<MatchWinnerInfoUI>("%team2");

        video1 = GetNode<VideoStreamPlayer>("%video1");
        video2 = GetNode<VideoStreamPlayer>("%video2");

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

    public void play(
        AllTeams pTeam1Playing,
        AllTeams pTeam2Playing,
        MatchWinner pWinner
    ) {
        if (!IsInsideTree()) { return; }

        team1.Theme = TeamUtil.getThemeForTeam(pTeam1Playing);
        team2.Theme = TeamUtil.getThemeForTeam(pTeam2Playing);

        team1.matchWinner = pWinner;
        team2.matchWinner = pWinner;

        video1.Paused = false;
        video2.Paused = false;

        video1.Volume = 1.0f;
        video2.Volume = 1.0f;

        switch (pWinner) {
            case MatchWinner.TEAM_1:
                video1.Stream = TeamUtil.getVideoForTeam(pTeam1Playing);
                video1.Play();
                video1.GetParent<Control>().Visible = true;

                video2.Stream = null;
                video2.Stop();
                video2.GetParent<Control>().Visible = false;

                animRoot.Theme = TeamUtil.getThemeForTeam(pTeam1Playing);
                animRoot.Visible = true;

                break;
            
            case MatchWinner.TEAM_2:
                video2.Stream = TeamUtil.getVideoForTeam(pTeam2Playing);
                video2.Play();
                video2.GetParent<Control>().Visible = true;

                video1.Stream = null;
                video1.Stop();
                video1.GetParent<Control>().Visible = false;
                
                animRoot.Theme = TeamUtil.getThemeForTeam(pTeam2Playing);
                animRoot.Visible = true;

                break;
            
            case MatchWinner.TIE:
                video1.Stream = TeamUtil.getVideoForTeam(pTeam1Playing);
                video1.Play();
                video1.GetParent<Control>().Visible = true;

                video2.Stream = TeamUtil.getVideoForTeam(pTeam2Playing);
                video2.Play();
                video2.GetParent<Control>().Visible = true;

                // Mute one video so sounds don't overlap
                video2.Volume = 0.0f;

                // No banners
                animRoot.Theme = null;
                animRoot.Visible = false;

                break;
        }

        anim.Play("start");
    }

    public void pause() {
        if (!IsInsideTree()) { return; }

        video1.Paused = true;
        video2.Paused = true;

        anim.Pause();
    }

    public void stop() {
        if (!IsInsideTree()) { return; }

        video1.Stream = null;
        video1.Stop();
        video1.GetParent<Control>().Visible = false;

        video2.Stream = null;
        video2.Stop();
        video2.GetParent<Control>().Visible = false;

        anim.Stop();
    }

    // functions

    private void updateLayout() {
        if (Engine.IsEditorHint()) { return; }
        
        Vector2 viewportSize = GetViewportRect().Size;
        Vector2 referenceSize = new Vector2(1152, 648);

        Vector2 scale = viewportSize / referenceSize;

        animRoot.SetAnchorsAndOffsetsPreset(LayoutPreset.TopLeft);
        animRoot.PivotOffset = Vector2.Zero;

        animRoot.OffsetLeft = 0;
        animRoot.OffsetTop = 0;
        animRoot.OffsetRight = referenceSize.X;
        animRoot.OffsetBottom = referenceSize.Y;

        animRoot.Scale = scale;
    }
}
