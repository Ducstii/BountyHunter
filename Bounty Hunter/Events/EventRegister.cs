using LabApi.Events.Handlers;
using LabApi.Features.Console;

namespace Bounty_Hunter.Events
{
    public static class EventRegister
    {
        public static void RegisterEvents()
        {
            try
            {
                ServerEvents.RoundStarted += EventHandler.OnRoundStarted;
                ServerEvents.RoundEnding += EventHandler.OnRoundEnding;
                PlayerEvents.Death += EventHandler.OnPlayerDying;
                Logger.Info("Registering events");
            }
            catch
            {
                Logger.Error("Failed to register events");
            }
        }

        public static void UnregisterEvents()
        {
            try
            {
                ServerEvents.RoundStarted -= EventHandler.OnRoundStarted;
                ServerEvents.RoundEnding -= EventHandler.OnRoundEnding;
                PlayerEvents.Death -= EventHandler.OnPlayerDying;
                Logger.Info("Unregistering events");
            }
            catch
            {
                Logger.Error("Failed to unregister events");
            }
        }
    }
}