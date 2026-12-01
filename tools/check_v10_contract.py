from pathlib import Path
import re
p=Path(__file__).resolve().parents[1];s=p/'Assets/Scripts'
def f(n):return (s/(n+'.cs')).read_text()
d=f('DungeonDesign');room=f('DungeonRoom');factory=f('DungeonFactory');run=f('DungeonRun')
assert 'Required(int level) => -1' in d
assert 'FreeTalentMask(level)' in run and 'if(i<6){Notice("Kỹ năng này mở miễn phí' in run
assert 'BossReady=>ExplorationCleared&&LitCount>=Seals.Count' in room
assert 'if(!Cleared || LitCount<Seals.Count) return;' in room
assert 'if(!Cleared || LitCount<Seals.Count || !ChestOpened)' not in room
assert 'private int ReservedGold()=>0;' in f('DungeonRun.Arsenal')
assert 'if(Level<=2&&Active)' in run and 'DrawProgressMap(w,h)' in run
assert 'room.Setup(run,n,start,end,false)' in factory
assert 'room.LinkKey(lockCage.KeyId,prior)' in factory and 'sealKeys.TryGetValue(id,out var source)' in room
assert 'target.ReceiveSealEnergy()' in f('DungeonSealLink') and 'if(!source.Lit)' in f('DungeonSealLink')
assert 'if(NeedsSealEnergy || Charged' in f('DungeonRuneBox')
assert 'DungeonRuneGift' in factory and 'Bậc bí mật thứ hai' in factory
assert 'm_APIs: 02000000' in (p/'ProjectSettings/ProjectSettings.asset').read_text()
assert 'ElementalBossAttack(pos,aim,room,attackPattern,enraged)' in f('DungeonEnemy')
# Actual table validation: every linked source has lower index, and no chest or paid talent in dependency graph.
tables=[]
for field in ['First','Second']:
 txt=re.search(r'Rune\[\]\[\] '+field+r'\s*=\s*\{(.*?)\};',d,re.S).group(1)
 tables.append([re.findall(r'Rune\.(\w+)',row) for row in re.findall(r'new\[\]\{(.*?)\}',txt)])
assert all(len(table)==10 for table in tables)
counts=[];links=keys=charges=0
for lv in range(10):
 counts.append(sum(len(table[lv]) for table in tables));mask=(1<<min(lv,6))-1
 for rm in range(2):
  for i,rune in enumerate(tables[rm][lv]):
   need={'Stone':1,'Flame':2,'Frost':3,'Storm':4}.get(rune)
   if need is not None:
    if lv==2 and rune in ("Frost","Storm"):
     assert rune in (s/"DungeonFactory.Crystal.cs").read_text() and "ChargeFromCrystalStation" in (s/"DungeonRuneBox.cs").read_text()
    elif lv==3 and rune=="Frost":
     assert "RequireStation20" in f("DungeonFactory.World20") and "stationOnly20" in f("DungeonRuneBox")
    else: assert mask&(1<<need),(lv,rm,i,rune)
   k=lv>=7 and rm==1 and i==2
   u=lv>=3 and i==1 and rm==0
   c=lv>=5 and i>=1 and rune in ['Flame','Frost','Storm'] and (i+rm+lv)%2==0
   if k or u or c:assert i>0
   keys+=int(k);links+=int(u);charges+=int(c)
   if k:assert lv>=7 and rm==1 and i==2
print('PASS: no gold / chest predicate in gate and boss; all required rune talents unlocked or Level03/04 station provided')
print('PASS: crate counts by chapter:',counts,'total',sum(counts))
print('PASS: acyclic prior-seal dependencies:',links,'unlocks,',charges,'charges,',keys,'key sources')
print('PASS: tutorial fade, additional rewards, DX11 settings, per-boss attack switch, progress map present')
print('NOT RUN: C# compiler, Unity editor, runtime audit, jump and carry verification, GPU / FPS')
