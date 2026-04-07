using System;
using Bounty_Hunter.BountyManager;
using CommandSystem;

namespace Bounty_Hunter.Commands
{
    [CommandHandler(typeof(RemoteAdminCommandHandler))]
    public class ClearBounty : ICommand
    {
        public string Command => "Clearbounty";
        public string[] Aliases => new[] {"clearbountys"};
        public string Description => "Clear Bounty";

        public bool Execute(ArraySegment<string> arguments, ICommandSender sender, out string response)
        {
            BountyManager.BountyManager.ClearBounty();
            response = "Bounty cleared";
            return true;
        }
    }
}