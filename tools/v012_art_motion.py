from pathlib import Path
from PIL import Image, ImageDraw, ImageFilter
import numpy as np, math, random, re, uuid, csv
P=Path(__file__).resolve().parents[1];A=P/'Assets/Resources/Art';D=P/'docs'; entries=[]
def save(im,n,method):
 p=A/(n+'.png');im.save(p,optimize=True);m=Path(str(p)+'.meta')
 if not m.exists():m.write_text(re.sub(r'(?m)^guid: \w+','guid: '+uuid.uuid5(uuid.NAMESPACE_URL,'BPA/v012motion/'+n).hex,(A/'V12FXSword0_0.png.meta').read_text(),count=1))
 entries.append([n,str(p.relative_to(P)),*im.size,method])
# Boost stroke volume, color separation and alpha glow of current 144 individual VFX frames.
for p in sorted(A.glob('V12FX*.png')):
 src=Image.open(p).convert('RGBA');a=src.getchannel('A');arr=np.array(src);maxc=np.max(arr[:,:,:3],axis=2);valid=(arr[:,:,3]>40)&(maxc>80)
 if not valid.any():continue
 col=tuple(int(x) for x in np.percentile(arr[valid,:3],70,axis=0));halo=Image.new('RGBA',src.size,col+(0,));halo.putalpha(a.filter(ImageFilter.GaussianBlur(2.3)).point(lambda v:int(v*.8)));core=Image.new('RGBA',src.size,(220,243,255,0));core.putalpha(a.filter(ImageFilter.MaxFilter(3)).point(lambda v:int(v*.48)));halo.alpha_composite(core);halo.alpha_composite(src);save(halo,p.stem,'Alpha-layered glow/core enhancement of 8-frame v12 sequence')
# New elemental animations. Pixel art geometric particles / branching lightning / crystals.
for kind,c in [('Flame',(255,117,36)),('Frost',(83,205,255)),('Storm',(161,125,255))]:
 for f in range(8):
  im=Image.new('RGBA',(128,128));d=ImageDraw.Draw(im);rng=random.Random(321+f*11);t=(f+1)/8;alpha=int(255*(1-.7*max(0,t-.5)/.5));rad=10+int(46*t)
  if kind=='Flame':
   for j in range(8):
    a=-1.1+j*.32;x=64+math.cos(a)*rad;y=64+math.sin(a)*rad;sz=10+int(7*math.sin(j+f));d.polygon([(x-5,y+sz),(x-10,y),(x-3,y-7),(x+3,y-15),(x+8,y-4),(x+12,y+3),(x+7,y+sz)],fill=c+(alpha,));d.polygon([(x-2,y+sz),(x-5,y+2),(x+2,y-6),(x+5,y+3),(x+2,y+sz)],fill=(255,236,130,alpha))
  elif kind=='Frost':
   for j in range(10):
    a=j*math.tau/10;cx=64+math.cos(a)*rad*.7;cy=64+math.sin(a)*rad*.7;dx,dy=math.cos(a),math.sin(a);px,py=-dy,dx;L=12+int(12*(1-t));pts=[(cx+dx*L,cy+dy*L),(cx+px*6,cy+py*6),(cx-dx*6,cy-dy*6),(cx-px*6,cy-py*6)];d.polygon(pts,fill=c+(alpha,));d.line([pts[0],pts[1],pts[2]],fill=(225,250,255,alpha),width=2)
   d.ellipse((64-rad,64-rad,64+rad,64+rad),outline=c+(alpha//2,),width=2)
  else:
   for j in range(5):
    a=-.65+j*.33;pts=[(38,64)];
    for k in range(1,8):pts.append((38+k*rad/6,64+math.sin(a)*k*rad/6+rng.randrange(-8,9)))
    d.line(pts,fill=c+(alpha,),width=5);d.line(pts,fill=(240,240,255,alpha),width=2);d.line([pts[3],(pts[3][0]+7,pts[3][1]-16),(pts[3][0]+15,pts[3][1]-11)],fill=c+(alpha,),width=2)
  for j in range(14):
   a=rng.random()*math.tau;rr=rad*rng.uniform(.4,1);x=64+math.cos(a)*rr;y=64+math.sin(a)*rr;d.rectangle((x,y,x+1,y+1),fill=(240,244,255,alpha))
  glow=Image.new('RGBA',im.size,c+(0,));glow.putalpha(im.getchannel('A').filter(ImageFilter.GaussianBlur(3)));glow.alpha_composite(im);save(glow,f'V12Spell{kind}_{f}','Original animated elemental FX')
with (D/'ASSET_MANIFEST_V012_ART.csv').open('a',newline='',encoding='utf-8') as f:csv.writer(f).writerows(entries)
print('Motion sprites:',len(entries))
