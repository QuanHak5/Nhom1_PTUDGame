using UnityEngine;
namespace BoxPusher
{
    public sealed class CrystalShortcut:MonoBehaviour
    {
        private DungeonRun run;private DungeonSeal source;private Vector3 ladder;private SpriteRenderer view;
        public void Setup(DungeonRun owner,DungeonSeal seal,Vector3 path){run=owner;source=seal;ladder=path;view=GetComponent<SpriteRenderer>();view.enabled=false;}
        private void Update(){if(!run||!source||!source.Lit)return;view.enabled=true;run.LaddersV12.Add(ladder);run.Notice("Đã mở thang tắt xuống cổng cuối!");enabled=false;}
    }
}
