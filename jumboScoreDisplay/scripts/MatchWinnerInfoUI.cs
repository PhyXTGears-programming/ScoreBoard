using Godot;
using MissionToMarsCommon;
using ScoreBroad;
using System;

namespace ScoreBroad;

[Tool] [GlobalClass] public partial class MatchWinnerInfoUI : Control {

    // exports

    [Export] public TeamSide side {
        get;

        set {
            field = value;
            updateSide();
        }

    } = TeamSide.TEAM_1;

    [Export] public MatchWinner matchWinner {
        get;

        set {
            field = value;
            updateWinnerInfo();
        }

    } = MatchWinner.TEAM_1;

    // vars

    public bool didWinMatch =>
        (side == TeamSide.TEAM_1 && matchWinner == MatchWinner.TEAM_1) || (side == TeamSide.TEAM_2 && matchWinner == MatchWinner.TEAM_2);
    
    public bool didLoseMatch =>
        ((side == TeamSide.TEAM_1 && matchWinner != MatchWinner.TEAM_1) || (side == TeamSide.TEAM_2 && matchWinner != MatchWinner.TEAM_2)) && !didTieMatch;

    public bool didTieMatch =>
        matchWinner == MatchWinner.TIE;

    // banner

    private static readonly StyleBox bannerWinStyleBox = new StyleBoxFlat {BgColor = new Color("#ff8400") };
    private static readonly StyleBox bannerLoseStyleBox = new StyleBoxFlat {BgColor = new Color("#313131") };
    private static readonly StyleBox bannerTieStyleBox = new StyleBoxFlat {BgColor = new Color("#313131") };

    private static readonly Texture2D bannerWinIcon = ResourceLoader.Load<Texture2D>("res://assets/icons/winner_icon.svg");
    private static readonly Texture2D bannerLoserIcon = ResourceLoader.Load<Texture2D>("res://assets/icons/loser_icon.svg");
    private static readonly Texture2D bannerTieIcon = ResourceLoader.Load<Texture2D>("res://assets/icons/draw_icon.svg");

    // nodes

    private TeamUI teamUI;
    private Label winningQuoteLabel;
    private PanelContainer winningQuoteContainer;
    private TextureRect bannerTextureRect;
    private Label bannerText;
    private PanelContainer bannerPanel;

    // godot functions

    public override void _Ready() {
        winningQuoteLabel = GetNode<Label>("%winningQuote");
        winningQuoteContainer = GetNode<PanelContainer>("%winningQuotePanel");
        teamUI = GetNode<TeamUI>("%team");

        bannerTextureRect = GetNode<TextureRect>("%bannerIcon");
        bannerText = GetNode<Label>("%bannerText");
        bannerPanel = GetNode<PanelContainer>("%banner");

        updateQuote();
        updateSide();
        updateWinnerInfo();
    }

    public override void _Notification(int what) {
        if (what == NotificationThemeChanged) {
            updateQuote();
        }
    }

    // functions

    private void updateQuote() {
        if (!IsInstanceValid(winningQuoteLabel)) { return; }

        if (!didWinMatch) {
            winningQuoteLabel.Text = "";
            winningQuoteContainer.Visible = false;

            return;
        }

        AllTeams team = (AllTeams) GetThemeConstant("team_id", "TeamUI");
        
        winningQuoteLabel.Text = team.GetWinningQuote();
        winningQuoteContainer.Visible = true;
    }

    private void updateSide() {
        if (!IsInstanceValid(teamUI)) { return; }

        teamUI.side = side;
    }

    private void updateWinnerInfo() {
        if (!IsInstanceValid(bannerTextureRect) || !IsInstanceValid(bannerText) || !IsInstanceValid(bannerPanel)) { return; }

        if (didWinMatch) {
            bannerTextureRect.Texture = bannerWinIcon;
            bannerText.Text = "WINNER";
            bannerPanel.AddThemeStyleboxOverride("panel", bannerWinStyleBox);
        }
        else if (didLoseMatch) {
            bannerTextureRect.Texture = bannerLoserIcon;
            bannerText.Text = "LOSER";
            bannerPanel.AddThemeStyleboxOverride("panel", bannerLoseStyleBox);
        }
        else if (didTieMatch) {
            bannerTextureRect.Texture = bannerTieIcon;
            bannerText.Text = "DRAW";
            bannerPanel.AddThemeStyleboxOverride("panel", bannerTieStyleBox);
        }
        else {
            bannerTextureRect.Texture = null;
            bannerText.Text = "";
            bannerPanel.AddThemeStyleboxOverride("panel", bannerLoseStyleBox);
        }

        updateQuote();
    }
}
