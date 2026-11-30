from pathlib import Path
import math,random,re,uuid,wave
import numpy as np
from PIL import Image,ImageDraw,ImageFilter
root=Path(__file__).resolve().parents[1]; art=root/'Assets/Resources/Art'; audio=root/'Assets/Resources/Audio'
def meta(p,src):
 m=Path(str(p)+'.meta')
 if not m.exists(): m.write_text(re.sub(r'(?m)^guid: \w+', 'guid: '+uuid.uuid5(uuid.NAMESPACE_URL,'BPA/V09/'+p.name).hex,Path(str(src)+'.meta').read_text(),count=1))
def save(im,n):
 p=art/(n+'.png');im.save(p,optimize=True);meta(p,art/'DShopSword.png')
def rgb(s):return tuple(int(s[i:i+2],16) for i in (1,3,5)) if isinstance(s,str) else s[:3]
def mix(a,b,t):return tuple(round(x+(y-x)*t) for x,y in zip(rgb(a),rgb(b)))
def glow(im,at,r,c,strength=.5):
 x,y=at;r=int(r);l=max(0,int(x-r));t=max(0,int(y-r));rr=min(im.width,int(x+r+1));bb=min(im.height,int(y+r+1));
 if rr<=l or bb<=t:return
 yy,xx=np.mgrid[t:bb,l:rr];v=np.maximum(0,1-np.hypot(xx-x,yy-y)/r)**1.8*255*strength;arr=np.empty((bb-t,rr-l,4),dtype=np.uint8);arr[:,:,:3]=rgb(c);arr[:,:,3]=v.astype('uint8');im.alpha_composite(Image.fromarray(arr),(l,t))
def poly(d,p,c,o='#111b2b',w=1):d.polygon(p,fill=c);d.line(p+[p[0]],fill=o,width=w)
# Weapon-free character. Hand and arm are real runtime layers. Enhance all frames with armor engravings, cape highlights and color separation.
for state,frames in [('Idle',4),('Run',8),('Jump',1),('Fall',1),('Land',1),('Dash',1),('Hurt',1)]:
 for i in range(frames):
  name='DHero'+state+(str(i) if frames>1 else '');im=Image.open(art/('V07'+name+'.png')).convert('RGBA');d=ImageDraw.Draw(im);bob=1 if i in [1,3,5,7] and state in ('Idle','Run') else 0;bx=4 if state=='Dash' else -3 if state=='Hurt' else 0;by=bob+(-5 if state=='Dash' else 2 if state=='Hurt' else 3 if state=='Land' else 0)
  # fine etching within torso/shoulder, without expanding collision silhouette
  def ln(points,c,w=1):d.line([(x+bx,y+by) for x,y in points],fill=c,width=w)
  ln([(38,47),(46,49),(54,46)],'#d4eefa');ln([(46,50),(46,57)],'#a8c8dd');ln([(34,55),(38,58),(46,61)],'#355a7d');ln([(32,43),(34,40),(39,43)],'#f3faff');ln([(38,64),(40,67)],'#f0cd77');ln([(54,65),(57,65)],'#edc77a');ln([(19,76),(22,62),(27,51)],'#4e97d0');ln([(16,88),(21,92),(28,86)],'#2e74b7');ln([(40,12),(45,14),(50,9)],'#b2f0ff');
  # remove original forearm only in weapon-free forward area; runtime articulated arm overlays shoulder.
  # leave the shoulder armor intact, clip old gauntlet from x >= 62, y >= 52 if outside torso.
  d.rectangle((64+bx,53+by,78+bx,66+by),fill=(0,0,0,0));
  save(im,'V09'+name)
base=Image.open(art/'V09DHeroIdle0.png').convert('RGBA')
for i in range(6):
 im=Image.open(art/('V09DHeroIdle'+str(i%4)+'.png')).convert('RGBA');save(im,'V09HeroAttack'+str(i))
# Dedicated victory and defeat silhouettes (unscaled pause-safe display)
death=base.rotate(82,Image.Resampling.NEAREST,expand=False,center=(54,76));death=Image.fromarray(np.array(death));save(death,'V09HeroDeath');win=base.copy();d=ImageDraw.Draw(win);d.line((49,4,49,12),fill='#ffe49a',width=2);d.line((44,8,54,8),fill='#ffe49a',width=2);save(win,'V09HeroVictory')
# Pivot sprites: center == exact grip, weapon direction = +X. Original 80x100 weapon art preserved and rotated around known hand pixel.
weapons=['Sword','Staff','Bow','Spear','Saber','Axe'];grips={'Sword':(40,83),'Staff':(40,65),'Bow':(53,49),'Spear':(39,65),'Saber':(23,79),'Axe':(40,77)}
for n in weapons:
 im=Image.open(art/('V07Held'+n+'.png')).convert('RGBA');canvas=Image.new('RGBA',(192,192));gx,gy=grips[n];canvas.alpha_composite(im,(96-gx,96-gy));
 if n!='Bow':canvas=canvas.rotate(-90 if n!='Saber' else -55,Image.Resampling.NEAREST,center=(96,96))
 save(canvas,'V09Grip'+n)
hand=Image.new('RGBA',(24,24));d=ImageDraw.Draw(hand);poly(d,[(4,5),(16,3),(21,8),(21,16),(15,21),(5,19),(2,12)],'#4d718e','#142638',2);poly(d,[(4,7),(12,5),(17,7),(16,13),(5,14)],'#c7dce9');d.line((7,8,7,13),fill='#f5fbff',width=2);d.line((11,8,11,13),fill='#829fb9');save(hand,'V09Hand')
arm=Image.new('RGBA',(48,24));d=ImageDraw.Draw(arm);poly(d,[(2,5),(38,3),(46,8),(46,15),(38,21),(2,18)],'#436582','#111c2a',2);poly(d,[(3,6),(36,5),(43,9),(35,13),(4,12)],'#abc7d7');d.line((6,7,35,7),fill='#e4f5fd',width=2);save(arm,'V09Arm')
# Large directional VFX with multi-layer arc, streak, impact spark; color is supplied by runtime.
for n in ['Sword','Spear','Saber','Axe','Flame','Storm','Frost']:
 im=Image.new('RGBA',(256,192));d=ImageDraw.Draw(im);r=random.Random('v9'+n)
 if n in ('Sword','Saber','Axe'):
  for k in range(11):d.arc((7+k*4,5+k*3,248-k*4,187-k*3),-83,83,fill=(235,247,255,min(250,22+k*20)),width=3+k//3)
  d.arc((32,13,228,179),-78,78,fill='white',width=4)
  for j in range(7):
   a=math.radians(-75+j*25);x=128+105*math.cos(a);y=96+80*math.sin(a);d.polygon([(x-14,y-3),(x+10,y),(x-7,y+4)],fill=(255,255,255,160))
 elif n=='Spear':
  for j in range(7):d.polygon([(7,96),(170,72+j*3),(251,96),(170,120-j*3)],fill=(255,255,255,25+j*26))
  d.line((13,96,245,96),fill='white',width=4)
 elif n=='Flame':
  for j in range(11):
   y=25+j*13;x=r.randint(140,242);d.polygon([(9,y),(x-60,y-9),(x,y+4),(x-45,y+10),(48,y+15)],fill=(255,255,255,r.randint(55,190)))
  glow(im,(170,96),74,'#ffffff',.65)
 elif n=='Storm':
  for j in range(5):
   pts=[(5,96)]+[(k*34,r.randint(15,177)) for k in range(1,7)]+[(250,96)];d.line(pts,fill=(255,255,255,80+j*28),width=9-j)
 elif n=='Frost':
  for j in range(18):
   a=j*math.tau/18;cx,cy=128,96;ex=cx+math.cos(a)*r.randint(60,92);ey=cy+math.sin(a)*r.randint(54,82);d.polygon([(cx,cy),(ex-6,ey+6),(ex,ey),(ex+6,ey-6)],fill=(255,255,255,180))
  d.ellipse((27,10,229,182),outline=(255,255,255,220),width=4)
 for j in range(70):
  x=r.randrange(10,250);y=r.randrange(6,186);d.line((x,y,x+r.randrange(1,6),y),fill=(255,255,255,r.randrange(45,170)),width=1)
 save(im,('V09FX'+n) if n in weapons else 'V09'+n)
# Real layered atmosphere: each biome has a different landscape, silhouettes and light sources, not only recolor.
biomes='Crypt Moss Crystal Ember Ice Storm Temple Blood Void Royal'.split(); colors=['#8a9dbd','#4fce9d','#68dffb','#ff8c47','#87dcff','#b68bf8','#55c9bc','#e86e8a','#a894fc','#e8c37b']
for idx,(name,c) in enumerate(zip(biomes,colors)):
 W,H=800,450;r=random.Random(940+idx);night=(8,13,26);a=rgb(c);yy,xx=np.mgrid[0:H,0:W];light=np.maximum(0,1-np.hypot((xx-W*.60)/(W*.75),(yy-H*.25)/(H*.9)));arr=np.zeros((H,W,4),np.uint8)
 for ch in range(3):arr[:,:,ch]=np.clip(night[ch]+a[ch]*(.07+.19*light),0,255).astype('uint8')
 arr[:,:,3]=255;im=Image.fromarray(arr);d=ImageDraw.Draw(im)
 for layer in range(3):
  pts=[(0,H)];step=72-layer*14
  for x in range(-step,W+step,step):
   y=H*.88-r.randint(35,145)-layer*16;pts.extend([(x,y+26),(x+step*.35,y),(x+step*.66,y-12)])
  pts.append((W,H));d.polygon(pts,fill=mix(night,c,.12+layer*.025))
 if name in ('Crypt','Temple','Blood','Royal','Storm'):
  for x in range(-120,W+140,180):
   top=r.randint(28,75);foot=H-32;ww=145;stone=mix(night,c,.25);edge=mix(night,c,.42)
   arch=[(x,foot),(x,top+95),(x+22,top+45),(x+ww//2,top),(x+ww-22,top+45),(x+ww,top+95),(x+ww,foot)]
   d.polygon(arch,fill=stone);d.polygon([(x+16,foot),(x+16,top+100),(x+33,top+56),(x+ww//2,top+17),(x+ww-33,top+56),(x+ww-16,top+100),(x+ww-16,foot)],fill=mix(night,c,.08));d.line(arch[:-1],fill=edge,width=3)
   for y in range(top+98,foot,22):d.line((x,y,x+15,y),fill=night,width=2);d.line((x+ww-15,y,x+ww,y),fill=night,width=2)
   if name in ('Royal','Blood'):d.polygon([(x+53,top+67),(x+95,top+67),(x+95,top+183),(x+74,top+208),(x+53,top+183)],fill=mix(night,c,.45));d.line((x+73,top+75,x+73,top+182),fill=edge,width=2)
   if name=='Storm':d.line([(x+75,top+20),(x+58,top+59),(x+89,top+88),(x+62,top+128)],fill=edge,width=3)
 elif name in ('Crystal','Ice','Ember','Void'):
  for j in range(35):
   x=r.randint(-25,W+25);y=r.randint(H-90,H-15);h=r.randint(40,160);w=r.randint(10,35);tone=mix(night,c,.17+r.random()*.16);d.polygon([(x-w,y),(x-w,y-h+24),(x,y-h),(x+w,y-h+24),(x+w,y)],fill=tone);d.polygon([(x,y-h),(x+w,y-h+24),(x+w,y),(x,y-5)],fill=mix(night,c,.16));d.line((x-w,y-h+24,x,y-h,x+w,y-h+24),fill=mix(night,c,.46),width=2)
  if name=='Ember':
   for j in range(4):
    x=r.randint(40,W-40);d.line([(x,0),(x-14,94),(x+8,185),(x-3,H)],fill=mix(night,c,.43),width=10);glow(im,(x,H-60),110,c,.3)
 else:
  for j in range(15):
   x=r.randrange(W);d.line([(x,0),(x-12,110),(x+18,190),(x-25,290)],fill=mix(night,c,.33),width=r.randint(3,8));
   for k in range(6):
    y=32+k*43;d.ellipse((x-18,y,x+5,y+10),fill=mix(night,c,.34))
 # Deep skylight, foreground rock silhouettes, sparse motes.
 glow(im,(int(W*.65),80),260,c,.25);d=ImageDraw.Draw(im)
 for j in range(160):
  x=r.randrange(W);y=r.randrange(15,H-15);v=r.random();d.rectangle((x,y,x+(1 if v>.9 else 0),y+(1 if v>.9 else 0)),fill=mix(night,c,.26+v*.26))
 save(im,'V09BG'+name)
 # transparent middle-depth scene objects, rendered independently via parallax
 mid=Image.new('RGBA',(800,450));d=ImageDraw.Draw(mid)
 for j in range(12):
  x=r.randrange(800);h=r.randint(50,140);w=r.randint(15,45);y=450;d.polygon([(x-w,y),(x-w//2,y-h+20),(x,y-h),(x+w//2,y-h+18),(x+w,y)],fill=(*mix(night,c,.27),160));d.line((x-w//2,y-h+20,x,y-h,x+w//2,y-h+18),fill=(*mix(night,c,.46),130),width=2)
 save(mid,'V09Mid'+name)
light=Image.new('RGBA',(128,128));glow(light,(64,64),62,'#ffffff',.95);save(light,'V09Light')
# Ambient loop: original generated wind, sparse water drips and soft low resonance.
rate=22050;duration=8;N=rate*duration;t=np.arange(N)/rate;rng=np.random.default_rng(907)
noise=rng.normal(0,1,N);spec=np.fft.rfft(noise);freq=np.fft.rfftfreq(N,1/rate);spec*=1/(1+(freq/180)**2);wind=np.fft.irfft(spec,n=N);wind=wind/(np.max(np.abs(wind))+1e-6);sound=.12*wind+.025*np.sin(2*np.pi*55*t)*(.55+.45*np.sin(2*np.pi*.25*t))
for stamp in [1.2,3.6,6.4]:
 start=int(stamp*rate);n=int(.4*rate);tt=np.arange(n)/rate;sound[start:start+n]+=.06*np.exp(-tt*10)*np.sin(2*np.pi*(690*tt-180*tt**2))
p=audio/'V09Ambient.wav';
with wave.open(str(p),'wb') as f:f.setnchannels(1);f.setsampwidth(2);f.setframerate(rate);f.writeframes((np.clip(sound,-1,1)*32767).astype('<i2').tobytes())
meta(p,audio/'V08Menu.wav')
print('new art assets',len(list(art.glob('V09*.png'))),'ambient loop')
