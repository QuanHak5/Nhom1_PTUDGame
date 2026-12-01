using System;
using UnityEditor;
using UnityEngine;
namespace BoxPusher.Editor
{
    public static class CombatFidelityCheck
    {
        [MenuItem("Box Pusher/QA/Combat Fidelity - Assets and Pool")]
        public static void Run()
        {
            if(EditorApplication.isPlayingOrWillChangePlaymode) throw new InvalidOperationException("Stop Play Mode first.");
            string[] elements={"Arcane","Flame","Frost","Storm"};int count=0;
            void Check(string key){if(!Resources.Load<Sprite>("Art/"+key))throw new Exception("Missing sprite "+key);count++;}
            foreach(string w in DungeonWeapons.Arts)foreach(string e in elements){for(int m=0;m<3;m++)for(int i=0;i<8;i++)Check("CFX"+w+e+m+"_"+i);if(e!="Arcane")for(int i=0;i<4;i++)Check("CFAura"+w+e+i);}
            foreach(string e in elements){foreach(string shape in new[]{"Arrow","Orb","Wave"})for(int i=0;i<4;i++)Check("CF"+shape+e+i);for(int i=0;i<8;i++)Check("CFImpact"+e+i);}
            if(count!=728)throw new Exception("Asset count mismatch");
            var host=new GameObject("Temporary Combat QA");
            try
            {
                var pool=host.AddComponent<DungeonFxPool>();var items=new DungeonFx[160];
                for(int i=0;i<items.Length;i++){items[i]=pool.Spawn("CFImpactFlame0",Vector2.zero,Vector2.one,10,Color.white,1,Vector2.zero);if(!items[i])throw new Exception("Pool allocation failed at "+i);}
                if(pool.Spawn("CFImpactFlame0",Vector2.zero,Vector2.one,10,Color.white,1,Vector2.zero))throw new Exception("Pool cap exceeded");
                foreach(var item in items)pool.Release(item);
                if(pool.ActiveCount!=0||pool.Created!=160)throw new Exception("Pool release mismatch");
                var reused=pool.Spawn("CFImpactFrost0",Vector2.zero,Vector2.one,10,Color.white,1,Vector2.zero);if(!reused||pool.Created!=160||pool.ActiveCount!=1)throw new Exception("Pool reuse failed");
                pool.Release(reused);
            }
            finally{UnityEngine.Object.DestroyImmediate(host);}
            Debug.Log("Combat Fidelity: imported 728 sprites; VFX pool cap/reuse passed. Gameplay not covered.");
        }
    }
}
