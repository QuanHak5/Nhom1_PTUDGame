from pathlib import Path
from PIL import Image
import re,hashlib,zipfile,sys,math
p=Path(__file__).resolve().parents[1];a=p/'Assets/Resources/Art';s=p/'Assets/Scripts';sha=lambda b:hashlib.sha256(b).hexdigest();read=lambda n:(s/(n+'.cs')).read_text()
keys=re.findall(r'\{"([^"]+)",new Vector4',read('Phase2PoseLibrary'));assert len(set(keys))==285
prefix=['P16','R1O1','R1O2','R1O3']; count=0
for key in keys:
 for pre in prefix:
  for layer in ('Hero','Cape'):
   with Image.open(a/f'{pre}{layer}{key}.png') as im:assert im.size==(112,112) and im.mode=='RGBA' and im.getchannel('A').getbbox();count+=1
print(f'PASS: {count} valid nonempty pose sprites on the existing 285-key rig.')
for i,pre in enumerate(prefix):
 for layer in ('Back','Front'):
  fs=[a/f'RC5Regalia{i}{layer}{j}.png' for j in range(16)];assert len({sha(f.read_bytes()) for f in fs})>=12
  for f in fs:
   with Image.open(f) as im:assert im.size==(112,112) and im.getchannel('A').getbbox()
 for j in range(8):
  with Image.open(a/f'{pre}MenuBodyIdle{j}.png') as im:assert im.size==(112,112) and im.getchannel('A').getbbox()
 for t in ('Upper','Fore','Hand'):
  with Image.open(a/f'{"P2Rig" if i==0 else "RC3Rig"+str(i)}{t}.png') as im:assert im.size==(32,20) and im.getchannel('A').getbbox()
 with Image.open(a/f'R1Portrait{i}.png') as im:assert im.size==(96,96)
 with Image.open(a/f'P16MaterialSword{["Arcane","Flame","Frost","Storm"][i]}.png') as im:assert im.size==(192,192) and im.getchannel('A').getbbox()
print('PASS: 128 nonempty VFX frames, 32 menu frames, 12 arm textures, 4 portraits, 4 sword materials.')
assert not any('P16Scarf' in f.read_text(errors='ignore') or 'scarfView' in f.read_text(errors='ignore') for f in (p/'Assets').rglob('*.cs'))
print('PASS: retired generic scarf overlay has no live C# reference.')
guids={}
for f in (p/'Assets').rglob('*.meta'):
 g=re.search(r'^guid: ([0-9a-f]{32})$',f.read_text(errors='replace'),re.M);assert g and g[1] not in guids,f;guids[g[1]]=f
for f in (p/'Assets').rglob('*'):
 if f.is_file() and not f.name.endswith('.meta'):assert Path(str(f)+'.meta').exists(),f
print('PASS:',len(guids),'unique GUIDs, metadata present.')
with zipfile.ZipFile(sys.argv[1]) as base,zipfile.ZipFile(sys.argv[2]) as arc:
 removed=set(arc.namelist());assert len(removed)==96
 for n in removed:assert base.read(n)==arc.read(n) and not (p/n).exists(),n
 changed=[]
 for n in base.namelist():
  if n.endswith('/') or n in removed:continue
  assert (p/n).is_file(),n
  if (p/n).read_bytes()!=base.read(n):changed.append(n)
 for n in changed:
  if n.startswith('Assets/'):
   assert n.endswith('.png') or n in ['Assets/Scripts/Player.cs','Assets/Scripts/DungeonRun.V08.cs','Assets/Scripts/DungeonRun.cs','Assets/Scripts/DungeonRun.Release1.cs','Assets/Editor/RC3AssetAudit.cs'],n
 print('PASS: RC5 comparison;',sum(n.endswith('.png') for n in changed),'PNG changed; 48 retired scarf PNG + .meta archived exactly; all other Assets unchanged except 5 visual/UI/audit C# files.')
 old=base.read('Assets/Scripts/Player.cs').decode();new=read('Player');assert old[old.index('        private void CheckGround()'):]==new[new.index('        private void CheckGround()'):]
 assert 'BPA.ReduceVFX' in new and 'BPA.ReduceFlash' in new
 print('PASS: physics section unchanged, VFX accessibility switches retained.')
# inherited RC4 model, only optical/boss logic portion, not art checksums
prior=(p/'tools/check_rc4.py').read_text();start=prior.index('# Optical model');end=prior.index('# Metadata unique');exec(prior[start:end],globals())
print('NOT RUN: Unity compilation, gameplay, animation acceptance, FPS, Windows build. Reference-derived cutouts are not hand-drawn full pose sheets.')
