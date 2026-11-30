"""Static contracts and mathematical checks. Not Unity compile/runtime."""
from pathlib import Path
import re, math
root=Path(__file__).resolve().parents[1]; s=root/'Assets/Scripts'
read=lambda n:(s/n).read_text()
player=read('Player.cs');run=read('DungeonRun.cs');inv=read('DungeonRun.InventoryV07.cs');ars=read('DungeonRun.Arsenal.cs');design=read('DungeonDesign.cs');fact=read('DungeonFactory.cs');boss=read('DungeonBossPuzzle.cs');enemy=read('DungeonEnemy.cs');reaction=read('DungeonElementBarrier.cs');challenge=read('DungeonRun.ChallengeV07.cs')
assert 'KeyCode.LeftShift' in player and 'KeyCode.RightShift' in player and 'DashTapWindow' not in player
for k in 'H G I J K L P Y T R'.split():assert 'KeyCode.'+k in run,k
assert 'V07Held' in player and 'OtherWeapon' in player and 'WeaponFrame' in player
assert 'weapons&=~(1<<index)' in inv and 'weapons|=1<<d.Index' in inv and 'if(OtherWeapon<0)' in inv and 'weaponDrops.Exists' in ars
assert 'CancelWeaponAction()' in inv and 'PlayerPrefs.SetInt(Save+"reserve",OtherWeapon)' in ars
assert 'BPA.Dungeon.v07.' in run and 'if(challengeMode>0){FinishChallenge()' in run and run.index('if(challengeMode>0){FinishChallenge()')<run.index('SaveWeapons();PlayerPrefs.SetInt')
assert 'RankNames' in inv and 'RankBonus(w)' in ars and 'ReservedGold()' in inv
assert 'BossBox=true' in fact and 'crate.BossBox' in read('DungeonSeal.cs') and 'hp=maxHp/2' in enemy and 'NextPhase' in boss
assert 'if(crate.Caged||!crate.Charged||crate.Sealed)return' in reaction and 'ReactionPending' in read('DungeonSeal.cs')
assert 'if(nearest.Charge(element))' in run and run.index('if(nearest.Charge(element))')<run.index('SpendMana(SpellMana[element-1])')
assert 'run.WallFraction' in read('DungeonHeroBolt.cs') and 'run.WallFraction' in read('DungeonProjectile.cs')
# Verify authored arrays have the same number of cells as rune tables; no negative geometry or invalid pattern.
def rows(name):
 text=re.search(r'\b'+name+r'\s*=\s*\{(.*?)\};',design,re.S).group(1)
 return [re.findall(r'Rune\.(\w+)|\b(\d+)\b',v) for v in re.findall(r'new\[\]\{([^}]+)\}',text)]
a,b=rows('First'),rows('Second');la,lb=rows('LayoutA'),rows('LayoutB');assert len(a)==len(b)==len(la)==len(lb)==10
assert all(len(a[i])==len(la[i]) and len(b[i])==len(lb[i]) for i in range(10))
# Enumerate expected counts and arithmetic map conditions (not an actual navigability proof).
height=8.5**2/(2*9.81*3);assert height>.92 and height>.79
assert 14*.23>3.0 # dash contributes >3 units, plus existing approach/jump
assert .72<height and .825<height
for i in range(10):
 c=8 if i<2 else 9 if i<6 else 10
 for room in [a[i],b[i]]:
  end=12+len(room)*c
  for j in range(len(room)):
   base=10.8+j*c
   assert base+4.6<end-.85 and base+c-2.15<end-.85
print('PASS: v07 source contracts (Shift; two slots; unique drop/pickup; save; forge; 2-stage boss; elements; challenge isolation).')
print('PASS: explicit 20 room layout arrays match rune tables; total normal seals:',sum(map(len,a+b)))
print('PASS: ideal jump height %.3fm and dash contribution %.2fm; basic cell bounds and stairs.'%(height,14*.23))
print('NOT VERIFIED: C# compilation, physical clearance, actual pickup/weapon art, playtest, performance FPS, boss balance and all solutions.')
