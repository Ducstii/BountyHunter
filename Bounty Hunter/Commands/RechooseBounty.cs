using System;
using CommandSystem;


namespace Bounty_Hunter.Commands
{
    [CommandHandler(typeof(RemoteAdminCommandHandler))]
    public class RechooseBounty : ICommand
    {
        public string Command => "RedoBounty";
        public string[] Aliases => new []{ "RB" };
        public string Description => "Redo bounty";
        public bool Execute(ArraySegment<string> arguments, ICommandSender sender, out string response)
        {
            BountyManager.BountyManager.SetBounty(BountyManager.BountyManager.DetermineBountyPlayer());
            response = "Bounty redetermined";
            return true;
        }
    }
}