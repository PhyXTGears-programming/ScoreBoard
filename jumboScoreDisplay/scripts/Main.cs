using Godot;
using MissionToMarsCommon;
using MissionToMarsCommonGodot;
using System.Threading;

namespace ScoreBroad;

public partial class Main : Control {

    // vars
    
    public static NetworkConnection FMS {get; private set;}
    public static bool isReadyForMatch {get; private set;}

    public static FieldNotificationViewer fieldNotificationViewer {get; private set;}
    private static FieldNotification FMSNotConnectedNotificationTempRef;

    public static AllTeams team1Playing {get; private set;}
    public static AllTeams team2Playing {get; private set;}

    public static bool isMatchActive => !matchActiveCts.IsCancellationRequested;
    public static CancellationToken matchToken => matchActiveCts.Token;
    
    private static CancellationTokenSource matchActiveCts = new CancellationTokenSource();

    private static event MatchStartedEvent matchStartedEvent;
    private static event MatchStoppedEvent matchStoppedEvent;
    private static event TeamsSetEvent teamsSetEvent;


    // godot functions

    public override void _EnterTree() {
        NetworkObjectManager.warmUp();

        fieldNotificationViewer = GetNode<FieldNotificationViewer>("fieldNotifications");

#if DEBUG
        Window window = GetWindow();

        window.Position = new Vector2I(0,25);
        window.Size = new Vector2I(1920, 648);

#endif

        FMS = NetworkConnection.connectTo(
            NetworkConstants.FMS_IP,
            NetworkConstants.FMS_PORT_JSD,
            pLocalPort:NetworkConstants.JSD_PORT
        );

        FMSNotConnectedNotificationTempRef =
            fieldNotificationViewer.pushNotification(FieldNotifications.FMSNotConnected);
    }

    public override void _Ready() {
        // No match yet
        matchActiveCts.Cancel();
        
        netSetupEvents();
        
        FMS.start();
    }

    public override async void _ExitTree() {
        await FMS.DisposeAsync();
    }

    // api

    public static void setTeams(AllTeams pTeam1Playing, AllTeams pTeam2Playing) {
        if (isMatchActive) {
            Debugger.print("There is an ongoing match", pErrorLevel:Debugger.ErrorLevel.WARNING);
            return;
        }

        Debugger.print("Setting teams...");
        
        team1Playing = pTeam1Playing;
        team2Playing = pTeam2Playing;

        Debugger.print($"{TeamSide.TEAM_1} is {team1Playing}");
        Debugger.print($"{TeamSide.TEAM_2} is {team2Playing}");

        teamsSetEvent?.Invoke();

        Debugger.print("Teams set");
    }

    public static void prematch() {
        if (isMatchActive) {
            Debugger.print("Match is already active", pErrorLevel:Debugger.ErrorLevel.WARNING);
            return;
        }

        isReadyForMatch = false;

        Debugger.print("Prematch signaling by FMS...");
        
        fieldNotificationViewer.pushNotification(FieldNotifications.prematch);

        Debugger.print($"Prematch signaled by FMS");
    }
    
    public static void startMatch() {
        if (isMatchActive) {
            Debugger.print("Match is already active", pErrorLevel:Debugger.ErrorLevel.WARNING);
            return;
        }

        if (!isReadyForMatch) {
            Debugger.print("Prematch was not called. Not ready", pErrorLevel:Debugger.ErrorLevel.WARNING);
            return;
        }

        Debugger.print("Starting match...");
        Debugger.print($"{TeamSide.TEAM_1} is {team1Playing}");
        Debugger.print($"{TeamSide.TEAM_2} is {team2Playing}");

        matchActiveCts.Cancel();
        matchActiveCts.Dispose();
        matchActiveCts = new CancellationTokenSource();

        matchStartedEvent?.Invoke();
        
        Debugger.print($"Match started: {team1Playing} VS {team2Playing}");
    }

    public static void stopMatch(bool wasInterrupted) {
        if (!isMatchActive) {
            Debugger.print("Match is not active", pErrorLevel:Debugger.ErrorLevel.WARNING);
            return;
        }

        Debugger.print("Stopping match...");

        if (wasInterrupted) {
            Debugger.print("Match was interrupted!", pErrorLevel:Debugger.ErrorLevel.WARNING);
        }

        matchActiveCts.Cancel();

        matchStoppedEvent?.Invoke();

        if (wasInterrupted) {
            fieldNotificationViewer.pushNotification(FieldNotifications.matchInterruptedAndStopped);
        }
        else {
            // FIXME: Add small delay before showing this so that the people can still see end of match visuals
            fieldNotificationViewer.pushNotification(FieldNotifications.matchOver);
        }
        
        isReadyForMatch = false;

        Debugger.print("Match stopped");
    }

    public static void whenTeamsSet(TeamsSetEvent setEvent) {
        teamsSetEvent += setEvent;
    }

    public static void whenMatchStarted(MatchStartedEvent startedEvent) {
        matchStartedEvent += startedEvent;
    }

    public static void whenMatchStopped(MatchStoppedEvent stoppedEvent) {
        matchStoppedEvent += stoppedEvent;
    }

    public static void removeWhenTeamsSet(TeamsSetEvent setEvent) {
        teamsSetEvent -= setEvent;
    }

    public static void removeWhenMatchStarted(MatchStartedEvent startedEvent) {
        matchStartedEvent -= startedEvent;
    }

    public static void removeWhenMatchStopped(MatchStoppedEvent stoppedEvent) {
        matchStoppedEvent -= stoppedEvent;
    }

    // functions

    private void netSetupEvents() {
        FMS.whenConnected(
        (bool pFirstConnection) => {
            if (pFirstConnection) {
                Debugger.print("Hello, FMS");
                fieldNotificationViewer.cancelNotification(FMSNotConnectedNotificationTempRef);
                FMSNotConnectedNotificationTempRef = null;
            }
            else {
                Debugger.print("Welcome back, FMS");
            }
        }
        );

        FMS.whenConnectionLost(
            () => {
                fieldNotificationViewer.pushNotification(FieldNotifications.FMSConnectionLostMatchInterrupted);
                stopMatch(wasInterrupted:true);
                // FIXME: If default teams change this is broken
                setTeams(AllTeams.MERCURY, AllTeams.MERCURY);
            }
        );

        FMS.whenMessagePublish("teams", netSetTeams);
        FMS.whenMessage("prematch", MessageFlags.NONE, netUpdatePrematchInfo);
        FMS.whenMessagePublish("matchInfo", netUpdateMatchInfo);
    }

    private static void netSetTeams(MessageContext context) {
        if (context.message.getPayload<TeamInfo>() is not TeamInfo teamInfo) { return; }

        setTeams(teamInfo.team1Playing, teamInfo.team2Playing);
    }

    private static void netUpdatePrematchInfo(MessageContext context) {
        prematch();
        
        Message message = Message.create("readyForMatch", MessageFlags.NONE);

        if (!fieldNotificationViewer.hasNotificationOnScreen) {
            isReadyForMatch = true;

            FMS.message(message);
        }
        else {
            void whenCleared() {
                isReadyForMatch = true;

                FMS.message(message);

                fieldNotificationViewer.removeWhenFieldNotificationAllCleared(whenCleared);
            }

            fieldNotificationViewer.whenFieldNotificationAllCleared(whenCleared);
        }
    }
    
    private static void netUpdateMatchInfo(MessageContext context) {
        if (context.message.getPayload<MatchInfo>() is not MatchInfo matchInfo) { return; }

        if (matchInfo.isMatchActive) {
            startMatch();
        }
        else {
            stopMatch(wasInterrupted:matchInfo.wasMatchInterrupted);
        }
    }
}

public delegate void TeamsSetEvent();
public delegate void MatchStartedEvent();
public delegate void MatchStoppedEvent();