using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace BoxPusher
{
    public static class DemoArt
    {
        public static readonly Color Ink = new Color32(12, 19, 27, 255);
        public static readonly Color Teal = new Color32(93, 236, 201, 255);
        public static readonly Color Cyan = new Color32(65, 205, 255, 255);
        public static readonly Color Amber = new Color32(255, 193, 97, 255);
        public static readonly Color Rose = new Color32(255, 111, 147, 255);
        public static readonly Color Chalk = new Color32(228, 241, 239, 255);
        private static readonly Dictionary<string, Sprite> sprites = new();
        private static Material unlitMaterial;
        private static readonly HashSet<string> missing = new();
        private static Sprite placeholder;
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetCache(){sprites.Clear();missing.Clear();unlitMaterial=null;placeholder=null;}

        public static Sprite GetSprite(string name)
        {
            if (string.IsNullOrEmpty(name)) return null;
            if (sprites.TryGetValue(name, out Sprite graphic) && graphic) return graphic;
            if (missing.Contains(name)) return null;
            graphic = Resources.Load<Sprite>("Art/" + name);
            if (graphic)
            {
                sprites[name] = graphic;
                if ((Application.isEditor || Debug.isDebugBuild) && PlayerPrefs.GetInt("BPA.RC3.AssetTrace", 0) != 0)
                    Debug.Log("[RC3 Asset] Art/" + name);
            }
            else if (missing.Add(name)) Debug.LogWarning("[RC3] Missing sprite Art/" + name);
            return graphic;
        }

        public static SpriteRenderer Paint(GameObject target, string name, Vector2 size, int order,
            Color? tint = null, bool tiled = false)
        {
            Sprite graphic = GetSprite(name);
            bool absent = !graphic;
            if (absent){
                if(!placeholder) placeholder=Sprite.Create(Texture2D.whiteTexture,new Rect(0,0,Texture2D.whiteTexture.width,Texture2D.whiteTexture.height),new Vector2(.5f,.5f),Texture2D.whiteTexture.width,0,SpriteMeshType.FullRect);
                graphic=placeholder;
            }

            var renderer = target.AddComponent<SpriteRenderer>();
            if (!unlitMaterial)
            {
                if (GraphicsSettings.currentRenderPipeline == null)
                {
                    Shader shader = Shader.Find("Sprites/Default");
                    if(shader) unlitMaterial = new Material(shader);
                }
                if(!unlitMaterial) unlitMaterial = Resources.Load<Material>("Art/SpriteUnlit");
            }
            renderer.sharedMaterial = unlitMaterial;
            renderer.sprite = graphic;
            renderer.drawMode = tiled ? SpriteDrawMode.Tiled : SpriteDrawMode.Sliced;
            renderer.size = size;
            renderer.sortingOrder = order;
            renderer.color = absent ? Color.magenta : (tint ?? Color.white);
            return renderer;
        }
    }
}
