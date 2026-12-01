using UnityEngine;
namespace BoxPusher
{
    public sealed class DungeonElementBarrier:MonoBehaviour
    {
        private DungeonRun run;private DungeonRuneBox crate;private SpriteRenderer view,beam,emitter,slug;private Collider2D col;private bool melt;private Vector2 basePoint;private float afterOpen;
        public bool Open{get;private set;}
        public string Hint=>crate.Element switch {
            Rune.Flame=>melt?"Chọn Lửa rồi Q: nạp hộp lửa, áp sát tường băng để làm tan.":"Chọn Lửa rồi Q: nạp hộp lửa, đưa sát dây leo để đốt đường.",
            Rune.Frost=>"Chọn Băng (hoặc trung tính tại trạm) rồi Q: nạp hộp băng, đưa sát màn lửa để dập tắt.",
            Rune.Storm=>"Chọn Sét rồi Q: nạp hộp sét, đưa sát cột dẫn để cấp điện mở cửa.",
            Rune.Wind=>"Hộp gió có sẵn năng lượng. Đưa sát cánh quạt để tạo luồng khí nâng người.",
            Rune.Light=>"Đưa hộp ánh sáng sát tinh thể để truyền tia mở đường.",
            Rune.Shadow=>"Đưa hộp bóng tối vào cột sáng để chặn tia bảo vệ.",
            Rune.Magnet=>"Đưa hộp từ tính gần chốt kim loại để hút chốt, mở đường.",_=>"Đưa hộp đúng nguyên tố đến vật cản."};
        public void Setup(DungeonRun owner,DungeonRuneBox box,bool melts){run=owner;crate=box;melt=melts;view=GetComponent<SpriteRenderer>();col=GetComponent<Collider2D>();basePoint=transform.position;
            if(box.Element==Rune.Shadow){emitter=Art("DReceiver",basePoint+new Vector2(-.8f,1.4f),new Vector2(.5f,.5f),Color.yellow);beam=Art("Solid",basePoint+new Vector2(-.8f,.48f),new Vector2(.09f,2.05f),new Color(1,.82f,.4f,.65f));}
            if(box.Element==Rune.Light){emitter=Art("DReceiver",basePoint+Vector2.up*1.1f,Vector2.one*.52f,Color.yellow);beam=Art("Solid",basePoint,Vector2.one*.08f,new Color(1,.9f,.5f,.85f));beam.enabled=false;}
            if(box.Element==Rune.Magnet){slug=Art("DKey",basePoint+new Vector2(.24f,.24f),new Vector2(.42f,.42f),Color.white);}
        }
        private SpriteRenderer Art(string name,Vector2 pos,Vector2 size,Color tint){var o=new GameObject("Cơ quan "+name);o.transform.SetParent(transform.parent,false);o.transform.position=pos;return DemoArt.Paint(o,name,size,7,tint);}
        private void FixedUpdate(){if(!run||!run.Active||!crate)return;
            if(Open){afterOpen+=Time.fixedDeltaTime;if(crate.Element==Rune.Light&&beam&&afterOpen>.55f)beam.enabled=false;if(crate.Element==Rune.Wind){foreach(var other in run.Crates){if(!other||other==crate||!other.CanMove||other.Element==Rune.Stone)continue;var otherPosition=other.transform.position;if(Mathf.Abs(otherPosition.x-(basePoint.x+.6f))<.65f&&otherPosition.y<2.15f&&otherPosition.y>.05f){var br=other.GetComponent<Rigidbody2D>();br.linearVelocityY=Mathf.Max(br.linearVelocityY,3.6f);}}}if(crate.Element==Rune.Wind&&!run.Carrying&&!run.Hero.HeldBox){var h=run.Hero.transform.position;if(Mathf.Abs(h.x-(basePoint.x+.6f))<.42f&&h.y<2.15f&&h.y>.05f){var rb=run.Hero.GetComponent<Rigidbody2D>();rb.linearVelocityY=Mathf.Max(rb.linearVelocityY,3.1f);}}return;}
            if(crate.Caged||!crate.Charged||crate.Sealed)return;Vector2 p=crate.transform.position,delta=p-basePoint;bool ready=Mathf.Abs(delta.x)<=1.18f&&Mathf.Abs(delta.y)<=.95f;
            if(crate.Element==Rune.Shadow)ready=Mathf.Abs(p.x-(basePoint.x-.8f))<.36f&&Mathf.Abs(delta.y)<.7f;
            if(crate.Element==Rune.Light&&ready&&beam){Vector2 end=emitter.transform.position;beam.enabled=true;beam.transform.position=(p+end)*.5f;beam.transform.rotation=Quaternion.Euler(0,0,Mathf.Atan2(end.y-p.y,end.x-p.x)*Mathf.Rad2Deg);beam.size=new Vector2(Vector2.Distance(p,end),.06f);}
            if(crate.Element==Rune.Magnet&&slug){if(Mathf.Abs(delta.x)<1.7f&&Mathf.Abs(delta.y)<.95f)slug.transform.position=Vector2.MoveTowards(slug.transform.position,p,Time.fixedDeltaTime*2.8f);ready=Vector2.Distance(slug.transform.position,p)<.52f;}
            if(!ready)return;Open=true;col.enabled=false;view.enabled=false;if(crate.Element==Rune.Shadow&&beam)beam.enabled=false;if(emitter)emitter.color=Color.green;if(slug)slug.enabled=false;
            run.ImpactBurst(transform.position,DungeonDesign.RuneColor(crate.Element),true);DemoAudio.Play("Rune");run.Notice("Phản ứng nguyên tố thành công! Đưa hộp tiếp tới ấn.");}
    }
}
