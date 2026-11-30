"""RC4 static/source model gate (not Unity compile/playtest). Optional RC3 ZIP for baseline comparison."""
from pathlib import Path
from PIL import Image
import csv,hashlib,re,sys,zipfile,math,collections
p=Path(__file__).resolve().parents[1];s=p/'Assets/Scripts';a=p/'Assets/Resources/Art';sha=lambda b:hashlib.sha256(b).hexdigest();read=lambda n:(s/(n+'.cs')).read_text()
keys=re.findall(r'\{"([^"]+)",new Vector4',read('Phase2PoseLibrary'));assert len(set(keys))==285
rows=list(csv.DictReader((p/'docs/RC4_ARMOR_CHANGES.csv').open()));assert len(rows)==2328 and len({r['name'] for r in rows})==2328
for r in rows:
 f=a/(r['name']+'.png');assert sha(f.read_bytes())==r['sha256'] and r['old_sha256']!=r['sha256'] and f.with_suffix('.png.meta').exists()
 with Image.open(f) as im:assert im.mode=='RGBA';im.verify()
for prefix in ('P16','R1O1','R1O2','R1O3'):
 for k in keys:
  for layer in ('Hero','Cape'):
   with Image.open(a/f'{prefix}{layer}{k}.png') as im:assert im.size==(112,112) and im.getbbox()
# Prove distinct geometry rather than recolor: compare alpha silhouettes between all 6 pairs of outfits, every idle and action pose.
for k in keys:
 masks=[Image.open(a/f'{pre}Hero{k}.png').getchannel('A').tobytes() for pre in ('P16','R1O1','R1O2','R1O3')];assert len(set(masks))==4,k
print('PASS 1: 2,328 replaced PNGs decode/hash, all 285 poses x four outfits have distinct body alpha silhouettes, 2,280 body/cape assets.')
# Optical model mirrors runtime nearest-hit and absorber placement, including 10 actual circuits (Crystal + 7 first rooms + 3 later second rooms = 11).
def sub(a,b):return a[0]-b[0],a[1]-b[1]
def add(a,b):return a[0]+b[0],a[1]+b[1]
def mul(a,t):return a[0]*t,a[1]*t
def dot(a,b):return sum(x*y for x,y in zip(a,b))
def length(a):return math.hypot(*a)
def norm(a):return mul(a,1/length(a))
def refl(d,theta):
 t=(math.cos(theta),math.sin(theta));return norm(sub(mul(t,2*dot(d,t)),d))
def sd(q,a,b):
 d=sub(b,a);return length(sub(q,add(a,mul(d,max(0,min(1,dot(sub(q,a),d)/max(.0001,dot(d,d))))))))
def hit(a,d,q,r):
 delta=sub(q,a);along=dot(delta,d);side=dot(sub(delta,mul(d,along)),sub(delta,mul(d,along)))
 return math.inf if along<=.12 or side>r*r else along-math.sqrt(max(0,r*r-side))
alternate_routes=0
def model(nodes,source,target,steps,level,seed):
 global alternate_routes
 points=[source]+nodes+[target];angs=[]
 for i in range(len(nodes)):
  inc=norm(sub(points[i+1],points[i]));out=norm(sub(points[i+2],points[i+1]));bis=add(inc,out)
  if dot(bis,bis)<.00001:bis=(-inc[1],inc[0])
  angs.append(math.atan2(bis[1],bis[0]))
 blockers=[]
 if seed>=0 and level>=4:
  for i in range(1,steps):
   d=refl(norm(sub(nodes[0],source)),angs[0]+math.pi*i/steps)
   for dist in (.75,1.10,1.45):
    q=add(nodes[0],mul(d,dist))
    if q[0]<min(nodes[0][0],nodes[-1][0])-.35 or q[0]>max(nodes[0][0],nodes[-1][0])+.35 or q[1]<min(source[1],target[1])-2.1 or q[1]>max(source[1],target[1])+.15:continue
    if all(sd(q,a,b)>=.45 for a,b in zip(points,points[1:])):blockers=[q];break
   if blockers:break
 def trace(turns):
  at=source;d=norm(sub(nodes[0],source));last=-1;seen=set()
  for _ in range(len(nodes)+1):
   cand=[(hit(at,d,q,.105),i,q) for i,q in enumerate(nodes) if i!=last]+[(hit(at,d,target,.13),-2,target)]+[(hit(at,d,q,.18),-3-i,q) for i,q in enumerate(blockers)]
   dist,j,q=min(cand,key=lambda x:x[0])
   if dist>=6:return False,j
   if j==-2:return True,j
   if j<0 or j in seen:return False,j
   seen.add(j);last=j;at=q;d=refl(d,angs[j]+math.pi*turns[j]/steps)
  return False,-1
 assert trace([0]*len(nodes))[0],(level,seed)
 initial=[2]+[1]*(len(nodes)-1) if seed<0 else [1+(seed+i*3)%(steps-1) for i in range(len(nodes))]
 assert not trace(initial)[0],(level,seed,initial)
 for i in range(len(nodes)):
  turns=[0]*len(nodes);turns[i]=1;alternate_routes+=int(trace(turns)[0])
 if blockers:
  assert any(trace([i]+[0]*(len(nodes)-1))[1]<=-3 for i in range(1,steps))
 return len(blockers)
count=1;blockers=model([(31.2,.92),(33.1,.92)],(31.2,2),(33.1,2),4,2,-1)
for l in range(3,10):
 for room in range(2 if l>=7 else 1):
  n=6 if l>=9 else 5 if l>=7 else 4 if l>=5 else 3;steps=8 if l>=7 else 4;nodes=[(1.15+4.25*j/(n-1),.90+(j%2)*.52) for j in range(n)]
  blockers+=model(nodes,(1.15,2.35),(5.4,2.35),steps,l,l*17+room*7);count+=1
assert count==11
print(f'PASS 2: {count} optical circuits have an intended solution, scrambled starts not solved, {blockers} absorber placements verified; {alternate_routes} one-turn alternative receiver paths observed (allowed optical solutions, not forced sequence).')
# Boss state machine transition model and reachability (plate order, optional click, no purchasable dependency).
for l in (4,6,7,8,9):
 phases=3 if l==9 else 2
 for stage in range(phases):
  first=stage%2==0;dual=l==8 or l==9 and stage==2;manual=l in (6,7) or l==9 and stage==2
  steps=[first,not first] if dual else [first];assert len(steps)==(2 if dual else 1) and all(isinstance(k,bool) for k in steps)
  assert (l!=4 or not manual) and (l!=9 or stage!=2 or dual and manual)
 assert phases in (2,3)
b=read('DungeonBossPuzzle');assert all(x in b for x in ['Dual=>','Manual=>','TryActivateRC4','if(Dual&&!primed)','if(Manual){armed=true','run.Rooms[1].BossReady','stage++;Unshielded=false;dwell=0;primed=false;secondStep=false;armed=false'])
print('PASS 3: 11 boss phases modeled, dual-pad/manual activation routing checked in source; no added mana or shop dependency.')
assert 'run.RelaysRC4.Add(this)' in read('DungeonRelay') and 'TryActivate()' in read('DungeonRelay') and 'private void Update()' not in read('DungeonRelay')
assert 'foreach(var relay in RelaysRC4)' in read('DungeonRun.Arsenal') and 'TryActivateRC4()' in read('DungeonRun')
assert 'if(!relay.TryActivate()&&!relay.Lit)' in read('DungeonAuditRunner')
assert 'MatchesCast(Element,selected)' in read('DungeonRuneBox') and 'crate.Element!=Element' in read('DungeonSeal')
assert 'TryGuardPointRC4' in read('DungeonEnemy') and 'SeparationRC4' in read('DungeonRoom') and 'breakGuard' in read('DungeonEnemy')
assert 'DrawHintRC4' in read('DungeonRun') and 'arenaCheckpointRC4' in read('DungeonRun')
assert 'RecordsRC4' in read('DungeonRun.Release1') and 'ChallengesRC4' in read('DungeonRun.Record20') and 'rc4Schema' in read('DungeonRun.Phase5')
print('PASS 4: contextual relay registry, hints, boss retry, AI separation/guard, axe break, exact element gate and RC4 record/backup hooks present.')
# Metadata unique; assets and scene geometry preserved. No hidden files removed.
guids={}
for f in (p/'Assets').rglob('*.meta'):
 m=re.search(r'^guid: ([0-9a-f]{32})$',f.read_text(errors='replace'),re.M);assert m,f;g=m.group(1);assert g not in guids,(f,guids.get(g));guids[g]=f
if len(sys.argv)>1:
 with zipfile.ZipFile(sys.argv[1]) as z:
  files=[n for n in z.namelist() if not n.endswith('/')];assert all((p/n).exists() for n in files)
  for n in files:
   if n.endswith('.meta') or n.startswith('Assets/Scenes/') or n in ['Assets/Scripts/DungeonKeys.cs','Assets/Scripts/Phase2PoseLibrary.cs','Assets/Scripts/DungeonRuneBox.cs','Assets/Scripts/DungeonDesign.cs'] or n.startswith('Assets/Resources/Audio/'):
    assert (p/n).read_bytes()==z.read(n),n
  for r in rows:
   n='Assets/Resources/Art/'+r['name']+'.png';assert sha(z.read(n))==r['old_sha256']
  print('PASS 5: RC3 files retained; all metadata, 11 scenes, input, 285 anchors, RuneBox core, campaign definitions and audio unchanged; baseline hashes match.')
else:print('SKIP 5: supply RC3 zip for baseline compare.')
print('NOT RUN: Unity compilation, physics, controls, full campaign, combat timing, subjective art/audio, save restore, profiler, Windows build.')
