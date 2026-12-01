from pathlib import Path
from PIL import Image, ImageDraw, ImageFont, ImageFilter
import random, math, uuid, re
import numpy as np
root=Path(__file__).resolve().parents[1]; art=root/'Assets/Resources/Art'
biomes='Crypt Moss Crystal Ember Ice Storm Temple Blood Void Royal'.split()
colors=['#8ca8bd','#71cf97','#69dcf3','#ff864c','#9fe5fa','#bba3ff','#58c7be','#ea7088','#9e87f5','#eac275']
night=(10,13,24)
def rgb(c):return tuple(bytes.fromhex(c[1:])) if isinstance(c,str) else c[:3]
def mix(a,b,t):return tuple(int(x+(y-x)*t) for x,y in zip(rgb(a),rgb(b)))
def save(im,n,src):
 p=art/(n+'.png'); im.save(p,optimize=True);m=Path(str(p)+'.meta');m.write_text(re.sub(r'(?m)^guid: \w+','guid: '+uuid.uuid5(uuid.NAMESPACE_URL,'BPA/V10/'+n).hex,(art/(src+'.png.meta')).read_text(),count=1))
def line(d,p,c,w=1):d.line(p,fill=c,width=w)
def glow(im,x,y,r,c,k=.22):
 l=max(0,x-r);t=max(0,y-r);rr=min(im.width,x+r+1);bb=min(im.height,y+r+1)
 if rr<=l or bb<=t:return
 yy,xx=np.mgrid[t:bb,l:rr];v=np.maximum(0,1-np.hypot(xx-x,yy-y)/r)**2*k*255;arr=np.zeros((bb-t,rr-l,4),dtype=np.uint8);arr[:,:,:3]=rgb(c);arr[:,:,3]=v.astype('uint8');im.alpha_composite(Image.fromarray(arr),(l,t))
def stone(d,x,y,w,h,base,c,r):
 d.rectangle((x,y,x+w-1,y+h-1),fill=mix(base,night,.4));p=[(x+2,y+1),(x+w-3,y+1),(x+w-1,y+3),(x+w-1,y+h-3),(x+w-4,y+h-1),(x+2,y+h-1),(x,y+h-3),(x,y+3)]
 d.polygon(p,fill=base);line(d,p[:3],mix(base,c,.33));line(d,[p[0],p[-1],p[-2]],mix(base,c,.17));line(d,p[3:7],mix(base,night,.55))
 for i in range(max(1,w*h//40)):
  xx=r.randint(x+3,x+w-4) if w>=8 else x+2;yy=r.randint(y+3,y+h-3) if h>=6 else y+2;d.point((xx,yy),fill=mix(base,c,r.uniform(.02,.20)))
 if w>=20 and r.random()<.65:
  xx=x+r.randint(5,w-8);line(d,[(xx,y+2),(xx+2,y+5),(xx-1,y+8),(xx+4,y+11)],mix(base,night,.5))
def crystal(d,x,y,w,h,c,base,edge):
 p=[(x-w,y),(x-w,y-h+int(w*.8)),(x,y-h),(x+w,y-h+int(w*.8)),(x+w,y)];d.polygon(p,fill=base);d.polygon([(x,y-h),(x+w,y-h+int(w*.8)),(x+w,y),(x,y)],fill=mix(base,night,.32));line(d,p[1:4],edge,2);line(d,[(x,y-h),(x,y-3)],mix(base,c,.4));line(d,[(x-w+3,y-h+w),(x-w+3,y-h+w+max(5,h//3))],edge)
def arch(d,x,bottom,top,w,c,r,ornate=False):
 stonec=mix(night,c,.24);edge=mix(night,c,.48);deep=mix(night,c,.06);p=[(x,bottom),(x,top+65),(x+w*.2,top+23),(x+w/2,top),(x+w*.8,top+23),(x+w,top+65),(x+w,bottom)];d.polygon(p,fill=stonec);q=[(x+11,bottom),(x+11,top+69),(x+w*.24,top+34),(x+w/2,top+14),(x+w*.76,top+34),(x+w-11,top+69),(x+w-11,bottom)];d.polygon(q,fill=deep);line(d,p[:-1],edge,2);line(d,q,mix(night,c,.34));
 for y in range(top+75,bottom,15):
  line(d,[(x,y),(x+10,y)],night,2);line(d,[(x+w-10,y),(x+w,y)],night,2)
 if ornate:
  line(d,[(x+4,top+64),(x+w/2,top+6),(x+w-4,top+64)],mix(night,c,.65));d.ellipse((x+w*.5-8,top+20,x+w*.5+8,top+36),outline=edge,width=2)
for idx,(b,c) in enumerate(zip(biomes,colors)):
 r=random.Random(10101+idx); W,H=640,360;yy,xx=np.mgrid[:H,:W];l=np.clip(1-np.hypot((xx-W*.52)/(W*.7),(yy-H*.22)/(H*.95)),0,1);noise=np.random.default_rng(80+idx).integers(-2,3,(H,W));arr=np.zeros((H,W,4),np.uint8)
 for k,ch in enumerate(rgb(c)):arr[:,:,k]=np.clip(night[k]+ch*(.05+.17*l)+noise,0,255)
 arr[:,:,3]=255;im=Image.fromarray(arr);d=ImageDraw.Draw(im)
 # Nonuniform far silhouette and architectural depth.
 if b in ['Crypt','Storm','Temple','Blood','Royal']:
  for y in range(16,H,22):
   for x in range(-30+(y//22%2)*23,W,47):
    t=mix(night,c,.075+r.random()*.04);d.rectangle((x,y,x+44,y+20),fill=t);line(d,[(x,y),(x+44,y)],mix(t,c,.08))
  widths={'Crypt':104,'Storm':135,'Temple':163,'Blood':124,'Royal':160};w=widths[b]
  for x in range(-w//2,W+w,w+33):arch(d,x,H-18,r.randint(20,80),w,c,r,b in ['Blood','Royal'])
  if b=='Crypt':
   for x in range(30,W,113):d.rounded_rectangle((x,H-115,x+40,H-19),radius=12,fill=mix(night,c,.19),outline=mix(night,c,.36),width=2);line(d,[(x+20,H-105),(x+20,H-69)],mix(night,c,.5),2);line(d,[(x+12,H-91),(x+28,H-91)],mix(night,c,.5),2)
  if b=='Storm':
   for x in range(65,W,135):
    cy=128+r.randint(-40,30);d.ellipse((x-29,cy-29,x+29,cy+29),outline=mix(night,c,.45),width=5);d.ellipse((x-19,cy-19,x+19,cy+19),outline=mix(night,c,.29),width=2)
    for j in range(12):a=j*math.pi/6;line(d,[(x+25*math.cos(a),cy+25*math.sin(a)),(x+33*math.cos(a),cy+33*math.sin(a))],mix(night,c,.47),4)
    line(d,[(x,cy+28),(x,cy+90),(x+43,cy+90),(x+43,H)],mix(night,c,.45),3);glow(im,x,cy,65,c,.24);d=ImageDraw.Draw(im)
  if b=='Temple':
   for x in [80,280,480]:
    for j in range(13):line(d,[(x+j*2,45),(x+j*2+5,140),(x+j*2-4,315)],mix(night,c,.12+j*.006));
    glow(im,x,140,75,c,.2);d=ImageDraw.Draw(im)
  if b in ['Royal','Blood']:
   for x in range(80,W,150):
    y=54;clr=mix(night,c,.38);d.polygon([(x-21,y),(x+21,y),(x+21,y+115),(x,y+138),(x-21,y+115)],fill=clr);line(d,[(x-17,y+6),(x-17,y+111),(x,y+130),(x+17,y+111),(x+17,y+6)],mix(night,c,.63));d.polygon([(x,y+34),(x+10,y+49),(x,y+71),(x-10,y+49)],outline=mix(night,c,.7))
 else:
  for layer in range(3):
   step=48-layer*8;pts=[(0,H)];
   for x in range(-step,W+step,step):
    y=r.randint(85+layer*24,210+layer*20);pts.extend([(x,y+22),(x+step//2,y),(x+step,y+36)])
   pts.append((W,H));d.polygon(pts,fill=mix(night,c,.09+layer*.045))
  if b=='Moss':
   for x in range(-20,W+50,72):
    dx=r.randint(-30,30);line(d,[(x,0),(x+dx,90),(x+dx-10,210),(x+dx-25,350)],mix(night,c,.25),r.randint(5,13))
    for j in range(10):
     y=r.randrange(0,230);d.ellipse((x+dx-20,y,x+dx+10,y+9),fill=mix(night,c,.18+r.random()*.15))
  elif b=='Ember':
   for x in [70,260,510]:
    pts=[(x,0),(x-15,60),(x+12,120),(x-8,210),(x+20,H)];line(d,pts,mix(night,c,.26),22);line(d,pts,mix(night,c,.65),7);line(d,pts,mix(night,c,.8),2);glow(im,x,270,95,c,.25);d=ImageDraw.Draw(im)
  elif b=='Void':
   for i in range(18):
    x=r.randint(0,W);y=r.randint(40,300);w=r.randint(12,42);d.polygon([(x-w,y),(x+w,y),(x+w//2,y+17),(x,y+35),(x-w//2,y+15)],fill=mix(night,c,.26),outline=mix(night,c,.35));line(d,[(x-w,y),(x+w,y)],mix(night,c,.5),2)
   d.ellipse((215,23,425,233),outline=mix(night,c,.28),width=2);d.ellipse((233,41,407,215),outline=mix(night,c,.19))
  else:
   for j in range(30):
    x=r.randint(-20,W+20);y=r.randint(H-40,H+5);w=r.randint(5,23);h=r.randint(40,180);crystal(d,x,y,w,h,c,mix(night,c,.18+r.random()*.19),mix(night,c,.37+r.random()*.20))
   if b=='Ice':
    for x in range(0,W,22):h=r.randint(15,87);d.polygon([(x,0),(x+14,0),(x+5,h)],fill=mix(night,c,.38));line(d,[(x,0),(x+5,h)],mix(night,c,.53))
 # Atmospheric lamps and pixel flecks; reserve walk plane and player silhouette contrast.
 glow(im,int(W*.59),65,235,c,.22);d=ImageDraw.Draw(im)
 for j in range(320):
  x=r.randrange(W);y=r.randrange(H);v=r.random();d.point((x,y),fill=mix(night,c,.16+v*.22))
 save(im,'V10BG'+b,'V09BG'+b)
 # Mid layer: discrete motifs with alpha, not just recolored rocks.
 mid=Image.new('RGBA',(W,H));d=ImageDraw.Draw(mid)
 for j in range(13):
  x=r.randint(-15,W+15);y=H+r.randint(-4,8);w=r.randint(9,35);h=r.randint(32,100);tone=mix(night,c,.16)
  if b in ['Crystal','Ice']:crystal(d,x,y,w,h,c,(*tone,180),(*mix(night,c,.42),195))
  elif b=='Moss':
   d.polygon([(x-w,y),(x-w//2,y-h),(x+w//2,y-h-4),(x+w,y)],fill=(*tone,210));d.ellipse((x-w//2,y-h-7,x+w//2,y-h+2),fill=(*mix(night,c,.5),180))
  elif b in ['Crypt','Storm','Temple','Blood','Royal']:
   d.rectangle((x-w//2,y-h,x+w//2,y),fill=(*tone,190));d.rectangle((x-w//2-4,y-h,x+w//2+4,y-h+6),fill=(*mix(night,c,.32),205));line(d,[(x-w//2,y-h+10),(x-w//2,y)],(*mix(night,c,.42),170))
  else:d.polygon([(x-w,y),(x-w//2,y-h+10),(x+3,y-h),(x+w,y)],fill=(*tone,185),outline=(*mix(night,c,.35),190))
 save(mid,'V10Mid'+b,'V09Mid'+b)
 # Detailed tileable foreground, each biome palette/material.
 tile=Image.new('RGBA',(64,64),mix(night,c,.14));d=ImageDraw.Draw(tile)
 for row in range(4):
  for x in range(-16*(row%2),64,32):
   base=mix(night,c,.30+r.random()*.12);stone(d,x,row*16,32,16,base,c,r)
   if b in ['Moss','Temple'] and row in [0,2]:line(d,[(x+4,row*16+2),(x+12,row*16+3),(x+17,row*16+2)],mix(base,c,.56),2)
   if b in ['Ice','Crystal','Void','Storm'] and r.random()<.65:line(d,[(x+5,row*16+12),(x+12,row*16+7),(x+20,row*16+9)],mix(base,c,.45))
   if b=='Ember' and r.random()<.5:line(d,[(x+5,row*16+2),(x+7,row*16+8),(x+18,row*16+13)],mix(night,c,.64))
 save(tile,'V10Tile'+b,'DTile'+b)
 edge=Image.new('RGBA',(64,16));d=ImageDraw.Draw(edge);d.rectangle((0,3,63,15),fill=mix(night,c,.30));d.line((0,4,63,4),fill=mix(night,c,.75),width=2);d.line((0,8,63,8),fill=mix(night,c,.44));
 for x in range(0,64,8):d.line((x,10,x,15),fill=mix(night,c,.13));d.point((x+2,6),fill=mix(night,c,.85))
 save(edge,'V10Edge'+b,'DEdge'+b)
 col=Image.new('RGBA',(40,256));d=ImageDraw.Draw(col);base=mix(night,c,.28);d.rectangle((8,0,31,255),fill=base)
 for y in range(0,256,32):stone(d,8,y,24,32,mix(base,c,.04+r.random()*.07),c,r)
 for x in [5,34]:d.line((x,0,x,255),fill=mix(night,c,.44),width=2)
 for y in [0,10,242,250]:d.rectangle((2,y,37,min(255,y+5)),fill=mix(night,c,.35));d.line((3,y,36,y),fill=mix(night,c,.60))
 save(col,'V10Column'+b,'DColumn'+b)
# Character polish preserves all animation silhouettes, adds small metal and cape texture by pixel mask.
for p in list(art.glob('V09DHero*.png'))+list(art.glob('V09HeroAttack*.png')):
 im=Image.open(p).convert('RGBA');a=np.array(im);y,x=np.indices(a.shape[:2]);blue=(a[:,:,2].astype(int)>a[:,:,0].astype(int)+22)&(a[:,:,2].astype(int)>a[:,:,1].astype(int)+4)&(a[:,:,3]>0);metal=(a[:,:,0]>75)&(a[:,:,1]>a[:,:,0])&(a[:,:,2]>a[:,:,1])&((a[:,:,2].astype(int)-a[:,:,0].astype(int))<65)&(a[:,:,3]>0)
 for mask,amount in [(blue&((x+y)%4==0),8),(metal&((x-y)%5==0),14)]:a[:,:,:3][mask]=np.clip(a[:,:,:3][mask].astype(int)+amount,0,255).astype(np.uint8)
 save(Image.fromarray(a),'V10'+p.stem[3:],p.stem)
# Layered impact textures with bright core and faint secondary strokes. Runtime applies per-weapon tint.
for name in ['Sword','Spear','Saber','Axe','Flame','Storm','Frost']:
 src='V09'+('FX' if name in ['Sword','Spear','Saber','Axe'] else '')+name
 im=Image.open(art/(src+'.png')).convert('RGBA');a=im.getchannel('A');halo=Image.new('RGBA',im.size,(255,255,255,0));halo.putalpha(a.filter(ImageFilter.GaussianBlur(4)).point(lambda z:int(z*.34)));halo.alpha_composite(im);d=ImageDraw.Draw(halo);r=random.Random(182+len(name));W,H=im.size
 for i in range(28):
  x=r.randint(W//4,W-8);y=r.randint(9,H-9);v=r.randint(65,200);d.line((x,y,min(W-1,x+r.randint(2,10)),y+r.randint(-3,3)),fill=(255,255,255,v),width=1+(i%5==0))
 save(halo,'V10'+('FX' if name in ['Sword','Spear','Saber','Axe'] else '')+name,src)
for n in ['Link','Gift','EnemyBolt']:
 im=Image.new('RGBA',(48,48));d=ImageDraw.Draw(im);glow(im,24,24,23,'#ffffff',.55);d=ImageDraw.Draw(im)
 if n=='Link':
  d.polygon([(24,3),(42,24),(24,45),(6,24)],outline='white',width=3);d.line((14,24,34,24),fill='white',width=3);d.line((24,14,24,34),fill='white',width=3)
 elif n=='Gift':d.polygon([(24,3),(37,16),(32,36),(24,45),(15,36),(10,16)],fill=(175,220,255,240),outline='white',width=2);d.line((24,5,24,43),fill='white',width=2)
 else:d.polygon([(5,24),(25,12),(45,24),(25,36)],fill=(218,235,255,235));d.polygon([(17,24),(29,18),(42,24),(29,30)],fill='white')
 save(im,'V10'+n,'DIconWood')
print('Generated',len(list(art.glob('V10*.png'))),'V10 assets')
