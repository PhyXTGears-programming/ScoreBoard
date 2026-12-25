using Godot;
using MissionToMarsCommon;
using System;

namespace ScoreBroad;

public partial class TeamIntroduction : Control {

    // nodes

    private Theme teamMercuryTheme;
    private Theme teamVenusTheme;
    private Theme teamJupiterTheme;
    private Theme teamSaturnTheme;

    private Panel side1Panel;
    private Panel side2Panel;

    private Label team1NameLabel;
    private Label team2NameLabel;

    private AnimationPlayer anim;
    private Control animRoot;

    // godot functions

    public override void _Ready() {
        teamMercuryTheme = ResourceLoader.Load<Theme>("res://assets/team_mercury_theme.tres");
        teamVenusTheme = ResourceLoader.Load<Theme>("res://assets/team_venus_theme.tres");
        teamJupiterTheme = ResourceLoader.Load<Theme>("res://assets/team_jupiter_theme.tres");
        teamSaturnTheme = ResourceLoader.Load<Theme>("res://assets/team_saturn_theme.tres");

        side1Panel = GetNode<Panel>("%side1");
        side2Panel = GetNode<Panel>("%side2");
        
        team1NameLabel = GetNode<Control>("%side1Info").GetNode<Label>("name");
        team2NameLabel = GetNode<Control>("%side2Info").GetNode<Label>("name");

        anim = GetNode<AnimationPlayer>("anim");
        animRoot = GetNode<Control>("animRoot");

        GetViewport().SizeChanged += updateLayout;
        updateLayout();
    }
    

    // api

    public void reset() {
        if (!IsInsideTree()) { return; }

        anim.Play("RESET");
    }

    public void play(AllTeams team1Playing, AllTeams team2Playing) {
        if (!IsInsideTree()) { return; }

        side1Panel.Theme = getThemeForTeam(team1Playing);
        side2Panel.Theme = getThemeForTeam(team2Playing);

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

    private Theme getThemeForTeam(AllTeams pTeam) {
        Theme teamTheme = null;

        switch (pTeam) {
            case AllTeams.MERCURY:
                teamTheme = teamMercuryTheme;
                break;
    
            case AllTeams.VENUS:
                teamTheme = teamVenusTheme;
                break;
    
            case AllTeams.JUPITER:
                teamTheme = teamJupiterTheme;
                break;
    
            case AllTeams.SATURN:
                teamTheme = teamSaturnTheme;
                break;
        }

        if (teamTheme == null) {
            Debugger.printError($"No team theme loaded for {pTeam.ToString()}");
            return null;
        }

        return teamTheme;
    }

    private void updateLayout() {
        Vector2 viewportSize = GetViewportRect().Size;
        Vector2 referenceSize = new Vector2(1152, 648);

        float scale = Mathf.Min(
            viewportSize.X / referenceSize.X,
            viewportSize.Y / referenceSize.Y
        );

        Vector2 scaledSize = referenceSize * scale;

        animRoot.SetAnchorsPreset(LayoutPreset.TopLeft);
        animRoot.PivotOffset = Vector2.Zero;
        animRoot.Position = (viewportSize - scaledSize) / 2;
        animRoot.Size = referenceSize;
        animRoot.Scale = Vector2.One * scale;
    }
}
