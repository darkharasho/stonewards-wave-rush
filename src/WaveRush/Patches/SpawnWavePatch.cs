using System.Collections;
using System.Reflection;
using HarmonyLib;
using UnityEngine;

namespace WaveRush.Patches
{
    /// <summary>
    /// <c>EnemyManager.SpawnCurrentWave</c> is a coroutine that yields a <see cref="WaitForSeconds"/> before each
    /// spawn group. This wraps the coroutine the game starts and replaces those waits with our own, which can end
    /// early. Everything else (enemy lists, counts, zones, wave progress) is left to the game, so other mods that
    /// change the wave contents still work.
    /// </summary>
    [HarmonyPatch(typeof(EnemyManager), "SpawnCurrentWave")]
    internal static class SpawnWavePatch
    {
        private const float PollInterval = 0.25f;

        private static readonly FieldInfo SecondsField = AccessTools.Field(typeof(WaitForSeconds), "m_Seconds");

        private static void Postfix(ref IEnumerator __result)
        {
            if (Plugin.Enabled.Value)
                __result = Hurry(__result);
        }

        private static IEnumerator Hurry(IEnumerator inner)
        {
            while (inner.MoveNext())
            {
                object current = inner.Current;
                if (!(current is WaitForSeconds wait) || SecondsField == null)
                {
                    yield return current;
                    continue;
                }

                float requested = (float)SecondsField.GetValue(wait);
                float limit = WaitPolicy.CappedWait(requested, Plugin.HardMode.Value, Plugin.MaxGapSeconds.Value);
                if (limit < requested)
                    Plugin.Log.LogDebug($"Next spawn group in {limit:F1}s instead of {requested:F1}s.");

                // Scaled time, like WaitForSeconds, so pausing the game also pauses the wait.
                float elapsed = 0f, sincePoll = PollInterval, clearFor = 0f;
                int alive = int.MaxValue;
                while (elapsed < limit)
                {
                    bool rush = Plugin.RushWhenClear.Value;
                    int threshold = Plugin.RushThreshold.Value;
                    if (rush && sincePoll >= PollInterval)
                    {
                        sincePoll = 0f;
                        alive = AliveWaveEnemies();
                        if (alive > threshold)
                            clearFor = 0f;
                    }
                    if (WaitPolicy.ShouldRush(rush, alive, threshold, clearFor, Plugin.ClearDelaySeconds.Value))
                    {
                        Plugin.Log.LogDebug($"Field clear; sending the next spawn group {limit - elapsed:F1}s early.");
                        break;
                    }

                    yield return null;
                    elapsed += Time.deltaTime;
                    sincePoll += Time.deltaTime;
                    if (alive <= threshold)
                        clearFor += Time.deltaTime;
                }
            }
        }

        /// <summary>Living enemies that belong to the wave, counted the same way the game's anti-stall check does.</summary>
        private static int AliveWaveEnemies()
        {
            int alive = 0;
            foreach (EnemyController enemy in Object.FindObjectsByType<EnemyController>(FindObjectsSortMode.None))
            {
                if (enemy != null && !enemy.isDead && !enemy.IsIndependent)
                    alive++;
            }
            return alive;
        }
    }
}
