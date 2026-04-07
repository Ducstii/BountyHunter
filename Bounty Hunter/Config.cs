using System.Collections.Generic;
using System.ComponentModel;

namespace Bounty_Hunter
{
    public class Config
    {
        [Description("Whether the plugin is enabled or not")]
        public bool IsEnabled { get; set; } = true;
        [Description("The possible RewardItems that can be recieved on bounty death.")]
        public List<string> RewardItems { get; set; } = new List<string> { "Medkit" };
    }
}