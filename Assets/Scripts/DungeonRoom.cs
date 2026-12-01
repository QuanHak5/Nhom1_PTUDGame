using System.Collections.Generic;
using UnityEngine;
namespace BoxPusher
{
    public sealed class DungeonRoom : MonoBehaviour
    {
        public readonly List<DungeonSeal> Seals=new();
        public readonly List<DungeonEnemy> Enemies=new();
        private int liveBolts20;
        public bool CanFire20=>liveBolts20<(BossReady&&BossPuzzle?24:14);
        public void RegisterBolt20(){liveBolts20++;}
        public void ReleaseBolt20(){liveBolts20=Mathf.Max(0,liveBolts20-1);}
        public bool CanAttack20(DungeonEnemy caller){if(caller.IsBoss)return true;int count=0;foreach(var e in Enemies)if(e&&e!=caller&&e.Alive&&e.AttackBusy20)count++;return count<DungeonDifficulty.AttackSlots(Run.Level);}
        public float SeparationRC4(DungeonEnemy self,Vector2 pos){float force=0;foreach(var e in Enemies){if(!e||e==self||!e.Alive||e.IsBoss||e.KindRC4==Foe.Bat)continue;Vector2 delta=pos-(Vector2)e.transform.position;if(Mathf.Abs(delta.y)>.55f||Mathf.Abs(delta.x)>.68f)continue;force+=(Mathf.Abs(delta.x)<.01f?(Enemies.IndexOf(self)<Enemies.IndexOf(e)?-1:1):Mathf.Sign(delta.x))*(.68f-Mathf.Abs(delta.x))*2f;}return Mathf.Clamp(force,-1.1f,1.1f);}
        public bool TryGuardPointRC4(DungeonEnemy self,Vector2 hero,out float x){x=0;float best=4f;foreach(var e in Enemies){if(!e||!e.Alive||e==self||(e.KindRC4!=Foe.Archer&&e.KindRC4!=Foe.Mage))continue;Vector2 at=e.transform.position;float d=Vector2.Distance(self.transform.position,at);if(d>=best||Mathf.Abs(at.y-self.transform.position.y)>.6f)continue;best=d;x=at.x+Mathf.Sign(hero.x-at.x)*1.3f;}return best<4f;}
        public DungeonBossPuzzle BossPuzzle{get;set;}
        public DungeonRun Run {get; private set;}
        public float StartX {get; private set;}
        public float EndX {get; private set;}
        public int Index {get; private set;}
        public bool Ordered {get; private set;}
        public bool ChestOpened {get; private set;}
        public bool Open {get; private set;}
        public int Defeated {get; private set;}
        public int LitCount {get; private set;}
        public bool ChestVisible=>chest&&chest.enabled;
        private readonly List<DungeonCage> cages=new();
        private readonly HashSet<int> keys=new();
        private readonly Dictionary<int,DungeonSeal> sealKeys=new();
        public void LinkKey(int id,DungeonSeal source){if(source)sealKeys[id]=source;}
        public bool IsSealKey(int id)=>sealKeys.ContainsKey(id);
        private readonly HashSet<int> releasedKeys=new();
        private readonly Dictionary<DungeonEnemy,List<int>> carriers=new();
        public void AssignKeys(){for(int id=0;id<cages.Count;id++){if(sealKeys.ContainsKey(id)||Enemies.Count==0)continue;var normal=Enemies.FindAll(e=>e&&!e.IsBoss);if(normal.Count==0)continue;var e=normal[normal.Count-1-id%normal.Count];if(!carriers.TryGetValue(e,out var list)){list=new List<int>();carriers[e]=list;}list.Add(id);e.MarkKeyCarrier();}}
        private readonly Dictionary<int,DungeonLoot> keyDrops=new();
        public int KeyCount=>keys.Count;
        public int CageCount=>cages.Count;
        public int AssignedKeyCount{get{int n=sealKeys.Count;foreach(var a in carriers.Values)n+=a.Count;return n;}}
        public bool HasKey=>keys.Count>=cages.Count;
        public bool NeedsKey=>cages.Count>0;
        public int RegisterCage(DungeonCage cage){cages.Add(cage);return cages.Count-1;}
        public bool HasCageKey(int id)=>keys.Contains(id);
        private void EnsureKeys(){for(int id=0;id<cages.Count;id++){if(sealKeys.TryGetValue(id,out var source)){if(!source||!source.Lit)continue;}else if(!ExplorationCleared&&!releasedKeys.Contains(id))continue;if(keys.Contains(id))continue;if(keyDrops.TryGetValue(id,out var drop)&&drop)continue;Vector2 pos=source?(Vector2)source.transform.position+new Vector2(.85f,.85f):(elevatedKey.HasValue?elevatedKey.Value+Vector2.right*(id*.35f):chestPosition+new Vector2(-.55f-id*.58f,.30f));keyDrops[id]=Drop(0,true,pos,id);}}
        public void CollectKey(int id){if(id<0||id>=cages.Count)return;if(keys.Add(id)){Run.Notice("Đã nhặt chìa khóa "+(id+1)+" của phòng "+(Index+1)+". Nhấp chuột trái gần lồng vàng.");}}
        public bool Cleared => Defeated>=Enemies.Count;
        public bool ExplorationCleared {get{foreach(var e in Enemies)if(e&&e.Alive&&!e.IsBoss)return false;return true;}}
        public bool BossReady=>ExplorationCleared&&LitCount>=Seals.Count;
        public bool ChestNearby => ExplorationCleared && !ChestOpened && Vector2.Distance(Run.Hero.transform.position,chestPosition)<=1.75f;
        private BoxCollider2D blocker;
        private SpriteRenderer gate, chest;
        private Vector2 chestPosition;
        private Vector2? elevatedKey;
        public void SetElevatedKey(Vector2 p){elevatedKey=p;}
        private int reward;
        private float gateMotion;
        public void Setup(DungeonRun owner,int index,float start,float end,bool ordered)
        {Run=owner;Index=index;StartX=start;EndX=end;Ordered=ordered;}
        public void SetGate(BoxCollider2D col,SpriteRenderer sprite){blocker=col;gate=sprite;}
        public void SetChest(SpriteRenderer sprite,Vector2 position,int gold){chest=sprite;chestPosition=position;reward=gold;chest.enabled=false;}
        public bool CanSeal(int number)=>!Ordered || number==LitCount;
        public void OnSeal(){LitCount++;EnsureKeys();if(Run.Level==8||Run.Level==9){Run.Notice("Mạch phòng "+(Index+1)+" • "+LitCount+"/"+Seals.Count+" ấn đã neo"+(LitCount==Seals.Count?" • Mạch hoàn tất!":""));}
            else Run.Notice("Đã kích hoạt ấn! "+LitCount+"/"+Seals.Count);}
        public void OnKill(int gold,Vector2 pos,DungeonEnemy enemy=null)
        {
            Defeated++;if(enemy&&carriers.TryGetValue(enemy,out var ids)){foreach(int id in ids)releasedKeys.Add(id);EnsureKeys();Run.Notice("Quái giữ chìa đã bị hạ! Tìm chìa khóa vàng ở kho tầng cao.");}Drop(gold,false,new Vector2(Mathf.Clamp(pos.x,StartX+1,EndX-1),Run.Level==2?pos.y:Mathf.Min(pos.y,.78f)));Run.Burst(pos,new Color32(255,206,82,255));
            if(ExplorationCleared&&!chest.enabled){chest.enabled=true;Run.Burst(chestPosition,new Color32(255,215,90,255),18);DemoAudio.Play("ChestReveal");Run.Notice("Đã dọn sạch phòng! Rương kho báu xuất hiện.");EnsureKeys();}
        }
        private DungeonLoot Drop(int gold,bool key,Vector2 position,int keyId=-1)
        {
            var o=new GameObject(key?"Chìa khóa":"Vàng rơi");o.transform.SetParent(transform,false);o.transform.position=position;
            DemoArt.Paint(o,key?"DKey":"DCoin",key?new Vector2(.47f,.38f):Vector2.one*.38f,8);
            var loot=o.AddComponent<DungeonLoot>();loot.Setup(this,gold,key,position,keyId);return loot;
        }
        public bool TryChest()
        {
            if(!ChestNearby||!Run.CanTarget(chestPosition)) return false;
            if(!ExplorationCleared){Run.Notice("Hạ hết quái trong phòng để mở rương.");return true;}
            ChestOpened=true;chest.sprite=DemoArt.GetSprite("DChestOpen");Run.Gain(reward);Run.RestoreMana(45);Run.Heal(Run.Level<3?3:2);
            DemoAudio.Play("Chest");Run.Notice("Rương thưởng +"+reward+" vàng, hồi máu và mana");Run.Burst(chestPosition,new Color32(255,220,90,255));return true;
        }
        private void Update()
        {
            if(!Run||!Run.Active)return;EnsureKeys();
            if(Open)
            {
                gateMotion=Mathf.MoveTowards(gateMotion,1f,Time.deltaTime*1.7f);
                float height=Mathf.Lerp(7.6f,.10f,gateMotion);gate.size=new Vector2(.85f,height);gate.transform.position=new Vector3(gate.transform.position.x,7.6f-height*.5f,0);
                if(gateMotion>=1)gate.enabled=false;
                return;
            }
            if(!Cleared || LitCount<Seals.Count) return;
            Open=true;blocker.enabled=false;DemoAudio.Play("Door");Run.Notice("Hoàn thành nhiệm vụ phòng! Cửa đã mở.");
        }
    }
}
