using UnityEngine;
namespace BoxPusher
{
    public sealed partial class DungeonRun
    {
        public const int MaxMana=100;
        public float Mana {get;private set;}
        private float manaDelay;
        private static readonly int[] SpellMana={20,24,26};
        private static readonly string[] SkillIcons={"DShopDash","DIconStone","DIconFlame","DIconFrost","DIconStorm","DShopJump","DShopSword","DShopArmor","DShopHeart"};
        private static readonly string[] MasteryIcons={"DIconFlame","DIconFrost","DIconStorm","DShopSword","DShopHeart","DShopFocus"};
        private bool SpendMana(int cost)
        {
            if(Mana<cost){Notice("Không đủ mana (cần "+cost+"). Đánh thường hoặc chờ hồi mana.");return false;}
            Mana=Mathf.Max(0,Mana-cost);manaDelay=.85f;return true;
        }
        private void TickMana(float dt){manaDelay=Mathf.Max(0,manaDelay-dt);if(manaDelay<=0)Mana=Mathf.Min(MaxMana,Mana+dt*(relic1==2?10.35f:9f));}
        public void RestoreMana(float amount){Mana=Mathf.Min(MaxMana,Mana+amount);}
        private readonly RaycastHit2D[] lineHits=new RaycastHit2D[24];
        public float WallFraction(Vector2 from,Vector2 to)
        {
            var filter=new ContactFilter2D{useTriggers=false};int count=Physics2D.Linecast(from,to,filter,lineHits);float fraction=1.01f;
            if(count>=lineHits.Length){foreach(var h in Physics2D.LinecastAll(from,to))if(h.collider&&!h.collider.isTrigger&&!h.collider.GetComponent<Player>())fraction=Mathf.Min(fraction,h.fraction);}
            else for(int i=0;i<count;i++){var h=lineHits[i];if(h.collider&&!h.collider.GetComponent<Player>())fraction=Mathf.Min(fraction,h.fraction);}
            return fraction;
        }
        public bool ClearAttackLine(Vector2 from,Vector2 to)=>WallFraction(from,to)>1f;
        private void Thrust(Vector2 origin,float range,int damage,bool power)
        {
            var room=CurrentRoom();if(!room||range<=0)return;
            foreach(var enemy in room.Enemies){if(!enemy||!enemy.Alive)continue;Vector2 d=(Vector2)enemy.transform.position-origin;
                if(Vector2.Dot(d,strikeAim)<-.15f||Vector2.Dot(d,strikeAim)>range||Mathf.Abs(d.x*strikeAim.y-d.y*strikeAim.x)>(power?.85f:.55f)||!ClearAttackLine(origin,enemy.transform.position))continue;
                int before=enemy.HP;enemy.Hit(damage,ElementInfusedV12&&ElementIsFrostV12);if(enemy.HP>=before)continue;enemy.CombatKnockback(origin,power?3.4f:1.6f);ElementAfterHit(enemy,strikeElement,damage,room,true,-1,power);ElementAreaAfterHit(room,enemy.transform.position,strikeElement,ElementRank(strikeElement),power,chargedStrike>.35f);DemoAudio.Play("V07HitSpear");if(!power)RestoreMana(3);ImpactBurst(enemy.transform.position,InfusedWeaponTintV12((int)Weapon.Spear),power,ElementImpactArtV12("DV06Flash"));}
        }
        private void GroundSlam(Vector2 origin,float range,int damage)
        {
            var room=CurrentRoom();if(!room)return;
            foreach(var enemy in room.Enemies){if(!enemy||!enemy.Alive)continue;Vector2 d=(Vector2)enemy.transform.position-origin;
                if(Mathf.Abs(d.x)>range||Mathf.Abs(d.y)>.85f||!ClearAttackLine(origin,enemy.transform.position))continue;
                enemy.Hit(damage,ElementInfusedV12&&ElementIsFrostV12);ElementAfterHit(enemy,strikeElement,damage,room,true);DemoAudio.Play("V07HitAxe");ImpactBurst(enemy.transform.position,InfusedWeaponTintV12((int)Weapon.Axe),true,ElementImpactArtV12("DV06EarthHit"));}
            Pulse(ElementImpactArtV12("DV06EarthHit"),origin+Vector2.down*.4f,InfusedWeaponTintV12((int)Weapon.Axe),new Vector2(.5f,.4f),new Vector2(range*2,1.2f),.36f);
        }
        public int WeaponFrame {get {float p=AttackProgress;if(WeaponSpecialPose&&(Equipped==Weapon.Sword||Equipped==Weapon.Spear)){float phase=p<.39f?p/.39f:p<.57f?(p-.39f)/.18f:(p-.57f)/.43f;return Mathf.Clamp(Mathf.FloorToInt(phase*6),0,5);}return Mathf.Clamp(Mathf.FloorToInt(p*6),0,5);}}
        public void ImpactBurst(Vector2 position,Color color,bool power,string motif="DV06Flash")
        {
            int e=motif=="DV06FireHit"?1:motif=="DV06FrostHit"?2:motif=="DV06ThunderHit"?3:0;
            string prefix="P16CFImpact"+ElementKey(e);
            if(!v12Frames.TryGetValue(prefix,out var frames)){frames=new Sprite[8];for(int i=0;i<8;i++)frames[i]=DemoArt.GetSprite(prefix+i);v12Frames[prefix]=frames;}
            var fx=FxPool.Spawn(prefix+"0",position,Vector2.one*(power?1.75f:.90f),13,new Color(1,1,1,PlayerPrefs.GetInt("BPA.ReduceFlash",0)!=0?.55f:1f),power?.30f:.19f,Vector2.zero);if(fx)fx.Animate(frames);
            Burst(position,color,power?8:3);
            if(power){CombatHitStop();Shake(.10f);DemoAudio.Play("ImpactPower");}
        }
        public void CastAura(Vector2 position,Color color){Pulse("DV06Ring",position,color,Vector2.one*.65f,Vector2.one*2.2f,.43f);Burst(position,color,12);}
        private void Pulse(string art,Vector2 pos,Color tint,Vector2 start,Vector2 finish,float duration)
        {
            var fx=FxPool.Spawn(art,pos,start,13,tint,duration,Vector2.zero);if(fx)fx.SetupPulse(start,finish,duration);
        }
        private void DrawIcon(string name,Rect rect)
        {
            var icon=DemoArt.GetSprite(name);if(!icon)return;
            var t=icon.texture;var r=icon.textureRect;var uv=new Rect(r.x/t.width,r.y/t.height,r.width/t.width,r.height/t.height);
            float scale=Mathf.Min(rect.width/r.width,rect.height/r.height);var fit=new Rect(rect.center.x-r.width*scale*.5f,rect.center.y-r.height*scale*.5f,r.width*scale,r.height*scale);
            GUI.DrawTextureWithTexCoords(fit,t,uv,true);
        }
        private bool PriceButton(float x,float y,float width,float height,string text,int price,bool enabled,bool showPrice,bool required=false)
        {
            if(!showPrice)return Btn(x,y,width,height,text,enabled);
            var r=new Rect(x,y,width,height);bool afford=Gold>=price&&(required||Gold-price>=ReservedGold());
            Fill(r,enabled&&afford?(r.Contains(Event.current.mousePosition)?new Color32(122,84,44,255):new Color32(79,58,42,255)):new Color32(45,42,56,255));
            if(width<160){Label(x+5,y,49,height,text,small);DrawIcon("DCoin",new Rect(x+57,y+(height-18)/2,18,18));Label(x+81,y,width-84,height,price.ToString(),small);}else{Label(x+13,y,width*.54f,height,text,button);DrawIcon("DCoin",new Rect(x+width-87,y+(height-22)/2,22,22));Label(x+width-60,y,55,height,price.ToString(),sub);}
            return enabled&&afford&&GUI.Button(r,GUIContent.none,GUIStyle.none);
        }
    }
}
