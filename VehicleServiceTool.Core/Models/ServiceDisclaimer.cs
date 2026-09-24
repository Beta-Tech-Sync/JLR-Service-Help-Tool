namespace VehicleServiceTool.Models;

public sealed record ServiceDisclaimer(
    string Title,
    string Content,
    string AcceptanceText)
{
    public static ServiceDisclaimer Default => new(
        Title: "Service Reset Disclaimer",
        Content: @"IMPORTANT: Before proceeding with service code reset, please confirm:

1. ALL REQUIRED MAINTENANCE has been completed on this vehicle
2. You have professionally verified all work was done correctly
3. All fluids, filters, and parts have been replaced as needed
4. No diagnostic faults or warnings remain unresolved
5. You accept full responsibility for any vehicle issues after reset
6. This tool is used in compliance with local vehicle regulations

By signing this disclaimer, you acknowledge that:
- You performed or verified all maintenance work
- The vehicle is in proper working condition
- You understand resetting codes without completing maintenance may cause vehicle damage
- You assume all liability for improper use of this tool",
        AcceptanceText: "I have completed all required maintenance and accept full responsibility");
}
