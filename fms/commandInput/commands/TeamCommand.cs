using CommandLine;
using MissionToMarsCommon;

namespace FMS;

[Verb("teams", HelpText = "Used to control which teams are playing")]
public partial class TeamCommand {
    // required

    [Value(0, Required = true, MetaName = "action")]
    public string action { get; set; }

    
    [Option("team1", Required = true)]
    public AllTeams? team1 { get; set; }

    [Option("team2", Required = true)]
    public AllTeams? team2 { get; set; }

    // normal

    // running

    public static int run(TeamCommand opts) {

        switch (opts.action) {
            case "set":
                if (opts.team1.HasValue && opts.team2.HasValue) {
                    FMSMain.setTeams(opts.team1.Value, opts.team2.Value);
                }
                break;

            case "get":
                Debugger.print($"{TeamSide.TEAM_1} is {FMSMain.team1Playing}");
                Debugger.print($"{TeamSide.TEAM_2} is {FMSMain.team2Playing}");
                break;

            default:
                Debugger.print("Invalid action.", pErrorLevel:Debugger.ErrorLevel.WARNING);
                return 1;
        }

        return 0;
    }
}