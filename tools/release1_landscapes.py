from pathlib import Path
from PIL import Image, ImageDraw
import numpy as np, random, math, csv, hashlib, re, uuid
P=Path(__file__).resolve().parents[1];A=P/'Assets/Resources/Art';D=P/'docs'
# The far layer stays darker than walkable platforms, with three painted depth bands.
# All shapes, brickwork, color ramps and motifs are original raster art.
PALS={
'Crypt':((12,18,29),(38,52,65),(109,99,76),(207,158,84)),
'Moss':((12,24,27),(32,60,49),(84,114,69),(155,183,86)),
'Crystal':((9,20,38),(28,62,83),(55,105,124),(91,201,222)),
'Ember':((27,15,30),(65,29,41),(115,51,52),(227,108,51)),
'Ice':((12,25,44),(39,75,104),(93,145,166),(173,220,235)),
'Storm':((19,17,39),(48,40,83),(91,69,129),(171,126,240)),
'Temple':((8,30,48),(19,73,87),(48,119,122),(91,206,193)),
'Blood':((25,12,28),(63,27,44),(102,49,64),(207,88,97)),
'Void':((16,14,34),(39,31,71),(78,61,125),(149,111,230)),
'Royal':((22,21,35),(53,47,66),(110,91,75),(215,169,86))}
W,H=384,216
rows=[]
def mix(a,b,t):return tuple(int(x*(1-t)+y*t) for x,y in zip(a,b))
def tint(c,f):return tuple(int(max(0,min(255,x*f))) for x in c)
def make(name,palette):
 dark,mid,stone,light=palette;r=random.Random('release1:'+name);np_r=np.random.default_rng(sum(map(ord,name))+110)
 X,Y=np.meshgrid(np.arange(W),np.arange(H));center=100 if name in ('Moss','Temple') else 237
 glow=np.exp(-(((X-center)/165)**2+((Y-43)/126)**2))*0.68
 fade=np.clip(glow+.11*(1-Y/H),0,1);a=np.array(dark);b=np.array(mid);base=a[None,None,:]+fade[:,:,None]*(b-a)[None,None,:];n=np_r.integers(-2,3,(H,W,1));im=Image.fromarray(np.clip(base+n,0,255).astype('uint8'),'RGB');d=ImageDraw.Draw(im)
 # distance: organic rock pillars and ruined silhouettes rather than a repeated wall.
 def rockband(y,c,amp,step):
  pts=[(0,H),(0,y)];
  for x in range(0,W+step,step):pts.append((x,y+r.randrange(-amp,amp+1)))
  pts.extend([(W,H)]);d.polygon(pts,fill=c)
 rockband(134,mix(dark,mid,.55),29,13);rockband(169,mix(dark,mid,.43),24,17)
 # dark top silhouette, jagged stalactites and hanging roots
 if name in ('Crystal','Ice','Ember','Moss','Temple','Void'):
  pts=[(0,0),(W,0),(W,14)];
  for x in range(W,-1,-8):pts.append((x,r.randint(1,18)+(r.randint(8,41) if r.random()<.20 else 0)))
  d.polygon(pts,fill=tint(dark,.72))
 # rear wall/window stones using irregular courses; top highlight and side shadow.
 def block(x,y,w,h,c):
  if w<2 or h<2:return
  pts=[(x+1,y),(x+w-2,y),(x+w-1,y+1),(x+w-1,y+h-2),(x+w-2,y+h-1),(x+1,y+h-1),(x,y+h-2),(x,y+1)]
  d.polygon(pts,fill=tint(c,r.uniform(.86,1.12)));d.line((x+2,y,x+w-3,y),fill=tint(c,1.22));d.line((x+w-1,y+2,x+w-1,y+h-2),fill=tint(c,.58));
  if h>2 and w>2 and r.random()<.46:d.point((x+r.randrange(1,w-1),y+r.randrange(1,h-1)),fill=tint(c,.65))
 def pillar(x,y,w,h,c):
  d.rectangle((x+2,y,x+w-3,y+h),fill=tint(c,.57));
  for yy in range(y+5,y+h-5,8):block(x+2,yy,w-4,min(7,y+h-5-yy),c)
  for xx,ww in [(x,w),(x-2,w+4)]:block(xx,y+h-7,ww,6,c)
  block(x-2,y,w+4,5,c);d.line((x+3,y+7,x+3,y+h-8),fill=tint(c,1.35),width=1)
 def arch(cx,top,rx,ry,base,c):
  # voussoirs formed by annular polygon segments, nonuniform stone colors
  for j in range(16):
   a0=math.pi+j*math.pi/16+.012;a1=math.pi+(j+1)*math.pi/16-.012
   def q(a,r0,r1):return (round(cx+r0*math.cos(a)),round(top+r1*math.sin(a)))
   p=[q(a0,rx,ry),q(a1,rx,ry),q(a1,rx-7,ry-7),q(a0,rx-7,ry-7)];d.polygon(p,fill=tint(c,r.uniform(.75,1.15)));d.line((p[0],p[1]),fill=tint(c,1.32))
  pillar(cx-rx,top,8,base-top,c);pillar(cx+rx-7,top,8,base-top,c)
 def cluster(x,y,h,c,count=4):
  for j in range(count):
   dx=r.randint(-16,16);hh=r.randint(max(6,h//3),h);ww=r.randint(4,10);tip=x+dx+r.randint(-8,8);q=[(x+dx-ww,y),(x+dx-ww,y-hh//2),(tip,y-hh),(x+dx+ww,y-hh//2),(x+dx+ww-2,y)];d.polygon(q,fill=tint(c,.65),outline=tint(c,.44));d.polygon([q[0],q[1],q[2],(x+dx,y-1)],fill=tint(c,1.04));d.line((tip,y-hh,x+dx,y-2),fill=tint(c,1.35));
 # individually designed motifs, room-scale negative space in the middle.
 far=mix(mid,stone,.29);near=mix(mid,stone,.59)
 if name=='Crypt':
  for cx,top,rx,ry in [(48,86,32,46),(137,77,37,55),(275,91,33,49),(354,76,31,48)]:arch(cx,top,rx,ry,196,far)
  for x in [24,106,300]:
   for y in range(159,206,7):block(x,y,26,6,near)
 elif name=='Moss':
  arch(45,93,39,53,205,near);arch(328,96,45,52,200,near)
  for x in (31,75,312,350):
   for j in range(5):
    xx=x+j*3;pts=[(xx,0)]+[(xx+int(5*math.sin(y/13+j)),y) for y in range(0,r.randint(42,105),4)];d.line(pts,fill=tint(near,.85),width=2)
    for a,b in pts[3::3]:d.ellipse((a-3,b-2,a+3,b+2),fill=tint(near,1.35))
 elif name=='Crystal':
  arch(70,91,42,55,207,far);arch(305,91,51,57,211,near);arch(184,118,24,32,185,far)
  for x,y,h in [(24,202,61),(80,207,30),(130,189,35),(277,203,56),(343,211,83)]:cluster(x,y,h,mix(near,light,.34))
 elif name=='Ember':
  for x in [22,81,287,347]:pillar(x,26+r.randrange(30),15,150,near)
  arch(183,88,67,49,195,far)
  for x in [40,311]:
   d.polygon([(x,36),(x+14,36),(x+20,173),(x-8,198)],fill=mix(mid,light,.38));d.line((x+7,39,x+11,177),fill=mix(mid,light,.58),width=2)
 elif name=='Ice':
  for x,y,h in [(25,207,78),(70,207,53),(141,205,43),(280,205,71),(350,205,110)]:cluster(x,y,h,mix(near,light,.39),5)
  arch(178,88,45,52,204,far)
 elif name=='Storm':
  for x in (28,318):pillar(x,30,24,164,near)
  for cx,cy,rr in [(61,82,35),(320,76,43),(190,105,36)]:
   for z in (rr,rr-8,rr-17):d.ellipse((cx-z,cy-z,cx+z,cy+z),outline=mix(mid,light,.36),width=2)
   for j in range(12):
    a=j*math.tau/12;d.line((cx+(rr-8)*math.cos(a),cy+(rr-8)*math.sin(a),cx+rr*math.cos(a),cy+rr*math.sin(a)),fill=near,width=2)
 elif name=='Temple':
  for cx,top,rx,ry in [(49,87,37,50),(149,93,41,45),(309,74,57,59)]:arch(cx,top,rx,ry,205,near)
  for x in range(8,377,12):
   if r.random()<.65:
    h=r.randrange(9,38);pts=[(x+int(5*math.sin(y/8)),210-y) for y in range(0,h,3)];d.line(pts,fill=mix(mid,light,.22),width=2)
  for j in range(36):
   x=80+j*5+r.randrange(-7,8);y=73+int(17*math.sin(j*.23))+r.randrange(-6,7);d.polygon([(x,y),(x+5,y-1),(x+8,y),(x+5,y+1)],fill=mix(mid,light,.28))
 elif name=='Blood':
  for x in [35,120,269,341]:pillar(x,30,13,169,near)
  for cx in [78,306]:
   d.polygon([(cx-35,159),(cx-35,78),(cx,33),(cx+35,78),(cx+35,159)],fill=far);d.polygon([(cx-25,158),(cx-25,81),(cx,45),(cx+25,81),(cx+25,158)],fill=tint(dark,.85));d.line((cx,47,cx,157),fill=mix(mid,light,.28),width=2)
 elif name=='Void':
  for x,y,w in [(18,60,53),(279,49,69),(42,146,72),(265,147,84),(167,183,40)]:
   for i in range(0,w-3,9):block(x+i,y,8,6,near)
   d.polygon([(x,y+6),(x+w,y+6),(x+w*.62,y+20),(x+w*.34,y+23)],fill=far)
  for rr in (43,34,25):d.ellipse((192-rr,78-rr,192+rr,78+rr),outline=mix(mid,light,.33),width=2)
 elif name=='Royal':
  for x in [20,86,279,347]:pillar(x,25,18,180,near)
  arch(192,80,64,59,210,near)
  for x in [49,313]:
   d.polygon([(x,39),(x+23,39),(x+23,133),(x+12,124),(x,133)],fill=mix(mid,light,.21));d.line((x+2,42,x+2,128),fill=mix(mid,light,.4))
 # sparse ground fragments: visual mass stays below playable plane.
 for j in range(90):
  x=r.randrange(W);y=r.randrange(187,216);ww=r.randrange(2,11);d.polygon([(x,y),(x+ww,y-r.randrange(1,5)),(x+ww+2,y+4),(x+1,y+4)],fill=tint(near,r.uniform(.54,.94)))
 # subdued shafts overlay, no white bloom masking interactables.
 ov=Image.new('RGBA',(W,H));o=ImageDraw.Draw(ov)
 for k in range(3):
  x=center+k*23-24;lean=-50 if name in ('Temple','Moss') else -36;o.polygon([(x,0),(x+8,0),(x+lean+45,210),(x+lean-12,210)],fill=(*light,8+k*3))
 im=Image.alpha_composite(im.convert('RGBA'),ov).resize((768,432),Image.Resampling.NEAREST)
 return im
for name,pal in PALS.items():
 im=make(name,pal);p=A/('R1Far'+name+'.png');im.save(p);m=(A/('P16Far'+name+'.png.meta')).read_text();Path(str(p)+'.meta').write_text(re.sub(r'(?m)^guid: .*$', 'guid: '+uuid.uuid5(uuid.NAMESPACE_URL,'BPA-release1/'+p.name).hex,m));rows.append([str(p.relative_to(P)),'original pixel raster','PNG',hashlib.sha256(p.read_bytes()).hexdigest()])
with (D/'R1_ASSETS.csv').open('a',newline='') as f:csv.writer(f).writerows(rows)
