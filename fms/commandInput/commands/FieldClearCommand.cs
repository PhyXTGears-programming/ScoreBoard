using CommandLine;
using MissionToMarsCommon;

namespace FMS;

[Verb("fieldClear", HelpText = "Used to signal that the field is clear")]
public partial class FieldClearCommand {
    // required

    // normal

    // running

    public static int run(FieldClearCommand opts) {
        FMSMain.singalFieldClear();
        
        return 0;
    }
}