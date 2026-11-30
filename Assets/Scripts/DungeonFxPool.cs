using System.Collections.Generic;
using UnityEngine;
namespace BoxPusher { public sealed class DungeonFxPool:MonoBehaviour {
 private readonly Stack<DungeonFx> free=new();private int created; public int ActiveCount{get;private set;}public int Created=>created;
 public DungeonFx Spawn(string art,Vector2 pos,Vector2 size,int order,Color color,float life,Vector2 speed,float angle=0,bool flip=false){
  DungeonFx fx=null;while(free.Count>0&&!fx)fx=free.Pop();if(!fx){if(created>=160)return null;var o=new GameObject("Pooled VFX");o.transform.SetParent(transform,false);DemoArt.Paint(o,art,size,order,color);fx=o.AddComponent<DungeonFx>();created++;}var view=fx.GetComponent<SpriteRenderer>();view.sprite=DemoArt.GetSprite(art);view.size=size;view.color=color;view.sortingOrder=order;view.flipX=flip;view.flipY=false;fx.transform.position=pos;fx.transform.rotation=Quaternion.Euler(0,0,angle);fx.transform.localScale=Vector3.one;fx.Owner=this;fx.Setup(speed,life);ActiveCount++;fx.gameObject.SetActive(true);return fx;
 }
 public void Release(DungeonFx fx){if(!fx||!fx.gameObject.activeSelf)return;ActiveCount=Mathf.Max(0,ActiveCount-1);fx.gameObject.SetActive(false);free.Push(fx);}
} }