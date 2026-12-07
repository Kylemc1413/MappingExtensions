namespace MappingExtensions
{
    // Precise values (1000 or more, -1000 or less) are in thousandths of a lane or layer, with 1000 as lane or layer 0.
    internal static class Precision
    {
        internal static bool IsPrecise(int value)
        {
            return value is >= 1000 or <= -1000;
        }

        // Also used for wall widths; -1000 is lane 0, like 1000.
        internal static float Lane(int lineIndex)
        {
            if (!IsPrecise(lineIndex))
            {
                return lineIndex;
            }

            if (lineIndex <= -1000)
            {
                lineIndex += 2000;
            }

            return lineIndex / 1000f - 1f;
        }

        // Unlike lanes, -1000 is layer -2.
        internal static float Layer(int lineLayer)
        {
            return IsPrecise(lineLayer) ? lineLayer / 1000f - 1f : lineLayer;
        }

        // Distance of a lane from the middle, as the game places notes.
        internal static float LaneX(float lane, int laneCount, float laneDistance)
        {
            return (-(laneCount - 1) * 0.5f + lane) * laneDistance;
        }

        // The game spaces its layers evenly.
        internal static float LayerDistance =>
            StaticBeatmapObjectSpawnMovementData.LineYPosForLineLayer(NoteLineLayer.Upper) - StaticBeatmapObjectSpawnMovementData.LineYPosForLineLayer(NoteLineLayer.Base);

        internal static float LayerY(float layer)
        {
            return StaticBeatmapObjectSpawnMovementData.LineYPosForLineLayer(NoteLineLayer.Base) + layer * LayerDistance;
        }
    }
}
