using CommandLine;
using MissionToMarsCommon;

namespace FMS;

[Verb("match", HelpText = "Used to control matches")]
public partial class MatchCommand {
    // required

    [Value(0, Required = true, MetaName = "action")]
    public string action { get; set; }

    // normal

    // running

    public static int run(MatchCommand opts) {
    
        switch (opts.action) {
            case "start":
                FMSMain.startMatch();
                break;

            case "stop":
                FMSMain.stopMatch(wasInterrupted:true);
                break;

            default:
                Debugger.print("Invalid match action defaulting to stop for safety...", pErrorLevel:Debugger.ErrorLevel.WARNING);
                FMSMain.stopMatch(wasInterrupted:true);
                return 1;
        }

        return 0;
    }
}