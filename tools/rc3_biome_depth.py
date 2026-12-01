"""Biome-specific midground art, composited at pixel scale over existing alpha layer.
Only renderer textures change, no collider or puzzle geometry changes.
"""
from pathlib import Path
from PIL import Image,ImageDraw
import random, math,csv,hashlib
p=Path(__file__).resolve().parents[1];a=p/'Assets/Resources/Art';rows=[]
profiles={'Crypt':((36,43,55),(67,72,78),(108,100,84)),'Moss':((24,46,42),(42,77,57),(78,114,70)),'Crystal':((22,44,63),(36,75,91),(73,130,144)),'Ember':((49,27,37),(85,45,43),(165,81,43)),'Ice':((29,53,76),(51,94,119),(113,171,192)),'Storm':((35,31,57),(67,57,100),(118,94,162)),'Temple':((19,49,59),(36,86,94),(74,133,132)),'Blood':((51,28,41),(82,45,58),(124,69,80)),'Void':((30,28,58),(54,46,95),(101,76,149)),'Royal':((44,42,53),(77,67,68),(131,108,77))}
def c(col,k=1,alpha=255):return tuple(min(255,max(0,int(x*k))) for x in col)+(alpha,)
def build(name,seed):
 dark,mid,light=profiles[name];r=random.Random(seed);im=Image.new('RGBA',(384,216));d=ImageDraw.Draw(im)
 def rock(x,y,w,h):
  pts=[(x,y),(x+int(w*.23),y-int(h*.25)),(x+int(w*.7),y-int(h*.37)),(x+w,y+int(h*.05)),(x+int(w*.78),y+h),(x+int(w*.40),y+int(h*.8)),(x+int(w*.17),y+int(h*.38))];d.polygon(pts,fill=c(dark));d.line(pts[:4],fill=c(mid));d.polygon([pts[0],pts[1],pts[5],pts[6]],fill=c(mid,.8))
 def crystal(x,y,w,h,bright=1):
  pts=[(x-w//2,y),(x-w//3,y-int(h*.68)),(x,y-h),(x+w//3,y-int(h*.72)),(x+w//2,y)];d.polygon(pts,fill=c(mid));d.polygon([pts[0],pts[1],pts[2],(x+1,y)],fill=c(light,bright*.72));d.polygon([pts[2],pts[3],pts[4],(x+1,y)],fill=c(dark,1.15));d.line([pts[1],pts[2],pts[3]],fill=c(light,bright),width=1);d.line((x,y-h+2,x,y-4),fill=c(light,.65));
 def pillar(x,top,bottom,w=13,broken=False):
  d.rectangle((x,top,x+w,bottom),fill=c(dark));d.rectangle((x+1,top+2,x+w-2,bottom-2),fill=c(mid,.8));d.line((x+2,top+3,x+2,bottom-1),fill=c(light,.71));d.line((x+w-2,top+3,x+w-2,bottom),fill=c(dark,.75));
  for y in range(top+6,bottom,8):d.line((x+1,y,x+w-1,y),fill=c(dark,.85));d.line((x+2,y+1,x+w-3,y+1),fill=c(mid,1.17));
  for y in (top,bottom-4):d.rectangle((x-3,y,x+w+3,y+4),fill=c(mid));d.line((x-2,y,x+w+2,y),fill=c(light,.72))
 def arch(x,y,w,h):
  # segmented arch; carved stone band and dark opening retained as transparent
  radius=w*.5;cx=x+radius;cy=y+radius
  for k in range(14):
   t0=math.pi+k*math.pi/14;t1=math.pi+(k+1)*math.pi/14-.018
   rr=radius;ir=radius-7;pts=[(cx+rr*math.cos(t0),cy+rr*math.sin(t0)),(cx+rr*math.cos(t1),cy+rr*math.sin(t1)),(cx+ir*math.cos(t1),cy+ir*math.sin(t1)),(cx+ir*math.cos(t0),cy+ir*math.sin(t0))];d.polygon(pts,fill=c(mid,r.uniform(.72,1.10)));d.line(pts[:2],fill=c(light,.73))
  pillar(x,round(cy),y+h,7);pillar(x+w-7,round(cy),y+h,7)
 def roots(x,top):
  for j in range(4):
   pts=[(x+j*7,top),(x+int(math.sin(j)*12)+j*5,top+34),(x+j*9-6,top+65),(x+j*5+5,top+93)];d.line(pts,fill=c(dark),width=7-j);d.line([(xx-1,yy) for xx,yy in pts],fill=c(mid),width=2)
   for i in range(8):
    yy=top+10+i*10;xx=pts[0][0]+r.randint(-6,6);d.ellipse((xx-4,yy-2,xx+2,yy+2),fill=c(light,r.uniform(.4,.8)))
 def gear(x,y,rad):
  pts=[]
  for i in range(32):
   t=i*math.tau/32;rr=rad+(3 if i%4 in (1,2) else 0);pts.append((x+rr*math.cos(t),y+rr*math.sin(t)))
  d.polygon(pts,fill=c(dark));d.ellipse((x-rad+5,y-rad+5,x+rad-5,y+rad-5),outline=c(light,.72),width=2);d.ellipse((x-4,y-4,x+4,y+4),fill=c(light,.6));
  for j in range(6):
   t=j*math.tau/6;d.line((x,y,x+math.cos(t)*(rad-7),y+math.sin(t)*(rad-7)),fill=c(mid),width=3)
 def kelp(x,y):
  for j in range(3):
   pts=[(x+j*3,y),(x+j*3+(-1)**j*4,y-9),(x+j*3+(-1)**j*1,y-20-r.randrange(7))];d.line(pts,fill=c(mid,1.2),width=2)
   for xx,yy in pts[1:]:d.polygon([(xx,yy),(xx+(-1)**j*6,yy-5),(xx+(-1)**j*4,yy+3)],fill=c(light,.59))
 # Midground only: edges and bottom clusters; center stays open and readable.
 if name=='Crypt':
  for x in (24,302):arch(x,77,54,109)
  for x in (15,107,285,347):
   y=193-r.randrange(12);d.polygon([(x,y),(x+9,y-12),(x+40,y-12),(x+48,y),(x+48,y+10),(x,y+10)],fill=c(dark));d.line((x+10,y-12,x+39,y-12),fill=c(light,.72));d.rectangle((x+4,y,x+44,y+3),fill=c(mid));
 elif name=='Moss':
  for x in (6,330):roots(x,-14);arch(x+9,88,44,103)
  for x in range(10,375,15):
   if 117<x<260:continue
   y=r.randrange(194,212);rock(x,y,16,r.randrange(7,17));kelp(x+7,y)
 elif name=='Crystal':
  arch(17,56,70,141);arch(295,70,68,127)
  for x in [9,32,67,101,283,307,337,364,379]:
   y=r.randrange(193,215);crystal(x,y,r.randrange(7,20),r.randrange(18,66),.91);rock(x-6,y,19,9)
  for x in [7,52,322,366]:crystal(x,-7,14,33) if False else d.polygon([(x-9,0),(x+7,0),(x+1,32),(x-3,42)],fill=c(dark,.88))
 elif name=='Ember':
  for x in (20,320):
   pillar(x,37,196,13);d.polygon([(x+24,0),(x+41,0),(x+38,102),(x+46,190),(x+25,207),(x+29,103)],fill=c(light,.53));d.line((x+32,0,x+34,92,x+34,176),fill=c(light,.83),width=3)
  for x in (80,299):
   for y in range(5,143,8):d.ellipse((x,y,x+5,y+8),outline=c(mid,1.2),width=1)
  for x in range(5,384,26):
   if 120<x<260:continue
   rock(x,204,22,r.randrange(11,20))
 elif name=='Ice':
  for x in [7,32,62,91,287,319,351,376]:crystal(x,r.randrange(195,215),r.randrange(8,19),r.randrange(29,68),.83)
  for x in (15,35,59,310,344,371):d.polygon([(x-5,0),(x+8,0),(x+1,r.randrange(19,65))],fill=c(mid,.7));d.line((x-3,1,x+1,23),fill=c(light,.64))
  for x in (78,277):pillar(x,79,194,13)
 elif name=='Storm':
  for x in (28,335):pillar(x,15,206,14);gear(x+15,78,22);gear(x+22,133,14);d.line([(x+8,38),(x+33,38),(x+33,65)],fill=c(light,.65),width=2)
  for x in (82,292):gear(x,185,15)
 elif name=='Temple':
  for x in (13,306):arch(x,80,60,111)
  for x in [6,22,46,77,92,286,304,326,354,373]:
   y=r.randrange(194,214);kelp(x,y);rock(x-4,y,16,8)
  for x in (54,322):
   y=190;d.line((x,y,x,y-16,x-7,y-24),fill=c(light,.62),width=2);d.line((x,y-12,x+8,y-19),fill=c(light,.62),width=2)
 elif name=='Blood':
  for x in (22,310):
   d.polygon([(x,174),(x,83),(x+24,48),(x+48,83),(x+48,174)],fill=c(dark));d.line([(x,174),(x,83),(x+24,48),(x+48,83),(x+48,174)],fill=c(mid,1.15),width=3);d.line((x+24,51,x+24,173),fill=c(light,.65),width=1);d.line((x+3,110,x+45,110),fill=c(mid),width=2)
  for x in (12,97,282,371):pillar(x,49,202,10)
 elif name=='Void':
  for x,y,w in [(8,67,50),(57,136,48),(290,113,55),(330,61,48),(18,198,75),(303,193,76)]:
   rock(x,y,w,r.randrange(22,45));d.line((x,y,x+w,y),fill=c(light,.7),width=2)
  for x,y in ((26,96),(354,97),(85,169),(301,150)):
   d.ellipse((x-7,y-7,x+7,y+7),outline=c(light,.66));d.line([(x,y-4),(x+4,y),(x,y+4),(x-4,y),(x,y-4)],fill=c(light,.75))
 elif name=='Royal':
  for x in (18,75,290,348):pillar(x,13,204,15)
  for x in (36,321):
   d.polygon([(x,15),(x+23,15),(x+23,87),(x+12,99),(x,87)],fill=c(mid,.8));d.line((x+2,16,x+2,85),fill=c(light,.72));d.line([(x+8,43),(x+12,37),(x+16,43),(x+12,50),(x+8,43)],fill=c(light,.8))
  arch(113,74,158,122)
 # Pixel rubble and chips at bottom; visual layer far behind actual floor.
 for j in range(36):
  x=r.randrange(384);y=r.randrange(201,216);w=r.randrange(2,8);d.polygon([(x,y),(x+w//2,y-3),(x+w,y),(x+w-2,y+3),(x+1,y+3)],fill=c(dark,r.uniform(.9,1.2)));d.point((x+w//2,y-3),fill=c(mid,.9))
 return im.resize((768,432),Image.Resampling.NEAREST)
for i,b in enumerate(profiles):
 n='P15Mid'+b;f=a/(n+'.png');old=f.read_bytes();im=Image.open(f).convert('RGBA');assert im.size==(768,432)
 # Midground elements are muted by design; original transparent layer remains underneath.
 layer=build(b,504+i);layer.putalpha(layer.getchannel('A').point(lambda x:round(x*.78)));im.alpha_composite(layer);im.save(f,optimize=True)
 rows.append([n,hashlib.sha256(old).hexdigest(),hashlib.sha256(f.read_bytes()).hexdigest(),768,432])
with (p/'docs/RC3_ART_CHANGES.csv').open('a') as f:csv.writer(f).writerows(rows)
print('10 biome-specific midground layers revised, same GUID and geometry.')
