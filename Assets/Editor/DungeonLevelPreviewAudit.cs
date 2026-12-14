using System;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace BoxPusher.Editor
{
    public static class DungeonLevelPreviewAudit
    {
        [MenuItem("Tools/Box Pusher Dungeon/Validate Level Preview")]
        public static void Run()
        {
            var source = CaptureScenes();
            Scene active = SceneManager.GetActiveScene();
            var selection = Selection.objects;
            float timeScale = Time.timeScale;
            int difficulty = DungeonDifficulty.Current;
            int previewScenes = EditorSceneManager.previewSceneCount;

            for (int level = 0; level < DungeonDesign.Count; level++)
            {
                string name = DungeonDesign.Scene(level);
                DungeonLevelPreviewData data = DungeonLevelPreviewData.Read(level, true, out var visual);
                using (visual)
                    CheckVisual(visual, name, DungeonDesign.Biomes[level]);
                Require(EditorSceneManager.previewSceneCount == previewScenes, name + " releases its Visual Preview scene");
                Require(data.Items.Count(item => item.Layer == PreviewLayer.Player) == 1, name + " player spawn");
                Require(data.Items.Count(item => item.Layer == PreviewLayer.Crate) ==
                    DungeonDesign.First[level].Length + DungeonDesign.Second[level].Length +
                    (level < 2 ? 1 : 0) + (DungeonDesign.HasBoss(level, 1) ? 1 : 0) + (level == 6 ? 2 : level == 7 ? 1 : 0), name + " crates");
                Require(Has(data, PreviewLayer.Terrain) && Has(data, PreviewLayer.Switch)
                    && Has(data, PreviewLayer.Gate) && Has(data, PreviewLayer.Enemy)
                    && Has(data, PreviewLayer.Route) && Has(data, PreviewLayer.Reward), name + " required layers");
                Require(Has(data, PreviewLayer.Mirror) == (level >= 2), name + " mirrors");
                Require(Has(data, PreviewLayer.Lift) == (level == 2 || level == 5), name + " lift or ferry");
                Require(Has(data, PreviewLayer.Boss) == DungeonDesign.HasBoss(level, 1), name + " boss");
                var anchors = data.Items.Where(item => item.Anchor.HasValue).ToArray();
                Require(anchors.Length == (level == 0 ? 3 : level == 1 ? 4 : 1)
                    && anchors.Select(item => item.Anchor.Value.Id).Distinct().Count() == anchors.Length,
                    name + " unique editable positions");
                Require(DungeonLevelOverrides.Load(level), name + " has a per-level override asset");
                Require(data.Items.All(item => item.Bounds.size.x > 0f && item.Bounds.size.y > 0f),
                    name + " marker sizes");
                Require(source.SequenceEqual(CaptureScenes()) && active == SceneManager.GetActiveScene(),
                    name + " preserves loaded scenes, roots, and dirty flags");
                Require(selection.SequenceEqual(Selection.objects), name + " preserves selection");
                Require(Mathf.Approximately(timeScale, Time.timeScale) && difficulty == DungeonDifficulty.Current,
                    name + " preserves runtime globals");
                Debug.Log("RC6 Level Preview audit passed " + name + " with " + data.Items.Length + " markers.");
            }
            Debug.Log("RC6 Level Preview audit passed schematic and visual checks for all ten levels.");
        }

        private static void CheckVisual(DungeonLevelVisualPreview preview, string level, string biome)
        {
            Scene art = preview.ArtScene;
            Require(EditorSceneManager.IsPreviewScene(art), level + " has an isolated visual scene");
            GameObject root = art.GetRootGameObjects().Single();
            var sprites = root.GetComponentsInChildren<SpriteRenderer>();
            Require(root.GetComponentsInChildren<Component>().All(component => component is Transform or SpriteRenderer),
                level + " visual scene only contains transforms and SpriteRenderers");

            var backgrounds = new[]
            {
                ("R1Far" + biome, -30), ("P15Mid" + biome, -23), ("R1Atmos" + biome, -19),
                ("P16Fore" + biome, -17), ("V08Mist", -15)
            };
            foreach (var (asset, order) in backgrounds)
                Require(sprites.Any(sprite => sprite.sprite && sprite.sprite.name == asset && sprite.sortingOrder == order),
                    level + " uses the expected background sprite and order for " + asset);
            Require(sprites.Any(sprite => sprite.drawMode == SpriteDrawMode.Tiled), level + " has tiled sprites");

            preview.SetVisible(true);
            ulong mask = EditorSceneManager.GetSceneCullingMask(art);
            Require((mask & SceneCullingMasks.MainStageSceneViewObjects) != 0 &&
                (mask & SceneCullingMasks.GameViewObjects) == 0, level + " art is only visible in Scene View");
        }

        private static (Scene Scene, int Roots, bool Dirty)[] CaptureScenes()
        {
            var result = new (Scene, int, bool)[SceneManager.sceneCount];
            for (int i = 0; i < result.Length; i++)
            {
                Scene scene = SceneManager.GetSceneAt(i);
                result[i] = (scene, scene.rootCount, scene.isDirty);
            }
            return result;
        }

        private static bool Has(DungeonLevelPreviewData data, PreviewLayer layer)
            => data.Items.Any(item => item.Layer == layer);

        private static void Require(bool condition, string check)
        {
            if (!condition)
                throw new InvalidOperationException("RC6 Level Preview audit failed: " + check);
        }
    }
}
