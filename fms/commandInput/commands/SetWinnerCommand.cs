using CommandLine;
using MissionToMarsCommon;

namespace FMS;

[Verb("winner", HelpText = "Used to declare a winner")]
public partial class SetWinnerCommand {
    // required

    [Value(0, Required = true, MetaName = "action")]
    public string action { get; set; }
    
    [Option("winner", Required = false)]
    public MatchWinner? winner { get; set; }

    // normal

    // running

    public static int run(SetWinnerCommand opts) {
        switch (opts.action) {
            case "set":
                if (opts.winner is not MatchWinner matchWinner) {
                    Debugger.printError("You must provide a value for which team won");
                    return 1;
                }

                FMSMain.declareWinner(matchWinner);
                break;
            
            default:
                Debugger.print("Invalid action", pErrorLevel:Debugger.ErrorLevel.WARNING);
                return 1;
        }

        return 0;
    }
}