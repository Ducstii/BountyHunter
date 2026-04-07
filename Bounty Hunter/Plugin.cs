using System;
using Bounty_Hunter.Events;
using LabApi.Loader.Features.Plugins;

namespace Bounty_Hunter
{
    public class BountyPlugin : Plugin<Config>
    {
        public override string Name => "Bounty Hunter";
        public override string Author => "Ducstii";
        public override Version Version => new Version(1, 0, 0);
        public override string ConfigFileName => "BountyHunter";

        public override string Description =>
            "Adds a bounty system to SCP: SL. At the start of every round, a random player is selected to have a bounty. If killed, the killer receives the bounty reward item. ALl of which can be configured.";

        public override Version RequiredApiVersion => new Version(1, 0, 0);


        public static BountyPlugin Instance { get; private set; }

        public override void Enable()
        {
            if (Config.IsEnabled) return;
            Instance = this;
            EventRegister.RegisterEvents();
        }

        public override void Disable()
        {
            EventRegister.UnregisterEvents();
            Instance = null;
        }
    }
}  