from pathlib import Path
import math, re, uuid,wave
import numpy as np
root=Path(__file__).resolve().parents[1]; audio=root/'Assets/Resources/Audio'
rate=22050; seconds=10;n=rate*seconds;t=np.arange(n)/rate
for i in range(10):
 rng=np.random.default_rng(9100+i);noise=rng.normal(0,1,n);f=np.fft.rfftfreq(n,1/rate);s=np.fft.rfft(noise);s*=1/(1+(f/(90+i*20))**2);wind=np.fft.irfft(s,n=n);wind/=max(abs(wind))+.0001
 v=.10*wind+.017*np.sin(2*np.pi*(40+4*i)*t)*(.7+.3*np.sin(2*np.pi*.2*t))
 # Echoing drips, sparks or quiet crystalline chimes, sparse enough to leave combat cues clear.
 for stamp in [1.0+float(rng.random()),4.1+float(rng.random()),7.1+float(rng.random())]:
  m=int(rate*.7);x=np.arange(m)/rate;freq=[440,620,1100,125,850,190,540,360,260,720][i]
  burst=.035*np.exp(-x*(8+i%3))*np.sin(2*np.pi*(freq*x-(freq*.25)*x*x));a=int(stamp*rate);v[a:a+m]+=burst
 fade=int(.08*rate);v[:fade]*=np.linspace(0,1,fade);v[-fade:]*=np.linspace(1,0,fade)
 p=audio/f'V10Ambient{i}.wav'
 with wave.open(str(p),'wb') as w:w.setnchannels(1);w.setsampwidth(2);w.setframerate(rate);w.writeframes((np.clip(v,-1,1)*32767).astype('<i2').tobytes())
 m=Path(str(p)+'.meta');m.write_text(re.sub(r'(?m)^guid: \w+','guid: '+uuid.uuid5(uuid.NAMESPACE_URL,'BPA/V10/'+p.name).hex,(audio/'V09Ambient.wav.meta').read_text(),count=1))
print('Generated 10 distinct ambient loops')
