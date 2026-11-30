using UnityEngine;
namespace BoxPusher
{
    public sealed class LevelCircuitIndicator : MonoBehaviour
    {
        private DungeonMirror circuit;
        private SpriteRenderer sprite;
        public void Setup(DungeonMirror mirror) { circuit = mirror; sprite = GetComponent<SpriteRenderer>(); }
        private void Update()
        {
            if (!circuit || !sprite) return;
            sprite.color = circuit.Solved ? new Color(.25f,1f,.4f,.85f) :
                circuit.ReachedMirrors > 0 ? new Color(1f,.7f,.2f,.65f) : new Color(1f,.2f,.2f,.5f);
        }
    }
}
