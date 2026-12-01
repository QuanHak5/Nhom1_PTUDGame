from pathlib import Path
from PIL import Image
import re,hashlib,csv,math,collections
p=Path(__file__).resolve().parents[1];s=p/'Assets/Scripts';a=p/'Assets/Resources/Art';f=(s/'DungeonFactory.cs').read_text();run=(s/'DungeonRun.Ascension.cs').read_text();pl=(s/'Player.cs').read_text();bolt=(s/'DungeonHeroBolt.cs').read_text();ars=(s/'DungeonRun.Arsenal.cs').read_text();enemy=(s/'DungeonEnemy.cs').read_text()
manifest=list(csv.DictReader((p/'docs/ASCENSION_ASSET_MANIFEST.csv').open()));assert len(manifest)==len({r['name'] for r in manifest})
for r in manifest:
 path=p/r['path'];assert path.exists() and Path(str(path)+'.meta').exists(),r
 with Image.open(path) as im:assert im.mode=='RGBA' and im.size==(int(r['width']),int(r['height'])) and im.getchannel('A').getextrema()==(0,255),r['name']
print('PASS:',len(manifest),'manifest assets, RGBA alpha and import metadata')
states={'Idle':8,'Run':12,'Jump':6,'Fall':6,'Land':6,'Double':6,'Dash':8,'Climb':8,'Push':8,'Pull':8,'Lift':6,'Carry':8,'Place':6,'Hurt':6,'Death':10,'Victory':10,'Charge':6,'Cast':6}
hero=[f'AscHero{k}{i}' for k,n in states.items() for i in range(n)]+[f'AscHero{w}{mode}{i}' for w in ['Sword','Staff','Bow','Spear','Saber','Axe'] for mode in ['Attack','Special'] for i in range(6)]
assert all((a/(n+'.png')).exists() for n in hero)
assert 'AscHero"+weapon' in pl and 'Elbow(shoulder,grip)' in pl and 'bowStringA' in pl and 'GripLocal(dir,pose,extension)' in pl and 'Phase2PoseLibrary.Shoulder' in pl
unique=len({hashlib.sha256((a/(n+'.png')).read_bytes()).hexdigest() for n in hero})
print('PASS:',len(hero),'hero frames referenced by state/weapon patterns;',unique,'unique pixel payloads (shared poses expected)')
for e in ['Flame','Frost','Storm','Arcane']:
 for shape in ['Arrow','Orb','Wave']:
  frames=[a/f'Asc{shape}{e}{i}.png' for i in range(4)];assert len({hashlib.sha256(x.read_bytes()).hexdigest() for x in frames})==4
assert 'hit.Clear()' in bolt and 'ReturnBolt(this)' in bolt and 'boltCreated>=64' in run and 'strikeElement=element' in ars and 'SwordWave(CurrentRoom()' in ars and 'ElementAfterHit' in bolt and 'burnTick' in enemy
print('PASS: 48 distinct animated projectile frames, pooled swept flight, snapshot and status source wiring')
for name in ['Fire','Ice','Shadow','Storm','Royal']:
 for suffix in ['0','1','2','3','Wind','Hurt','Attack0','Attack1','Attack2','Death0','Death1','Death2','Death3']:assert (a/f'V08Boss{name}{suffix}.png').exists()
for name in ['Slime','Skeleton','Bat','Mage','Archer','Shield']:
 for suffix in ['0','1','2','3','Wind','Hurt','Attack0','Attack1','Attack2']:assert (a/f'AscFoe{name}{suffix}.png').exists()
 assert all((a/f'DFoe{name}Death{i}.png').exists() for i in range(4))
print('PASS: 5 x 13 boss frames; 6 normal families x 9 states and 4 death frames')
rows=re.findall(r'new float\[\]\{([^}]+)\}',re.search(r'UpperV11=\{(.*?)\};',f,re.S).group(1));xs=[float(v.rstrip('f')) for v in re.search(r'TunnelV11=\{([^}]+)\}',f).group(1).split(',')];assert len(rows)==len(xs)==20
assert len(set(rows))==20; apex=8.5**2/(2*3*9.81)
for i,row in enumerate(rows):
 vals=[float(v.rstrip('f')) for v in row.split(',')];upper=list(zip(vals[::3],vals[1::3],vals[2::3]));combat=18 if i//2<2 else 25 if i//2<6 else 30;tw=5.0 if i//2<2 else (9.0 if i%2==0 else 8.4) if i//2>=6 else (7.5 if i%2==0 else 7.0);assert xs[i]+tw<combat-2
 for j,(x,w,y) in enumerate(upper):
  assert 0<x<x+w<combat and y<4.3
  if j:
   lx,lw,ly=upper[j-1];dy=y-ly;dx=max(0,x-lx-lw);assert dy<apex and dx<5*(8.5+math.sqrt(8.5**2-2*3*9.81*dy))/(3*9.81)
  else:assert y<apex
assert 'DungeonLiftAsc' in f and 'verticalCell' in f and 'patrolLeft=left+.35f' in f
print('PASS: 20 unique upper route arrays, 20 lower chambers, theoretical base jump geometry; lift and vertical puzzle source wiring')
print('NOT RUN: compilation, Play Mode, actual collider and ladder navigation, boss fights, shader/render review, profiler and Windows build.')
