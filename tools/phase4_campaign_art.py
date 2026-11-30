from PIL import Image, ImageDraw
from pathlib import Path
import random,math,re,uuid,hashlib,csv
root=Path(__file__).resolve().parents[1];a=root/'Assets/Resources/Art';rng=random.Random(1303);rows=[]
meta=(a/'V10TileCrystal.png.meta').read_text()
def canvas(w,h):
 im=Image.new('RGBA',(w,h));return im,ImageDraw.Draw(im)
def save(name,im):
 p=a/(name+'.png');im.save(p);p.with_suffix('.png.meta').write_text(re.sub(r'guid: [0-9a-f]+','guid: '+uuid.uuid5(uuid.NAMESPACE_URL,'bpa.phase4/'+name).hex,meta,count=1));rows.append((name,im.width,im.height,hashlib.sha256(p.read_bytes()).hexdigest()))
def stone(d,x,y,w,h,c):
 d.rectangle((x,y,x+w-1,y+h-1),fill=c);d.line((x,y,x+w-1,y),fill=tuple(min(255,t+20) for t in c));d.line((x,y+h-1,x+w-1,y+h-1),fill=tuple(max(0,t-14) for t in c))
im,d=canvas(160,176)
for x in [8,122]:
 for y in range(47,172,12):stone(d,x,y,29,11,(53,51,70))
for i in range(14):
 t0=math.pi*i/14+.014;t1=math.pi*(i+1)/14-.014
 def pt(t,r):return(round(80+r*math.cos(t)),round(80-r*math.sin(t)))
 d.polygon([pt(t0,72),pt(t1,72),pt(t1,48),pt(t0,48)],fill=(62,59,77));d.line([pt(t0,71),pt(t1,71)],fill=(101,91,99),width=2)
for y in range(128,174,8):stone(d,36-(y-128)//5,y,88+(y-128)//3,7,(44,42,60))
d.polygon([(80,51),(92,66),(80,82),(68,66)],fill=(136,104,52));d.polygon([(80,54),(88,66),(80,78),(72,66)],fill=(208,168,89));d.line((80,56,80,76),fill=(255,220,133));save('P4CryptShrine',im)
im,d=canvas(160,176)
for x in [14,115]:
 for y in range(40,174,12):stone(d,x,y,30,11,(34,54,51))
for j in range(11):
 x=rng.randrange(160);pts=[(x,0)]
 for y in range(12,165,12):x=max(2,min(157,x+rng.randrange(-13,14)));pts.append((x,y))
 d.line(pts,fill=(22,42,36),width=8);d.line(pts,fill=(50,83,57),width=3)
 for x,y in pts[1::2]:d.polygon([(x,y),(x+8,y-5),(x+10,y+3)],fill=(61,98,67))
for i in range(140):
 x=rng.randrange(160);y=rng.randrange(150,176);d.rectangle((x,y,x+2,y+1),fill=rng.choice([(42,74,52),(63,107,63),(86,128,77)]))
save('P4MossRoot',im)
im,d=canvas(64,12)
for x in range(0,64,8):stone(d,x,1,7,10,(110,79,48));d.point((x+2,3),fill=(199,157,80));d.point((x+5,8),fill=(72,56,43))
d.line((0,0,63,0),fill=(199,159,94));save('P4Bridge',im)
im,d=canvas(96,96);d.ellipse((1,1,94,94),fill=(255,255,255,36),outline=(255,255,255,220),width=3);d.ellipse((9,9,86,86),outline=(255,255,255,120),width=1);save('P4WarningRing',im)
im,d=canvas(48,128);d.rectangle((1,0,46,127),fill=(255,255,255,38),outline=(255,255,255,220),width=2);d.line((24,0,24,127),fill=(255,255,255,180),width=1);save('P4StormWarning',im)
im,d=canvas(48,128)
for _ in range(6):
 x=24;pts=[(x,0)];
 for y in range(8,128,8):x=max(2,min(45,x+rng.randrange(-11,12)));pts.append((x,y))
 d.line(pts,fill=(91,37,185,150),width=5);d.line(pts,fill=(225,190,255),width=2);d.line(pts,fill=(255,255,255),width=1)
save('P4StormStrike',im)
im,d=canvas(128,24);d.polygon([(0,12),(45,2),(127,12),(45,21)],fill=(91,40,156,210));d.polygon([(0,12),(47,7),(127,12),(47,16)],fill=(208,153,255));d.line((5,12,123,12),fill=(255,255,255),width=2);save('P4ShadowCut',im)
for name,kind in [('P4FireBurst','fire'),('P4IceBurst','ice'),('P4VoidBurst','void')]:
 im,d=canvas(96,96)
 for i in range(20):
  t=2*math.pi*i/20;r=rng.randrange(31,46);x=48+math.cos(t)*r;y=48+math.sin(t)*r;dx=math.sin(t)*5;dy=-math.cos(t)*5
  c={'fire':(255,100,26),'ice':(66,180,239),'void':(132,72,220)}[kind];light={'fire':(255,226,115),'ice':(210,252,255),'void':(223,183,255)}[kind]
  d.polygon([(round(x),round(y)),(round(48+math.cos(t)*14+dx),round(48+math.sin(t)*14+dy)),(round(48+math.cos(t)*23-dx),round(48+math.sin(t)*23-dy))],fill=c);d.line((round(x),round(y),round(48+math.cos(t)*19),round(48+math.sin(t)*19)),fill=light,width=2)
 d.ellipse((31,31,65,65),outline=light,width=2);save(name,im)
with (root/'docs/PHASE4_ASSETS.csv').open('w',newline='') as f:
 w=csv.writer(f);w.writerow(['name','width','height','sha256']);w.writerows(rows)
print('Created',len(rows),'phase4 assets')
