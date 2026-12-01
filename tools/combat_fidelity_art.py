from pathlib import Path
from PIL import Image, ImageDraw, ImageFilter
import math,random,hashlib,csv,uuid
P=Path(__file__).resolve().parents[1]; A=P/'Assets/Resources/Art'; D=P/'docs'
W=['Sword','Staff','Bow','Spear','Saber','Axe']; E=['Arcane','Flame','Frost','Storm']; colors=[((31,74,124),(99,185,235),(236,251,255)),((123,25,12),(255,106,20),(255,248,170)),((14,81,145),(42,212,255),(226,255,255)),((72,20,139),(186,76,255),(250,232,255))]
meta=(A/'AscWaveFlame0.png.meta').read_text(); rows=[]
def save(name,im):
 p=A/(name+'.png'); im.save(p); m=p.with_suffix('.png.meta');
 if not m.exists(): m.write_text(meta.replace('841bf1d4f1d75c6f8165a80a78f85c9e',uuid.uuid5(uuid.NAMESPACE_URL,'BPA.combat.fidelity/'+name).hex,1))
 rows.append([name,str(p.relative_to(P)),*im.size,hashlib.sha256(p.read_bytes()).hexdigest()])
def glow(im,col,rad=3):
 a=im.getchannel('A').filter(ImageFilter.GaussianBlur(rad)).point(lambda x:min(135,int(x*.85))); bg=Image.new('RGBA',im.size,col+(0,));bg.putalpha(a);return Image.alpha_composite(bg,im)
def line(d,pts,c,w=1):d.line([(round(x),round(y)) for x,y in pts],fill=c,width=w,joint='curve')
def poly(d,pts,c):d.polygon([(round(x),round(y)) for x,y in pts],fill=c)
def shard(d,x,y,dx,dy,c,h):
 poly(d,[(x-dy*.22,y+dx*.22),(x+dx,y+dy),(x+dy*.22,y-dx*.22),(x-dx*.22,y-dy*.22)],c);line(d,[(x,y),(x+dx,y+dy)],h)
def bolt(d,x,y,X,Y,r,c,h):
 pts=[(x,y)]+[(x+(X-x)*i/6+r.uniform(-5,5),y+(Y-y)*i/6+r.uniform(-9,9)) for i in range(1,6)]+[(X,Y)];line(d,pts,c,4);line(d,pts,h,1)
 for a,b in pts[1:-1:2]:line(d,[(a,b),(a+r.uniform(-15,15),b+r.uniform(-12,12)),(a+r.uniform(-20,20),b+r.uniform(-18,18))],c,1)
def fx(w,e,m,f):
 im=Image.new('RGBA',(160,112));d=ImageDraw.Draw(im);r=random.Random(70000+w*10000+e*1000+m*100+f);dark,mid,hi=colors[e]; t=f/7; amp=(.77+.11*m); alpha=round(255*(1-.58*max(0,(t-.58)/.42))); dark=dark+(alpha,);mid=mid+(alpha,);hi=hi+(alpha,); cx=14;cy=56
 if w in (0,4,5):
  # angular sweep that traverses the forward hemisphere; outer wedge differs by weapon
  center=-12+74*t; span=48+12*m+(22 if w==4 else 0); R=(124 if w==4 else 116 if w==0 else 110)*amp
  angles=[math.radians(center-span/2+span*i/23) for i in range(24)]
  def pt(a,rr):return (cx+rr*math.cos(a),cy+rr*.46*math.sin(a))
  outer=[pt(a,R*(.78+.22*i/23)) for i,a in enumerate(angles)]; inner=[pt(a,R*(.78+.22*i/23)-(5+22*math.sin(math.pi*i/23))*(1.4 if w==5 else 1)) for i,a in enumerate(angles)]
  poly(d,outer+inner[::-1],dark);poly(d,outer+[pt(a,R*(.78+.22*i/23)-(2+12*math.sin(math.pi*i/23))) for i,a in reversed(list(enumerate(angles)))],mid);line(d,outer[6:],hi,2)
  anchors=outer[3:-2:3]
  if w==4:line(d,[pt(a,R*.58) for a in angles],mid,2)
  if w==5:
   for x,y in anchors:poly(d,[(x-10,y+4),(x+4,y-7),(x+14,y+2),(x+2,y+10)],mid)
 elif w==3:
  reach=151-105*t**1.25; x=min(151,reach); half=(8+4*m)*(1-.72*t);poly(d,[(7,cy),(x*.43,cy-half),(x*.77,cy-half*.8),(x,cy),(x*.77,cy+half*.8),(x*.43,cy+half)],dark);poly(d,[(12,cy),(x*.70,cy-half*.53),(x,cy),(x*.70,cy+half*.53)],mid);line(d,[(x*.27,cy),(x-1,cy)],hi,2);anchors=[(x*i/7,cy+(-1)**i*half*.55) for i in range(2,7)]
 elif w==1:
  x=82+8*t;rr=(9+24*math.sin(math.pi*(.16+.7*t)))*(1+.10*m);poly(d,[(10,cy),(x-7,cy-rr*.6),(x+rr,cy),(x-7,cy+rr*.6)],dark);d.ellipse((x-rr,cy-rr,x+rr,cy+rr),fill=mid);d.ellipse((x-rr*.52,cy-rr*.52,x+rr*.52,cy+rr*.52),fill=hi);anchors=[(x+rr*math.cos(i*math.tau/9),cy+rr*math.sin(i*math.tau/9)) for i in range(9)]
 else:
  x=35+110*t;anchors=[]
  for j in range(m+1):
   yy=cy+(j-m/2)*13;poly(d,[(8,yy),(x-8,yy-5),(x,yy),(x-8,yy+5)],mid);line(d,[(18,yy),(x-3,yy)],hi,1);anchors.append((x-12,yy))
 for x,y in anchors:
  if e==1:
   length=r.uniform(9,24)*(1+.12*m);poly(d,[(x-7,y+3),(x-length,y+r.uniform(-18,8)),(x-2,y-8),(x+4,y-3),(x+6,y+2)],dark);poly(d,[(x-4,y+2),(x-length*.62,y-8),(x+3,y-2)],mid)
  elif e==2:shard(d,x,y,r.uniform(-13,15),r.choice([-1,1])*r.uniform(8,22),mid,hi)
  elif e==3:bolt(d,x-10,y,x+r.uniform(10,21),y+r.uniform(-14,14),r,mid,hi)
  else:line(d,[(x-8,y+2),(x+4,y-3)],hi,1)
 for i in range(12+5*m):
  x,y=r.choice(anchors);x+=r.uniform(-25,9)*(1+t);y+=r.uniform(-19,19);s=r.choice([1,1,2]);d.rectangle((x,y,x+s,y+s),fill=mid if i%3 else hi)
 # ensure fully opaque samples before fade is applied in runtime, not in sprite alpha
 if alpha<255: im.putalpha(im.getchannel('A').point(lambda v:min(255,round(v*255/alpha))))
 return glow(im,colors[e][1],4 if e else 2)
def projectile(shape,e,f):
 im=Image.new('RGBA',(128,80));d=ImageDraw.Draw(im);r=random.Random(300+e*20+f);dark,mid,hi=[c+(255,) for c in colors[e]];cy=40; x=83;anchors=[]
 if shape=='Arrow':
  poly(d,[(9,cy),(40,cy-5),(99,cy-2),(119,cy),(99,cy+3),(40,cy+5)],dark);line(d,[(23,cy),(111,cy)],hi,2);poly(d,[(92,cy-8),(119,cy),(92,cy+8),(98,cy)],mid);poly(d,[(17,cy),(8,cy-8),(34,cy-2),(34,cy+2),(8,cy+8)],mid);anchors=[(35+i*10,cy) for i in range(7)]
 elif shape=='Orb':
  rad=19+f%3;poly(d,[(4,cy),(x-12,cy-rad),(x+rad,cy),(x-12,cy+rad)],dark);d.ellipse((x-rad,cy-rad,x+rad,cy+rad),fill=mid);d.ellipse((x-10,cy-10,x+10,cy+10),fill=hi);anchors=[(x+rad*math.cos(i*math.tau/8),cy+rad*math.sin(i*math.tau/8)) for i in range(8)]
 else:
  angles=[math.radians(-76+i*152/22) for i in range(23)]; pts=[(20+88*math.cos(a),cy+38*math.sin(a)) for a in angles];inner=[(20+(88-16*math.sin(i*math.pi/22))*math.cos(a),cy+(38-5*math.sin(i*math.pi/22))*math.sin(a)) for i,a in enumerate(angles)];poly(d,pts+inner[::-1],mid);line(d,pts,hi,2);anchors=pts[2:-1:3]
 for x,y in anchors:
  if e==1:poly(d,[(x,y-4),(x-r.uniform(9,28),y+r.uniform(-13,13)),(x+2,y+5)],mid)
  if e==2:shard(d,x,y,r.uniform(-15,3),r.choice([-1,1])*r.uniform(5,15),mid,hi)
  if e==3:bolt(d,x-12,y,x+3,y+r.uniform(-8,8),r,mid,hi)
  d.point((max(0,x-r.randint(5,27)),y+r.randint(-7,7)),fill=hi)
 return glow(im,colors[e][1],3)
def aura(w,e,f):
 src=Image.open(A/(('AscGripBow' if w==2 else 'V09Grip'+W[w])+'.png')).convert('RGBA');mask=src.getchannel('A');im=Image.new('RGBA',src.size);d=ImageDraw.Draw(im);r=random.Random(w*100+e*10+f);dark,mid,hi=[c+(255,) for c in colors[e]];px=mask.load();eligible=[]
 for y in range(2,190):
  for x in range(2,190):
   if (x>112 if w!=2 else x>65) and px[x,y]>200 and min(px[x-1,y],px[x+1,y],px[x,y-1],px[x,y+1])<100:eligible.append((x,y))
 for x,y in eligible:d.point((x,y),fill=mid)
 for x,y in r.sample(eligible,min(len(eligible),22)):
  if e==1:poly(d,[(x-2,y),(x+r.randint(-4,5),y-r.randint(3,12)),(x+3,y)],mid)
  elif e==2:shard(d,x,y,r.randint(-5,6),r.choice([-1,1])*r.randint(4,9),mid,hi)
  else:line(d,[(x-2,y),(x+3,y-4),(x-1,y-7),(x+4,y-10)],hi)
 return glow(im,colors[e][1],2)
def impact(e,f):
 im=Image.new('RGBA',(112,112));d=ImageDraw.Draw(im);r=random.Random(950+e);dark,mid,hi=[c+(255,) for c in colors[e]];t=f/7;cx=cy=56;rad=7+36*t
 for j in range(11):
  a=j*math.tau/11+r.uniform(-.22,.22);x=cx+rad*math.cos(a);y=cy+rad*math.sin(a);dx=math.cos(a)*(9+6*t);dy=math.sin(a)*(9+6*t)
  if e==2:shard(d,x,y,dx,dy,mid,hi)
  elif e==3:bolt(d,cx,cy,x,y,r,mid,hi)
  else:
   poly(d,[(cx+math.cos(a-.14)*rad*.25,cy+math.sin(a-.14)*rad*.25),(x+dx,y+dy),(x-dy*.25,y+dx*.25)],mid);line(d,[(cx+dx*.35,cy+dy*.35),(x,y)],hi,1)
  d.rectangle((x,y,x+1,y+1),fill=hi)
 rr=max(1,10-8*t);d.ellipse((cx-rr,cy-rr,cx+rr,cy+rr),fill=hi)
 return glow(im,colors[e][1],3)
for e in range(4):
 for f in range(8):save(f'CFImpact{E[e]}{f}',impact(e,f))
for w in range(6):
 for e in range(4):
  for m in range(3):
   for f in range(8):save(f'CFX{W[w]}{E[e]}{m}_{f}',fx(w,e,m,f))
  if e:
   for f in range(4):save(f'CFAura{W[w]}{E[e]}{f}',aura(w,e,f))
for shape in ['Arrow','Orb','Wave']:
 for e in range(4):
  for f in range(4):save(f'CF{shape}{E[e]}{f}',projectile(shape,e,f))
with (D/'COMBAT_FIDELITY_ASSETS.csv').open('w',newline='') as f:wr=csv.writer(f);wr.writerow(['name','path','width','height','sha256']);wr.writerows(rows)
# actual asset contact sheet, representative peak frames, no gameplay claims
sheet=Image.new('RGB',(900,680),'#111b30');d=ImageDraw.Draw(sheet);d.text((12,10),'COMBAT FIDELITY | runtime PNG samples | charged / special frame 0',fill='white')
for e,key in enumerate(E):d.text((170+e*180,33),key,fill='white')
for w,key in enumerate(W):
 d.text((12,89+w*100),key,fill='white')
 for e in range(4):
  a=Image.open(A/f'CFX{key}{E[e]}2_0.png');a.thumbnail((165,96));sheet.paste(a,(155+e*180,52+w*100),a)
sheet.save(D/'COMBAT_FIDELITY_SPRITES.png');print('Generated',len(rows),'runtime sprites')
