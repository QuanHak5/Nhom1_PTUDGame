"""Current static evidence, optional exact RC4 zip and legacy archive comparisons. No Unity execution."""
from pathlib import Path
from PIL import Image
from collections import Counter
import csv,re,hashlib,zipfile,sys,math
p=Path(__file__).resolve().parents[1];s=p/'Assets/Scripts';a=p/'Assets/Resources/Art';sha=lambda b:hashlib.sha256(b).hexdigest();read=lambda n:(s/(n+'.cs')).read_text()
keys=re.findall(r'\{"([^"]+)",new Vector4',read('Phase2PoseLibrary'));assert len(set(keys))==285
prefix=['P16','R1O1','R1O2','R1O3']; count=0
for key in keys:
 masks=[]
 for pre in prefix:
  for layer in ('Hero','Cape'):
   with Image.open(a/f'{pre}{layer}{key}.png') as im:
    assert im.size==(112,112) and im.mode=='RGBA' and im.getbbox();count+=1
    if layer=='Hero':masks.append(im.getchannel('A').tobytes())
 assert len(set(masks))==4,key
print(f'PASS 1: {count} pose sprites, 285 pose keys, four different silhouettes for every key.')
fx_count=0
for i in range(4):
 for layer in ('Back','Front'):
  hashes=set()
  for j in range(16):
   f=a/f'RC5Regalia{i}{layer}{j}.png';hashes.add(sha(f.read_bytes()));
   with Image.open(f) as im:
    assert im.size==(112,112) and im.mode=='RGBA' and im.getbbox();fx_count+=1
  assert len(hashes)==16,(i,layer,len(hashes))
print(f'PASS 2: {fx_count} distinct loop frames, eight 16-frame sequences.')
for pre,i in zip(prefix,range(4)):
 for j in range(8):assert (a/f'{pre}MenuBodyIdle{j}.png').is_file()
 for j in range(12):assert (a/f'{pre}Scarf{j}.png').is_file()
 assert (a/f'R1Portrait{i}.png').is_file()
 for t in ('Upper','Fore','Hand'):assert (a/f'{"P2Rig" if i==0 else "RC3Rig"+str(i)}{t}.png').is_file()
for needle in ['RC5Regalia','BPA.ReduceVFX','BPA.ReduceFlash','regaliaBack.flipX=regaliaFront.flipX','ShoulderLocal-Phase2PoseLibrary.Shoulder("Idle0"'] :assert needle in read('Player'),needle
assert 'RC5Regalia' in read('DungeonRun.V08') and 'Outfit1.Index' in read('DungeonRun.V08')
assert not any('P16HairIdle' in f.read_text(errors='ignore') or 'P16BlinkIdle' in f.read_text(errors='ignore') for f in (p/'Assets').rglob('*.cs'))
print('PASS 3: 32 menu frames, 48 scarf frames, 12 arm sprites, four portraits and runtime/menu cosmetic-layer references.')
guids={}
for f in (p/'Assets').rglob('*.meta'):
 g=re.search(r'^guid: ([0-9a-f]{32})$',f.read_text(errors='replace'),re.M);assert g,f;assert g[1] not in guids,(f,guids.get(g[1]));guids[g[1]]=f
for f in (p/'Assets').rglob('*'):
 if f.is_file() and not f.name.endswith('.meta'):assert Path(str(f)+'.meta').exists(),f
for f in (p/'Assets').rglob('*.cs'):
 t=re.sub(r'//[^\n]*|/\*[\s\S]*?\*/|@?"(?:\\.|[^"\\])*"|\'(?:\\.|[^\'\\])*\'','',f.read_text());stack=[]
 for c in t:
  if c in '([{':stack.append(c)
  elif c in ')]}':assert stack and stack.pop()=='([{'[')]}'.index(c)],f
 assert not stack,f
print('PASS 4:',len(guids),'unique asset GUIDs; all C# lexical delimiter checks (not compilation).')
if len(sys.argv)>2:
 with zipfile.ZipFile(sys.argv[1]) as base,zipfile.ZipFile(sys.argv[2]) as legacy:
  names={n for n in base.namelist() if not n.endswith('/')};arch={n for n in legacy.namelist() if not n.endswith('/')};assert len(arch)==208
  for n in arch:assert n in names and base.read(n)==legacy.read(n) and not (p/n).exists(),n
  for n in names-arch:
   assert (p/n).exists(),n
   if n.endswith('.meta') or n.startswith('Assets/Scenes/') or n.startswith('Assets/Resources/Audio/') or n.startswith('Assets/Scripts/') and n not in ['Assets/Scripts/Player.cs','Assets/Scripts/DungeonRun.V08.cs','Assets/Scripts/DungeonRun.cs','Assets/Scripts/DungeonRun.Release1.cs']:
    assert (p/n).read_bytes()==base.read(n),n
  # Only visual/UI changes allowed in existing gameplay scripts.
  old=base.read('Assets/Scripts/Player.cs').decode();new=read('Player');assert old[old.index('        private void CheckGround()'):]==new[new.index('        private void CheckGround()'):]
  for n in ['DungeonRun.cs','DungeonRun.Release1.cs']:
   old=base.read('Assets/Scripts/'+n).decode().replace('v1.0 RC4 •','v1.0 RC5 •').replace('"Lam • Vương vệ","Hỏa • Long giáp","Băng • Tinh giáp","Lôi • Thiên giáp"','"Lam • Hoàng Kim Vệ","Hỏa • Ma Long Kỵ Sĩ","Băng • Tiên Tri Băng Tinh","Lôi • Thiên Lôi Chiến Thần"');assert old==read(n[:-3]),n
  old=base.read('Assets/Scripts/DungeonRun.V08.cs').decode();assert old[old.index('  private bool MenuButton15'):]==read('DungeonRun.V08')[read('DungeonRun.V08').index('  private bool MenuButton15'):]
  # verify all generated PNGs, unchanged GUIDs above, and actual replacement bytes (not historical RC4 checksum).
  rows=list(csv.DictReader((p/'docs/RC5_ART_CHANGES.csv').open()));assert len(rows)==2504
  changed=0;added=0
  for r in rows:
   n='Assets/Resources/Art/'+r['name']+'.png';f=p/n;assert sha(f.read_bytes())==r['sha256'];
   with Image.open(f) as im:im.verify()
   if n in names:assert base.read(n)!=f.read_bytes(),n;changed+=1
   else:added+=1
  print(f'PASS 5: {changed} PNGs replaced vs RC4, {added} added; 104 obsolete overlays and metadata byte-exact in archive. Existing meta, scenes, input, anchors, audio and other gameplay scripts preserved.')
else:print('SKIP 5: provide original RC4 zip and legacy archive to compare.')
# Run RC4 logic model sections only, without the historic RC4 art checks or RC3 comparison.
prior=(p/'tools/check_rc4.py').read_text();start=prior.index('# Optical model');end=prior.index('# Metadata unique');exec(prior[start:end],globals())
print('PASS 6: inherited RC4 optical and boss model + source contract checks executed above.')
print('NOT RUN: Unity compilation/import, gameplay, visual acceptance, FPS, save round-trip, Windows build, beta, store approval.')
