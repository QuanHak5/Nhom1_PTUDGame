from pathlib import Path
from PIL import Image
import re,csv,hashlib,json,math,zipfile,collections
p=Path(__file__).resolve().parents[1];s=p/'Assets/Scripts';a=p/'Assets/Resources/Art';src=(s/'DungeonFactory.Crystal.cs').read_text()
rows=list(csv.DictReader((p/'docs/PHASE3_ASSETS.csv').open()))
assert len(rows)==14
for r in rows:
 f=a/(r['name']+'.png');assert hashlib.sha256(f.read_bytes()).hexdigest()==r['sha256']
 with Image.open(f) as im:assert im.mode=='RGBA' and im.size==(int(r['width']),int(r['height']))
 assert 'filterMode: 0' in f.with_suffix('.png.meta').read_text() and 'enableMipMap: 0' in f.with_suffix('.png.meta').read_text()
print('PASS: 14 new art modules, SHA256, RGBA, point filtering, no mipmaps')
# Extract five box spawn and seal coordinates directly from the authored source.
def parse(v):return {'low':-1.4,'high':2.4}.get(v,float(v.rstrip('f')) if v not in ['low','high'] else 0)
pattern=r'CrystalBox\(([ab]),"(B\d+)",Rune\.(\w+),new Vector2\(([^,]+),([^\)]+)\),new Vector2\(([^,]+),([^\)]+)\)\)'
boxes=[]
for room,id,rune,x,y,tx,ty in re.findall(pattern,src):boxes.append(dict(room=room,id=id,rune=rune,spawn=[parse(x),parse(y)],seal=[parse(tx),parse(ty)]))
assert [(b['id'],b['rune']) for b in boxes]==[('B01','Stone'),('B02','Wood'),('B03','Storm'),('B04','Frost'),('B05','Wood')]
surfaces=[(0,36,0),(44,60,0),(36,44,-1.4),(8,17,2.4),(26,32,2.4),(47,55,2.4)]
for b in boxes:
 for key in ['spawn','seal']:
  x,y=b[key];assert any(l+.45<x<r-.45 and abs(y-h)<.001 for l,r,h in surfaces),(b,key)
 assert abs(b['spawn'][1]-b['seal'][1])<.001 and abs(b['spawn'][0]-b['seal'][0])>=3
assert 'if(level==2){BuildCrystalDungeon(cam);return;}' in (s/'DungeonFactory.cs').read_text()
assert 'new[]{Rune.Storm,Rune.Frost,Rune.Wood}' in (s/'DungeonDesign.cs').read_text()
assert len(re.findall(r'CrystalLadder\("',src))==6 and len(re.findall(r'CrystalEnemy\([ab],Foe\.',src))==7
print('PASS: authored source contains 5 boxes on supported surfaces, 6 climb paths, 7 enemies, independent Level03 entry; 2.4/0/-1.4 tiers')
# Free station geometry and power linkage.
for name,x,y,box in [('Sét',30,.56,boxes[2]),('Băng',39.8,-.84,boxes[3])]:
 assert math.dist((x,y),(box['spawn'][0],box['spawn'][1]+.48))<2
assert 'Setup(run,s3,.10f,high-.10f)' in src and 'Setup(run,s4)' in src and 'Setup(run,s5,new Vector3' in src
station=(s/'CrystalChargeStation.cs').read_text();crate=(s/'DungeonRuneBox.cs').read_text();run=(s/'DungeonRun.cs').read_text()
assert 'if(TryCrystalCharge())return;' in run and 'run.Level!=2' in crate and 'crate.ChargeFromCrystalStation()' in station and 'SpendMana' not in station
assert 'run.Level==2&&(Element==Rune.Storm||Element==Rune.Frost)' in crate
assert 'source.Lit' in (s/'CrystalPoweredLift.cs').read_text() and 'source.Lit' in (s/'CrystalShortcut.cs').read_text()
assert 'if(Sealed||Carried)return;' in crate and 'if(!body || Sealed) return true;' in crate
assert 'if(keys.Add(id))' in (s/'DungeonRoom.cs').read_text()
assert 'if(!Cleared || LitCount<Seals.Count) return;' in (s/'DungeonRoom.cs').read_text()
assert 'r.Setup(run,index,start,end,ordered)' in src and 'bool ordered=true' in src and 'room.CanSeal(Number)' in (s/'DungeonSeal.cs').read_text()
# Model dependency graph: closure must reach EXIT without optional reward, talents, gold, or chest.
graph={'SPAWN':[], 'BOW':['SPAWN'],'COMBAT_A':['BOW','MELEE_A_RC2'],'MELEE_A_RC2':['SPAWN'],'RELAY_A':['SPAWN'],'B01':['COMBAT_A','RELAY_A'],'ARROW':['BOW'],'B02':['B01','ARROW'],'GATE1':['B01','B02','COMBAT_A'],'COMBAT_B':['GATE1','MELEE_B_RC2'],'MELEE_B_RC2':['GATE1'],'K01':['COMBAT_B'],'CAGE01':['K01'],'MIRROR':['COMBAT_B'],'STORM_CHARGE':['CAGE01','MIRROR'],'B03':['STORM_CHARGE'],'LIFT':['B03'],'FROST_CHARGE':['GATE1'],'B04':['B03','FROST_CHARGE'],'BRIDGE':['B04'],'RELAY_B':['LIFT','BRIDGE'],'B05':['B04','RELAY_B'],'SHORTCUT':['B05'],'GATE2':['B03','B04','B05','COMBAT_B'],'EXIT':['GATE2']}
def closure(blocked=()):
 done=set();changed=True
 while changed:
  old=len(done);done|={n for n,deps in graph.items() if n not in blocked and set(deps)<=done};changed=len(done)>old
 return done
assert closure()==set(graph)
for necessary in ['B01','B02','B03','B04','B05','K01','MIRROR','FROST_CHARGE','STORM_CHARGE','LIFT']:assert 'EXIT' not in closure([necessary]),necessary
assert not any('CHEST' in n or 'GOLD' in n for n in graph)
print('PASS: authored dependency MODEL has no cycle, reaches EXIT with no gold/chest; removing each mandatory model node blocks EXIT (not a runtime proof).')
# Geometric estimates: all mandatory elevation transitions use ladder/lift; low floor safe; lift meets high landing.
assert -1.4+.55>-1.9
assert abs((2.4-.10)+.10-2.4)<.0001 and 47-(45.9+2.15/2)<.05
assert 2.4>8.5**2/(2*3*9.81)
print('PASS: lower floor above fall threshold, lift top matches high floor and horizontal gap 0.025m; mandatory climbs use ladders/lift rather than double jump (ideal geometry only).')
(p/'docs/PHASE3_CRYSTAL_GRAPH.json').write_text(json.dumps({'boxes':boxes,'surfaces':surfaces,'dependencies_design_model':graph},ensure_ascii=False,indent=2))
# GUID integrity, no missing metadata, original base path preservation.
guids=[]
for m in (p/'Assets').rglob('*.meta'):
 g=re.search(r'^guid: (\w+)',m.read_text(errors='replace'),re.M)
 if g:guids.append(g.group(1))
assert len(guids)==len(set(guids))
print('PASS: unique Unity asset GUIDs:',len(guids))
print('NOT RUN: Unity compile, input/physics playthrough, cage/mirror interaction, station gameplay, lift contact, actual time 8–12 minutes, frame rate, visual parity.')
