from PIL import Image, ImageDraw
import random, math, pathlib, uuid, re, wave
import numpy as np
root=pathlib.Path(__file__).resolve().parents[1]; art=root/'Assets/Resources/Art'; audio=root/'Assets/Resources/Audio'
meta=(art/'Worker.png.meta').read_text(); ameta=(audio/'Jump.wav.meta').read_text()
def guid(n):return uuid.uuid5(uuid.NAMESPACE_URL,'boxpusher-dungeon-v03/'+n).hex
def save(im,n,ppu=32):
 p=art/(n+'.png'); im.save(p); p.with_suffix('.png.meta').write_text(re.sub(r'guid: [a-f0-9]+','guid: '+guid(n),meta).replace('spritePixelsToUnits: 32',f'spritePixelsToUnits: {ppu}'))
def img(w,h):return Image.new('RGBA',(w,h),(0,0,0,0))
def rect(d,box,c):d.rectangle(tuple(map(int,box)),fill=c)
def poly(d,pts,c):d.polygon([(int(x),int(y)) for x,y in pts],fill=c)
def blend(a,b,t):return tuple(int(x+(y-x)*t) for x,y in zip(a,b))
# Ten distinct pixel environments: background, stone palette, glow and accent.
P={
'Crypt':((12,17,31),(33,44,62),(65,77,92),(126,143,152),(251,182,83)),
'Moss':((10,25,27),(25,55,46),(46,78,61),(98,143,85),(186,234,111)),
'Crystal':((12,17,43),(32,44,79),(57,74,112),(126,164,205),(129,222,255)),
'Ember':((32,12,27),(77,28,42),(105,42,52),(179,72,53),(255,135,49)),
'Ice':((12,27,44),(37,70,93),(64,108,137),(146,205,220),(191,248,255)),
'Storm':((22,16,43),(56,42,82),(79,58,113),(154,125,186),(206,156,255)),
'Temple':((10,32,38),(32,67,73),(61,100,96),(132,168,138),(126,232,198)),
'Blood':((31,12,31),(66,29,51),(105,41,66),(175,77,94),(255,104,125)),
'Void':((12,12,34),(34,25,69),(61,44,101),(123,87,174),(181,139,255)),
'Royal':((21,17,30),(55,44,65),(89,72,83),(169,137,102),(255,220,133))}
for ix,(name,(dark,far,stone,light,glow)) in enumerate(P.items()):
 r=random.Random(400+ix); W,H=384,216; bg=img(W,H);d=ImageDraw.Draw(bg)
 for y in range(H):
  t=y/(H-1);rect(d,(0,y,W,y),blend(dark,far,math.sin(t*math.pi)*.72))
 # glowing central cave opening, subtle dither
 for j in range(18,0,-1):
  f=j/18; x=185; y=94; d.ellipse((x-104*f,y-88*f,x+104*f,y+88*f),fill=blend(far,dark,.30+f*.61))
 # distant jagged silhouettes, varying landscape
 for band in range(3):
  c=blend(dark,far,.42+band*.20); low=154+band*21; pts=[(-10,H)]
  for x in range(-8,W+13,12):pts.append((x,low-r.randint(2,40)-int(11*math.sin(x*.035+band))))
  pts.extend([(W+10,H)]);poly(d,pts,c)
 if name in ('Crypt','Temple','Royal','Storm','Blood'):
  # ruins and arched recesses in rear wall
  for x in range(-25,W+40,64):
   rect(d,(x,45,x+12,185),blend(far,stone,.27));rect(d,(x+3,47,x+5,180),blend(far,light,.25))
   d.arc((x+8,35,x+65,113),180,360,fill=blend(far,light,.22),width=5)
   rect(d,(x+10,85,x+14,169),blend(far,stone,.20));rect(d,(x+58,85,x+62,169),blend(far,stone,.20))
   for y in range(48,170,12):rect(d,(x,y,x+12,y+1),dark)
 else:
  for _ in range(30):
   x=r.randint(0,W); y=r.randint(123,199); h=r.randint(10,65); w=r.randint(4,12); c=blend(far,glow,r.uniform(.12,.37))
   poly(d,[(x-w,y),(x-w,y-h+5),(x,y-h),(x+w,y-h+9),(x+w,y)],c);poly(d,[(x,y-h),(x+w,y-h+9),(x+w,y),(x,y)],blend(c,dark,.35))
   d.line((x-w+1,y-h+6,x,y-h+1,x+w-1,y-h+10),fill=blend(c,glow,.5),width=1)
 # foreground stalactites and mineral silhouettes
 top=[(0,0),(W,0)]+[(x,r.randint(10,38)+int(8*math.sin(x*.045))) for x in range(W,-10,-11)]
 poly(d,top,blend(dark,stone,.32));
 for x in range(-4,W,19):
  y=r.randint(10,27);h=r.randint(8,40);w=r.randint(3,12);poly(d,[(x-w,0),(x+w,0),(x+w,y),(x,y+h),(x-w,y)],blend(dark,stone,.46));poly(d,[(x,2),(x+w,0),(x+w,y),(x,y+h)],blend(dark,far,.3))
 if name in ('Moss','Temple'):
  for x in range(0,W,5):
   if r.random()<.7:rect(d,(x,0,x+2,r.randint(8,40)),blend(far,glow,.24))
 if name=='Ember':
  for i in range(20):
   x=r.randrange(W);y=r.randrange(45,185);rect(d,(x,y,x+1,y+2),blend(far,glow,.75))
 for _ in range(120):
  x=r.randrange(W);y=r.randrange(40,205)
  if r.random()<.30:rect(d,(x,y,x,y),blend(far,glow,.18))
 save(bg,'DBG'+name,32)
 # 32px brick / rock tile with irregular staggered masonry
 tile=img(32,32);d=ImageDraw.Draw(tile);rect(d,(0,0,31,31),blend(dark,stone,.65))
 for y in (0,10,20,30):
  shift=0 if y%20==0 else -8
  for x in range(shift,32,16):
   c=blend(stone,light,r.uniform(.04,.30));rect(d,(x+1,y+1,x+14,y+8),c);rect(d,(x+1,y+1,x+14,y+2),blend(c,light,.43));rect(d,(x+1,y+8,x+14,y+8),blend(c,dark,.45));rect(d,(x+13,y+3,x+14,y+7),blend(c,dark,.28));
   for _ in range(6):
    xx=x+r.randint(2,12);yy=y+r.randint(3,7);rect(d,(xx,yy,xx+1,yy),blend(c,dark,r.uniform(.10,.22)))
 save(tile,'DTile'+name)
 edge=img(32,8);d=ImageDraw.Draw(edge);rect(d,(0,1,31,6),light);rect(d,(0,1,31,2),blend(light,glow,.4));rect(d,(0,6,31,7),stone)
 for x in range(0,32,4):rect(d,(x,2,x+2,r.randint(3,5)),blend(light,glow,.22))
 save(edge,'DEdge'+name)
 col=img(20,128);d=ImageDraw.Draw(col)
 rect(d,(4,4,15,123),blend(dark,stone,.64));rect(d,(5,6,7,120),blend(stone,light,.18));rect(d,(13,6,15,120),blend(dark,stone,.42));
 for y in range(12,122,12):rect(d,(4,y,15,y+1),dark)
 for y in (0,4,118,124):rect(d,(1,y,18,y+3),blend(stone,light,.13));rect(d,(1,y,18,y),light)
 save(col,'DColumn'+name)
 deco=img(48,36);d=ImageDraw.Draw(deco)
 for x,h,w in [(10,19,5),(19,32,7),(31,24,5),(39,11,4)]:
  poly(d,[(x-w,35),(x-w,36-h+5),(x,36-h),(x+w,36-h+6),(x+w,35)],blend(stone,glow,.5));poly(d,[(x,36-h),(x+w,36-h+6),(x+w,35),(x,35)],blend(stone,glow,.18));d.line((x-w+1,36-h+6,x,36-h+1),fill=blend(light,glow,.8))
 save(deco,'DDecor'+name)
 hazard=img(64,20);d=ImageDraw.Draw(hazard);rect(d,(0,14,63,19),blend(dark,glow,.42))
 for x in range(0,64,8):poly(d,[(x,15),(x+4,1),(x+8,15)],glow);poly(d,[(x+4,1),(x+8,15),(x+5,15)],stone)
 save(hazard,'DHazard'+name)
# Original blue-haired swordsman; full-body 48x56, frames share anchor and silhouette.
ink=(19,22,40,255); hair=(23,88,160,255); blue=(49,143,225,255); hl=(112,209,250,255); skin=(250,190,132,255); armor=(110,131,156,255); silver=(201,218,225,255); darkarmor=(52,66,94,255); gold=(221,164,76,255)
def hero(name,frame=0):
 im=img(56,56);d=ImageDraw.Draw(im); run='Run' in name; push='Push' in name; jump=('Jump' in name or 'Fall' in name or 'Dash' in name); fall='Fall' in name; dash='Dash' in name; land='Land' in name; attack='Attack' in name; cast='Cast' in name; hurt='Hurt' in name
 bob=0 if jump else (-1 if (frame%3==1 and (run or push)) else 0);dy=bob+(2 if hurt or land else -1 if dash else 0)
 def R(x1,y1,x2,y2,c):rect(d,(x1,y1+dy,x2,y2+dy),c)
 def Pts(p,c):poly(d,[(x,y+dy) for x,y in p],c)
 # flowing cape, leg silhouettes
 Pts([(17,21),(11,25),(8-(frame%3 if run else 0),42),(15,47),(24,37),(24,23)],ink);Pts([(17,23),(12,27),(10,42),(15,44),(21,36),(21,25)],(28,70,132,255));Pts([(13,28),(12,39),(15,41),(17,32)],(54,119,191,255))
 stride=[0,3,6,3,0,-3,-6,-3][frame%8] if run else (2 if push else 5 if dash else -3 if fall else 0)
 for x,offset in [(20,-stride),(29,stride)]:
  end=x+offset; yy=46 if fall else 43 if jump else 47 if land else 49; Pts([(x-3,36),(x+5,36),(end+5,yy-4),(end+6,yy),(end-4,yy),(end-4,yy-5)],ink);Pts([(x-2,38),(x+3,38),(end+3,yy-5),(end-2,yy-5)],darkarmor);R(end-2,yy-5,end+3,yy-3,armor);R(end-3,yy-2,end+5,yy-1,silver)
 # chest and belt
 Pts([(18,20),(32,20),(36,27),(34,37),(18,37),(14,27)],ink);Pts([(19,22),(31,22),(34,28),(31,35),(20,35),(16,27)],armor);Pts([(20,22),(30,22),(31,28),(26,31),(20,27)],silver);R(22,30,30,33,darkarmor);R(18,35,33,38,(92,54,42,255));R(24,35,28,38,gold);R(25,36,27,37,ink)
 # head and blue spiked hair
 Pts([(17,8),(18,4),(24,6),(29,2),(30,7),(37,5),(34,10),(41,12),(36,16),(36,23),(30,26),(20,25),(15,19),(15,12)],ink)
 Pts([(17,11),(19,6),(24,8),(28,4),(29,9),(35,7),(33,11),(38,13),(34,16),(31,14),(28,18),(19,19),(17,16)],hair)
 Pts([(19,10),(23,9),(28,6),(27,11),(33,9),(30,13),(23,15),(18,15)],blue);R(22,9,25,10,hl);R(31,10,33,11,hl)
 Pts([(20,17),(24,16),(27,14),(29,17),(34,16),(34,21),(30,24),(23,23),(20,21)],skin);R(29,17,30,20,ink);R(32,17,33,19,ink);R(29,17,29,18,hl);R(25,22,30,22,(196,109,84,255))
 if frame==3 and 'Idle' in name:R(29,18,33,18,ink)
 # shoulder and gauntlet
 Pts([(16,22),(21,20),(24,24),(22,29),(16,29),(13,26)],ink);Pts([(16,23),(21,22),(22,25),(20,27),(16,27),(15,25)],silver)
 if attack or cast or push:
  reach=39 if push else 37; armY=26 if push else 25
  Pts([(30,23),(35,23),(reach,armY-3),(reach+4,armY),(reach,armY+4),(33,30)],ink);Pts([(32,24),(35,25),(reach,armY-1),(reach,armY+2),(34,28)],silver);R(reach,armY-1,reach+3,armY+2,skin)
 else:
  Pts([(30,22),(36,24),(38,31),(34,35),(30,31),(28,26)],ink);Pts([(31,24),(35,25),(36,30),(33,32),(30,29)],silver)
 # sword, in front during attack, on back otherwise
 if attack:
  # Four authored sword poses: wind-up, arc, follow-through, recover.
  angles=[-1.20,-.47,.30,1.02]; theta=angles[frame%4]; hx,hy=39,25
  tx,ty=hx+17*math.cos(theta),hy+17*math.sin(theta); nx,ny=-math.sin(theta),math.cos(theta)
  Pts([(hx-2*nx,hy-2*ny),(tx-2*nx,ty-2*ny),(tx+2*math.cos(theta),ty+2*math.sin(theta)),(tx+2*nx,ty+2*ny),(hx+2*nx,hy+2*ny)],ink)
  Pts([(hx-nx,hy-ny),(tx-nx,ty-ny),(tx+math.cos(theta),ty+math.sin(theta)),(tx+nx,ty+ny),(hx+nx,hy+ny)],silver)
  Pts([(hx-4*nx,hy-4*ny),(hx+4*nx,hy+4*ny),(hx+4*nx+2,hy+4*ny+1),(hx-4*nx+2,hy-4*ny+1)],gold)
  if frame in (1,2):d.arc((22,1+dy,55,48+dy),-68,65,fill=(247,220,139,230),width=2)
 elif cast:
  radius=[3,5,7,4][frame%4]; cx,cy=46,19+dy
  d.ellipse((cx-radius,cy-radius,cx+radius,cy+radius),fill=(82,128,230,255));d.ellipse((cx-radius//2,cy-radius//2,cx+radius//2,cy+radius//2),fill=(184,248,255,255))
  for k in range(4):
   a=k*math.pi/2+frame*.5; x=cx+(radius+3)*math.cos(a);y=cy+(radius+3)*math.sin(a);rect(d,(x,y,x+1,y+1),(143,217,255,255))
 elif not push:
  Pts([(12,32),(10,11),(11,5),(14,10),(16,30)],ink);Pts([(12,29),(11,11),(12,8),(13,12),(14,30)],silver);R(10,29,16,31,gold)
 save(im,name,32)
for n,count in [('Idle',4),('Run',8),('Push',4),('Attack',4),('Cast',4)]:
 for f in range(count):hero('DHero'+n+str(f),f)
for n in ('Jump','Cast','Hurt','Fall','Land','Dash'):hero('DHero'+n,0)
# monster sprite animations
for kind in ('Slime','Skeleton','Bat','Mage','Guardian'):
 for f in range(4):
  im=img(48,48);d=ImageDraw.Draw(im);b=f%2
  if kind=='Slime':
   y=22+b*3;poly(d,[(8,38),(6,31),(10,y+4),(18,y),(29,y),(39,y+6),(42,33),(39,40),(10,40)],ink);poly(d,[(9,33),(13,y+5),(19,y+2),(29,y+2),(37,y+8),(39,35),(35,38),(12,38)],(46,136,87));poly(d,[(13,y+7),(19,y+4),(28,y+4),(33,y+8),(24,y+10),(15,y+10)],(104,221,134));rect(d,(17,y+9,20,y+12),ink);rect(d,(29,y+9,32,y+12),ink)
  elif kind=='Bat':
   t=7 if b else 17;poly(d,[(24,18),(13,t),(3,t-3),(6,31),(15,26),(20,34),(28,34),(33,26),(43,31),(45,t-3),(35,t),(24,18)],ink);poly(d,[(21,20),(13,t+2),(6,t),(8,27),(14,23),(20,29)],(102,63,149));poly(d,[(27,20),(35,t+2),(42,t),(40,27),(34,23),(28,29)],(102,63,149));d.ellipse((17,15,31,37),fill=(56,40,98));rect(d,(21,21,23,23),(255,112,124));rect(d,(27,21,29,23),(255,112,124));poly(d,[(19,16),(18,8),(23,15)],(129,81,169));poly(d,[(27,15),(31,8),(32,17)],(129,81,169))
  elif kind=='Skeleton':
   d.ellipse((15,5,33,23),fill=ink);d.ellipse((17,7,31,21),fill=(215,218,198));rect(d,(18,13,22,16),ink);rect(d,(27,13,30,16),ink);rect(d,(23,18,25,20),ink);rect(d,(22,23,26,36),(191,195,177));
   for y in (24,28,32):rect(d,(16,y,32,y+2),(215,218,198))
   for x,o in [(19,-b*3),(28,b*3)]:d.line((x,34,x+o,44),fill=(214,216,197),width=4)
   d.line((17,25,10,35),fill=(206,208,190),width=4);d.line((31,25,37,31),fill=(206,208,190),width=4);d.line((36,32,43,12),fill=(171,190,205),width=4);rect(d,(33,29,40,32),gold)
  else:
   big=kind=='Guardian';c=(105,54,126) if not big else (121,48,59);light=(189,109,215) if not big else (222,114,78)
   poly(d,[(24,3),(35,12),(40,40),(32,45),(15,45),(7,40),(13,12)],ink);poly(d,[(24,6),(33,13),(37,39),(31,43),(16,43),(10,39),(15,14)],c);poly(d,[(24,7),(31,15),(28,24),(19,24),(16,15)],light);poly(d,[(17,16),(31,16),(29,24),(20,25)],ink);rect(d,(20,18,23,20),(255,182,72));rect(d,(27,18,30,20),(255,182,72));rect(d,(22,29,26,34),light)
   if big:
    poly(d,[(12,15),(5,4),(17,10)],gold);poly(d,[(34,13),(43,4),(40,18)],gold);rect(d,(4,26,10,38),light);rect(d,(38,26,44,38),light)
   else:
    rect(d,(37,14,39,43),(151,100,72));d.ellipse((34,9+b,42,18+b),fill=(233,157,255));d.ellipse((36,11+b,40,15+b),fill=(255,224,255))
  save(im,'DFoe'+kind+str(f))
# rune objects with recognizable icon shapes
colors={'Wood':(203,139,70),'Stone':(157,170,187),'Flame':(237,86,52),'Frost':(75,196,241),'Storm':(169,102,238)}
def icon(d,name,x,y,s,c):
 def p(a):return [(x+int(xx*s/16),y+int(yy*s/16)) for xx,yy in a]
 if name=='Wood':poly(d,p([(3,4),(13,4),(13,12),(3,12)]),c);d.line(p([(5,6),(11,10),(5,10),(11,6)]),fill=ink,width=max(1,s//12))
 elif name=='Stone':poly(d,p([(8,1),(14,6),(11,14),(5,14),(2,6)]),c)
 elif name=='Flame':poly(d,p([(8,0),(12,6),(14,4),(15,11),(11,15),(5,15),(1,11),(4,4),(5,9)]),c)
 elif name=='Frost':
  for a in [[(8,1),(8,15)],[(2,4),(14,12)],[(2,12),(14,4)]]:d.line(p(a),fill=c,width=max(1,s//5))
 elif name=='Storm':poly(d,p([(9,0),(3,9),(8,9),(6,16),(15,5),(10,5)]),c)
for name,c in colors.items():
 im=img(36,36);d=ImageDraw.Draw(im);rect(d,(1,1,34,34),ink);rect(d,(3,3,32,32),blend(c,(40,40,54),.53));rect(d,(4,4,31,7),blend(c,(255,255,255),.18));rect(d,(4,29,31,31),blend(c,ink[:3],.42));rect(d,(4,7,7,28),c);rect(d,(28,7,31,28),blend(c,ink[:3],.25));rect(d,(9,9,26,26),blend(c,ink[:3],.64));icon(d,name,10,10,16,blend(c,(255,255,255),.24));
 for x,y in [(5,5),(29,5),(5,29),(29,29)]:rect(d,(x,y,x+1,y+1),(241,224,192))
 save(im,'DBox'+name)
 im=img(40,12);d=ImageDraw.Draw(im);rect(d,(1,4,38,11),ink);rect(d,(3,3,36,9),blend(c,ink[:3],.3));rect(d,(5,2,34,5),c);rect(d,(7,2,32,3),blend(c,(255,255,255),.3));save(im,'DSeal'+name)
 im=img(24,24);d=ImageDraw.Draw(im);d.ellipse((1,1,22,22),fill=(22,25,44,210),outline=c,width=2);icon(d,name,5,5,14,blend(c,(255,255,255),.3));save(im,'DIcon'+name)
im=img(40,12);d=ImageDraw.Draw(im);rect(d,(0,3,39,11),ink);rect(d,(2,2,37,8),(255,255,255));rect(d,(4,0,35,3),(255,255,255));save(im,'DSealLit')
for opened in (False,True):
 im=img(40,36);d=ImageDraw.Draw(im);rect(d,(4,16,35,32),ink);rect(d,(6,18,33,30),(147,62,32));rect(d,(6,18,33,20),(218,107,43));rect(d,(7,28,32,30),(204,143,48));rect(d,(7,17,9,31),gold);rect(d,(30,17,32,31),gold)
 if opened:
  rect(d,(4,5,35,17),ink);rect(d,(6,7,33,15),(107,44,30));rect(d,(6,6,33,8),gold);rect(d,(9,17,30,19),(255,208,73));
  for x,y in [(12,14),(18,12),(22,15),(28,11)]:d.ellipse((x,y,x+5,y+5),fill=(255,225,93))
 else:
  poly(d,[(3,17),(5,10),(9,6),(30,6),(34,10),(37,17)],ink);poly(d,[(5,16),(7,11),(10,8),(29,8),(32,11),(35,16)],(188,79,39));rect(d,(7,10,9,17),gold);rect(d,(30,10,32,17),gold);rect(d,(3,16,36,19),gold);rect(d,(17,14,23,23),ink);rect(d,(18,15,22,21),(255,217,103))
 save(im,'DChestOpen' if opened else 'DChest')
for f in range(4):
 im=img(20,36);d=ImageDraw.Draw(im);rect(d,(8,18,11,34),(110,70,51));rect(d,(6,16,13,20),(190,130,68));poly(d,[(4,18),(3,12),(7,6),(9,10),(11,1+f),(16,7),(17,14),(14,19)],(226,88,45));poly(d,[(7,16),(6,12),(11,5+f),(14,12),(13,17)],(255,185,65));poly(d,[(9,16),(10,10),(13,14),(12,17)],(255,242,152));save(im,'DTorch'+str(f))
save(Image.open(art/'DTorch0.png'),'DTorch')
im=img(24,128);d=ImageDraw.Draw(im);rect(d,(1,0,22,127),(25,24,42));
for x in (4,11,18):rect(d,(x,0,x+3,127),(127,126,152));rect(d,(x,0,x,127),(205,188,164))
for y in range(6,128,22):rect(d,(1,y,22,y+3),(169,120,73));rect(d,(1,y,22,y),(225,181,112))
save(im,'DGate')
im=img(32,128);d=ImageDraw.Draw(im);rect(d,(0,0,4,127),(113,102,121));rect(d,(27,0,31,127),(113,102,121));rect(d,(1,0,1,127),(194,167,133));rect(d,(30,0,30,127),(194,167,133));save(im,'DArch')
im=img(48,64);d=ImageDraw.Draw(im);d.ellipse((3,1,44,59),fill=(55,40,75),outline=(188,139,74),width=3);d.ellipse((8,6,39,55),fill=(40,63,97),outline=(117,209,230),width=2)
for j in range(7):
 x=12+j*4;d.line((x,15,x-4,42),fill=(74+j*12,141+j*9,190+j*6),width=2)
rect(d,(4,57,43,62),(155,118,78));rect(d,(7,57,40,58),(232,205,133));save(im,'DPortal')
im=img(16,16);d=ImageDraw.Draw(im);d.ellipse((1,1,14,14),fill=(167,73,144),outline=(255,184,194),width=2);d.ellipse((5,5,10,10),fill=(255,243,220));save(im,'DOrb')
# Original synthesized sound effects and five seamless melodic ambient loops.
SR=22050
def wav(n,s):
 s=np.asarray(s);p=audio/(n+'.wav');s=np.clip(s,-1,1);w=wave.open(str(p),'wb');w.setnchannels(1);w.setsampwidth(2);w.setframerate(SR);w.writeframes((s*32767).astype('<i2').tobytes());w.close();p.with_suffix('.wav.meta').write_text(re.sub(r'guid: [a-f0-9]+','guid: '+guid(n),ameta))
rng=np.random.default_rng(84)
for name,fr,dur in [('Sword',230,.16),('Hit',120,.13),('Hurt',150,.25),('Coin',820,.23),('Chest',520,.6),('Rune',460,.42),('Spell',300,.48),('Dash',220,.26),('Warn',390,.4),('Defeat',130,.9)]:
 t=np.arange(int(SR*dur))/SR; env=np.minimum(1,t*100)*np.maximum(0,1-t/dur)**1.4; sweep=fr*(t+(.7 if name in ('Coin','Rune','Chest') else -.35)*t*t/dur)
 s=.42*np.sin(2*np.pi*sweep)+.17*np.sin(2*np.pi*sweep*1.5)+(.23 if name in ('Sword','Dash','Hit') else .045)*rng.normal(size=t.size);wav(name,s*env*.7)
for k in range(5):
 dur=16; t=np.arange(SR*dur)/SR; arr=np.zeros_like(t); bases=[110,98,130.81,82.41,116.54]; base=bases[k]
 for j in range(8):
  st=j*2; tt=t-st; mask=(tt>=0)&(tt<2); local=tt[mask]; f=base*[1,1,1.1892,1.12246,1,1.4983,1.33484,1.12246][j]; env=np.sin(np.pi*local/2)**.75
  arr[mask]+=(.11*np.sin(2*np.pi*f*local)+.065*np.sin(2*np.pi*f*1.5*local)+.045*np.sin(2*np.pi*f*2.0*local))*env
 for j in range(32):
  st=j*.5; idx=int(st*SR); ln=min(int(.47*SR),len(arr)-idx);local=np.arange(ln)/SR; f=base*2*[1,1.4983,1.1892,2,1.33484,1.4983,1.12246,1.1892][(j+k)%8]; env=np.minimum(1,local*70)*np.exp(-local*8)*np.minimum(1,(.47-local)*25)
  arr[idx:idx+ln]+=.075*(np.sin(2*np.pi*f*local)+.3*np.sin(4*np.pi*f*local))*env
 wav('DungeonMusic'+str(k),arr)
print('generated dungeon art and sound')
