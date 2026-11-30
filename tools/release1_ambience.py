from pathlib import Path
import soundfile as sf,numpy as np,hashlib,uuid,re,csv
P=Path(__file__).resolve().parents[1];U=P/'Assets/Resources/Audio';D=P/'docs';sr=22050;n=sr*12;t=np.arange(n)/sr;freq=np.fft.rfftfreq(n,1/sr);rows=[]
# frequency bands and rates deliberately distinct; FFT produces a periodic bed.
profiles=[(100,1300,4,220),(230,3400,8,640),(450,4800,10,880),(80,1750,12,130),(310,5000,7,990),(90,2500,9,330),(130,1300,13,420),(80,1000,3,175),(180,2800,8,520),(120,1900,5,262)]
for i,(lo,hi,count,hz) in enumerate(profiles):
 r=np.random.default_rng(1201+i)
 def band(a,b):
  z=np.fft.rfft(r.normal(size=n));w=np.exp(-.5*(np.log(np.maximum(freq,1)/np.sqrt(a*b))/.70)**2);z*=w;z[0]=0;return np.fft.irfft(z,n=n)
 shared=band(lo,hi);shared/=max(np.std(shared),1e-7);lr=[]
 for ch in range(2):
  noise=band(lo,hi);noise/=max(np.std(noise),1e-7);bed=(shared*.018+noise*.009)*(0.8+.2*np.sin(2*np.pi*t/12*(2+i%3)+ch*.7));lr.append(bed)
 y=np.stack(lr,axis=-1)
 for j in range(count):
  start=r.uniform(0,12);p=r.uniform(.1,.9);dur=.35 if i in (0,3,5,7) else .7;tt=np.arange(int(dur*sr))/sr;env=np.sin(np.pi*tt/dur)**2*np.exp(-tt*3);note=hz*r.choice([.75,1,1.25,1.5,2]);wave=np.sin(2*np.pi*(note*tt+(.3 if i==5 else -.12)*note*tt*tt))*env*.024
  if i in (1,3,5,6):wave+=r.normal(size=len(tt))*env*.010
  ix=(int(start*sr)+np.arange(len(tt)))%n;y[ix,0]+=wave*np.sqrt(1-p);y[ix,1]+=wave*np.sqrt(p)
 p=U/f'R1V10Ambient{i}.ogg';sf.write(p,y,sr,format='OGG',subtype='VORBIS');m=(U/f'P15Explore{i}.ogg.meta').read_text();Path(str(p)+'.meta').write_text(re.sub(r'(?m)^guid: .*$', 'guid: '+uuid.uuid5(uuid.NAMESPACE_URL,'BPA-release1/'+p.name).hex,m));rows.append([str(p.relative_to(P)),'original periodic stereo synthesis','ambient OGG',hashlib.sha256(p.read_bytes()).hexdigest()])
with (D/'R1_ASSETS.csv').open('a',newline='') as f:csv.writer(f).writerows(rows)
