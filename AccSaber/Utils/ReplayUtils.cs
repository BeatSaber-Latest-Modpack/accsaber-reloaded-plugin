using System;
using System.Reflection;

namespace AccSaber.Utils
{
    /// <summary>
    /// Detects whether the level currently being played is a replay from another mod
    /// (BeatLeader or ScoreSaber). Uses reflection so neither mod is a hard dependency.
    /// </summary>
    internal static class ReplayUtils
    {
        private const BindingFlags StaticFlags = BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Static;

        // BeatLeader: public static bool BeatLeader.Replayer.ReplayerLauncher.IsStartedAsReplay
        private static readonly Lazy<PropertyInfo?> beatLeaderReplayFlag = new(() =>
            Type.GetType("BeatLeader.Replayer.ReplayerLauncher, BeatLeader", false)?.GetProperty("IsStartedAsReplay", StaticFlags));

        // ScoreSaber: internal static bool ScoreSaber.Features.Replays.ReplayStateRegistry.IsPlaybackEnabled
        private static readonly Lazy<PropertyInfo?> scoreSaberReplayFlag = new(() =>
            Type.GetType("ScoreSaber.Features.Replays.ReplayStateRegistry, ScoreSaber", false)?.GetProperty("IsPlaybackEnabled", StaticFlags));

        /// <summary>
        /// Returns the name of the mod playing a replay, or null if this is a normal play.
        /// </summary>
        internal static string? GetActiveReplaySource()
        {
            if (ReadFlag(beatLeaderReplayFlag))
                return "BeatLeader";

            if (ReadFlag(scoreSaberReplayFlag))
                return "ScoreSaber";

            return null;
        }

        private static bool ReadFlag(Lazy<PropertyInfo?> flag)
        {
            try
            {
                return flag.Value?.GetValue(null) is true;
            }
            catch (Exception e)
            {
                Plugin.Log.Debug("Failed to read replay state: " + e.Message);
                return false;
            }
        }
    }
}
