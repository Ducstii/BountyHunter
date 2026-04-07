using System;
using System.Collections.Generic;
using System.Linq;
using LabApi.Features.Console;
using LabApi.Features.Wrappers;

namespace Bounty_Hunter.BountyManager
{
    public static class BountyManager
    {
        private static readonly Random Random = new Random();
        private static int _bountyPlayerId = -1;

        public static int DetermineBountyPlayer()
        {
            var players = Player.List.ToList();
            if (players.Count == 0)
                return -1;

            return players[Random.Next(players.Count)].PlayerId;
        }

        public static void SetBounty(int playerId)
        {
            _bountyPlayerId = playerId;
        }

        public static int GetBountyPlayer()
        {
            return _bountyPlayerId;
        }

        public static void ClearBounty()
        {
            _bountyPlayerId = -1;
        }

        public static List<ItemType> ParseRewardItems()
        {
            var result = new List<ItemType>();
            foreach (var entry in BountyPlugin.Instance.Config.RewardItems)
            {
                if (int.TryParse(entry, out int id) && Enum.IsDefined(typeof(ItemType), id))
                {
                    result.Add((ItemType)id);
                }
                else if (Enum.TryParse<ItemType>(entry, true, out var itemType))
                {
                    result.Add(itemType);
                }
                else
                {
                    Logger.Warn($"[Bounty Hunter] Unknown reward item '{entry}', skipping.");
                }
            }
            return result;
        }
    }
}