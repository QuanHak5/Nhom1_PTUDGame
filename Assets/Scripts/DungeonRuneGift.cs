using UnityEngine;
namespace BoxPusher {
 public sealed class DungeonRuneGift:MonoBehaviour {
  DungeonRun run;DungeonSeal source;SpriteRenderer view;bool health,collected;Vector2 at;float time;
  public void Setup(DungeonRun owner,DungeonSeal seal,bool hp){run=owner;source=seal;health=hp;at=transform.position;view=GetComponent<SpriteRenderer>();view.enabled=false;view.color=health?new Color(.65f,1,.75f):new Color(.65f,.82f,1);gameObject.AddComponent<PickupV12>().Setup(run,hp?"[Chuột trái] Nhặt sinh lực":"[Chuột trái] Nhặt mana",()=>!collected&&source&&source.Lit,Collect);}
  private void Update(){if(!run||!run.Active||!source||!source.Lit)return;view.enabled=true;time+=Time.deltaTime;transform.position=at+Vector2.up*(Mathf.Sin(time*4f)*.12f);}
  private void Collect(){if(collected)return;if(health?run.Health>=run.MaxHealth:run.Mana>=DungeonRun.MaxMana){run.Notice(health?"Sinh lực đã đầy.":"Mana đã đầy.");return;}collected=true;if(health)run.Heal(run.RelicRecovery1?3:2);else run.RestoreMana(35);run.Burst(transform.position,view.color,12);run.Notice(health?"Tinh thể sinh lực +"+(run.RelicRecovery1?3:2)+" HP":"Tinh thể mana +35 MP");DemoAudio.Play("KeyPickup");Destroy(gameObject);}
 }
}
