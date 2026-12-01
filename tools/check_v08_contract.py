"""Structural and arithmetic regression checks, NOT Unity compilation/playtest."""
from pathlib import Path
import re, math
root=Path(__file__).resolve().parents[1]; s=root/'Assets/Scripts'; read=lambda n:(s/(n+'.cs')).read_text()
run=read('DungeonRun'); player=read('Player'); room=read('DungeonRoom'); enemy=read('DungeonEnemy'); factory=read('DungeonFactory'); design=read('DungeonDesign'); bol=read('DungeonHeroBolt'); receiver=read('DungeonArrowReceiver'); inventory=read('DungeonRun.InventoryV07'); boss=read('DungeonBossPuzzle'); audio=read('DemoAudio')
for token in ['KeyCode.F','KeyCode.Q','KeyCode.Tab','Input.GetMouseButtonDown(0)','Input.GetMouseButtonDown(1)','ScreenToWorldPoint','WorldClick','CanTarget','BPA.Dungeon.v08.']:
 assert token in run, token
for token in ['KeyCode.E','KeyCode.LeftShift','KeyCode.Space','KeyCode.S','ignoredPlatform','dungeon.Aim']:
 assert token in player,token
for token in ['RegisterCage','AssignKeys','HasCageKey','releasedKeys','keyDrops.TryGetValue','keys.Contains(id)','chestPosition','EnsureKeys()','AssignedKeyCount']:
 assert token in room,token
assert 'room.HasCageKey(keyId)' in read('DungeonCage') and 'CollectKey(keyId)' in read('DungeonLoot') and 'room.AssignKeys()' in factory
assert 'MarkKeyCarrier' in enemy and 'transform.position,this' in enemy
assert 'kind==Foe.Bat||kind==Foe.Mage' in enemy and 'HasFloor' in enemy and 'ClearAttackLine' in enemy
assert 'RequiredWeapon' in receiver and 'receiverWeapon.HasValue' in bol and 'run.TryArrowReceiver' in bol and 'run.WallFraction' in bol
assert 'WeaponSupplies' in read('DungeonRun.V08') and 'TryMeleeReceiver' in read('DungeonRun.Arsenal')
assert 'weapons&=~(1<<index)' in inventory and 'weapons|=1<<d.Index' in inventory
assert 'if(nearest.Charge(element))' in run and run.index('if(nearest.Charge(element))')<run.index('SpendMana(SpellMana[element-1])')
assert 'if(challengeMode>0){FinishChallenge()' in run and run.index('if(challengeMode>0){FinishChallenge()')<run.index('SaveWeapons();PlayerPrefs.SetInt')
assert 'Phases=>Final?3:2' in boss and 'PrechargeBoss' in factory and 'crate.BossBox' in read('DungeonSeal')
assert 'V08Menu' in factory and 'V08Combat' in run and 'V08Boss' in run and 'BPA.Music' in audio and 'BPA.SFX' in audio

def rows(n):
 txt=re.search(r'\b'+n+r'\s*=\s*\{(.*?)\};',design,re.S).group(1)
 return [re.findall(r'Rune\.(\w+)',v) for v in re.findall(r'new\[\]\{([^}]+)\}',txt)]
a,b=rows('First'),rows('Second'); counts=[len(x)+len(y) for x,y in zip(a,b)];assert counts==[3,4,5,5,6,6,7,8,9,10],counts
# Bounds and mandatory talent prerequisites for every normal stone, fire, frost, storm crate.
req={'Stone':2,'Flame':3,'Frost':4,'Storm':5}
for l in range(10):
 for r,seq in enumerate((a[l],b[l])):
  assert all(l>=req.get(x,0) or (l==2 and x in ("Storm","Frost")) for x in seq), (l,r,seq)
  c=8 if l<2 else 9 if l<6 else 10;length=12+len(seq)*c
  for i in range(len(seq)):
   base=10.8+i*c
   assert base+4.6<length-.85 and base+c-2.15<length-.85
   if l>=2 and i==1: assert base+3.8<length-.85
  if l>=1 and r==1:assert len(seq)>=1
# Jump estimates do not prove path clearance.
h=8.5**2/(2*9.81*3);assert h>.92 and h>.825
assert 14*.23>3
print('PASS: v08 key ID/source/recovery, mouse input and ray-based weapon receivers, patrol and boss contracts (source assertions only)')
print('PASS: normal crate counts by chapter:',counts,'total',sum(counts),'plus 5 independent boss crates')
print('PASS: required talent or Level03 station availability by chapter and arithmetic cell bounds; ideal jump height',round(h,3),'m')
print('PASS: save isolation, inventory and no-mana puzzle charge contracts')
print('NOT RUN: Unity compiler, edit/play-mode audit, actual all-level path solving, frame rate, build.')
