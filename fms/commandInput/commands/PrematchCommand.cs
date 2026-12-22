using CommandLine;
using MissionToMarsCommon;

namespace FMS;

[Verb("prematch", HelpText = "Used to signal that a match is about too start")]
public partial class PrematchCommand {
    // required

    // normal

    // running

    public static int run(PrematchCommand opts) {
        
        FMSMain.prematch();

        return 0;
    }
}