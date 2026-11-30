using System;
using System.Collections.Generic;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;

namespace BoxPusher.Editor
{
    internal sealed class DungeonLevelVisualPreview : IDisposable
    {
        private const HideFlags ArtFlags = HideFlags.HideInHierarchy | HideFlags.NotEditable;

        private readonly Scene scene;
        private readonly ulong privateMask;
        private readonly List<(SpriteRenderer Renderer, bool Mist)> backdrops = new();
        private (Vector2 Position, float HalfHeight, float Aspect)? cameraFrame;
        private bool visible;

        internal Scene ArtScene => scene;

        private DungeonLevelVisualPreview(Scene scene)
        {
            this.scene = scene;
            privateMask = EditorSceneManager.GetSceneCullingMask(scene);
        }

        internal static DungeonLevelVisualPreview Capture(Transform source)
        {
            Scene scene = EditorSceneManager.NewPreviewScene();
            var preview = new DungeonLevelVisualPreview(scene);
            try
            {
                // Created during extraction, when the isolated additive scene is active.
                var art = new GameObject("RC6 Visual Preview");
                SceneManager.MoveGameObjectToScene(art, scene);
                art.hideFlags = ArtFlags;
                preview.CopyChildren(source, art.transform);
                return preview;
            }
            catch
            {
                preview.Dispose();
                throw;
            }
        }

        private void CopyChildren(Transform source, Transform parent)
        {
            foreach (Transform child in source)
            {
                if (!child.gameObject.activeSelf)
                    continue;

                var renderer = child.GetComponent<SpriteRenderer>();
                bool hasSprite = renderer && renderer.enabled && !renderer.forceRenderingOff && renderer.sprite;
                if (!hasSprite && child.childCount == 0)
                    continue;

                var copy = new GameObject(child.name) { layer = child.gameObject.layer };
                // Parenting cannot move a GameObject across a preview scene boundary.
                SceneManager.MoveGameObjectToScene(copy, scene);
                copy.hideFlags = ArtFlags;
                Transform target = copy.transform;
                target.SetParent(parent, false);
                target.SetLocalPositionAndRotation(child.localPosition, child.localRotation);
                target.localScale = child.localScale;
                if (hasSprite)
                {
                    SpriteRenderer sprite = CopySprite(renderer, copy);
                    // Player.Awake is intentionally skipped during extraction.
                    if (child.TryGetComponent(out Player _))
                        Player.PaintDungeonIdle(sprite);
                    if (child.TryGetComponent(out DungeonGlow glow))
                    {
                        Color color = sprite.color;
                        color.a = glow.OpacityAt(0f);
                        sprite.color = color;
                    }
                    if (child.TryGetComponent(out DungeonBackdrop backdrop))
                        backdrops.Add((sprite, backdrop.IsMist));
                }
                CopyChildren(child, target);
            }
        }

        private static SpriteRenderer CopySprite(SpriteRenderer source, GameObject target)
        {
            var copy = target.AddComponent<SpriteRenderer>();
            copy.sharedMaterial = source.sharedMaterial;
            copy.sprite = source.sprite;
            copy.color = source.color;
            copy.flipX = source.flipX;
            copy.flipY = source.flipY;
            copy.drawMode = source.drawMode;
            copy.tileMode = source.tileMode;
            copy.adaptiveModeThreshold = source.adaptiveModeThreshold;
            if (source.drawMode != SpriteDrawMode.Simple)
                copy.size = source.size;
            copy.maskInteraction = source.maskInteraction;
            copy.spriteSortPoint = source.spriteSortPoint;
            copy.sortingLayerID = source.sortingLayerID;
            copy.sortingOrder = source.sortingOrder;
            return copy;
        }

        internal void SetVisible(bool show)
        {
            if (visible == show || !scene.IsValid())
                return;

            visible = show;
            EditorSceneManager.SetSceneCullingMask(scene, show
                ? SceneCullingMasks.MainStageSceneViewObjects
                : privateMask);
            if (show)
            {
                RenderPipelineManager.beginCameraRendering += BeforeScriptableCamera;
                Camera.onPreCull += BeforeCamera;
            }
            else
            {
                RenderPipelineManager.beginCameraRendering -= BeforeScriptableCamera;
                Camera.onPreCull -= BeforeCamera;
            }
        }

        private void BeforeScriptableCamera(ScriptableRenderContext context, Camera view) => BeforeCamera(view);

        private void BeforeCamera(Camera view)
        {
            if (view.cameraType != CameraType.SceneView || !view.orthographic)
                return;

            // Each Scene View gets the same framing math as the runtime orthographic camera.
            var frame = (Position: (Vector2)view.transform.position, HalfHeight: view.orthographicSize, Aspect: view.aspect);
            if (cameraFrame == frame)
                return;

            foreach (var (renderer, mist) in backdrops)
                DungeonBackdrop.Frame(renderer, frame.Position, frame.HalfHeight, frame.Aspect, mist);
            cameraFrame = frame;
        }

        public void Dispose()
        {
            SetVisible(false);
            if (scene.IsValid())
                EditorSceneManager.ClosePreviewScene(scene);
        }
    }
}
