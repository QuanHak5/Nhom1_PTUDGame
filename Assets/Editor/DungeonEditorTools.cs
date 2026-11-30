using System;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace BoxPusher.Editor
{
    [InitializeOnLoad]
    public static class DungeonEditorTools
    {
        const string Flag="BoxPusher.Dungeon.Audit";
        static DungeonEditorTools(){EditorApplication.playModeStateChanged+=PlayState;}
        [MenuItem("Tools/Box Pusher Dungeon/Open Main Menu")]
        public static void OpenMenu()
        {
            if(EditorApplication.isPlayingOrWillChangePlaymode)return;
            if(EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())EditorSceneManager.OpenScene("Assets/Scenes/MainMenu.unity");
        }
        [MenuItem("Tools/Box Pusher Dungeon/Validate Campaign Assets")]
        public static void Validate()
        {
            int errors=0;
            void Need(string name){if(!AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Resources/Art/"+name+".png")){Debug.LogError("Missing sprite: "+name);errors++;}}
            foreach(string b in DungeonDesign.Biomes)foreach(string prefix in new[]{"DBG","DTile","DEdge","DColumn","DDecor","DHazard"})Need(prefix+b);
            foreach(Rune r in Enum.GetValues(typeof(Rune)))foreach(string prefix in new[]{"DBox","DSeal","DIcon"})Need(prefix+r);
            foreach(Foe f in Enum.GetValues(typeof(Foe)))for(int i=0;i<4;i++)Need("DFoe"+f+i);
            foreach(string a in new[]{"DSlash","DSpellFlame","DSpellFrost","DSpellStorm","DChest","DChestOpen","DPortal","DGate","DArch","DOrb","DSealLit","DTorch"})Need(a);

            for(int i=0;i<4;i++)Need("DTorch"+i);

            foreach(string w in DungeonWeapons.Arts)if(w!="Bow"&&w!="Staff")Need("DWFX"+w);

            foreach(Foe f in Enum.GetValues(typeof(Foe))){Need("DFoe"+f+"Wind");Need("DFoe"+f+"Hurt");for(int i=0;i<3;i++)Need("DFoe"+f+"Attack"+i);}
            foreach(string n in new[]{"DCoin","DKey","DCage","DMirror","DReceiver","DLiftMark","DChain","DArrow","DWarning"})Need(n);
            foreach(string n in new[]{"WSword","WStaff","WBow","WSpear","WSaber","WAxe","PSword","PStaff","PBow","PSpear","PSaber","PAxe","BossStrike","FoeSwing","FoeDeath","KeyPickup","ChestReveal","CageOpen","MirrorTurn","CastFlame","CastFrost","CastStorm"})if(!AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Resources/Audio/"+n+".wav")){Debug.LogError("Missing v05 audio: "+n);errors++;}
            foreach(string n in new[]{"Sword","Staff","Bow","Spear","Saber","Axe","Dash","Jump","Armor","Heart","Focus"})Need("DShop"+n);
            foreach(string n in new[]{"Ring","Flash","Arcane","Fire","Thunder","ArrowHit","FrostHit","ArcaneHit","FireHit","ThunderHit","EarthHit"})Need("DV06"+n);
            if(!AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Resources/Audio/ImpactPower.wav")){Debug.LogError("Missing ImpactPower");errors++;}
            foreach(string b in DungeonDesign.Biomes)Need("V07Mural"+b);
            foreach(string name in new[]{"Flame","Frost","Storm","Wind","Light","Shadow","Magnet","Melt"})Need("V07Barrier"+name);


            Need("V07PlateI");Need("V07PlateII");
            foreach(string name in DungeonWeapons.Arts){Need("V07Held"+name);if(!AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Resources/Audio/V07Hit"+name+".wav")){Debug.LogError("Missing v07 hit sound: "+name);errors++;}}
            foreach(string n in new[]{"V08Target","V08MenuHero","V08MenuArt","V08Mist"})Need(n);
            foreach(string boss in new[]{"Fire","Ice","Storm","Shadow","Royal"})foreach(string frame in new[]{"0","1","2","3","Wind","Hurt","Attack0","Attack1","Attack2"})Need("V08Boss"+boss+frame);
            foreach(string n in new[]{"V08Menu","V08Combat","V08Boss","FoeCast"})if(!AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Resources/Audio/"+n+".wav")){Debug.LogError("Missing v08 audio: "+n);errors++;}
            foreach(string b in DungeonDesign.Biomes){Need("V09BG"+b);Need("V09Mid"+b);}
            foreach(string w in DungeonWeapons.Arts)Need("V09Grip"+w);
            foreach(string n in new[]{"V09Hand","V09Arm","V09Light","V09Flame","V09Storm","V09Frost","V09FXSword","V09FXSpear","V09FXSaber","V09FXAxe"})Need(n);



            if(!AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Resources/Audio/V09Ambient.wav")){Debug.LogError("Missing ambient");errors++;}
            foreach(string b in DungeonDesign.Biomes)foreach(string prefix in new[]{"V10BG","V10Mid","V10Tile","V10Edge","V10Column"})Need(prefix+b);
            foreach(string n in new[]{"V10Link","V10Gift","V10EnemyBolt","V10Flame","V10Frost","V10Storm","V10FXSword","V10FXSpear","V10FXAxe","V10FXSaber"})Need(n);


            for(int j=0;j<10;j++)if(!AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Resources/Audio/R1V10Ambient"+j+".ogg")){errors++;Debug.LogError("Missing v10 ambient "+j);}

            Need("V12PickupMarker");Need("RC2Vine");for(int j=1;j<=24;j++)Need("V12Radial"+j);foreach(string w in DungeonWeapons.Arts)for(int m=0;m<3;m++)for(int j=0;j<8;j++)Need("V12FX"+w+m+"_"+j);
            Need("V11ChestRare");Need("V11ChestLegend");foreach(string b in DungeonDesign.Biomes)Need("V11Banner"+b);
            foreach(string n in new[]{"V11Awaken","V11Charged","V11Treasure"})if(!AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Resources/Audio/"+n+".wav")){errors++;Debug.LogError("Missing v11 audio "+n);}
            foreach(string n in new[]{"P3Stone","P3Edge","P3Column","P3Arch","P3Crystal0","P3Crystal1","P3Moss","P3Lift","P3Station"})Need(n);for(int i=0;i<5;i++)Need("P3Landmark"+i);
            for(int i=-1;i<DungeonDesign.Count;i++)
            {
                string name=i<0?"MainMenu":DungeonDesign.Scene(i);
                string path="Assets/Scenes/"+name+".unity";
                if(!AssetDatabase.LoadAssetAtPath<SceneAsset>(path)){Debug.LogError("Missing scene: "+name);errors++;}
                if(!Array.Exists(EditorBuildSettings.scenes,s=>s.enabled&&s.path==path)){Debug.LogError("Scene not in active build list: "+name);errors++;}
            }
            foreach(string s in new[]{"Sword","Hit","Hurt","Coin","Chest","Rune","Spell","Dash","Warn","Defeat","DungeonMusic0","DungeonMusic1","DungeonMusic2","DungeonMusic3","DungeonMusic4","Victory","Door","Jump","Grab"})
                if(!AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Resources/Audio/"+s+".wav")){Debug.LogError("Missing audio: "+s);errors++;}
            if(errors==0)Debug.Log("Dungeon asset/scene validation passed. This is not a gameplay test.");else Debug.LogError("Dungeon validation errors: "+errors);
        }
        [MenuItem("Tools/Box Pusher Dungeon/Run All-Chamber Spawn Audit")]
        public static void Audit()
        {
            if(EditorApplication.isPlayingOrWillChangePlaymode){Debug.LogWarning("Stop Play mode before audit.");return;}
            if(!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())return;
            EditorSceneManager.OpenScene("Assets/Scenes/MainMenu.unity");SessionState.SetBool(Flag,true);EditorApplication.EnterPlaymode();
        }
        private static void PlayState(PlayModeStateChange state)
        {
            if(!SessionState.GetBool(Flag,false))return;
            if(state==PlayModeStateChange.EnteredPlayMode)
            {
                var o=new GameObject("Dungeon Spawn Auditor");UnityEngine.Object.DontDestroyOnLoad(o);
                o.AddComponent<DungeonAuditRunner>().StartAudit(()=>EditorApplication.delayCall+=()=>{if(EditorApplication.isPlaying)EditorApplication.ExitPlaymode();});
            }
            if(state==PlayModeStateChange.EnteredEditMode)SessionState.EraseBool(Flag);
        }
    }
}
