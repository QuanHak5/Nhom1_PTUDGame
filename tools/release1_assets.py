from pathlib import Path
from PIL import Image,ImageDraw
import numpy as np, random, math, re, uuid, hashlib,csv
import soundfile as sf
from scipy.signal import butter,sosfilt
P=Path(__file__).resolve().parents[1]; A=P/'Assets/Resources/Art'; U=P/'Assets/Resources/Audio'; D=P/'docs'; rows=[]
def meta(p,template):
 s=Path(str(template)+'.meta').read_text();Path(str(p)+'.meta').write_text(re.sub(r'(?m)^guid: .*$', 'guid: '+uuid.uuid5(uuid.NAMESPACE_URL,'BPA-release1/'+p.name).hex,s))
def add(p,source,kind):rows.append([str(p.relative_to(P)),str(source),kind,hashlib.sha256(p.read_bytes()).hexdigest()])
def save(n,im,template):
 p=A/(n+'.png');im.save(p);meta(p,A/(template+'.png'));add(p,template,'PNG')
# Authored alternate cloth and metal palettes; retain the original silhouette, timing and face/hair.
pal=[((.95,.40,.23),(1.12,.76,.52)),((.40,.92,1.12),(.82,1.06,1.15)),((.75,.40,1.10),(1.1,.89,1.15))]
for p in sorted(A.glob('P16*.png')):
 n=p.stem
 if not re.match(r'P16(?:Hero|Cape|Scarf|MenuBodyIdle)',n):continue
 im=Image.open(p).convert('RGBA'); v=np.array(im);rgb=v[:,:,:3].astype(float);h,w=v.shape[:2]; yy,xx=np.indices((h,w));
 # Blue cloth + silver armor only, exclude face and head on body sheets.
 if n.startswith(('P16Cape','P16Scarf')): mask=v[:,:,3]>0; metal=np.zeros_like(mask)
 else:
  blue=(rgb[:,:,2]>rgb[:,:,0]+9)&(rgb[:,:,2]>rgb[:,:,1]+5);mask=blue&(yy>h*.38)&(v[:,:,3]>0);metal=(rgb[:,:,0]>65)&(rgb[:,:,2]>=rgb[:,:,0])&(rgb[:,:,2]-rgb[:,:,0]<65)&(yy>h*.42)&(~mask)&(v[:,:,3]>0)
 for i,(cloth,armor) in enumerate(pal,1):
  out=v.copy(); l=rgb[:,:,0]*.22+rgb[:,:,1]*.51+rgb[:,:,2]*.27
  # Preserve shade ramp, material texture and alpha.
  out[:,:,:3][mask]=np.clip(l[mask,None]*np.array(cloth)*1.22,0,255).astype('uint8');out[:,:,:3][metal]=np.clip(rgb[metal]*np.array(armor),0,255).astype('uint8');save('R1O'+str(i)+n[3:],Image.fromarray(out),n)
# HUD portraits are a cropped, composited idle frame, not a static concept.
for i in range(4):
 pre='P16' if i==0 else 'R1O'+str(i); body=Image.open(A/(pre+'HeroIdle0.png')).convert('RGBA'); cape=Image.open(A/(pre+'CapeIdle0.png')).convert('RGBA');hair=Image.open(A/'P16HairIdle0_0.png').convert('RGBA');cape.alpha_composite(body);cape.alpha_composite(hair); bb=cape.getbbox(); crop=cape.crop((bb[0],bb[1],bb[2],min(bb[3],bb[1]+int((bb[3]-bb[1])*.64)))); bg=Image.new('RGBA',(96,96),(13,25,46,255));d=ImageDraw.Draw(bg);d.ellipse((9,9,87,87),fill=(26,45,70,255),outline=(171,132,68,255),width=2);crop.thumbnail((70,74),Image.Resampling.NEAREST);bg.alpha_composite(crop,((96-crop.width)//2,10));save('R1Portrait'+str(i),bg,'V12Portrait')
# Decorative menu emblem and biome-specific distant light-window overlays. Low contrast behind geometry.
im=Image.new('RGBA',(256,256)); d=ImageDraw.Draw(im)
for r,a in [(122,55),(115,85),(102,44),(84,35)]:d.ellipse((128-r,128-r,128+r,128+r),outline=(206,166,93,a),width=2)
for j in range(24):
 t=j*math.tau/24;x=128+110*math.cos(t);y=128+110*math.sin(t);d.line((x,y,128+119*math.cos(t),128+119*math.sin(t)),fill=(242,195,108,110),width=2)
for j in range(6):
 t=j*math.tau/6;x=128+93*math.cos(t);y=128+93*math.sin(t);d.polygon([(x,y-5),(x+4,y),(x,y+5),(x-4,y)],fill=(213,170,92,80))
save('R1MenuSigil',im,'P15MenuPedestal')
# Ten original distant stained-glass / cavern-light silhouettes; no collision or foreground obstruction.
colors={'Crypt':(213,161,92),'Moss':(120,185,111),'Crystal':(90,212,235),'Ember':(243,116,55),'Ice':(157,215,240),'Storm':(172,123,238),'Temple':(75,199,199),'Blood':(213,80,99),'Void':(146,111,236),'Royal':(237,190,98)}
for idx,(name,c) in enumerate(colors.items()):
 rng=random.Random(310+idx);im=Image.new('RGBA',(384,216));d=ImageDraw.Draw(im);cx=192;cy=83
 # varied rays, with muted alpha to preserve gameplay silhouettes
 for j in range(6):
  x=34+j*60+rng.randint(-13,13); top=rng.randint(-35,20); lean=rng.randint(-60,65);d.polygon([(x,top),(x+rng.randint(4,15),top),(x+lean+42,216),(x+lean-16,216)],fill=(*c,8+rng.randrange(7)))
 if name in ('Storm','Void','Royal','Blood'):
  for rr in (36,43,54):d.ellipse((cx-rr,cy-rr,cx+rr,cy+rr),outline=(*c,20),width=1)
  for j in range(12):
   t=j*math.tau/12;x=cx+50*math.cos(t);y=cy+50*math.sin(t);d.line((x,y,cx+54*math.cos(t),cy+54*math.sin(t)),fill=(*c,45))
 elif name in ('Crystal','Ice'):
  for j in range(9):
   x=rng.randrange(20,364);y=rng.randrange(145,209);h=rng.randrange(12,45);d.polygon([(x-6,y),(x-8,y-h//2),(x+3,y-h),(x+8,y-h//2),(x+5,y)],fill=(*c,22),outline=(*c,36))
 elif name=='Temple':
  for j in range(30):
   x=rng.randrange(384);y=rng.randrange(45,180);r=rng.randrange(1,4);d.ellipse((x-r,y-r,x+r,y+r),outline=(*c,25))
 else:
  for j in range(18):
   x=rng.randrange(384);y=rng.randrange(25,200);d.point((x,y),fill=(*c,55))
 save('R1Atmos'+name,im,'P16Far'+name)
# Audio: preserve source songs; master each into a distinct runtime copy (RMS target, peak guard).
for p in sorted(U.glob('P15*.ogg')):
 y,sr=sf.read(p,dtype='float32',always_2d=True);rms=float(np.sqrt(np.mean(y*y)));peak=float(np.max(np.abs(y)));gain=min(10**(-19/20)/max(rms,1e-6),10**(-2.5/20)/max(peak,1e-6));z=y*gain
 # soften encoder discontinuity with a tiny edge ramp, no timing changes
 n=min(96,len(z)//8);r=np.linspace(0,1,n,dtype=np.float32);z[:n]*=r[:,None];z[-n:]*=r[::-1,None];out=U/('R1'+p.name);sf.write(out,z,sr,format='OGG',subtype='VORBIS');meta(out,p);add(out,p.name,'mastered stereo')
# Four distinct footstep sounds, using original synthesised noise and envelopes.
sr=44100
for idx,name in enumerate(['Stone','Ice','Water','Heavy']):
 rng=np.random.default_rng(161+idx);t=np.arange(int(sr*.30))/sr;noise=rng.normal(size=len(t)); low=sosfilt(butter(2,[80,1100],btype='bandpass',fs=sr,output='sos'),noise);high=sosfilt(butter(2,[1600,6200],btype='bandpass',fs=sr,output='sos'),noise)
 env=np.exp(-t*(18 if name=='Heavy' else 28));hit=np.sin(2*np.pi*(74 if name=='Heavy' else 115)*t)*np.exp(-t*25)
 z=(.75*low+.26*hit)*env if name in ('Stone','Heavy') else (.58*high+.22*np.sin(2*np.pi*1400*t)*np.exp(-t*35))*env if name=='Ice' else (.64*low+.34*high*np.sin(2*np.pi*17*t)**2)*np.exp(-t*13)
 z*=np.minimum(t/.005,1); z=z/max(abs(z).max(),1e-6)*.42;p=U/('R1Step'+name+'.wav');sf.write(p,z,sr,subtype='PCM_16');meta(p,U/'P5Step.wav');add(p,'original synthesis','WAV')
with (D/'R1_ASSETS.csv').open('w',newline='') as f:
 w=csv.writer(f);w.writerow(['path','source','kind','sha256']);w.writerows(rows)
print('assets',len(rows))
