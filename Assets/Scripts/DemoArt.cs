using System.Collections.Generic;
using UnityEngine;

namespace BoxPusher
{
    public static class DemoArt
    {
        public static readonly Color Ink = new Color32(12, 19, 27, 255);
        public static readonly Color Teal = new Color32(93, 236, 201, 255);
        public static readonly Color Amber = new Color32(255, 193, 97, 255);
        public static readonly Color Rose = new Color32(255, 111, 147, 255);
        public static readonly Color Chalk = new Color32(228, 241, 239, 255);
        private static readonly Dictionary<string, Sprite> sprites = new();
        private static Material unlitMaterial;

        public static SpriteRenderer Paint(GameObject target, string name, Vector2 size, int order,
            Color? tint = null, bool tiled = false)
        {
            if (!sprites.TryGetValue(name, out Sprite graphic) || !graphic)
            {
                graphic = Resources.Load<Sprite>("Art/" + name);
                if (!graphic)
                    graphic = Sprite.Create(Texture2D.whiteTexture,
                        new Rect(0, 0, Texture2D.whiteTexture.width, Texture2D.whiteTexture.height),
                        new Vector2(0.5f, 0.5f), Texture2D.whiteTexture.width, 0, SpriteMeshType.FullRect);
                sprites[name] = graphic;
            }

            var renderer = target.AddComponent<SpriteRenderer>();
            if (!unlitMaterial)
                unlitMaterial = Resources.Load<Material>("Art/SpriteUnlit");
            renderer.sharedMaterial = unlitMaterial;
            renderer.sprite = graphic;
            renderer.drawMode = tiled ? SpriteDrawMode.Tiled : SpriteDrawMode.Sliced;
            renderer.size = size;
            renderer.sortingOrder = order;
            renderer.color = tint ?? Color.white;
            return renderer;
        }
    }
}
