using Godot;
using MissionToMarsCommon;
using System;
using System.Collections.Generic;

namespace ScoreBroad;

public partial class ScoreBoard : Panel {

    // nodes

    private HBoxContainer teamsBanner;

    private TeamUI team1UI;
    private TeamUI team2UI;
    
    private TeamIntroduction teamIntroductionAnimation;
    private MatchWinnerAnimation matchWinnerAnimation;
    private AnimationPlayer bellAnimation;
    private AnimationPlayer buzzerAnimation;

    private MusicPlaylistPlayer backgroundMusic;
    
    // godot functions

    public override void _Ready() {
        teamsBanner = GetNode<HBoxContainer>("%teamsBanner");

        team1UI = GetNode<TeamUI>("%team1");
        team2UI = GetNode<TeamUI>("%team2");

        teamIntroductionAnimation = GetNode<TeamIntroduction>("%teamIntroduction");
        matchWinnerAnimation = GetNode<MatchWinnerAnimation>("%matchWinner");
        bellAnimation = GetNode<AnimationPlayer>("%bell/anim");
        buzzerAnimation = GetNode<AnimationPlayer>("%buzzer/anim");
        backgroundMusic = GetNode<MusicPlaylistPlayer>("music");

        updateTeam1(Main.team1Playing);
        updateTeam2(Main.team2Playing);

        netSetupEvents();
    }

    public override void _Input(InputEvent input) {
        if (input.IsActionPressed("toggleBackgroundMusic")) {
            bool wasMuted = AudioServer.IsBusMute(Main.backgroundMusicBus);

            AudioServer.SetBusMute(Main.backgroundMusicBus, !wasMuted);
            backgroundMusic.StreamPaused = !wasMuted;

            if (wasMuted && !backgroundMusic.Playing) {
                backgroundMusic.Play();
            }
        }

        if (input.IsActionPressed("nextBackgroundTrack")) {
            backgroundMusic.currentTrack ++;
        }

        const float VOLUME_DIFF = 0.5f;
        if (input.IsActionPressed("backgroundMusicVolumeUp")) {
            float newVolume = AudioServer.GetBusVolumeDb(Main.backgroundMusicBus) + VOLUME_DIFF;

            AudioServer.SetBusVolumeDb(Main.backgroundMusicBus, newVolume);

            Debugger.print($"Background music volume offset at: {newVolume:F2} db");
        }
        else if (input.IsActionPressed("backgroundMusicVolumeDown")) {
            float newVolume = AudioServer.GetBusVolumeDb(Main.backgroundMusicBus) - VOLUME_DIFF;

            AudioServer.SetBusVolumeDb(Main.backgroundMusicBus, newVolume);

            Debugger.print($"Background music volume offset at: {newVolume:F2} db");
        }
    }


    // api

    
    public TimeSpan getTeamTime(TeamSide pTeam) {
        switch (pTeam) {
            case TeamSide.TEAM_1:
                if (IsInstanceValid(team1UI)) { return team1UI.time; }
                break;
            case TeamSide.TEAM_2:
                if (IsInstanceValid(team2UI)) { return team2UI.time; }
                break;
        }

        return TimeSpan.Zero;
    }

    public int getDisplayedTeamScore(TeamSide pTeam) {
        switch (pTeam) {
            case TeamSide.TEAM_1:
                if (IsInstanceValid(team1UI)) { return team1UI.score; }
                break;
            case TeamSide.TEAM_2:
                if (IsInstanceValid(team2UI)) { return team2UI.score; }
                break;
        }

        return 0;
    }

    // functions

    private void setLocalTeamScore(TeamSide pTeam, int pScore) {
        switch (pTeam) {
            case TeamSide.TEAM_1:
                if (IsInstanceValid(team1UI)) { team1UI.score = pScore; }
                break;
            case TeamSide.TEAM_2:
                if (IsInstanceValid(team2UI)) { team2UI.score = pScore; }
                break;
        }
    }
    
    private void startTeamLocalTimer(TeamSide pTeam) {
        switch (pTeam) {
            case TeamSide.TEAM_1:
                if (IsInstanceValid(team1UI)) { team1UI.startTimer(); }
                break;
            case TeamSide.TEAM_2:
                if (IsInstanceValid(team2UI)) { team2UI.startTimer(); }
                break;
        }
    }

    private void stopTeamLocalTimer(TeamSide pTeam) {
        switch (pTeam) {
            case TeamSide.TEAM_1:
                if (IsInstanceValid(team1UI)) { team1UI.stopTimer(); }
                break;
            case TeamSide.TEAM_2:
                if (IsInstanceValid(team2UI)) { team2UI.stopTimer(); }
                break;
        }
    }
    

    private void updateTeam1(AllTeams pTeam) {
        if (!IsInstanceValid(team1UI)) { return; }

        team1UI.Theme = TeamUtil.getThemeForTeam(pTeam);
    }

    private void updateTeam2(AllTeams pTeam) {
        if (!IsInstanceValid(team2UI)) { return; }

        team2UI.Theme = TeamUtil.getThemeForTeam(pTeam);
    }

    private void teamsSet(bool pHintResetTeams) {
        updateTeam1(Main.team1Playing);
        updateTeam2(Main.team2Playing);
        
        if (!pHintResetTeams) { teamIntroductionAnimation.play(Main.team1Playing, Main.team2Playing); }
    }

    private void matchStarted() {
        netStartTimer(TeamSide.TEAM_1);
        netStartTimer(TeamSide.TEAM_2);

        bellAnimation.Play("bellRing");
        
        teamIntroductionAnimation.reset();
    }

    private void matchStopped(bool pWasInterrupted) {
        stopTeamLocalTimer(TeamSide.TEAM_1);
        stopTeamLocalTimer(TeamSide.TEAM_2);

        buzzerAnimation.Play("buzzerPlay");

        teamIntroductionAnimation.reset();
    }

    // networking

    private void netSetupEvents() {
        Main.whenTeamsSet(teamsSet);
        Main.whenMatchStarted(matchStarted);
        Main.whenMatchStopped(matchStopped);

        Main.FMS.whenMessagePublish("score", netUpdateScore);
        Main.FMS.whenGetResponse("syncTime", netSyncTimer);
        Main.FMS.whenMessagePublish("stopTime", netStopTimer);
        Main.FMS.whenMessagePublish("winner", netDeclareWinner);
    }

    private void netUpdateScore(MessageContext context) {
        if (context.message.getPayload<ScoreInfo>() is not ScoreInfo scoreInfo) { return; }

        setLocalTeamScore(scoreInfo.side, scoreInfo.score);
    }

    private void netStartTimer(TeamSide pSide) {
        Message message = Message.createGet("syncTime");

        startTeamLocalTimer(pSide);

        Main.FMS.message(message);
    }


    // FIXME: Sync time is two separate messages one for each side this means on high ping the timers can become out of sync
    // TEAM_2 is always behind slightly no matter the ping since its sync request happens after TEAM_1
    // This is only visuals and the FMS still has the correct times
    // With ping under 100ms it is barely noticeable
    private void netSyncTimer(MessageContext context) {
        if (context.message.getPayload<TimeInfo>() is not TimeInfo timeInfo) { return; }

        netStopTeamOffsetTimer(timeInfo.side, timeInfo.time);
    }

    private void netStopTimer(MessageContext context) {
        if (context.message.getPayload<TimerStartStopInfo>() is not TimerStartStopInfo timerStartStopInfo) { return; }

        stopTeamLocalTimer(timerStartStopInfo.side);
    }
    
    private void netStartTeamOffsetTimer(TeamSide pTeam) {
        switch (pTeam) {
            case TeamSide.TEAM_1:
                if (IsInstanceValid(team1UI)) { team1UI.netStartOffsetTimer(); }
                break;
            case TeamSide.TEAM_2:
                if (IsInstanceValid(team2UI)) { team1UI.netStartOffsetTimer(); }
                break;
        }
    }

    private void netStopTeamOffsetTimer(TeamSide pTeam, TimeSpan pTimeAtSend) {
        switch (pTeam) {
            case TeamSide.TEAM_1:
                if (IsInstanceValid(team1UI)) { team1UI.netStopOffsetTimer(pTimeAtSend); }
                break;
            case TeamSide.TEAM_2:
                if (IsInstanceValid(team2UI)) { team1UI.netStopOffsetTimer(pTimeAtSend); }
                break;
        }
    }

    private void netDeclareWinner(MessageContext context) {
        if (context.message.getPayload<MatchWinnerInfo>() is not MatchWinnerInfo matchWinnerInfo) { return; }

        matchWinnerAnimation.play(Main.team1Playing, Main.team2Playing, matchWinnerInfo.winner);
    }
}
