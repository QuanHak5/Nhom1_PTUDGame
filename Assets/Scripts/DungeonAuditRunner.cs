#if UNITY_EDITOR
using System;
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
namespace BoxPusher
{
    public sealed class DungeonAuditRunner:MonoBehaviour
    {
        public void StartAudit(Action finish)=>StartCoroutine(Run(finish));
        private IEnumerator Run(Action finish)
        {
            int errors=0;
            for(int level=-1;level<DungeonDesign.Count;level++)
            {
                Time.timeScale=1;
                yield return SceneManager.LoadSceneAsync(level<0?"MainMenu":DungeonDesign.Scene(level));
                yield return null;
                var run=FindAnyObjectByType<DungeonRun>();
                if(!run||run.Level!=level){Debug.LogError("Dungeon audit: wrong or missing run at "+level);errors++;continue;}
                if(level<0)continue;
                if(!run.Hero||run.Rooms.Count!=2){Debug.LogError("Dungeon audit: missing player or rooms at "+level);errors++;continue;}
                run.Hero.ExternalInput=true;run.Hero.Interactive=false;
                int total=DungeonDesign.First[level].Length+DungeonDesign.Second[level].Length;
                if(level<2)total++; // One optional wood crate per upgraded chapter.
                if(level==6)total+=2; // Optional wind and frost boxes.
                if(level==7)total++;  // Optional light box.
                for(int r=0;r<2;r++)if(System.Array.IndexOf(DungeonDesign.Enemies(level,r),Foe.Guardian)>=0)total++;
                if(run.Crates.Count!=total){Debug.LogError("Dungeon audit: unexpected crates at "+level);errors++;}
                foreach(var c in run.Crates)if(c&&!c.Charged&&!c.BossBox){for(int chosen=0;chosen<4;chosen++)if(!DungeonRuneBox.MatchesCast(c.Element,chosen)&&(c.Charge(chosen)||c.Charged)){Debug.LogError("RC2: incorrect element charged a box");errors++;}}
                for(int r=0;r<2;r++)
                {
                    var chamber=run.Rooms[r];var expected=r==0?DungeonDesign.First[level]:DungeonDesign.Second[level];
                    if(chamber.AssignedKeyCount!=chamber.CageCount){Debug.LogError("Dungeon audit: cage missing assigned key carrier");errors++;}
                    if(chamber.Seals.Count!=expected.Length||chamber.Enemies.Count!=DungeonDesign.Enemies(level,r).Length+(level==0?0:level<=2?1:level>=7?3:2)||chamber.Open)
                    {Debug.LogError("Dungeon audit: unexpected chamber setup "+level+"/"+r);errors++;}
                    else for(int i=0;i<expected.Length;i++)if(chamber.Seals[i].Element!=expected[i]){Debug.LogError("Dungeon audit: wrong rune type");errors++;}
                }
                if(run.Cages.Count!=(level>=7?2:level>=1?1:0)||run.Mirrors.Count!=(level>=7?2:level>=2?1:0)){Debug.LogError("Dungeon audit: cage/mirror count mismatch at "+level);errors++;}
                foreach(var mirror in run.Mirrors){int expectedMirrors=level>=9?6:level>=7?5:level>=5?4:3;if(mirror.MirrorCount!=expectedMirrors||mirror.OrientationCount!=(level>=7?8:4)){Debug.LogError("RC2 mirror count/orientation mismatch");errors++;}}
                int receivers=level==2?1:level>=2?2:0;for(int r=0;r<2;r++){var table=r==0?DungeonDesign.First[level]:DungeonDesign.Second[level];for(int i=0;i<table.Length;i++)if(DungeonDesign.ExtraWeapon(level,r,i).HasValue)receivers++;}
                if(run.ArrowTargets.Count!=receivers){Debug.LogError("Dungeon audit: missing arrow targets");errors++;}
                int elevated=0;foreach(var chamber in run.Rooms){if(chamber.ChestVisible){Debug.LogError("Dungeon audit: chest visible before combat");errors++;}foreach(var seal in chamber.Seals)if(seal.Elevated)elevated++;}
                if(elevated!=(level>=3?DungeonFactory.ElevatedCount20(level):level>=2?1:0)){Debug.LogError("Dungeon audit: elevated seal mismatch");errors++;}
                int expectedRelays=level>=8?8:level>=6?3:2;
                if(FindObjectsByType<DungeonRelay>().Length!=expectedRelays){Debug.LogError("Dungeon audit: relay count mismatch at "+level);errors++;}
                int expectedGates=0; // v0.20 uses room gates and seal ordering, not cell partitions.
                if(FindObjectsByType<DungeonPuzzleGate>().Length!=expectedGates){Debug.LogError("Dungeon audit: partition count mismatch at "+level);errors++;}
                int bossExpected=0;for(int r=0;r<2;r++)if(System.Array.IndexOf(DungeonDesign.Enemies(level,r),Foe.Guardian)>=0)bossExpected++;
                if(FindObjectsByType<DungeonBossPuzzle>().Length!=bossExpected){Debug.LogError("Dungeon audit: boss puzzle count mismatch at "+level);errors++;}
                int reactions=0;for(int r=0;r<2;r++){var list=r==0?DungeonDesign.First[level]:DungeonDesign.Second[level];for(int i=0;i<list.Length;i++)if((int)list[i]>=5||(level>=3&&r==0&&i==0&&(list[i]==Rune.Flame||list[i]==Rune.Frost||list[i]==Rune.Storm)))reactions++;}
                if(level==3)reactions++;if(FindObjectsByType<DungeonElementBarrier>().Length!=reactions){Debug.LogError("Dungeon audit: reaction count mismatch at "+level);errors++;}
                if(level==2){
                    if(run.CrystalStations.Count!=2||FindObjectsByType<CrystalPoweredLift>().Length!=1||FindObjectsByType<CrystalShortcut>().Length!=1||run.LaddersV12.Count!=7){Debug.LogError("Crystal audit: missing station, lift, shortcut or ladder");errors++;}
                    var bridge=GameObject.Find("BRIDGE • cầu Băng");if(!bridge||bridge.GetComponent<Collider2D>().enabled){Debug.LogError("Crystal audit: bridge must start locked");errors++;}
                    var alcove = GameObject.Find("Sàn hốc pha lê bí mật");
                    if (!alcove || !alcove.TryGetComponent<Collider2D>(out var alcoveFloor) || alcoveFloor.enabled ||
                        !alcoveFloor.usedByEffector || !alcove.TryGetComponent<PlatformEffector2D>(out var alcoveEffector) || !alcoveEffector.useOneWay)
                    {
                        Debug.LogError("Crystal audit: alcove floor must be one-way and start locked");
                        errors++;
                    }
                    foreach(var c in run.Crates)if((c.Element==Rune.Storm||c.Element==Rune.Frost)&&(c.Charged||c.Charge(c.Element==Rune.Frost?2:3))){Debug.LogError("Crystal audit: station-only box charged without station");errors++;}
                    if(run.BonusChests.Count!=3||run.BowSupplies.Count!=2){Debug.LogError("Crystal audit: missing optional reward/free bow");errors++;}
                }
                if(!Camera.main||!Camera.main.orthographic){Debug.LogError("Dungeon audit: camera missing");errors++;}
                for(int talent=0;talent<Mathf.Min(level,6);talent++)if(!run.Has((Talent)talent)){Debug.LogError("V10 audit: missing free progression talent");errors++;}
                if(level==0){var leverObject=GameObject.Find("L01-R01 • cần gạt cầu");var relay=leverObject?leverObject.GetComponent<DungeonRelay>():null;if(!relay){Debug.LogError("RC6 audit: main bridge lever missing");errors++;}else{run.Hero.Teleport((Vector2)relay.transform.position+Vector2.up*.35f);yield return new WaitForSeconds(.4f);if(!relay.TryActivate()&&!relay.Lit){Debug.LogError("RC4 audit: manual relay did not activate");errors++;}}foreach(var chamber in run.Rooms){foreach(var enemy in chamber.Enemies)if(enemy&&enemy.Alive)enemy.Hit(999);foreach(var seal in chamber.Seals){var box=seal.PuzzleCrate;var rb=box.GetComponent<Rigidbody2D>();var at=(Vector2)seal.transform.position+Vector2.up*box.GetComponent<Collider2D>().bounds.extents.y;rb.position=at;box.transform.position=at;rb.linearVelocity=Vector2.zero;yield return new WaitForSeconds(.65f);if(!seal.Lit){Debug.LogError("V10 audit: first chapter seal did not light");errors++;}}yield return new WaitForSeconds(.25f);if(!chamber.Open||chamber.ChestOpened){Debug.LogError("V10 audit: gate failed without opening chest");errors++;}}}
                Debug.Log("Dungeon spawn audit checked chapter "+(level+1));
            }
            Debug.Log(errors==0?"Dungeon spawn audit passed all ten chapters. Manual combat and puzzle playthrough still required.":"Dungeon spawn audit completed with "+errors+" errors.");
            finish?.Invoke();
        }
    }
}
#endif
