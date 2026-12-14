using System;

namespace WaveRush
{
    /// <summary>
    /// Decides how long the wave spawner really waits before its next spawn group. Has no Unity dependencies, so it
    /// can be unit tested.
    /// </summary>
    internal static class WaitPolicy
    {
        /// <summary>
        /// The longest the spawner may wait for a gap the game asked to last <paramref name="requested"/> seconds.
        /// Hard mode never waits. A <paramref name="maxGap"/> of 0 or less means no cap.
        /// </summary>
        public static float CappedWait(float requested, bool hardMode, float maxGap)
        {
            if (hardMode || requested <= 0f)
                return 0f;
            return maxGap > 0f ? Math.Min(requested, maxGap) : requested;
        }

        /// <summary>
        /// True when the field has been clear long enough to send the next group early. The field counts as clear
        /// when at most <paramref name="threshold"/> wave enemies are alive.
        /// </summary>
        public static bool ShouldRush(bool rushEnabled, int aliveEnemies, int threshold, float clearForSeconds, float clearDelay)
        {
            return rushEnabled && aliveEnemies <= threshold && clearForSeconds >= clearDelay;
        }
    }
}
