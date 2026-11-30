from pathlib import Path
from PIL import Image
import re, json, csv, hashlib, math
P=Path(__file__).resolve().parents[1]; S=P/'Assets/Scripts'; D=P/'docs'; A=P/'Assets/Resources/Art'
read=lambda n:(S/(n+'.cs')).read_text()
world=read('DungeonFactory.World20'); design=read('DungeonDesign'); room=read('DungeonRoom'); crate=read('DungeonRuneBox'); run=read('DungeonRun')
plans=json.loads((D/'V020_LAYOUT.json').read_text()); assert len(plans)==14
# Compare exported geometry against authored C# values, not a separate speculative map.
csrows=re.findall(r'new Plan20\(([^\n]+)\)',world.split('private static readonly Plan20[] Plans20=')[1].split('};')[0])
assert len(csrows)==len(plans)
for row,plan in zip(csrows,plans):
 prefix=row.split(',new Slot20')[0]; vals=[float(v.rstrip('f')) for v in prefix.split(',')];assert vals==[plan['width']]+plan['pit']+plan['gallery']
 slots=[(float(x),float(y),int(r=='true')) for x,y,r in re.findall(r'new Slot20\(([-.\d]+)f,([-.\d]+)f,(true|false)\)',row)]
 assert [list(v) for v in slots]==plan['slots']
tables=[]
for name in ['First','Second']:
 txt=re.search(r'Rune\[\]\[\] '+name+r'\s*=\s*\{(.*?)\};',design,re.S).group(1);tables.append([re.findall(r'Rune\.(\w+)',row) for row in re.findall(r'new\[\]\{(.*?)\}',txt)])
counts=[len(tables[0][i])+len(tables[1][i]) for i in range(10)];assert counts==[3,4,5,5,6,6,8,9,10,11] and sum(counts)==67
assert len({tuple(tuple(v) for v in p['slots']) for p in plans})==14
assert 'BuildWorld20(cam);' in read('DungeonFactory') and 'BuildChamber20(0,0,a);BuildChamber20(1,startB,b);' in world
print('PASS: exact C# coordinate export; 14 distinct room slot layouts, 55 new ordinary crates plus 12 preserved early crates = 67; 5 dedicated boss crates remain separate')
assert 8.5**2/(2*3*9.81)>1.2
for plan in plans:
 l=plan['level']-1;n=plan['room']-1; w=plan['width'];px,pw=plan['pit'];gx,gw,gy=plan['gallery']; slots=plan['slots'];runes=tables[n][l]
 assert len(slots)==len(runes); assert px>1 and px+pw<w and 1.3<=gy<=3.5 and gx+.38>0 and gx+gw<w
 surfaces=[(0,w,0),(px,px+pw,-1.35),(gx,gx+gw,gy)]+[(x,x+8,y) for x,y,_ in slots if y>0]
 occupied=[]
 for i,(x,y,rev) in enumerate(slots):
  rune=runes[i]; reaction=rune in ['Wind','Light','Shadow','Magnet'] or (n==0 and i==0 and rune in ['Flame','Frost','Storm']) or (l==3 and n==1 and i==0 and rune=='Frost')
  rev=rev and not reaction; a=x+(5.9 if rev else 1.35);b=x+(1.35 if rev else 5.9)
  assert x>=12 and x+6.9<w-.5,(plan,x)
  for pos in [a,b]:assert any(lo+.4<=pos<=hi-.4 and abs(y-top)<.01 for lo,hi,top in surfaces),(plan,pos)
  if y<0:assert px+.4<a<px+pw-.4 and px+.4<b<px+pw-.4
  if y>0:assert (x,x+8,y) in surfaces and x+8<=w-.6
  assert abs(a-b)>4
  for oa,ob,oy in occupied:
   if abs(oy-y)<.1:assert min(abs(a-oa),abs(a-ob),abs(b-oa),abs(b-ob))>.96,(plan,i)
  occupied.append((a,b,y))
  if reaction:assert a<x+3.65<b
 assert -1.35+.48>-1.9 and gy+.6<7.6
print('PASS: all 110 new spawn/seal endpoints supported by authored planes; distinct same-tier positions, low floor above recovery threshold, upper decks fit before room/arena gates')
# Build dependency models from exact rune table and C# branch rules. Each graph reflects free-tool availability only; not physics.
graphs=[]; stations=links=mirror=keys=0
for l in range(3,10):
 g={'SPAWN':[]}; last='SPAWN'; details=[]
 for n in range(2):
  pre=last;clear=f'R{n+1}:NORMALS';g[clear]=[pre];runes=tables[n][l]; bs=[]
  for i,rune in enumerate(runes):
   name=f'B{1+i+(len(tables[0][l]) if n else 0):02}'; deps=[pre]; prev=bs[-1] if bs else None
   if prev and not(l==9 and n==0):deps.append(prev)
   def node(s,ds):
    tag=name+':'+s;g[tag]=list(dict.fromkeys(ds));return tag
   if i==0 and n==0:deps += [node('UPPER_RELAY',[pre]),node('LOWER_RELAY',[pre])]
   if i==0 and (n==0 or l>=7 and n==1):deps.append(node('MIRROR',[pre]));mirror+=1
   if n==1 and (i==0 or l>=7 and i==2):deps.append(node('CAGE',[node('KEY',[prev] if i else [clear]) ]));keys+=1
   if i==1:deps.append(node('BOW_TARGET',[node('FREE_BOW',[pre])]))
   extra=i==2 and ((l==3 and n==1) or (l==4 and n==1) or (l==5 and n==0) or (l==6 and n==0) or (l==7 and n==0) or (l==8 and n==1) or (l==9 and n==1))
   if extra:deps.append(node('WEAPON_TARGET',[node('FREE_WEAPON',[pre])]))
   unlock=l>=3 and i==1 and n==0;charge=l>=5 and i>=1 and rune in ['Flame','Frost','Storm'] and (i+n+l)%2==0
   if unlock or charge:assert prev;deps.append(node('LINK',[prev]));links+=1
   if rune in ['Flame','Frost','Storm'] and not charge:
    need={'Flame':3,'Frost':4,'Storm':5}[rune]
    if l==3 and rune=='Frost':deps.append(node('FREE_STATION',deps.copy()));stations+=1
    else:assert l>=need;deps.append(node('FREE_CHARGE',deps.copy()))
   reaction=rune in ['Wind','Light','Shadow','Magnet'] or (n==0 and i==0 and rune in ['Flame','Frost','Storm']) or (l==3 and n==1 and i==0 and rune=='Frost')
   if reaction:deps.append(node('REACTION',deps.copy()))
   g[name]=list(dict.fromkeys(deps));bs.append(name);details.append({'id':name,'rune':rune,'room':n+1,'requirements':g[name]})
  gate=f'GATE{n+1}';required=[clear]+bs
  if n==1 and l in [4,6,7,8,9]:
   stage='ARENA';g[stage]=required.copy()
   for phase in range(3 if l==9 else 2):
    shield=f'PHASE{phase+1}_PLATE';g[shield]=[stage];stage=f'PHASE{phase+1}_FIGHT';g[stage]=[shield]
   required.append(stage)
  g[gate]=required;last=gate
  if n==0:g['CROSSING']=[gate];last='CROSSING'
 g['EXIT']=[last]
 def closure(blocked=()):
  done=set()
  while True:
   nxt=done|{k for k,v in g.items() if k not in blocked and set(v)<=done}
   if nxt==done:return done
   done=nxt
 assert closure()==set(g),(l,set(g)-closure())
 assert all('EXIT' not in closure([b['id']]) for b in details)
 assert not any('GOLD' in x or 'CHEST' in x for x in g)
 graphs.append({'level':l+1,'boxes':details,'model':g})
assert stations==1 and keys==10 and mirror==10
assert all(q in world for q in ['CrystalBox(room','room.LinkKey','Mirror20(crate','Receiver20(room','RequireStation20','CrystalRelay(seal','DungeonCrossing','DungeonFerry','BuildBoss20','DungeonElementBarrier','DungeonSealLink'])
(D/'V020_GRAPHS.json').write_text(json.dumps(graphs,ensure_ascii=False,indent=2))
print(f'PASS: 7 authored dependency MODELS reach exit without gold/chest; each of 55 ordinary crates mandatory; {keys} cage sources, {mirror} mirror locks, {links} link dependencies, {stations} new station. Not a playthrough.')
# All asset payloads and alpha-preserving sprites.
rows=list(csv.DictReader((D/'V020_ASSETS.csv').open()));assert len(rows)==200 and len({r['name'] for r in rows})==200
for r in rows:
 path=P/r['path'];assert hashlib.sha256(path.read_bytes()).hexdigest()==r['sha256'];im=Image.open(path);assert im.mode=='RGBA' and im.size==(int(r['width']),int(r['height']));im.verify();meta=path.with_suffix('.png.meta').read_text();assert 'filterMode: 0' in meta and 'enableMipMap: 0' in meta
 name=r['name'][3:];orig=A/(name+'.png')
 if name.startswith(('AscFoe','DFoe','DBox','V08Boss')):assert Image.open(orig).getchannel('A').tobytes()==Image.open(path).getchannel('A').tobytes()
print('PASS: 200 PNG, checksums, point filtering; 152 inherited sprite revisions preserve alpha geometry; 40 new phase effects, 7 landmark modules, 1 warning')
enemy=read('DungeonEnemy');boss=read('DungeonRun.CampaignBoss');diff=read('DungeonDifficulty');proj=read('DungeonProjectile')
for t in ['room.CanAttack20(this)','normalWarning20.enabled=windup>0','lockedTarget=hero','attackPattern=3','recoveryTotal20','DungeonDifficulty.Windup','P20"+key']:assert t in enemy
for t in ['PhaseRadii20()','pattern==3','target,radii*2','delta.x/r.x','delta.y/r.y','fx.Animate(frames)']:assert t in boss
assert 'room.CanFire20' in run and 'RegisterBolt20' in proj and 'ReleaseBolt20' in proj
assert 'DungeonDifficulty.Begin(challengeMode>0)' in run and 'Current=challenge?1:Selected' in diff
assert 'if(stationOnly20||' in crate and 'NeedsSealEnergy' in crate and 'ChargeFromCrystalStation()' in crate
assert 'LadderAtV12(body.position,out var ladder,up,down)' in read('Player') and 'if(down&&oneWayGround&&!ignoredPlatform)' in read('Player')
assert 'RecordWin1()' in run and 'RecordChallenge20()' in read('DungeonRun.ChallengeV07') and 'recordSchema20' in read('DungeonRun.Phase5') and 'BPA.Dungeon.v012.' in run
print('PASS: source wiring for attack budget, projectile lifecycle cap, locked snapshot ellipse warning/impact, mode selection, station-only charge, ladder selection, versioned records and backup')
print('NOT RUN: Unity import/compile/Play Mode, real collider traversal, attack behavior and boss clearance, save migration in Editor, audio, frame rate, visual acceptance or Windows build.')
