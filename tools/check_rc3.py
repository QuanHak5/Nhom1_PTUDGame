"""Current RC3 static gate. Not a Unity compiler or playtest. Optional RC2 and archive paths for preservation/rollback check."""
from pathlib import Path
import re,csv,hashlib,zipfile,sys,collections,wave
from PIL import Image
p=Path(__file__).resolve().parents[1];art=p/'Assets/Resources/Art';audio=p/'Assets/Resources/Audio';scripts=p/'Assets/Scripts';docs=p/'docs'
sha=lambda b:hashlib.sha256(b).hexdigest()
keys=re.findall(r'\{"([^\"]+)",new Vector4',(scripts/'Phase2PoseLibrary.cs').read_text())
assert len(keys)==len(set(keys))==285
assert set(keys)=={f'{s}{i}' for s,n in zip(['Idle','Run','Dash','Jump','Apex','Fall','Land','Double','Climb','Push','Pull','Lift','Carry','Place','Hurt','Death','Victory','Charge','Cast'],[8,12,8,6,3,6,6,6,8,8,8,6,8,6,6,10,10,8,8]) for i in range(n)}|{w+m+str(i) for w in ['Sword','Staff','Bow','Spear','Saber','Axe'] for m in ['Attack','Charged','Special'] for i in range(8)}
def image(n,size=None):
 f=art/(n+'.png');assert f.is_file() and f.with_suffix('.png.meta').is_file(),n
 with Image.open(f) as im:
  assert im.mode=='RGBA',n
  if size:assert im.size==size,n
  im.verify()
 return f
for pre in ['P16','R1O1','R1O2','R1O3']:
 for k in keys:
  image(pre+'Hero'+k,(112,112));image(pre+'Cape'+k,(112,112))
 for i in range(8):image(pre+'MenuBodyIdle'+str(i),(112,112))
 for i in range(12):image(pre+'Scarf'+str(i))
for i in range(8):
 image('P16BlinkIdle'+str(i),(112,112));image('RC3Vine'+str(i),(24,32))
 for j in range(12):image(f'P16HairIdle{i}_{j}',(112,112))
for o in range(1,4):
 for n in ['Upper','Fore','Hand']:image(f'RC3Rig{o}{n}',(32,20))
print('PASS 1: 285 poses x 4 outfits x 2 layers (2,280) + menu, scarf, hair, blink, rig, vine assets decode and metadata present.')
for w in ['Sword','Staff','Bow','Spear','Saber','Axe']:
 for e in ['Arcane','Flame','Frost','Storm']:
  image('P16Material'+w+e,(192,192))
  if e!='Arcane':
   seq=[image('P16Aura'+w+e+str(i)) for i in range(12)]; assert len({sha(f.read_bytes()) for f in seq})>1
  for m in range(3):
   for i in range(8):image('P16CFX'+w+e+str(m)+'_'+str(i))
print('PASS 2: 24 weapon materials, 216 aura frames, 576 combat effect frames. This validates resources, not hitbox execution.')
biomes=['Crypt','Moss','Crystal','Ember','Ice','Storm','Temple','Blood','Void','Royal']
for b in biomes:
 a=image('P16Tile'+b,(64,64));alt=image('RC3Tile'+b+'B',(64,64));assert sha(a.read_bytes())!=sha(alt.read_bytes());image('P16Edge'+b,(64,12));image('R1Far'+b);image('R1Atmos'+b)
assert len({sha((art/f'RC3Vine{i}.png').read_bytes()) for i in range(8)})>=5
fac=(scripts/'DungeonFactory.cs').read_text();assert 'visual="RC3Tile"+visual.Substring(7)+"B"' in fac and 'Setup("RC3Vine",8' in fac
pl=(scripts/'Player.cs').read_text();assert 'Outfit1.Rig("Upper")' in pl and 'P16Hero"+phase2PoseKey' in pl and 'P16Cape"+capeKey' in pl and 'dungeon.Charging?.86f:dungeon.Attacking?.68f:.46f' in pl
assert not re.search(r'"(?:DHero|V07DHero|V09DHero|V10DHero|AscHero|P2Hero|P2Cape)',pl)
print('PASS 3: 10 biome materials + 10 variants + 10 edges, vine sequence, single current hero generation and outfit arms wired in source.')
arch=list(csv.DictReader((docs/'RC3_ARCHIVED.csv').open()));assert len(arch)==1010
assert all(not (p/r['path']).exists() and not Path(str(p/r['path'])+'.meta').exists() for r in arch)
oldguids={r['guid'] for r in arch};guids={}
for f in (p/'Assets').rglob('*.meta'):
 text=f.read_text(errors='replace');m=re.search(r'^guid: ([0-9a-f]{32})$',text,re.M);assert m,f;g=m.group(1);assert g not in guids,(f,guids.get(g));guids[g]=str(f)
assert not oldguids&guids.keys()
text='\n'.join(f.read_text(errors='replace') for f in (p/'Assets').rglob('*') if f.is_file() and f.suffix in ('.cs','.unity','.prefab','.asset','.anim','.controller','.mat','.spriteatlas','.playable','.json'))
assert not any(g in text for g in oldguids)
assert not re.search(r'"(?:DHero|V07DHero|V09DHero|V10DHero|AscHero|P2Hero|P2Cape|V12Ladder)',text)
print('PASS 4: 1,010 assets absent from active project; no archived GUID in inspected serialized text/C#; unique remaining GUIDs:',len(guids))
rows=list(csv.DictReader((docs/'RC3_ART_CHANGES.csv').open()));assert len(rows)==1815 and sum(not r['old_sha256'] for r in rows)==27
for r in rows:
 f=image(r['name'],(int(r['width']),int(r['height'])));assert sha(f.read_bytes())==r['sha256']
for r in csv.DictReader((docs/'RC3_AUDIO_CHANGES.csv').open()):
 f=audio/r['file'];assert sha(f.read_bytes())==r['sha256'];assert -12<float(r['peak_dbfs'])<-1
 with wave.open(str(f),'rb') as wav:assert wav.getframerate()==int(r['sample_rate']) and wav.getnchannels()==1 and wav.getsampwidth()==2
assert len(list(audio.glob('R1P15*.ogg')))==26 and len(list(audio.glob('R1V10Ambient*.ogg')))==10
assert 'string key=(n.StartsWith("P15")||n.StartsWith("V10Ambient"))?"R1"+n:n' in (scripts/'DemoAudio.cs').read_text()
print('PASS 5: RC3 art replacement hashes, 18 SFX file headers and peak levels, 36 mastered tracks, audio routing. No subjective listening.')
if len(sys.argv)>2:
 with zipfile.ZipFile(sys.argv[1]) as original,zipfile.ZipFile(sys.argv[2]) as archive:
  assert archive.testzip() is None
  for r in arch:
   a=r['path'];assert sha(archive.read(a))==r['sha256'];assert original.read(a)==archive.read(a);assert original.read(a+'.meta')==archive.read(a+'.meta')
  for f in original.namelist():
   if f.startswith('Assets/Scenes/') or f in ['Assets/Scripts/DungeonFactory.World20.cs','Assets/Scripts/DungeonFactory.Crystal.cs','Assets/Scripts/DungeonFactory.Campaign.cs','Assets/Scripts/DungeonMirror.cs','Assets/Scripts/DungeonRuneBox.cs','Assets/Scripts/DungeonSeal.cs','Assets/Scripts/DungeonRelay.cs','Assets/Scripts/DungeonKeys.cs','Assets/Scripts/DungeonRun.Record20.cs','Assets/Scripts/DungeonDifficulty.cs','Assets/Scripts/DungeonRun.Phase5.cs','Assets/Scripts/DungeonBossPuzzle.cs']:
    if not f.endswith('/'):assert (p/f).read_bytes()==original.read(f),f
  for r in rows:
   if r['old_sha256']:
    path='Assets/Resources/Art/'+r['name']+'.png';assert sha(original.read(path))==r['old_sha256'];assert original.read(path+'.meta')==(p/(path+'.meta')).read_bytes()
  old=original.read('ProjectSettings/ProjectSettings.asset').decode();new=(p/'ProjectSettings/ProjectSettings.asset').read_text();assert old.replace('\r\n','\n').replace('bundleVersion: 1.0.0-rc2','bundleVersion: 1.0.0-rc3')==new
 print('PASS 6: archived assets AND metadata byte-identical to RC2; 11 scenes and selected puzzle/save/input/difficulty files unchanged; retained art GUIDs unchanged; version-only ProjectSettings change.')
else:print('SKIP 6: supply RC2.zip and Legacy_Archive.zip for preservation audit.')
print('NOT RUN: Unity compilation, runtime import/dependency audit, Play Mode, graphics review, audio listening, campaign, save migration, profiler, build.')
