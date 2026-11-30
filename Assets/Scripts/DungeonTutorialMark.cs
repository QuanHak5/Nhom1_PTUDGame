using UnityEngine;
namespace BoxPusher {
    public sealed class DungeonTutorialMark:MonoBehaviour {
        DungeonRun run;string hint;GUIStyle style;
        public void Setup(DungeonRun owner,string text){run=owner;hint=text;}
        private void OnGUI(){if(!run||!run.Active||!run.Hero||!Camera.main)return;float distance=Vector2.Distance(run.Hero.transform.position,transform.position);if(distance>3.5f)return;Vector3 p=Camera.main.WorldToScreenPoint(transform.position);if(p.z<0)return;if(style==null){style=new GUIStyle(GUI.skin.label){alignment=TextAnchor.MiddleCenter,fontSize=14,fontStyle=FontStyle.Bold,wordWrap=true};}Color old=GUI.color;GUI.color=new Color(.85f,.92f,1f,Mathf.Clamp01((3.5f-distance)/1.5f)*.82f);GUI.Label(new Rect(p.x-160,Screen.height-p.y-18,320,36),hint,style);GUI.color=old;}
    }
}
