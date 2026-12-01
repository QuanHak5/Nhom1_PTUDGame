using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace BoxPusher.Editor
{
    [Flags]
    internal enum PreviewLayer
    {
        Terrain = 1 << 0,
        Player = 1 << 1,
        Crate = 1 << 2,
        Switch = 1 << 3,
        Gate = 1 << 4,
        Mirror = 1 << 5,
        Lift = 1 << 6,
        Enemy = 1 << 7,
        Boss = 1 << 8,
        Route = 1 << 9,
        Puzzle = 1 << 10,
        Reward = 1 << 11,
        All = (1 << 12) - 1
    }

    internal sealed class DungeonLevelPreviewData
    {
        internal sealed class Item
        {
            public readonly string Name;
            public readonly PreviewLayer Layer;
            public readonly Vector2 Position;
            public readonly Vector3[] Corners;
            public readonly Bounds Bounds;
            public readonly bool Conditional;
            public readonly bool HasCollider;
            public readonly bool ColliderEnabled;
            public readonly DungeonPositionAnchor? Anchor;

            public Item(string name, PreviewLayer layer, Vector2 position, Matrix4x4 world, Vector2 offset,
                Vector2 size, bool conditional, bool hasCollider = false, bool colliderEnabled = false,
                DungeonPositionAnchor? anchor = null)
            {
                Name = name;
                Layer = layer;
                Position = position;
                Conditional = conditional;
                HasCollider = hasCollider;
                ColliderEnabled = colliderEnabled;
                Anchor = anchor;
                Vector2 half = size * .5f;
                Corners = new[]
                {
                    world.MultiplyPoint3x4(offset + new Vector2(-half.x, -half.y)),
                    world.MultiplyPoint3x4(offset + new Vector2(-half.x, half.y)),
                    world.MultiplyPoint3x4(offset + new Vector2(half.x, half.y)),
                    world.MultiplyPoint3x4(offset + new Vector2(half.x, -half.y))
                };
                Bounds bounds = new(Corners[0], Vector3.zero);
                for (int i = 1; i < Corners.Length; i++)
                    bounds.Encapsulate(Corners[i]);
                Bounds = bounds;
            }
        }

        public readonly Item[] Items;
        public readonly Bounds Bounds;

        private DungeonLevelPreviewData(List<Item> items)
        {
            Items = items.ToArray();
            if (Items.Length == 0)
                throw new InvalidOperationException("DungeonFactory did not produce any preview geometry.");

            Bounds bounds = Items[0].Bounds;
            foreach (Item item in Items)
                bounds.Encapsulate(item.Bounds);
            Bounds = bounds;
        }

        public static DungeonLevelPreviewData Read(int level) => Read(level, false, out _);

        public static DungeonLevelPreviewData Read(int level, bool includeVisual, out DungeonLevelVisualPreview visual)
        {
            visual = null;
            if (level < 0 || level >= DungeonDesign.Count)
                throw new ArgumentOutOfRangeException(nameof(level));
            if (EditorApplication.isPlayingOrWillChangePlaymode)
                throw new InvalidOperationException("Preview is available in Edit Mode.");
            if (PrefabStageUtility.GetCurrentPrefabStage() != null)
                throw new InvalidOperationException("Return to the main Scene stage before previewing a level.");

            Scene original = SceneManager.GetActiveScene();
            UnityEngine.Object[] selection = Selection.objects;
            var random = UnityEngine.Random.state;
            Scene scratch = default;
            try
            {
                // Unity does not allow NewPreviewScene to become the active creation target.
                // Use an unsaved additive scene only for the synchronous factory call.
                scratch = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Additive);
                if (SceneManager.GetActiveScene() != scratch)
                    SceneManager.SetActiveScene(scratch);
                if (SceneManager.GetActiveScene() != scratch)
                    throw new InvalidOperationException("Could not isolate the generated level.");

                var root = new GameObject("RC6 preview extraction");
                root.SetActive(false);
                var factory = new DungeonFactory(root.transform, level);
                var anchors = factory.CollectPreviewAnchors();
                factory.Build();
                DungeonLevelPreviewData data = ReadItems(root, anchors);
                if (includeVisual)
                    visual = DungeonLevelVisualPreview.Capture(root.transform);
                return data;
            }
            finally
            {
                if (original.IsValid() && original.isLoaded && SceneManager.GetActiveScene() != original)
                    SceneManager.SetActiveScene(original);
                if (scratch.IsValid() && scratch.isLoaded)
                    EditorSceneManager.CloseScene(scratch, true);
                UnityEngine.Random.state = random;
                if (!SameSelection(selection, Selection.objects))
                    Selection.objects = selection;
            }
        }

        private static bool SameSelection(UnityEngine.Object[] before, UnityEngine.Object[] after)
        {
            if (before.Length != after.Length)
                return false;
            for (int i = 0; i < before.Length; i++)
                if (before[i] != after[i])
                    return false;
            return true;
        }

        private static DungeonLevelPreviewData ReadItems(GameObject root,
            IReadOnlyDictionary<Transform, DungeonPositionAnchor> anchors)
        {
            var items = new List<Item>();
            foreach (Transform at in root.GetComponentsInChildren<Transform>(true))
            {
                var actor = at.gameObject;
                var collider = actor.GetComponent<BoxCollider2D>();
                var sprite = actor.GetComponent<SpriteRenderer>();
                var layer = Classify(actor, collider, sprite);
                if (layer == 0)
                    continue;

                Vector2 offset = Vector2.zero;
                Vector2 size = Vector2.one * .45f;
                if (collider)
                {
                    offset = collider.offset;
                    size = collider.size;
                }
                else if (sprite && sprite.sprite)
                {
                    size = sprite.drawMode == SpriteDrawMode.Simple ? (Vector2)sprite.sprite.bounds.size : sprite.size;
                }
                bool conditional = (collider && !collider.enabled) || (sprite && !sprite.enabled);
                bool hasSolid = collider && !collider.isTrigger;
                items.Add(new Item(actor.name, layer, at.position, at.localToWorldMatrix, offset, size, conditional,
                    hasSolid, hasSolid && collider.enabled, anchors.TryGetValue(at, out var anchor) ? anchor : null));
            }

            foreach (DungeonRun run in root.GetComponentsInChildren<DungeonRun>(true))
            foreach (Vector3 ladder in run.LaddersV12)
            {
                float bottom = ladder.y - .55f;
                float top = ladder.z - .6f;
                var center = new Vector2(ladder.x, (bottom + top) * .5f);
                items.Add(new Item("Dây leo", PreviewLayer.Route, center,
                    Matrix4x4.Translate(center), Vector2.zero, new Vector2(.34f, top - bottom), false));
            }
            return new DungeonLevelPreviewData(items);
        }

        private static PreviewLayer Classify(GameObject actor, BoxCollider2D collider, SpriteRenderer sprite)
        {
            if (actor.TryGetComponent(out Player _))
                return PreviewLayer.Player;
            if (actor.TryGetComponent(out DungeonEnemy enemy))
                return enemy.IsBoss ? PreviewLayer.Boss : PreviewLayer.Enemy;
            if (actor.TryGetComponent(out DungeonRuneBox _))
                return PreviewLayer.Crate;
            if (actor.TryGetComponent(out DungeonSeal _) || actor.TryGetComponent(out DungeonRelay _))
                return PreviewLayer.Switch;
            if (actor.TryGetComponent(out DungeonArenaGate _) || actor.TryGetComponent(out DungeonPuzzleGate _))
                return PreviewLayer.Gate;
            if (actor.TryGetComponent(out CrystalPoweredLift _) || actor.TryGetComponent(out DungeonFerry _)
                || actor.TryGetComponent(out DungeonLiftAsc _) || actor.TryGetComponent(out MovingPlatform _))
                return PreviewLayer.Lift;
            if (actor.TryGetComponent(out DungeonSealReward _) || actor.TryGetComponent(out DungeonCrossing _)
                || actor.TryGetComponent(out CrystalShortcut _))
                return PreviewLayer.Route;
            if (actor.TryGetComponent(out DungeonArrowReceiver _) || actor.TryGetComponent(out DungeonCage _)
                || actor.TryGetComponent(out DungeonElementBarrier _) || actor.TryGetComponent(out CrystalChargeStation _)
                || actor.TryGetComponent(out DungeonTrap _))
                return PreviewLayer.Puzzle;
            if (actor.TryGetComponent(out DungeonBonusChest _))
                return PreviewLayer.Reward;

            string art = sprite && sprite.sprite ? sprite.sprite.name : string.Empty;
            if (art == "DGate" || art == "DPortal" || actor.name.StartsWith("GATE", StringComparison.Ordinal)
                || actor.name.StartsWith("EXIT", StringComparison.Ordinal))
                return PreviewLayer.Gate;
            if (art == "DMirror" || actor.name.StartsWith("Gương ", StringComparison.Ordinal))
                return PreviewLayer.Mirror;
            if (art.StartsWith("DSeal", StringComparison.Ordinal)
                || actor.name.StartsWith("Ấn phá giáp", StringComparison.Ordinal))
                return PreviewLayer.Switch;
            if (art == "DReceiver")
                return PreviewLayer.Puzzle;
            if (art.StartsWith("V11Chest", StringComparison.Ordinal) || art == "DChest"
                || actor.name == "L02-KEY-GLOW")
                return PreviewLayer.Reward;
            if (collider && !collider.isTrigger)
                return PreviewLayer.Terrain;
            return 0;
        }
    }
}
