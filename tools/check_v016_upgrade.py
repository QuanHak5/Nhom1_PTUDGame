from pathlib import Path
from PIL import Image
import csv,hashlib,re,sys
P=Path(__file__).resolve().parents[1];A=P/'Assets/Resources/Art';S=P/'Assets/Scripts';D=P/'docs'
W='Sword Staff Bow Spear Saber Axe'.split();E='Flame Frost Storm'.split();B='Crypt Moss Crystal Ember Ice Storm Temple Blood Void Royal'.split()
rows=list(csv.DictReader((D/'V016_ASSET_MANIFEST.csv').open()));names={r['name'] for r in rows};assert len(names)==len(rows)==len(list(A.glob('P16*.png')))
for r in rows:
 f=P/r['path'];assert hashlib.sha256(f.read_bytes()).hexdigest()==r['sha256'];im=Image.open(f);assert im.mode=='RGBA' and im.size==(int(r['width']),int(r['height']));im.verify();m=f.with_suffix('.png.meta').read_text();assert 'filterMode: 0' in m and 'enableMipMap: 0' in m
print(f'PASS: {len(rows)} new PNGs, SHA256, dimensions, point filtering, mipmaps off')
def check(n):assert n in names,n
anchors=list(csv.DictReader((D/'PHASE2_POSE_ANCHORS.csv').open()));assert len(anchors)==285
for r in anchors:
 k=r['pose'];check('P16Hero'+k);check('P16Cape'+k)
 for layer in ['Hero','Cape']:
  old=Image.open(A/f'P2{layer}{k}.png');new=Image.open(A/f'P16{layer}{k}.png');assert new.size==old.size==(112,112)
  if layer=='Cape' or not k.startswith('Idle'):assert new.getchannel('A').tobytes()==old.getchannel('A').tobytes(),k
for i in range(8):
 check('P16BlinkIdle'+str(i));check('P16MenuBodyIdle'+str(i))
 hashes=set()
 for j in range(12):
  n=f'P16HairIdle{i}_{j}';check(n);hashes.add(hashlib.sha256((A/(n+'.png')).read_bytes()).hexdigest())
 assert len(hashes)>=4,(i,len(hashes))
for j in range(12):check('P16Scarf'+str(j))
print('PASS: 285 original pose keys + cape, exact pose dimensions, retained non-idle alpha/anchors, 96 layered hair sprites, 8 blink overlays, scarf and menu idle')
for w in W:
 for e in ['Arcane']+E:
  n='P16Material'+w+e;check(n);base=('AscGripBow' if w=='Bow' else 'V09Grip'+w) if e=='Arcane' else 'P2Material'+w+e
  assert Image.open(A/(n+'.png')).getchannel('A').tobytes()==Image.open(A/(base+'.png')).getchannel('A').tobytes()
  if e!='Arcane':
   seq=['P16Aura'+w+e+str(f) for f in range(12)]
   assert len({hashlib.sha256((A/(n+'.png')).read_bytes()).hexdigest() for n in seq})==12
   for n in seq:check(n)
  for m in range(3):
   for f in range(8):check('P16CFX'+w+e+str(m)+'_'+str(f))
for e in ['Arcane']+E:
 for f in range(8):check('P16CFImpact'+e+str(f))
 for shape in ['Arrow','Orb','Wave']:
  for f in range(4):check('P16CF'+shape+e+str(f))
print('PASS: 24 weapon materials preserve original alpha, 18 distinct 12-frame aura loops, 72 x 8 action frames, 32 impact and 48 projectile frames')
for b in B:
 for q in ['Far','Fore','Tile','Edge']:check('P16'+q+b)
for k in range(5):check('P16CrystalLandmark'+str(k))
for k in range(2):check('P16CrystalCluster'+str(k))
for k in range(12):check('P16Torch'+str(k));check('P16FallWater'+str(k))
for k in ['Ember','Snow','Leaf','Mote','Bubble','Fish','Rune','Spark','Dust','Wisp']:
 for f in range(8):check('P16'+k+str(f))
print('PASS: 10 biome environment sets, crystal landmark modules, 12-frame torch/waterfall and 10 ambient effect types')
pl=(S/'Player.cs').read_text();fac=(S/'DungeonFactory.cs').read_text();cr=(S/'DungeonFactory.Crystal.cs').read_text();enemy=(S/'DungeonEnemy.cs').read_text();box=(S/'DungeonRuneBox.cs').read_text();menu=(S/'DungeonRun.V08.cs').read_text();world=(S/'LivingWorld16.cs').read_text();aura=(S/'LivingAura16.cs').read_text();run=(S/'DungeonRun.cs').read_text();art=(S/'DungeonRun.V12.cs').read_text();asc=(S/'DungeonRun.Ascension.cs').read_text()
for t in ['P16Hero','P16Cape','P16Hair','P16Scarf','P16Blink','P16Material','P16Aura','LivingAura16.Attach','dungeon.WeaponElement>0','GripLocal','Phase2AttackFrame']:assert t in pl,t
assert all(t in fac for t in ['R1Far','P16Fore','LivingWorld16','LivingProp16','P16TileCrystal']) and 'LivingSurface16' in cr
assert 'LivingAura16.Attach' in box and 'Charged&&!Caged' in box and 'LivingAura16.Attach' in enemy and 'view.size' in enemy
assert all(t in menu for t in ['P16MenuBodyIdle','P16HairIdle','P16BlinkIdle','Time.unscaledTime'])
assert 'Capacity=32' in world and 'reduced?10:Capacity' in world and 'reduced?1:dots.Length' in aura and 'cameraView.orthographicSize' in aura
assert 'BPA.ReduceVFX' in aura and 'BPA.ReduceVFX' in world and 'P16CFX' in art and 'P16CF' in asc and 'arc.Animate' in asc
for f in S.glob('Living*16.cs'):
 t=f.read_text();assert not re.search(r'AddComponent\s*<\s*(?:\w*Collider\w*|Rigidbody\w*)\s*>',t),f
assert 'BPA.Dungeon.v012.' in run and 'GetInstanceID(' not in ''.join(f.read_text() for f in S.glob('*.cs'))
print('PASS: runtime source hooks, no colliders added by visual-only modules, aura off when neutral/locked, culling and reduced VFX limits, save namespace, CS0619 fix retained')
print('NOT RUN: Unity compiler, editor import, play mode, 72 combat combinations in runtime, 10-level traversal, audio audition, Profiler, art approval or Windows build.')
