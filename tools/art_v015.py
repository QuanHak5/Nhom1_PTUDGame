"""Original procedural pixel-art environment modules; no reference image pixels copied."""
from pathlib import Path
from PIL import Image,ImageDraw,ImageFilter
import numpy as np, random, math, re, uuid
ROOT=Path(__file__).resolve().parents[1]; A=ROOT/'Assets/Resources/Art'
P=[('Crypt',(11,18,31),(62,75,95),(235,169,78)),('Moss',(12,26,25),(64,99,73),(183,207,89)),('Crystal',(11,20,39),(45,84,113),(79,230,231)),('Ember',(29,14,25),(99,48,54),(255,117,48)),('Ice',(10,26,45),(77,127,151),(157,230,250)),('Storm',(19,18,42),(72,69,122),(184,133,250)),('Temple',(8,32,44),(43,104,116),(104,222,211)),('Blood',(32,16,28),(105,50,70),(242,105,111)),('Void',(16,13,39),(68,46,105),(182,128,246)),('Royal',(17,20,38),(88,77,103),(234,190,106))]
W,H=768,432
def col(a,b,t):return tuple(int(x+(y-x)*t) for x,y in zip(a,b))
def shift(c,n):return tuple(max(0,min(255,x+n)) for x in c)
def meta(name,template):
 f=A/(name+'.png.meta'); s=(A/(template+'.png.meta')).read_text(); s=re.sub(r'^guid: \w+', 'guid: '+uuid.uuid5(uuid.NAMESPACE_URL,'BPA-v015/'+name).hex,s,flags=re.M); f.write_text(s)
def save(im,name,template='V10BGCrypt'):
 im.save(A/(name+'.png'));meta(name,template)
def stone(d,box,c,r,detail=True):
 x,y,w,h=box
 if w<=2 or h<=2:return
 d.rectangle((x,y,x+w-1,y+h-1),fill=shift(c,-24));d.rectangle((x+1,y+1,x+w-2,y+h-2),fill=c)
 d.line((x+1,y+1,x+w-3,y+1),fill=shift(c,19));d.line((x+1,y+2,x+1,y+h-3),fill=shift(c,9));d.line((x+2,y+h-2,x+w-2,y+h-2),fill=shift(c,-16))
 if detail:
  for i in range(max(1,w*h//70)):
   px=r.randrange(x+2,max(x+3,x+w-2));py=r.randrange(y+2,max(y+3,y+h-2));d.point((px,py),fill=shift(c,r.choice([-11,-7,8,12])))
  if w>15 and h>8 and r.random()<.33:
   px=x+r.randrange(5,w-5);py=y+r.randrange(3,h-3);d.line((px,y+1,px-2,py,px+2,py+2),fill=shift(c,-23),width=1)
def column(d,x,y,w,h,c,r):
 d.rectangle((x,y,x+w,y+h),fill=shift(c,-21))
 for yy in range(y+7,y+h-6,11):
  stone(d,(x+3,yy,w-6,11),shift(c,r.randint(-6,5)),r)
 for xx in (x+5,x+w-7):d.line((xx,y+8,xx,y+h-7),fill=shift(c,12),width=2)
 for yy in (y,y+4,y+h-8,y+h-4):stone(d,(x-4,yy,w+8,5),shift(c,6),r)
def arch(d,x,y,w,h,c,r,th=14):
 # y is arch crown; open silhouette, voussoirs + masonry columns
 rad=w//2;cx=x+rad;cy=y+rad
 for i in range(14):
  a=math.pi+i*math.pi/14+.018;b=math.pi+(i+1)*math.pi/14-.018
  pts=[(round(cx+rr*math.cos(t)),round(cy+rr*math.sin(t))) for rr,t in [(rad,a),(rad,b),(rad-th,b),(rad-th,a)]]
  cc=shift(c,r.randint(-8,8));d.polygon(pts,fill=cc);d.line((pts[0],pts[1]),fill=shift(cc,19),width=2);d.line((pts[2],pts[3]),fill=shift(cc,-22),width=2)
 column(d,x,cy,th,h-rad,c,r);column(d,x+w-th,cy,th,h-rad,c,r)
def spire(d,x,y,w,h,c,r):
 pts=[(x-w//2,y),(x-w//3,y-h*2//3),(x+r.randint(-w//5,w//5),y-h),(x+w//2,y-h//3),(x+w//2,y)]
 d.polygon(pts,fill=shift(c,-22));d.polygon([pts[0],pts[1],pts[2],(x+2,y-4)],fill=c);d.polygon([pts[2],pts[3],pts[4],(x+2,y-4)],fill=shift(c,-8));d.line((pts[1],pts[2],pts[3]),fill=shift(c,36),width=1)
def vines(d,x,y,length,c,r):
 for k in range(3):
  px=x+k*3;py=y
  for j in range(0,length,4):
   nx=px+r.choice([-1,0,1]);d.line((px,py,nx,py+4),fill=shift(c,-8),width=1)
   if r.random()<.7:d.ellipse((nx-3,py,nx+2,py+3),fill=shift(c,r.randrange(-10,13)))
   px,py=nx,py+4

def scene(i,menu=False):
 name,dark,rock,accent=P[i];r=random.Random(1500+i+100*menu); Y,X=np.mgrid[:H,:W]; center=(.72 if menu else [.54,.33,.62,.48,.54,.63,.4,.5,.62,.72][i])*W
 g=np.exp(-((X-center)/(W*.37))**2-((Y-H*.31)/(H*.63))**2); g+=.21*np.exp(-((Y-H*.78)/(H*.15))**2);g=np.clip(g,0,1)
 base=np.array(dark)[None,None,:]+g[:,:,None]*(np.array(col(rock,accent,.19))-np.array(dark))[None,None,:]*.84
 rng=np.random.default_rng(480+i);base+=rng.integers(-2,3,(H,W,1));base=(np.clip(base,0,255)//3*3).astype('uint8');im=Image.fromarray(base,'RGB').convert('RGBA');d=ImageDraw.Draw(im)
 # Far silhouette of ridges and vaulted ruins. Different topology by biome.
 for depth in range(2):
  c=col(dark,rock,.21+.15*depth); horizon=H-58+depth*20; step=22+depth*8
  pts=[(-5,H),(-5,horizon-100)]+[(x,horizon-r.randint(35,135)) for x in range(0,W+step,step)]+[(W,H)]
  if i in (2,3,4,8):d.polygon(pts,fill=c)
  else:
   for x in range(-40+depth*41,W,115+depth*25):
    top=r.randrange(65,180); ww=r.randrange(48,92);d.rectangle((x,top,x+ww,horizon),fill=c);d.polygon([(x-7,top),(x+ww//2,top-20),(x+ww+7,top)],fill=c)
    for k in range(2):
     xx=x+9+k*ww//2;d.rectangle((xx,top+20,xx+10,horizon-18),fill=col(dark,rock,.12));d.ellipse((xx,top+13,xx+10,top+29),fill=col(dark,rock,.12))
 # Soft localized god-rays and atmosphere behind architecture.
 rays=Image.new('RGBA',(W,H));rd=ImageDraw.Draw(rays)
 if i in (1,2,4,6,9) or menu:
  for k in range(6):
   sx=int(center)+r.randrange(-45,45);ex=sx-r.randrange(60,250);rd.polygon([(sx,-5),(sx+9,-5),(ex+50,H),(ex,H)],fill=(*accent,r.randrange(8,19)))
  im=Image.alpha_composite(im,rays)
 d=ImageDraw.Draw(im)
 # Middle architecture integrated into far layer, deliberately lower contrast than gameplay.
 c=col(dark,rock,.49)
 if i in (0,1,6,7,9):
  xs=([-50,145,420,635] if not menu else [5,390,558]);
  for j,x in enumerate(xs):
   aw=145 if (j+i)%2 else 177;top=65+(j%3)*32
   arch(d,x,top,aw,320-top,c,r,13 if not menu else 17)
   if i in (1,6):
    for xx in (x+8,x+aw-12):vines(d,xx,top+aw//2,r.randint(34,92),col(c,accent,.26),r)
 elif i in (2,4,8):
  for j in range(17):
   x=r.randrange(W);y=r.randrange(260,440);w=r.randrange(12,44);h=r.randrange(35,115);spire(d,x,y,w,h,col(c,accent,.22),r)
 elif i==3:
  for x in [125,370,645]:
   d.rectangle((x,40,x+16,390),fill=col(c,accent,.28));d.line((x+6,40,x+6,390),fill=col(c,accent,.58),width=3)
 elif i==5:
  for x in [80,300,580]:
   column(d,x,120,25,245,c,r);d.ellipse((x-12,95,x+38,145),outline=col(c,accent,.45),width=3);d.line((x+12,145,x+12,268),fill=col(c,accent,.28),width=2)
 # Dark lower silhouettes, faint light motes; no foreground over actors.
 for k in range(120):
  x=r.randrange(W);y=r.randrange(30,H-30);v=r.random();cc=col(c,accent,.13+.24*v)
  d.point((x,y),fill=cc)
  if v>.95:d.point((x+1,y),fill=cc)
 if i==6: # underwater schools and bubbles
  for k in range(30):
   x=r.randint(180,570);y=int(190+25*math.sin(x/60))+r.randint(-15,15);cc=col(c,accent,.33);d.polygon([(x,y),(x+5,y-2),(x+8,y),(x+5,y+2),(x,y),(x-3,y-2),(x-3,y+2)],fill=cc)
  for k in range(14):
   x=r.choice([190,527,659])+r.randint(-6,6);y=r.randrange(90,330);d.ellipse((x,y,x+3,y+3),outline=col(c,accent,.33))
 # subtle vignette
 arr=np.asarray(im).copy();v=1-.25*((X-W/2)/(W/2))**2-.14*((Y-H/2)/(H/2))**2;arr[:,:,:3]=(arr[:,:,:3]*v[:,:,None]).astype('uint8');return Image.fromarray(arr,'RGBA')
def mid(i):
 name,dark,rock,accent=P[i];r=random.Random(1800+i);im=Image.new('RGBA',(W,H));d=ImageDraw.Draw(im);c=col(dark,rock,.68)
 # silhouettes around perimeter, leaving gameplay center open. Different profiles for each biome.
 if i in (0,1,6,7,9):
  arch(d,-48,5,170,325,c,r,20);arch(d,650,35,180,325,c,r,17)
  if i in (1,6):
   for x in (18,45,92,677,709):vines(d,x,25,r.randrange(40,135),col(c,accent,.31),r)
 else:
  pts=[(0,0),(W,0),(W,45)]+[(x, r.randrange(6,55)+(25 if x%91==0 else 0)) for x in range(W,-1,-17)]+[(0,0)]
  d.polygon(pts,fill=shift(dark,-2))
  for x in range(18,W,59):
   h=r.randint(20,80);d.polygon([(x-12,0),(x+16,0),(x+2,h)],fill=col(dark,rock,.36));d.line((x-9,0,x+2,h),fill=col(dark,rock,.55),width=1)
  if i in (2,4,8):
   for x in [12,58,699,744]:spire(d,x,H-12,r.randint(22,38),r.randint(45,95),col(c,accent,.3),r)
 return im

def tile(i):
 name,dark,rock,accent=P[i];r=random.Random(2100+i);im=Image.new('RGBA',(64,64),shift(rock,-31)+(255,));d=ImageDraw.Draw(im)
 for row,y in enumerate(range(-1,64,16)):
  for x in range(-18*(row%2),64,32):stone(d,(x,y,32,16),shift(rock,r.randrange(-14,8)),r)
 if i in (1,6):
  for k in range(24):
   x=r.randrange(64);y=r.randrange(64);d.point((x,y),fill=col(rock,accent,.42))
 return im

def edge(i):
 name,dark,rock,accent=P[i];r=random.Random(2300+i);im=Image.new('RGBA',(64,12));d=ImageDraw.Draw(im)
 for x in range(0,64,16):stone(d,(x,1,16,11),shift(rock,18+r.randrange(-5,6)),r)
 d.line((0,1,63,1),fill=col(rock,accent,.42),width=1)
 if i in (1,6,4,2,3):
  for x in range(64):
   if r.random()>.19:
    c=col(rock,accent,.55 if i!=3 else .4);d.line((x,0,x,r.randint(1,5)),fill=shift(c,r.randint(-14,12)))
 return im

def pillar(i):
 name,dark,rock,accent=P[i];r=random.Random(2500+i);im=Image.new('RGBA',(40,256));d=ImageDraw.Draw(im);c=col(dark,rock,.68);column(d,7,1,26,253,c,r)
 if i in (1,6):vines(d,18,7,110,col(c,accent,.32),r)
 if i in (2,4,5,8):
  for y in range(30,240,50):d.polygon([(20,y),(24,y+7),(20,y+14),(16,y+7)],fill=col(c,accent,.55))
 return im

for i,(name,*_) in enumerate(P):
 save(scene(i),'P15Far'+name);save(mid(i),'P15Mid'+name,'V10MidCrypt');save(tile(i),'P15Tile'+name,'V10TileCrypt');save(edge(i),'P15Edge'+name,'V10EdgeCrypt');save(pillar(i),'P15Column'+name,'V10ColumnCrypt')
save(scene(9,True),'P15Menu');print('Generated 51 original environment sprites')
# A separate, original altar sprite for the menu; the hero is composited live by the menu.
r=random.Random(402);im=Image.new('RGBA',(192,64));d=ImageDraw.Draw(im)
for x,y,w,h in [(14,40,164,20),(29,29,134,13),(43,19,106,12)]:
 for xx in range(x,x+w,24):stone(d,(xx,y,min(24,x+w-xx),h),(87,78,100),r)
 d.line((x,y,x+w-1,y),fill=(173,145,99),width=2)
d.ellipse((66,11,126,28),outline=(211,177,101),width=2);d.ellipse((78,14,114,24),outline=(108,164,199),width=1)
save(im,'P15MenuPedestal','V10MidCrypt')
# Small biome-specific decorative silhouettes; placed behind actors, never used for collision.
for i,(name,dark,rock,accent) in enumerate(P):
 r=random.Random(3600+i);im=Image.new('RGBA',(128,96));d=ImageDraw.Draw(im);c=col(rock,accent,.25)
 for j in range(5):
  x=r.randint(13,110);y=r.randint(73,93);d.polygon([(x-17,y),(x-12,y-8),(x+7,y-12),(x+18,y-3),(x+15,y+2)],fill=shift(rock,-18));d.line((x-12,y-8,x+7,y-12,x+18,y-3),fill=shift(rock,12),width=2)
 if i in (2,4,8):
  for x,h,w in [(39,58,24),(70,83,29),(95,37,20),(23,32,17),(81,44,16)]:spire(d,x,86,w,h,col(rock,accent,.62),r)
 elif i in (1,6):
  for x in range(12,113,12):
   h=r.randrange(22,68);cx=x
   for y in range(89,89-h,-5):
    nx=cx+r.randint(-4,4);d.line((cx,y,nx,y-6),fill=col(rock,accent,.42),width=3);d.ellipse((nx-5,y-4,nx+4,y+1),fill=shift(c,r.randint(-8,25)));cx=nx
  if i==1:
   for x,y in [(22,73),(57,67),(93,77)]:d.rectangle((x-1,y,x+2,86),fill=shift(rock,30));d.pieslice((x-9,y-8,x+10,y+4),180,360,fill=(172,132,93));d.point((x-3,y-5),fill=(230,185,121))
 elif i in (3,5):
  for x in (29,65,99):
   column(d,x-6,35 if x==65 else 52,15,51 if x==65 else 34,shift(rock,-8),r);d.ellipse((x-8,27 if x==65 else 44,x+8,43 if x==65 else 60),fill=col(rock,accent,.68),outline=accent,width=2)
   for k in range(5):d.point((x+r.randint(-8,8),r.randint(13,34)),fill=accent)
 else:
  column(d,46,32,30,54,rock,r);d.polygon([(46,32),(61,7),(76,32)],fill=shift(rock,9));d.line((61,8,61,31),fill=shift(rock,32),width=2);d.polygon([(61,44),(70,53),(61,62),(52,53)],outline=accent,width=2);d.ellipse((57,48,65,57),fill=col(rock,accent,.68))
 save(im,'P15Prop'+name,'V10MidCrypt')
# Rasterized title wordmark, not a font distribution. Two engraved, warm-metal rows.
from PIL import ImageFont
im=Image.new('RGBA',(840,232));d=ImageDraw.Draw(im);font=ImageFont.truetype('/usr/share/fonts/truetype/dejavu/DejaVuSerifCondensed-Bold.ttf',93)
for y,word in [(1,'BOX PUSHER'),(105,'ADVENTURE')]:
 mask=Image.new('L',im.size);md=ImageDraw.Draw(mask);md.text((10,y),word,font=font,fill=255,stroke_width=0)
 d.text((12,y+4),word,font=font,fill=(14,13,24),stroke_width=3,stroke_fill=(14,13,24));d.text((10,y),word,font=font,fill=(178,129,63),stroke_width=2,stroke_fill=(110,78,37))
 arr=np.zeros((232,840,4),dtype=np.uint8)
 for yy in range(232):
  k=(yy-y)/96;arr[yy,:,:3]=col((255,237,189),(187,142,81),max(0,min(1,k)))
 arr[:,:,3]=np.array(mask);im=Image.alpha_composite(im,Image.fromarray(arr,'RGBA'));d=ImageDraw.Draw(im)
save(im,'P15MenuTitle','V10MidCrypt')
