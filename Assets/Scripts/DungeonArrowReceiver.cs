using UnityEngine;
namespace BoxPusher {
 public sealed class DungeonArrowReceiver:MonoBehaviour {
  private DungeonRun run; private DungeonRuneBox crate; private SpriteRenderer view,lockView; public DungeonRoom Room{get;private set;} public bool Lit{get;private set;} public Weapon RequiredWeapon{get;private set;}
  public void Setup(DungeonRun owner,DungeonRoom room,DungeonRuneBox box,SpriteRenderer visual,Weapon required=Weapon.Bow){RequiredWeapon=required;run=owner;Room=room;crate=box;lockView=visual;view=GetComponent<SpriteRenderer>();crate.LockPuzzle();}
  public void Activate(){if(Lit)return;Lit=true;crate.UnlockPuzzle();view.color=Color.green;if(lockView)lockView.enabled=false;run.ImpactBurst(transform.position,Color.green,true);DemoAudio.Play("Rune");run.Notice("Cơ quan "+DungeonWeapons.Names[(int)RequiredWeapon]+" đã mở. Hộp được giải phóng nếu không còn khóa khác.");}
 }
}