"""Weapon transient/presence pass. Synthesized layers added to original game SFX, no external samples."""
from pathlib import Path
import numpy as np, wave, csv, hashlib, math
p=Path(__file__).resolve().parents[1]; audio=p/'Assets/Resources/Audio'; rows=[]
weapons=['Sword','Bow','Staff','Spear','Saber','Axe']
for i,w in enumerate(weapons):
 for k,prefix in enumerate(('W','P','V07Hit')):
  f=audio/(prefix+w+'.wav'); raw=f.read_bytes()
  with wave.open(str(f),'rb') as fp:
   fs=fp.getframerate(); n=fp.getnframes(); assert fp.getnchannels()==1 and fp.getsampwidth()==2; old=np.frombuffer(fp.readframes(n),'<i2').astype(float)/32768
  t=np.arange(n)/fs;rng=np.random.default_rng(3310+i*17+k);noise=rng.normal(0,1,n)
  # different gestures: sword and scythe high-pass whoosh; bow pluck; staff resonant tone; spear snap; axe low impact.
  hi=noise-np.r_[noise[0],noise[:-1]];hi/=max(1,np.max(np.abs(hi)))
  f0=[780,540,280,1050,440,140][i]; decay=[19,36,9,31,13,12][i]
  envelope=(1-np.exp(-t*(240 if k==2 else 95)))*np.exp(-t*decay*(1.4 if k==2 else .8 if k==1 else 1))
  phase=2*np.pi*(f0*t+(f0*.8)*t*t*(1 if w=='Staff' else -1))
  ringing=np.sin(phase)*.56+np.sin(phase*1.73)*.23+np.sin(phase*2.41)*.10
  low=np.sin(2*np.pi*(100 if w=='Axe' else 190)*t)*np.exp(-t*34)
  layer=(ringing*(.6 if w in ('Staff','Bow') else .30)+hi*(.46 if w in ('Sword','Saber','Spear') else .18)+low*(.60 if w=='Axe' else .13))*envelope
  oldpeak=max(.001,np.max(np.abs(old))); old=old/oldpeak
  y=.68*old+(.30 if k==2 else .22)*layer
  # short fade at boundaries and a controlled peak; mono stays at original sample rate.
  fade=max(1,int(fs*.004));y[:fade]*=np.linspace(0,1,fade);y[-fade:]*=np.linspace(1,0,fade)
  target=.76 if k==1 else .66 if k==2 else .60;y=y/max(.001,np.max(np.abs(y)))*target
  with wave.open(str(f),'wb') as fp:fp.setnchannels(1);fp.setsampwidth(2);fp.setframerate(fs);fp.writeframes(np.round(y*32767).astype('<i2').tobytes())
  rows.append([f.name,hashlib.sha256(raw).hexdigest(),hashlib.sha256(f.read_bytes()).hexdigest(),fs,round(n/fs,4),round(20*math.log10(np.max(np.abs(y))),2),round(20*math.log10(max(1e-6,np.sqrt(np.mean(y*y)))),2)])
with (p/'docs/RC3_AUDIO_CHANGES.csv').open('w') as f:
 w=csv.writer(f);w.writerow(['file','old_sha256','sha256','sample_rate','duration_s','peak_dbfs','rms_dbfs']);w.writerows(rows)
print('Weapon audio pass:',len(rows),'clips; signal-only verification, no subjective listening')
