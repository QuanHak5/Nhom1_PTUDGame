from pathlib import Path
import csv, hashlib, re, collections, math
from PIL import Image
import soundfile as sf
import numpy as np
p=Path(__file__).resolve().parents[1]; a=p/'Assets/Resources/Art'; s=p/'Assets/Scripts'; audio=p/'Assets/Resources/Audio'
r=list(csv.DictReader((p/'docs/R1_ASSETS.csv').open())); counts=collections.Counter(x['kind'] for x in r)
assert counts=={'PNG':1795,'mastered stereo':26,'ambient OGG':10,'WAV':4}; assert len({x['path'] for x in r})==len(r)
variants=0; rms=[]; peak=[]
for x in r:
 f=p/x['path']; assert hashlib.sha256(f.read_bytes()).hexdigest()==x['sha256']; meta=Path(str(f)+'.meta'); assert meta.exists()
 if x['kind']=='PNG':
  with Image.open(f) as im:
   assert im.mode=='RGBA'; im.load(); assert 'filterMode: 0' in meta.read_text() and 'enableMipMap: 0' in meta.read_text()
   if re.match(r'R1O[123]',f.stem):
    with Image.open(a/(x['source']+'.png')) as orig: assert im.size==orig.size and im.getchannel('A').tobytes()==orig.getchannel('A').tobytes()
    variants+=1
 else:
  y,sr=sf.read(f,always_2d=True); assert np.isfinite(y).all() and len(y)>0 and sr>=22050
  if x['kind']!='WAV': assert y.shape[1]==2
  if x['kind']=='mastered stereo':
   before=sf.info(audio/x['source']); assert abs(len(y)/sr-before.duration)<.04
   rms.append(20*math.log10(max(np.sqrt(np.mean(y*y)),1e-9))); peak.append(float(np.abs(y).max()))
  if x['kind']=='ambient OGG': assert abs(len(y)/sr-12)<.1
print(f'PASS: {len(r)} manifest payloads, hashes, decode, metadata, {variants} outfit variants preserve source alpha and dimensions')
print(f'PASS: 26 mastered tracks preserve duration; decoded RMS range {min(rms):.1f} to {max(rms):.1f} dBFS, max decoded sample peak {max(peak):.3f}; 10 ambient loops and 4 step clips decode')
assert max(peak)<1
keys=(s/'DungeonKeys.cs').read_text()
for name in ['Defaults','Classic']:
 arr=re.search(name+r'=\{([^}]+)\}',keys).group(1).split(','); assert len(arr)==len(set(arr))==22
assert 'BPA.V1.Key.' in keys and 'keys[j]==k' in keys
pl=(s/'Player.cs').read_text(); run=(s/'DungeonRun.cs').read_text(); release=(s/'DungeonRun.Release1.cs').read_text(); aud=(s/'DemoAudio.cs').read_text(); fac=(s/'DungeonFactory.cs').read_text(); backup=(s/'DungeonRun.Phase5.cs').read_text()
assert 'DungeonKeys.Held(21)' in pl and 'DungeonKeys.Down(2)' in pl and 'DungeonKeys.Down(20)' in run and 'Input.GetMouseButtonDown(2)' in run
assert 'R1Far' in fac and 'R1Atmos' in fac and 'Outfit1.Art' in pl and 'R1Portrait' in run
assert 'new AudioSource[8]' in aud and 'Mathf.Cos' in aud and 'Mathf.Sin' in aud and 'Audio/R1' in aud
assert 'RecordWin1()' in run and 'recordSchema1' in backup and 'recordSchema20' in backup and 'challengeMode==0?SelectedRelic1:0' in run
assert len({level+10*d+40*r for level in range(10) for d in range(4) for r in range(4)})==160
print('PASS: two conflict-free 22-key presets, mouse cycle, separate W/Space, outfit and audio wiring, 160 unique record indices (Python model), relic disabled in challenge, backup schema hooks')
print('NOT RUN: C# compile, Unity import, actual input, save migration, combat, art and audio acceptance, Profiler, Windows build')
