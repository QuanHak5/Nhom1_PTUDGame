using UnityEngine;
namespace BoxPusher
{
    public sealed class DungeonTorch:MonoBehaviour
    {
        private SpriteRenderer view;
        private void Awake(){view=GetComponent<SpriteRenderer>();}
        private void Update(){if(view)view.sprite=DemoArt.GetSprite("P16Torch"+Mathf.FloorToInt(Mathf.Repeat(Time.time*12+transform.position.x,12)));}
    }
}
