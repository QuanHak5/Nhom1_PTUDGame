using UnityEngine;
namespace BoxPusher
{
    public sealed class DungeonSeal : MonoBehaviour
    {
        public Rune Element {get; private set;}
        public bool Lit {get; private set;}
        public int Number {get; private set;}
        private DungeonRoom room;
        private SpriteRenderer view;
        private DungeonRuneBox candidate;
        private bool optional;
        private readonly System.Collections.Generic.List<DungeonRelay> relays=new();
        public DungeonRuneBox PuzzleCrate {get;set;}
        public bool LockedByPuzzle=>PuzzleCrate&&PuzzleCrate.Caged;
        public bool Elevated {get;set;}
        public DungeonArrowReceiver ArrowTarget{get;set;}
        public bool ArrowPending=>ArrowTarget&&!ArrowTarget.Lit;
        public DungeonElementBarrier Reaction {get;set;}
        public bool ReactionPending=>Reaction&&!Reaction.Open;
        public int RelayCount=>relays.Count;
        public int RelaysLit{get{int n=0;foreach(var relay in relays)if(relay&&relay.Lit)n++;return n;}}
        public bool RelayPending=>RelaysLit<RelayCount;
        private DungeonSeal kongBefore;
        public bool KongPending=>kongBefore&&!kongBefore.Lit;
        public string KongHint=>KongPending?"Hoàn thành ấn "+DungeonDesign.RuneName(kongBefore.Element)+" trước.":null;
        public void RequireKongSeal(DungeonSeal previous){kongBefore=previous;}
        public void ConfigureKongRelayOrder(){
            DungeonRelay previous=null;
            for(int i=0;i<relays.Count;i++){
                var relay=relays[i];string instruction=i==0?"Bắt đầu tại kho cao":"Bật R"+i+" trước";
                relay.ConfigureKong("R"+(i+1),instruction,previous);previous=relay;
                var mark=new GameObject("KONG • Nhãn R"+(i+1));mark.transform.SetParent(relay.transform,false);
                mark.transform.position=relay.transform.position+Vector3.up*1.05f;
                mark.AddComponent<DungeonTutorialMark>().Setup(room.Run,"R"+(i+1)+" • "+instruction);
            }
        }
        public string RelayHintRC4()
        {
            foreach (var relay in relays)
            {
                if (!relay || relay.Lit) continue;
                var position = relay.transform.position;
                string coordinates = $"X {position.x:0.0}, Y {position.y:0.0}";
                if (relay.KongHint is string kongHint) return kongHint + " • " + coordinates;
                string locationHint = "Cần còn thiếu tại " + coordinates + " • leo dây hoặc xuống hầm, click cần.";
                return relay.CircuitHint is string circuitHint ? circuitHint + " • " + locationHint : locationHint;
            }
            return "Đã bật đủ cần gạt.";
        }
        public void RequireRelay(DungeonRelay target){if(target&&!relays.Contains(target))relays.Add(target);}
        private float dwell;
        private readonly Collider2D[] hits=new Collider2D[16];
        public void Setup(DungeonRoom owner,Rune element,int number,SpriteRenderer lamp,bool sidePuzzle=false)
        {room=owner;Element=element;Number=number;view=lamp;optional=sidePuzzle;}
        private void FixedUpdate()
        {
            if(Lit || !room || !room.Run.Active) return;
            if(KongPending||RelayPending||ReactionPending||ArrowPending||LockedByPuzzle||(!optional&&!room.CanSeal(Number))){candidate=null;dwell=0;return;}
            var filter=new ContactFilter2D {useTriggers=false};
            int n=Physics2D.OverlapBox((Vector2)transform.position+Vector2.up*.17f,new Vector2(1.20f,.36f),0,filter,hits);
            DungeonRuneBox match=null;
            for(int i=0;i<n;i++)
            {
                var crate=hits[i].GetComponent<DungeonRuneBox>();
                if(!crate || (PuzzleCrate&&crate!=PuzzleCrate) || crate.BossBox || crate.Sealed || crate.Element!=Element || !crate.Charged || !crate.CanMove)continue;
                if(Mathf.Abs(crate.transform.position.x-transform.position.x)>.39f || Mathf.Abs(hits[i].bounds.min.y-transform.position.y)>.17f)continue;
                if(crate.GetComponent<Rigidbody2D>().linearVelocity.sqrMagnitude>.55f)continue;
                match=crate;break;
            }
            if(!match){candidate=null;dwell=0;return;}
            if(candidate!=match){candidate=match;dwell=0;}
            dwell+=Time.fixedDeltaTime;if(dwell<.28f)return;
            Lit=true;match.Anchor((Vector2)transform.position+Vector2.up*match.GetComponent<Collider2D>().bounds.extents.y);
            view.sprite=DemoArt.GetSprite("DSealLit");view.color=DungeonDesign.RuneColor(Element);
            DemoAudio.Play("Rune");
            if(optional)return;
            room.OnSeal();
            if(room.Run.Level==8||room.Run.Level==9)room.Run.Burst(transform.position,DungeonDesign.RuneColor(Element),room.LitCount==room.Seals.Count?16:8);

        }
    }
}
