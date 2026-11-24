using UnityEngine;

namespace BoxPusher
{
    public sealed class LevelDefinition
    {
        public string Title { get; }
        public string Hint { get; }
        public float Width { get; }
        public Vector2 Spawn { get; }
        public Vector2 Exit { get; }
        public Vector3[] Crates { get; }
        public Vector3[] Plates { get; }
        public Rect[] Platforms { get; }
        public float? GateX { get; }
        public Vector3? Lift { get; }
        public bool LatchFirstPlate { get; }

        // Crate z stores mass, plate z stores minimum mass, and lift z stores vertical travel.
        public LevelDefinition(string title, string hint, float width, Vector2 spawn, Vector2 exit,
            Vector3[] crates, Vector3[] plates, Rect[] platforms, float? gateX = null, Vector3? lift = null,
            bool latchFirstPlate = false)
        {
            Title = title;
            Hint = hint;
            Width = width;
            Spawn = spawn;
            Exit = exit;
            Crates = crates;
            Plates = plates;
            Platforms = platforms;
            GateX = gateX;
            Lift = lift;
            LatchFirstPlate = latchFirstPlate;
        }
    }

    public static class LevelCatalog
    {
        public const int Count = 6;
        public const float LightMass = 1.65f;
        public const float HeavyMass = 6f;
        public const float HeavyThreshold = 5f;
        public const float CrateHalfSize = 0.45f;

        public static readonly LevelDefinition[] Levels =
        {
            new("Intake Gate", "Leave the wooden crate on the amber plate.", 18f,
                new(2f, 0.63f), new(16.1f, 0f),
                new[] { new Vector3(4.6f, 0f, LightMass) },
                new[] { new Vector3(8.5f, 0f, 1f) }, System.Array.Empty<Rect>(), 13.8f),

            new("Quarry Ledge", "Move the crate to the ledge and jump from its top.", 18f,
                new(2f, 0.63f), new(16.1f, 1.88f),
                new[] { new Vector3(5.4f, 0f, LightMass) },
                System.Array.Empty<Vector3>(), new[] { new Rect(11f, 0f, 7f, 1.88f) }),

            new("Split Circuit", "Keep both pressure plates occupied to open the gate.", 23f,
                new(1.8f, 0.63f), new(20.8f, 0f),
                new[] { new Vector3(3.8f, 0f, LightMass), new Vector3(10.5f, 0f, LightMass) },
                new[] { new Vector3(6.6f, 0f, 1f), new Vector3(14.2f, 0f, 1f) },
                System.Array.Empty<Rect>(), 18f),

            new("Warehouse Return", "Hold E. Pull onto the far-left plate, then push back onto the other plate.", 20f,
                new(6.1f, 0.63f), new(2.1f, 0f),
                new[] { new Vector3(19.1f, 0f, LightMass) },
                new[] { new Vector3(9.2f, 0f, 1f), new Vector3(13.3f, 0f, 1f) },
                System.Array.Empty<Rect>(), 4.15f, latchFirstPlate: true),

            new("Load Rating", "The magenta plate requires the steel crate. Hold E to move it.", 24f,
                new(2f, 0.63f), new(21.7f, 0f),
                new[] { new Vector3(5.4f, 0f, LightMass), new Vector3(10.7f, 0f, HeavyMass) },
                new[] { new Vector3(15.3f, 0f, HeavyThreshold) }, System.Array.Empty<Rect>(), 18.8f),

            new("Freight Lift", "Power the lift, board it at floor level, and jump to the upper landing.", 21f,
                new(2f, 0.63f), new(19.3f, 3.62f),
                new[] { new Vector3(4.7f, 0f, LightMass) },
                new[] { new Vector3(8.25f, 0f, 1f) },
                new[] { new Rect(14.4f, 3.10f, 6.6f, 0.52f) }, lift: new Vector3(12.8f, 0.09f, 3.48f))
        };

        public static string SceneName(int level) => "Level" + (level + 1).ToString("00");
    }
}
