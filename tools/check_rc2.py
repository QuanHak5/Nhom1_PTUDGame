from pathlib import Path
import re,math,csv,hashlib,itertools,json
from PIL import Image
p=Path(__file__).resolve().parents[1]; s=p/'Assets/Scripts'
def read(n):return (s/(n+'.cs')).read_text()
# Match actual predicate and callers; independently evaluate all rune and input combinations.
box=read('DungeonRuneBox');run=read('DungeonRun');station=read('CrystalChargeStation');seal=read('DungeonSeal')
assert 'MatchesCast(Element,selected)' in box and 'nearest.Charge(element)' in run and 'selected!=0&&!DungeonRuneBox.MatchesCast(crate.Element,selected)' in station
assert 'Sealed||Caged||Carried||!MatchesCast' in box and 'NeedsSealEnergy || Charged || !run.Has' in box
assert 'crate.Element!=Element || !crate.Charged' in seal and 'crate.ChargeFromCrystalStation()' in station
pairs=re.findall(r'\(rune==Rune\.(\w+)&&selected==(\d)\)',box);assert set(pairs)=={('Flame','1'),('Frost','2'),('Storm','3')}
runes=['Wood','Stone','Flame','Frost','Storm','Wind','Light','Shadow','Magnet']; good={(r,int(i)) for r,i in pairs}; assert sum((r,i) in good for r in runes for i in range(4))==3
print('PASS: 36 rune/input combinations (3 ordinary accepted); selected-element call, locked/carry/station/link guards and seal charge/type checks wired. Model, not C# execution.')
# Independently compute all optical circuit orientations, matching actual builder count and coordinates.
mirror=read('DungeonMirror');world=read('DungeonFactory.World20');assert 'solutionAngles[i]+180f*turns[i]/steps' in mirror and 'reaches&=aligned' in mirror and 'if(reaches&&!solved)' in mirror
assert 'level>=9?6:level>=7?5:level>=5?4:3' in world and 'level>=7?8:4' in world
unit=lambda v:(v[0]/math.hypot(*v),v[1]/math.hypot(*v))
sub=lambda a,b:(a[0]-b[0],a[1]-b[1])
def verify(points,steps):
 for i in range(1,len(points)-1):
  inc=unit(sub(points[i],points[i-1]));out=unit(sub(points[i+1],points[i])); bis=(inc[0]+out[0],inc[1]+out[1]);theta=math.atan2(bis[1],bis[0]);hits=[]
  for t in range(steps):
   tangent=(math.cos(theta+math.pi*t/steps),math.sin(theta+math.pi*t/steps));proj=sum(x*y for x,y in zip(inc,tangent)); d=(2*proj*tangent[0]-inc[0],2*proj*tangent[1]-inc[1]);hits.append(sum(x*y for x,y in zip(out,d))>.995)
  assert hits==[True]+[False]*(steps-1),hits
verify([(31.2,2),(31.2,.92),(33.1,.92),(33.1,2)],4)
for level in range(3,10):
 count=6 if level>=9 else 5 if level>=7 else 4 if level>=5 else 3;steps=8 if level>=7 else 4
 points=[(1.15,2.35)]+[(1.15+4.25*j/(count-1),.90+.52*(j%2)) for j in range(count)]+[(5.4,2.35)]
 verify(points,steps)
 assert all(abs(y-.55)<1.75 for x,y in points[1:-1]);assert min(math.dist(a,b) for a,b in zip(points[1:-2],points[2:-1]))>.84
print('PASS: 2–6 mirror circuit geometry; each node exactly one valid orientation among 4/8; all nodes reachable in ideal gallery model; no duplicate orientations.')
# Parse all authored plans and assert new lever targets are on supported walkable surface, independent from solving Box.
rows=re.findall(r'new Plan20\(([^\n]+)\)',world);assert len(rows)==14
for idx,row in enumerate(rows):
 nums=[float(x.rstrip('f')) for x in row.split(',')[:6]]; width,px,pw,gx,gw,gy=nums
 slots=[(float(x),float(y)) for x,y in re.findall(r'new Slot20\(([\d.\-]+)f,([\d.\-]+)f,',row)]
 level=idx//2+3
 assert 1.15+4.25<gw-.5
 if idx%2==0:
  relays=[(gx+gw-(1.7 if level<5 else .95),gy),(px+pw-(1.8 if level<5 else .95),-1.35)]
  surfaces=[(gx,gx+gw,gy),(px,px+pw,-1.35)]+[(x,x+8,y) for x,y in slots if y>0]
  high=sorted([a for a in slots if a[1]>0],key=lambda a:-a[1]);
  if level>=6:assert high;relays.append((high[0][0]+7,high[0][1]))
  if level>=8:assert len(high)>=2;relays.append((high[1][0]+.95,high[1][1]))
  assert len(relays)==(4 if level>=8 else 3 if level>=6 else 2)
  for x,y in relays:assert any(lo+.4<=x<=hi-.4 and abs(y-h)<.001 for lo,hi,h in surfaces),(idx,x,y)
 # extra melee locations on independent gallery with 0.55 margin and 2+ unit initial spacing
 count=3 if level>=7 else 2
 points=[gx+1.15+j*(gw-2.3)/(count-1) for j in range(count)]
 assert all(gx+.55<x<gx+gw-.55 for x in points)
print('PASS: 14 plans support new gallery enemies; 7 first-room lever layouts use existing gallery/pit/decks (ideal geometry, no physical reachability claim).')
# Exact range derived from base weapons, projectile distance clamped, ranged trigger uses same source.
weapons=read('DungeonWeapons');enemy=read('DungeonEnemy');proj=read('DungeonProjectile')
assert 'Range[(int)Weapon.Bow]:Range[(int)Weapon.Staff]' in weapons and enemy.count('DungeonWeapons.EnemyRange(kind)')==2 and 'DungeonWeapons.EnemyRange(archer?Foe.Archer:Foe.Mage)' in run
assert 'Vector2.ClampMagnitude(step,remainingRange)' in proj and 'remainingRange-step.magnitude' in proj and 'WallFraction(old,next)' in proj
for range_,speed,dt in itertools.product((7.5,9),(4.8,7.5,9),(1/30,1/60,.25)):
 rem=range_;travel=0
 while rem>1e-8:
  dx=min(rem,speed*dt);travel+=dx;rem-=dx
 assert abs(travel-range_)<1e-7
print('PASS: normal ranged attack source parity with 7.5/9 baseline, 18 independent projectile distance simulations; retains wall sweep.')
# HUD sizing and click regions, sprite integrity, no actual game rendering.
hud=read('DungeonRun.V12');assert 'new Rect(x,y,116,40)' in hud and 'float x=(w-240)*.5f,y=12' in hud and 'DShopDash' not in hud
assert 'new Rect((w-240)*.5f,12,240,40).Contains(m)' in run and 'new Rect(14,h-189,446,76)' not in run
for w in (1280,1366,1920,2560):assert (w-240)/2>=502 and (w+240)/2<=w-330
for name in ['DungeonFactory','DungeonFactory.Campaign','DungeonFactory.Crystal']:assert '"V12Ladder"' not in read(name) and '"RC2Vine"' in read(name)
rows=list(csv.DictReader((p/'docs/RC2_ASSETS.csv').open()));assert len(rows)==19
for row in rows:
 f=p/row['path'];assert hashlib.sha256(f.read_bytes()).hexdigest()==row['sha256'];assert 'guid: '+row['guid'] in Path(str(f)+'.meta').read_text()
 with Image.open(f) as im:assert im.mode=='RGBA' and im.getchannel('A').getextrema()==(0,255)
assert 'RC2Lever"+target.Element+"Off"' in read('DungeonRelay') and 'RC2Lever"+target.Element+"On"' in read('DungeonRelay')
assert 'RecordsRC2' in read('DungeonRun.Release1') and 'ChallengesRC2' in read('DungeonRun.Record20') and 'rc2Schema' in read('DungeonRun.Phase5')
print('PASS: 19 RGBA assets, hashes, GUIDs; all ladder renderers route to vines; 2-chip top HUD and mouse guard at four logical widths; record isolation wiring.')
print('NOT RUN: Unity compiler, Play Mode, geometry/collision traversal, input feel, actual charge and enemy combat, all 10 clears, FPS, Windows build.')
