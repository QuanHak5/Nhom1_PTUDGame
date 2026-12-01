using UnityEngine;
namespace BoxPusher
{
    // Sprite-based lighting for the two authored upgrades; no project lighting pipeline change.
    public sealed class LevelPuzzleGlow : MonoBehaviour
    {
        [SerializeField, Range(.05f,.7f)] private float intensity = .27f;
        [SerializeField, Range(.1f,5f)] private float pulseSpeed = 2f;
        private DungeonRuneBox box;
        private DungeonMirror mirror;
        private SpriteRenderer sprite;
        private Color tint;
        public void Setup(DungeonRuneBox crate,DungeonMirror circuit,Color color)
        {box=crate;mirror=circuit;tint=color;sprite=GetComponent<SpriteRenderer>();}
        private void Update()
        {
            if(!sprite)return;
            float progress=box ? box.Charged?1.5f:.65f : mirror ? mirror.Solved?1.5f :
                mirror.ReachedMirrors>0?1.15f:.55f : 1f;
            float alpha=intensity*progress*(.82f+.18f*Mathf.Sin(Time.time*pulseSpeed));
            sprite.color=new Color(tint.r,tint.g,tint.b,Mathf.Clamp01(alpha));
        }
    }
}
