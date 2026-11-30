using System;
using UnityEngine;

namespace BoxPusher
{
    public sealed class SceneFactory
    {
        public const string PlayerPrefab = "Player";
        public const string BoxPrefab = "WoodCrate";
        public const string EnergyPrefab = "EnergyCrate";
        public const string EnergySwitchPrefab = "EnergySocket";
        public const string HeavyPrefab = "SteelCrate";
        public const string SwitchPrefab = "PressureSwitch";
        public const string HeavySwitchPrefab = "HeavyPressureSwitch";
        public const string DoorPrefab = "SecurityDoor";
        public const string LiftPrefab = "FreightLift";
        public const string ExitPrefab = "ExitZone";
        public const string ManagerPrefab = "GameManager";

        public static readonly string[] PrefabNames =
        {
            PlayerPrefab, BoxPrefab, HeavyPrefab, EnergyPrefab, SwitchPrefab, HeavySwitchPrefab, EnergySwitchPrefab,
            DoorPrefab, LiftPrefab, ExitPrefab, ManagerPrefab
        };

        private const float GateHeight = 4.7f;
        private readonly Transform root;
        private readonly Func<string, Transform, GameObject> instantiatePrefab;

        public SceneFactory(Transform root, Func<string, Transform, GameObject> instantiatePrefab)
        {
            this.root = root;
            this.instantiatePrefab = instantiatePrefab;
        }

        public void CreateMenu()
        {
            AddCamera(new Vector3(8f, 3.35f, -10f), 4.1f);
            Backdrop(16f, 0);
            FactoryFloor("Foundation", new Rect(0f, -1f, 16f, 1f), 0);
            for (int i = 0; i < 4; i++)
            {
                Draw(root, "Cargo", "Crate", new Vector2(11.4f + i * 0.93f, 0.45f),
                    new Vector2(0.90f, 0.90f), 2);
            }

            Draw(root, "Stored steel", "HeavyCrate", new Vector2(14.18f, 1.36f),
                new Vector2(0.90f, 0.90f), 3);
            Actor(ManagerPrefab, Vector2.zero).GetComponent<GameManager>().Configure(-1, null);
        }

        public void CreateLevel(int index)
        {
            LevelDefinition level = LevelCatalog.Levels[index];
            Backdrop(level.Width, index);
            float edge = 0f;
            foreach (Rect pit in level.Pits)
            {
                if (pit.xMin > edge) FactoryFloor("Foundation", new Rect(edge, -1f, pit.xMin-edge, 1f), index);
                Draw(root, "Danger", "Hazard", new Vector2(pit.center.x, -0.8f), new Vector2(pit.width, 0.35f), 1, DemoArt.Rose, true);
                edge = pit.xMax;
            }
            if (edge < level.Width) FactoryFloor("Foundation", new Rect(edge, -1f, level.Width-edge, 1f), index);
            Solid("Left boundary", new Rect(-0.42f, 0f, 0.42f, 7f), "Beam", DemoArt.Chalk);
            Solid("Right boundary", new Rect(level.Width, 0f, 0.42f, 7f), "Beam", DemoArt.Chalk);
            foreach (Rect platform in level.Platforms)
                FactoryFloor("Landing", platform, index);

            GameObject playerObject = Actor(PlayerPrefab, level.Spawn);
            Player player = playerObject.GetComponent<Player>();
            GameManager game = Actor(ManagerPrefab, Vector2.zero).GetComponent<GameManager>();
            game.Configure(index, player);

            foreach (Vector3 crate in level.Crates)
                Actor(crate.z >= LevelCatalog.HeavyThreshold ? HeavyPrefab : Mathf.Approximately(crate.z, LevelCatalog.EnergyMass) ? EnergyPrefab : BoxPrefab,
                    new Vector2(crate.x, crate.y + LevelCatalog.CrateHalfSize + 0.03f));

            var switches = new PressureSwitch[level.Plates.Length];
            for (int i = 0; i < level.Plates.Length; i++)
            {
                Vector3 plate = level.Plates[i];
                switches[i] = Actor(plate.z >= LevelCatalog.HeavyThreshold ? HeavySwitchPrefab : Mathf.Approximately(plate.z, LevelCatalog.EnergyThreshold) ? EnergySwitchPrefab : SwitchPrefab,
                    new Vector2(plate.x, plate.y)).GetComponent<PressureSwitch>();
                if (i == 0 && level.LatchFirstPlate)
                    switches[i].LatchOnFirstPress();
            }

            Door gate = null;
            if (level.GateX.HasValue)
            {
                GameObject gateObject = Actor(DoorPrefab, new Vector2(level.GateX.Value, 0f));
                gate = gateObject.GetComponent<Door>();
                gate.SetTimer(level.GateSeconds);
                game.SetGate(gate);
                gate.Configure(switches, gateObject.transform.Find("Panel"),
                    gateObject.transform.Find("Header/Signal").GetComponent<SpriteRenderer>());
            }

            if (level.Lift.HasValue)
            {
                Vector3 lift = level.Lift.Value;
                Draw(root, "Lift tracks", "Beam", new Vector2(lift.x, lift.z * 0.5f),
                    new Vector2(1.24f, lift.z + 0.5f), -2, new Color32(114, 140, 156, 255), true);
                Actor(LiftPrefab, lift).GetComponent<MovingPlatform>()
                    .Configure(switches[0], new Vector2(0f, lift.z));
            }

            for (int i=0; i<3; i++)
            {
                float x = Mathf.Lerp(2.8f, level.Width-2.2f, (i+1)/4f);
                float y = 1.0f;
                foreach (Rect platform in level.Platforms)
                    if (x > platform.xMin && x < platform.xMax) y = platform.yMax + 0.65f;
                foreach (Rect pit in level.Pits)
                    if (x > pit.xMin-0.2f && x < pit.xMax+0.2f) x = pit.xMin-0.65f;
                if (level.GateX.HasValue && Mathf.Abs(x-level.GateX.Value)<0.9f) x += 1.1f;
                var gem = Draw(root, "Energy shard "+i, "Gem", new Vector2(x,y), new Vector2(.36f,.48f), 6);
                var trigger = gem.gameObject.AddComponent<BoxCollider2D>();
                trigger.isTrigger = true;
                trigger.size = new Vector2(.55f,.65f);
                gem.gameObject.AddComponent<EnergyShard>().Configure(game);
            }
            Actor(ExitPrefab, level.Exit).GetComponent<ExitZone>().Configure(game, gate);

            Camera camera = AddCamera(new Vector3(level.Width * 0.5f, 2.8f, -10f), 3.75f);
            camera.gameObject.AddComponent<FollowCamera>().Configure(player.transform, level.Width);
        }

        private GameObject Actor(string name, Vector2 at)
        {
            GameObject item = instantiatePrefab != null ? instantiatePrefab(name, root) : CreateActor(name, root);
            item.transform.localPosition = at;
            if (Application.isPlaying && item.TryGetComponent(out Rigidbody2D body))
                body.position = item.transform.position;
            return item;
        }

        public static GameObject CreateActor(string name, Transform parent = null)
        {
            GameObject item = Object(name, parent, Vector2.zero);
            switch (name)
            {
                case PlayerPrefab:
                    BoxCollider2D playerShape = item.AddComponent<BoxCollider2D>();
                    playerShape.size = new Vector2(0.68f, 1.10f);
                    playerShape.sharedMaterial = Resources.Load<PhysicsMaterial2D>("PlayerContact");
                    Body(item, 1f, Player.GravityScale, 0f);
                    DemoArt.Paint(item, "Worker", new Vector2(0.91f, 1.17f), 7);
                    item.AddComponent<Player>();
                    break;
                case BoxPrefab:
                case HeavyPrefab:
                case EnergyPrefab:
                    bool energy = name == EnergyPrefab;
                    bool heavy = name == HeavyPrefab;
                    var side = Vector2.one * (LevelCatalog.CrateHalfSize * 2f);
                    item.AddComponent<BoxCollider2D>().size = side;
                    Body(item, heavy ? LevelCatalog.HeavyMass : energy ? LevelCatalog.EnergyMass : LevelCatalog.LightMass, 2.5f, 1.1f);
                    DemoArt.Paint(item, heavy ? "HeavyCrate" : energy ? "EnergyCrate" : "Crate", side, 5);
                    item.AddComponent<Box>();
                    break;
                case SwitchPrefab:
                case HeavySwitchPrefab:
                case EnergySwitchPrefab:
                    bool energyPlate = name == EnergySwitchPrefab;
                    bool heavyPlate = name == HeavySwitchPrefab;
                    Draw(item.transform, "Housing", "Beam", new Vector2(0f, 0.04f), new Vector2(1.4f, 0.15f), 3);
                    SpriteRenderer plate = Draw(item.transform, "Lamp", "Solid", new Vector2(0f, 0.10f),
                        new Vector2(1.21f, 0.07f), 4, heavyPlate ? DemoArt.Rose : energyPlate ? DemoArt.Cyan : DemoArt.Amber);
                    item.AddComponent<PressureSwitch>().Configure(heavyPlate ? LevelCatalog.HeavyThreshold : energyPlate ? LevelCatalog.EnergyThreshold : 1f, plate);
                    break;
                case DoorPrefab:
                    var blocker = item.AddComponent<BoxCollider2D>();
                    blocker.offset = new Vector2(0f, GateHeight * 0.5f);
                    blocker.size = new Vector2(0.66f, GateHeight);
                    Transform panel = Object("Panel", item.transform, new Vector2(0f, GateHeight)).transform;
                    Draw(panel, "Steel slats", "Gate", new Vector2(0f, -GateHeight * 0.5f),
                        new Vector2(0.72f, GateHeight), 4, tiled: true);
                    SpriteRenderer header = Draw(item.transform, "Header", "Hazard", new Vector2(0f, GateHeight),
                        new Vector2(1.09f, 0.40f), 5);
                    SpriteRenderer light = Draw(header.transform, "Signal", "Solid", new Vector2(0f, -0.02f),
                        new Vector2(0.27f, 0.10f), 6, DemoArt.Rose);
                    item.AddComponent<Door>().Configure(Array.Empty<PressureSwitch>(), panel, light);
                    break;
                case LiftPrefab:
                    item.AddComponent<BoxCollider2D>().size = new Vector2(2.6f, 0.17f);
                    Rigidbody2D lift = item.AddComponent<Rigidbody2D>();
                    lift.bodyType = RigidbodyType2D.Kinematic;
                    lift.interpolation = RigidbodyInterpolation2D.Interpolate;
                    DemoArt.Paint(item, "Hazard", new Vector2(2.65f, 0.25f), 4, tiled: true);
                    item.AddComponent<MovingPlatform>();
                    break;
                case ExitPrefab:
                    var trigger = item.AddComponent<BoxCollider2D>();
                    trigger.isTrigger = true;
                    trigger.offset = new Vector2(0f, 0.85f);
                    trigger.size = new Vector2(0.74f, 1.65f);
                    Draw(item.transform, "Exit marker", "Exit", new Vector2(0f, 0.93f),
                        new Vector2(1.28f, 1.86f), 2);
                    item.AddComponent<ExitZone>();
                    break;
                case ManagerPrefab:
                    item.AddComponent<GameManager>();
                    item.AddComponent<DemoAudio>();
                    break;
                default:
                    throw new ArgumentException("Unknown demo prefab " + name, nameof(name));
            }

            return item;
        }

        private Camera AddCamera(Vector3 position, float size)
        {
            GameObject item = Object("Main Camera", root, position);
            item.tag = "MainCamera";
            Camera camera = item.AddComponent<Camera>();
            camera.orthographic = true;
            camera.orthographicSize = size;
            camera.clearFlags = CameraClearFlags.SolidColor;
            camera.backgroundColor = new Color32(14, 24, 34, 255);
            item.AddComponent<AudioListener>();
            return camera;
        }

        private void FactoryFloor(string name, Rect rect, int index)
        {
            Color tone = (index == 1 || index == 6) ? new Color32(181, 177, 193, 255) : new Color32(186, 219, 223, 255);
            Solid(name, rect, (index == 1 || index == 6) ? "Rock" : "Deck", tone);
            Draw(root, name + " lip", index < 2 ? "RockLip" : "Hazard",
                new Vector2(rect.center.x, rect.yMax - 0.075f), new Vector2(rect.width, 0.15f), 1,
                tiled: true);
        }

        private void Solid(string name, Rect rect, string art, Color tint)
        {
            var graphic = Draw(root, name, art, rect.center, rect.size, 0, tint, true);
            graphic.gameObject.AddComponent<BoxCollider2D>().size = rect.size;
        }

        private void Backdrop(float width, int index)
        {
            bool mine = index == 1 || index == 6;
            Color wall = mine ? new Color32(142, 159, 175, 255) : index >= 7 ? new Color32(133, 157, 212, 255) : new Color32(146, 184, 199, 255);
            Draw(root, "Rear wall", mine ? "Cavern" : "Wall", new Vector2(width * 0.5f, 3.5f),
                new Vector2(width + 9f, 9f), -10, wall, true).gameObject.AddComponent<AmbientBackdrop>();
            Draw(root, "Service pipe", "Solid", new Vector2(width * 0.5f, 4.94f),
                new Vector2(width + 2f, 0.32f), -8, new Color32(44, 66, 77, 255));
            Draw(root, "Pipe edge", "Solid", new Vector2(width * 0.5f, 5.10f),
                new Vector2(width + 2f, 0.06f), -7, new Color32(72, 101, 104, 255));

            for (float x = 0.65f; x < width; x += 3.45f)
            {
                Draw(root, "Support", "Beam", new Vector2(x, 3.44f), new Vector2(0.44f, 7f), -6,
                    new Color32(95, 128, 140, 255), true);
                Draw(root, "Wall lamp", "Lamp", new Vector2(x + 0.73f, 4.45f),
                    new Vector2(0.55f, 0.52f), -5);
            }

            for (float x = 2.5f; x < width; x += 5.6f)
            {
                Draw(root, "Wall recess", mine ? "Seam" : "Vent", new Vector2(x, 1.49f),
                    new Vector2(1.45f, 1.32f), -7, new Color32(129, 161, 166, 255));
            }

            if (index == 3)
            {
                for (int i = 0; i < 3; i++)
                {
                    float y = 0.82f + i * 0.93f;
                    Draw(root, "Warehouse rack", "Beam", new Vector2(16.9f, y - 0.55f),
                        new Vector2(4.7f, 0.14f), -4, new Color32(133, 166, 171, 255), true);
                    Draw(root, "Stored cargo", "Crate", new Vector2(18.4f - i * 0.97f, y - 0.03f),
                        new Vector2(0.89f, 0.89f), -4, new Color32(128, 123, 129, 255));
                }
            }
        }

        private static Rigidbody2D Body(GameObject item, float mass, float gravity, float damping)
        {
            Rigidbody2D body = item.AddComponent<Rigidbody2D>();
            body.mass = mass;
            body.gravityScale = gravity;
            body.linearDamping = damping;
            body.constraints = RigidbodyConstraints2D.FreezeRotation;
            body.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
            body.interpolation = RigidbodyInterpolation2D.Interpolate;
            return body;
        }

        private static SpriteRenderer Draw(Transform parent, string label, string asset, Vector2 position,
            Vector2 size, int order, Color? tint = null, bool tiled = false)
            => DemoArt.Paint(Object(label, parent, position), asset, size, order, tint, tiled);

        private static GameObject Object(string name, Transform parent, Vector3 position)
        {
            var item = new GameObject(name);
            item.transform.SetParent(parent, false);
            item.transform.localPosition = position;
            return item;
        }
    }
}
