using HarmonyLib;
using UnityEngine;

namespace MappingExtensions.HarmonyPatches
{
    [HarmonyPatch(typeof(BeatmapObjectSpawnMovementData), nameof(BeatmapObjectSpawnMovementData.GetNoteOffset))]
    internal static class BeatmapObjectSpawnMovementDataGetNoteOffsetPatch
    {
        private static void Postfix(BeatmapObjectSpawnMovementData __instance, ref Vector3 __result, int noteLineIndex, NoteLineLayer noteLineLayer)
        {
            if (!Plugin.active || !(Precision.IsPrecise(noteLineIndex) || Precision.IsPrecise((int)noteLineLayer)))
            {
                return;
            }

            var x = Precision.LaneX(Precision.Lane(noteLineIndex), __instance.noteLinesCount, __instance.noteLinesDistance);
            __result = __instance._rightVec * x + new Vector3(0f, Precision.LayerY(Precision.Layer((int)noteLineLayer)), 0f);
        }
    }

    [HarmonyPatch(typeof(BeatmapObjectSpawnMovementData), nameof(BeatmapObjectSpawnMovementData.GetObstacleOffset))]
    internal static class BeatmapObjectSpawnMovementDataGetObstacleOffsetPatch
    {
        private static void Postfix(BeatmapObjectSpawnMovementData __instance, ref Vector3 __result, int noteLineIndex, NoteLineLayer noteLineLayer)
        {
            if (!Plugin.active || !(Precision.IsPrecise(noteLineIndex) || Precision.IsPrecise((int)noteLineLayer)))
            {
                return;
            }

            var x = Precision.LaneX(Precision.Lane(noteLineIndex), __instance.noteLinesCount, __instance.noteLinesDistance);
            var y = Precision.LayerY(Precision.Layer((int)noteLineLayer)) + StaticBeatmapObjectSpawnMovementData.kObstacleVerticalOffset;
            __result = __instance._rightVec * x + new Vector3(0f, y, 0f);
        }
    }

    // The game's HighestJumpPosYForLineLayer adds the jump offset to this.
    [HarmonyPatch(typeof(BeatmapObjectSpawnMovementData), nameof(BeatmapObjectSpawnMovementData.HighestJumpPosYForLineLayerWithoutJumpOffset))]
    internal static class BeatmapObjectSpawnMovementDataHighestJumpPosYForLineLayerWithoutJumpOffsetPatch
    {
        private static void Postfix(BeatmapObjectSpawnMovementData __instance, ref float __result, NoteLineLayer lineLayer)
        {
            var layer = (int)lineLayer;
            if (!Plugin.active || layer is >= 0 and <= 2)
            {
                return;
            }

            // Other layers continue from the upper and top jump heights, so precise layer 1000 jumps higher than layer 0.
            var distance = __instance._topLinesHighestJumpPosY - __instance._upperLinesHighestJumpPosY;
            __result = __instance._upperLinesHighestJumpPosY + (Precision.Layer(layer) - 1f) * distance;
        }
    }

    // The game places whole layers itself.
    [HarmonyPatch(typeof(StaticBeatmapObjectSpawnMovementData), nameof(StaticBeatmapObjectSpawnMovementData.LineYPosForLineLayer))]
    [HarmonyPatchCategory(Plugin.InlinablePatches)]
    internal static class StaticBeatmapObjectSpawnMovementDataLineYPosForLineLayerPatch
    {
        private static void Postfix(ref float __result, NoteLineLayer lineLayer)
        {
            var layer = (int)lineLayer;
            if (!Plugin.active || !Precision.IsPrecise(layer))
            {
                return;
            }

            __result = Precision.LayerY(Precision.Layer(layer));
        }
    }

    [HarmonyPatch(typeof(StaticBeatmapObjectSpawnMovementData), nameof(StaticBeatmapObjectSpawnMovementData.Get2DNoteOffset))]
    internal static class StaticBeatmapObjectSpawnMovementDataGet2DNoteOffsetPatch
    {
        private static void Postfix(ref Vector2 __result, int noteLineIndex, int noteLinesCount, NoteLineLayer noteLineLayer)
        {
            if (!Plugin.active || !(Precision.IsPrecise(noteLineIndex) || Precision.IsPrecise((int)noteLineLayer)))
            {
                return;
            }

            var x = Precision.LaneX(Precision.Lane(noteLineIndex), noteLinesCount, StaticBeatmapObjectSpawnMovementData.kNoteLinesDistance);
            __result = new Vector2(x, Precision.LayerY(Precision.Layer((int)noteLineLayer)));
        }
    }
}
