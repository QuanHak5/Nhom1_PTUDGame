using UnityEngine;
namespace BoxPusher
{
    // RC4 bounded optical ray tracing. Wrong orientations can hit another mirror, a red absorber or empty space.
    public sealed class DungeonMirror:MonoBehaviour
    {
        private DungeonRun run;
        private DungeonRuneBox crate;
        private SpriteRenderer[] mirrors,beams;
        private SpriteRenderer receiver,door;
        private Vector2 source,target;
        private int steps;
        private int[] turns;
        private float[] solutionAngles;
        private bool solved;
        private readonly System.Collections.Generic.List<Vector2> absorbers=new();
        private readonly System.Collections.Generic.List<SpriteRenderer> absorberViews=new();
        public int MirrorCount=>mirrors==null?0:mirrors.Length;
        public int OrientationCount=>steps;
        public bool Solved=>solved;
        public int ReachedMirrors {get;private set;}
        private Vector2 Point(int i)=>(Vector2)mirrors[i].transform.position;
        private static Vector2 Reflect(Vector2 incoming,float angle){float rad=angle*Mathf.Deg2Rad;var tangent=new Vector2(Mathf.Cos(rad),Mathf.Sin(rad));return (2*Vector2.Dot(incoming,tangent)*tangent-incoming).normalized;}
        private float Angle(int i)=>solutionAngles[i]+180f*turns[i]/steps;
        private bool Near(int i)=>run&&run.Hero&&Vector2.Distance(run.Hero.transform.position,Point(i))<1.75f;
        public bool Nearby{get{if(solved||mirrors==null)return false;for(int i=0;i<mirrors.Length;i++)if(Near(i))return true;return false;}}
        // Preserve the original two-node Crystal circuit and compatibility with the legacy factory.
        public void Setup(DungeonRun owner,DungeonRuneBox box,SpriteRenderer va,SpriteRenderer vb,SpriteRenderer vr,SpriteRenderer[] lines,Vector2 src,SpriteRenderer lockDoor)
        {SetupChain(owner,box,new[]{va,vb},vr,lines,src,lockDoor,4,-1);}
        public void SetupChain(DungeonRun owner,DungeonRuneBox box,SpriteRenderer[] nodes,SpriteRenderer vr,SpriteRenderer[] lines,Vector2 src,SpriteRenderer lockDoor,int orientations,int seed)
        {
            run=owner;crate=box;crate.LockPuzzle();mirrors=nodes;receiver=vr;door=lockDoor;beams=lines;source=src;target=vr.transform.position;
            steps=Mathf.Clamp(orientations,4,8);turns=new int[nodes.Length];solutionAngles=new float[nodes.Length];
            receiver.color=new Color(.48f,.74f,.92f);
            for(int i=0;i<nodes.Length;i++){
                Vector2 incoming=(Point(i)-(i==0?source:Point(i-1))).normalized;
                Vector2 outgoing=((i==nodes.Length-1?target:Point(i+1))-Point(i)).normalized;
                Vector2 bisector=incoming+outgoing;
                // A U-turn uses a tangent perpendicular to the incoming ray.
                if(bisector.sqrMagnitude<.00001f)bisector=new Vector2(-incoming.y,incoming.x);
                solutionAngles[i]=Mathf.Atan2(bisector.y,bisector.x)*Mathf.Rad2Deg;
                turns[i]=seed<0?(i==0?2:1):1+(seed+i*3)%(steps-1);
            }
            if(seed>=0&&owner.Level>=4)AddAbsorberRC4();
            Refresh();
        }
        private static float SegmentDistance(Vector2 p,Vector2 a,Vector2 b){Vector2 d=b-a;return Vector2.Distance(p,a+d*Mathf.Clamp01(Vector2.Dot(p-a,d)/Mathf.Max(.0001f,d.sqrMagnitude)));}
        private void AddAbsorberRC4(){
            // Place a non-colliding optical absorber only on a wrong ray, never on a solution segment.
            Vector2 at=Point(0),inc=(at-source).normalized;float low=Mathf.Min(source.y,target.y)-2.1f,high=Mathf.Max(source.y,target.y)+.15f;
            for(int i=1;i<steps;i++){
                Vector2 dir=Reflect(inc,solutionAngles[0]+180f*i/steps);
                for(float dist=.75f;dist<=1.45f;dist+=.35f){Vector2 p=at+dir*dist;
                    if(p.x<Mathf.Min(Point(0).x,Point(mirrors.Length-1).x)-.35f||p.x>Mathf.Max(Point(0).x,Point(mirrors.Length-1).x)+.35f||p.y<low||p.y>high)continue;
                    bool safe=true;for(int j=0;j<=mirrors.Length;j++){Vector2 a=j==0?source:Point(j-1),b=j==mirrors.Length?target:Point(j);if(SegmentDistance(p,a,b)<.45f){safe=false;break;}}
                    if(!safe)continue;absorbers.Add(p);var o=new GameObject("Vật hấp thụ tia đỏ RC4");o.transform.SetParent(transform,false);o.transform.position=p;absorberViews.Add(DemoArt.Paint(o,"DReceiver",Vector2.one*.35f,7,new Color(1,.28f,.28f)));return;
                }
            }
        }
        public bool TryRotate()
        {
            if(!Nearby)return false;
            int chosen=-1;float best=float.MaxValue;Vector2 hero=run.Hero.transform.position;
            for(int i=0;i<mirrors.Length;i++)if(Near(i)&&run.CanTarget(Point(i),.42f)){
                float d=Vector2.Distance(hero,Point(i));if(d<best){chosen=i;best=d;}
            }
            if(chosen<0)return false;
            turns[chosen]=(turns[chosen]+1)%steps;Refresh();DemoAudio.Play("MirrorTurn");return true;
        }
        private void Line(int i,Vector2 start,Vector2 end,bool visible)
        {
            var s=beams[i];s.enabled=visible;if(!visible)return;
            s.transform.position=(start+end)*.5f;s.transform.rotation=Quaternion.Euler(0,0,Mathf.Atan2(end.y-start.y,end.x-start.x)*Mathf.Rad2Deg);s.size=new Vector2(Vector2.Distance(start,end),.045f);
        }
        // Small disc intersections are evaluated in world coordinates; the closest hit wins.
        private static float RayHit(Vector2 at,Vector2 dir,Vector2 point,float radius){Vector2 delta=point-at;float along=Vector2.Dot(delta,dir);if(along<=.12f)return float.PositiveInfinity;float side=(delta-dir*along).sqrMagnitude;if(side>radius*radius)return float.PositiveInfinity;return along-Mathf.Sqrt(Mathf.Max(0,radius*radius-side));}
        private void Refresh()
        {
            for(int i=0;i<mirrors.Length;i++)mirrors[i].transform.rotation=Quaternion.Euler(0,0,Angle(i)-45f);
            foreach(var beam in beams)beam.enabled=false;foreach(var a in absorberViews)a.color=new Color(1,.28f,.28f);
            Vector2 at=source,dir=(Point(0)-source).normalized;int last=-1;bool reaches=false;var visited=new bool[mirrors.Length];
            ReachedMirrors=0;
            for(int segment=0;segment<beams.Length;segment++){
                int hit=-1;float best=6f;Vector2 end=at+dir*1.8f;
                for(int j=0;j<mirrors.Length;j++){if(j==last)continue;float d=RayHit(at,dir,Point(j),.105f);if(d<best){best=d;hit=j;end=Point(j);}}
                float targetHit=RayHit(at,dir,target,.13f);if(targetHit<best){best=targetHit;hit=-2;end=target;}
                for(int j=0;j<absorbers.Count;j++){float d=RayHit(at,dir,absorbers[j],.18f);if(d<best){best=d;hit=-3-j;end=absorbers[j];}}
                Line(segment,at,end,true);
                if(hit==-2){reaches=true;if(run.Level==2||run.Level==3)for(int j=0;j<visited.Length;j++)if(!visited[j])reaches=false;break;}if(hit<=-3){absorberViews[-3-hit].color=new Color(1,.72f,.30f);break;}
                if(hit<0||visited[hit])break;visited[hit]=true;ReachedMirrors++;last=hit;at=end;dir=Reflect(dir,Angle(hit));
            }
            if(run.Level==2||run.Level==3){
                for(int i=0;i<mirrors.Length;i++)mirrors[i].color=visited[i]?new Color(.55f,1f,.85f):Color.white;
                receiver.color=reaches?Color.green:ReachedMirrors>0?new Color(1f,.68f,.28f):new Color(.48f,.74f,.92f);
            }
            if(reaches&&!solved){solved=true;crate.UnlockPuzzle();if(door){door.enabled=false;var col=door.GetComponent<BoxCollider2D>();if(col)col.enabled=false;}receiver.color=Color.green;run.Burst(target,Color.cyan);DemoAudio.Play("Rune");run.Notice(crate.Caged?"Đã mở khóa ánh sáng. Còn điều kiện khóa khác.":"Tia sáng tới đích! Box đã được giải phóng.");}
        }
    }
}
