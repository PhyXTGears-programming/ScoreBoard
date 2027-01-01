using System;
using System.IO;
using System.Threading;
using Godot;
using MissionToMarsCommon;
using MissionToMarsCommonGodot;


namespace ScoreBroad;

public partial class Main : Control {

    // vars
    
    public static bool isTB1 {get; private set;}
    public static TeamSide mySide {get; private set;}
    
    public static NetworkConnection FMS {get; private set;}

    public static FieldNotificationViewer fieldNotificationViewer {get; private set;}
    private static FieldNotification FMSNotConnectedNotificationTempRef;

    public static bool isReadyForMatch {get; private set;}
    public static AllTeams myTeamPlaying {get; private set;}

    public static bool wasMatchActiveFlag {get; private set;}

    public static bool isTabletActive => !tabletActiveCts.IsCancellationRequested;
    public static CancellationToken tabletToken => tabletActiveCts.Token;
    
    private static CancellationTokenSource tabletActiveCts = new CancellationTokenSource();

    private static event TabletStartedEvent matchStartedEvent;
    private static event TabletStoppedEvent matchStoppedEvent;

    // godot functions

    public override void _EnterTree() {
        NetworkObjectManager.warmUp();
        
        fieldNotificationViewer = GetNode<FieldNotificationViewer>("fieldNotifications");


#if GODOT_ANDROID
        isTB1 = File.Exists("/storage/emulated/0/Android/data/com.missiontomars.scoringtablet/files/isTB1FlagFile.txt");
#else
        
        string[] args = OS.GetCmdlineArgs();
        
        if (Debugger.fatalIf(args.Length == 0, ErrorCodes.ERROR_GENERIC)) {
            return;
        }

        bool givenTBArg = false;
        foreach (string arg in args) {
            if (arg == "--TB1") {
                isTB1 = true;

                givenTBArg = true;
                break;
            }
            else if (arg == "--TB2") {
                isTB1 = false;

                givenTBArg = true;
                break;
            }
        }

        if (!givenTBArg) {
            Debugger.fatalIfNow("Argument --TB1 or --TB2 was not given", ErrorCodes.ERROR_GENERIC);
            return;
        }


#endif

        Debugger.print($"Starting as: {(isTB1 ? "TB1" : "TB2")}");

        mySide = isTB1 ? TeamSide.TEAM_1 : TeamSide.TEAM_2;

#if DEBUG
        Window window = GetWindow();

        window.Position = new Vector2I(isTB1 ? 0 : 1920/2 ,648);
        window.Size = new Vector2I(1920/2, 407-25);

#endif

        FMS = NetworkConnection.connectTo(
            NetworkConstants.FMS_IP,
            isTB1 ? NetworkConstants.FMS_PORT_TB1 : NetworkConstants.FMS_PORT_TB2,
            pLocalPort: isTB1 ? NetworkConstants.TB1_PORT : NetworkConstants.TB2_PORT
        );

        FMSNotConnectedNotificationTempRef =
            fieldNotificationViewer.pushNotification(FieldNotifications.FMSNotConnected);
    }

    // Putting this in ready ensures all children are already setup before this is called
    public override void _Ready() {
        // Cancel cts no match yet
        tabletActiveCts.Cancel();

        netSetupEvents();

        FMS.start();
    }

    public override async void _ExitTree() {
        await FMS.DisposeAsync();
        FMS = null;
        
        tabletActiveCts.Dispose();
        tabletActiveCts = null;
        
        matchStartedEvent = null;
        matchStoppedEvent = null;
    }

    public static void setTeams(AllTeams pTeam1Playing, AllTeams pTeam2Playing) {
        if (isTabletActive) {
            Debugger.print("There is an ongoing match", pErrorLevel:Debugger.ErrorLevel.WARNING);
            return;
        }


        Debugger.print("Setting team...");
        
        myTeamPlaying = isTB1 ? pTeam1Playing : pTeam2Playing;

        Debugger.print($"{TeamSide.TEAM_1} is {pTeam1Playing}");
        Debugger.print($"{TeamSide.TEAM_2} is {pTeam2Playing}");
        Debugger.print($"MY_TEAM is {myTeamPlaying}");
        
        Debugger.print("Team set");
    }

    public static void prematch() {
        if (isTabletActive) {
            Debugger.print("Tablet is already active", pErrorLevel:Debugger.ErrorLevel.WARNING);
            return;
        }

        isReadyForMatch = false;

        Debugger.print("Prematch signaling by FMS...");

        fieldNotificationViewer.pushNotification(FieldNotifications.prematch);

        Debugger.print($"Prematch signaled by FMS");
    }

    
    public static void fieldClear() {
        if (isTabletActive) {
            Debugger.print("There is already a ongoing match", pErrorLevel:Debugger.ErrorLevel.WARNING);
            return;
        }


        fieldNotificationViewer.pushNotification(FieldNotifications.fieldReset);
    }

    public static void startTablet() {
        if (isTabletActive) {
            Debugger.print("Tablet is already active", pErrorLevel:Debugger.ErrorLevel.WARNING);
            return;
        }
        
        if (!isReadyForMatch) {
            Debugger.print("Prematch was not called. Not ready", pErrorLevel:Debugger.ErrorLevel.WARNING);
            return;
        }

        wasMatchActiveFlag = true;

        Debugger.print("Starting tablet...");

        tabletActiveCts.Cancel();
        tabletActiveCts.Dispose();
        tabletActiveCts = new CancellationTokenSource();

        fieldNotificationViewer.pushNotification(FieldNotifications.matchStart);

        matchStartedEvent?.Invoke();
        
        Debugger.print($"Tablet started");
    }

    public static void stopTablet() {
        if (!isTabletActive) {
            Debugger.print("Tablet is not active", pErrorLevel:Debugger.ErrorLevel.WARNING);
            return;
        }

        wasMatchActiveFlag = false;

        Debugger.print("Stopping tablet...");

        tabletActiveCts.Cancel();

        matchStoppedEvent?.Invoke();

        isReadyForMatch = false;
        
        Debugger.print("Tablet stopped");
    }

    public static void whenTabletStarted(TabletStartedEvent startedEvent) {
        matchStartedEvent += startedEvent;
    }

    public static void whenTabletStopped(TabletStoppedEvent stoppedEvent) {
        matchStoppedEvent += stoppedEvent;
    }

    public static void removeWhenTabletStarted(TabletStartedEvent startedEvent) {
        matchStartedEvent -= startedEvent;
    }

    public static void removeWhenTabletStopped(TabletStoppedEvent stoppedEvent) {
        matchStoppedEvent -= stoppedEvent;
    }


    // functions

    // networking

    private static void netSetupEvents() {
        // network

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
                // FIXME: This is a little be sloppy being here
                if (wasMatchActiveFlag) {
                    fieldNotificationViewer.pushNotification(FieldNotifications.matchInterruptedAndStopped);
                }
                fieldNotificationViewer.pushNotification(FieldNotifications.FMSConnectionLostMatchInterrupted);
                stopTablet();
                // FIXME: If default teams change this is broken
                setTeams(AllTeams.MERCURY, AllTeams.MERCURY);
            }
        );

        FMS.whenMessagePublish("teams", netSetTeams);
        FMS.whenMessage("prematch", MessageFlags.NONE, netUpdatePrematchInfo);
        FMS.whenMessage("fieldClear", MessageFlags.NONE, netFieldClear);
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
            startTablet();
        }
        else {
            stopTablet();

            // FIXME: This is a little be sloppy being here
            if (matchInfo.wasMatchInterrupted) {
                fieldNotificationViewer.pushNotification(FieldNotifications.matchInterruptedAndStopped);
            }
            else {
                // FIXME: Add small delay before showing this so that the people can still see end of match visuals
                fieldNotificationViewer.pushNotification(FieldNotifications.matchOver);
            }
        }
    }

    private static void netFieldClear(MessageContext context) {
        fieldClear();
    }
}

public delegate void TabletStoppedEvent();
public delegate void TabletStartedEvent();