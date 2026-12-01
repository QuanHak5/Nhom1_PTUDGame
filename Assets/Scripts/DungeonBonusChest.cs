using UnityEngine;
namespace BoxPusher
{
    public sealed class DungeonBonusChest:MonoBehaviour
    {
        private DungeonRun run;
        private SpriteRenderer view;
        private int reward;
        private bool opened;private DungeonRoom room;public DungeonSeal RequiredSeal;
        internal DungeonRelay RequiredRelay {get;set;}
        private bool Ready=>room&&room.ExplorationCleared&&(!RequiredSeal||RequiredSeal.Lit)&&(!RequiredRelay||RequiredRelay.Lit);
        public void Setup(DungeonRun owner,int gold,DungeonRoom source){run=owner;room=source;reward=gold;view=GetComponent<SpriteRenderer>();view.enabled=false;}
        public bool Nearby => Ready && !opened && Vector2.Distance(run.Hero.transform.position,transform.position)<=1.45f;
        private void Update(){if(Ready)view.enabled=true;}
        public bool TryOpen()
        {
            if(!Nearby||!run.CanTarget(transform.position))return false;
            opened=true;view.sprite=DemoArt.GetSprite("DChestOpen");run.Gain(reward);run.RestoreMana(20);DemoAudio.Play("V11Treasure");run.Notice("Rương bí mật +"+reward+" vàng!");run.Burst(transform.position,new Color32(255,219,86,255));return true;
        }
    }
}
