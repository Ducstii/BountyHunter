using System.Linq;
using LabApi.Events.Arguments.PlayerEvents;
using LabApi.Events.Arguments.ServerEvents;
using LabApi.Features.Console;
using LabApi.Features.Wrappers;

namespace Bounty_Hunter.Events
{
    public static class EventHandler
    {
        public static void OnRoundStarted()
        {
            int bountyId = BountyManager.BountyManager.DetermineBountyPlayer();
            if (bountyId == -1)
            {
                Logger.Warn("[Bounty Hunter] No players found to assign bounty.");
                return;
            }

            BountyManager.BountyManager.SetBounty(bountyId);

            var bountyPlayer = Player.List.FirstOrDefault(p => p.PlayerId == bountyId);
            if (bountyPlayer == null)
                return;

            var rewardItems = BountyManager.BountyManager.ParseRewardItems();
            string rewardList = rewardItems.Count > 0
                ? string.Join(", ", rewardItems.Select(i => i.ToString()))
                : "nothing";

            string message = $"<b>BOUNTY:</b> {bountyPlayer.Nickname} has a bounty on their head!\nReward: {rewardList}";

            foreach (var player in Player.List)
                player.SendBroadcast(message, 10);

            Logger.Info($"[Bounty Hunter] Bounty assigned to {bountyPlayer.Nickname} (ID {bountyId}). Reward: {rewardList}");
        }

        public static void OnPlayerDying(PlayerDeathEventArgs ev)
        {
            if (ev.Player.PlayerId != BountyManager.BountyManager.GetBountyPlayer())
                return;

            if (ev.Attacker == null)
                return;

            var rewardItems = BountyManager.BountyManager.ParseRewardItems();
            foreach (var item in rewardItems)
                ev.Attacker.AddItem(item);

            BountyManager.BountyManager.ClearBounty();

            string rewardList = rewardItems.Count > 0
                ? string.Join(", ", rewardItems.Select(i => i.ToString()))
                : "nothing";

            foreach (var player in Player.List)
                player.SendBroadcast($"<b>{ev.Attacker.Nickname}</b> collected the bounty on {ev.Player.Nickname}!\nReward: {rewardList}", 8 );

            Logger.Info($"[Bounty Hunter] Bounty on {ev.Player.Nickname} collected by {ev.Attacker.Nickname}.");
        }

        public static void OnRoundEnding(RoundEndingEventArgs ev)
        {
            BountyManager.BountyManager.ClearBounty();
        }
    }
}