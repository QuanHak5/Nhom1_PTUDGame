"""Original pixel regalia, deterministic authored silhouettes on the existing pose curves.
No third-party sprite extraction. Does not alter anchors, collider or weapon timings."""
from pathlib import Path
from PIL import Image, ImageDraw, ImageColor
import math,re,uuid,hashlib,csv,sys
P=Path(__file__).resolve().parents[1]; A=P/'Assets/Resources/Art'; D=P/'docs'
# Only the motion curves and joint interpolation from the original generator are reused.
src=(P/'tools/phase2_character_art.py').read_text(); code=src[src.index('def add('):src.index('def plate(')] + src[src.index('def frame('):src.index('for state,n in STATES.items():')]
start=code.index(' # clamp to the existing'); code=code[:start]+''' return render(tuple(hip),tuple(shoulder),foot,arms,arm_targets,headtilt,capeWind,capeLift,state,i,n)
'''
exec(code,globals())
# Each material has a dedicated six-step ramp: deep outline to light glint.
STYLES=[dict(name='AURELIAN WARDEN',metal=['#142231','#293f52','#55768b','#92b5c3','#d2e4e8','#f9f6db'],trim=['#563523','#946238','#ce9a4e','#f6d28a','#fff2ba'],cloth=['#101b3b','#172f61','#26569a','#4485c4'],gem=['#125a9e','#4bc8ed','#d7ffff']),dict(name='INFERNAL DRAKE',metal=['#1c1721','#382832','#61414a','#986452','#d39b70','#ffe1a4'],trim=['#512821','#953a23','#e46425','#ffb144','#fff0a7'],cloth=['#261725','#541b2b','#8d2931','#d24932'],gem=['#ce3b18','#ff8226','#fff2ad']),dict(name='GLACIAL ORACLE',metal=['#14283b','#244863','#497e9d','#85c3d9','#cbf0f2','#f2ffff'],trim=['#284c69','#5485ab','#85bacf','#c0eff5','#f5ffff'],cloth=['#172d4c','#305d86','#609fc2','#b8e4eb'],gem=['#268ab4','#86edff','#f0ffff']),dict(name='TEMPEST SHOGUN',metal=['#1b152d','#35274a','#5d4677','#9077aa','#c5add3','#f4e1e4'],trim=['#5c3829','#987046','#c99a4c','#f4cd7f','#fff0c0'],cloth=['#201631','#402452','#733e84','#a66eb3'],gem=['#7c38b7','#d18aff','#ffefff'])]
rows=[]
def pts(p):return [(round(x),round(y)) for x,y in p]
def poly(d,p,c,edge=None):
 p=pts(p);d.polygon(p,fill=c)
 if edge:d.line(p+[p[0]],fill=edge,width=1)
def line(d,p,c,w=1):d.line(pts(p),fill=c,width=w)
def dot(d,x,y,c):d.point((round(x),round(y)),fill=c)
def mat(im,p,ramp,axis=(.35,1),edge=True,band=.22):
 # Sculpted, stepped highlights. Pixel-native, no blurring or antialiasing.
 p=pts(p); x0=max(0,min(x for x,y in p));y0=max(0,min(y for x,y in p));x1=min(im.width-1,max(x for x,y in p));y1=min(im.height-1,max(y for x,y in p));
 if x1<x0 or y1<y0:return
 mask=Image.new('L',(x1-x0+1,y1-y0+1));ImageDraw.Draw(mask).polygon([(x-x0,y-y0) for x,y in p],fill=255)
 col=Image.new('RGBA',mask.size);q=col.load();m=mask.load();w,h=mask.size; colors=[ImageColor.getrgb(c) for c in ramp]
 for yy in range(h):
  for xx in range(w):
   if not m[xx,yy]:continue
   t=(xx/max(1,w-1)*axis[0]+yy/max(1,h-1)*axis[1])/max(.01,abs(axis[0])+abs(axis[1]));
   # Edge and bright ridge, followed by a dark reflected band.
   v=0.22+0.70*math.exp(-((t-band)/.25)**2)+0.22*math.exp(-((t-.84)/.12)**2)
   j=max(0,min(len(colors)-1,int(v*(len(colors)-1)+(.24 if (xx+yy)%2==0 else 0))));q[xx,yy]=(*colors[j],255)
 im.alpha_composite(col,(x0,y0));d=ImageDraw.Draw(im)
 if edge:line(d,p+[p[0]],M[0])
 line(d,p[:min(len(p),3)],ramp[-2])
def translated(x,y,p):return [(x+a,y+b) for a,b in p]
def jewel(d,x,y,r=3):
 p=translated(x,y,[(0,-r),(r,0),(0,r),(-r,0)]);poly(d,p,T[0],M[0]);poly(d,translated(x,y,[(0,-r+1),(r-1,0),(0,r-1),(-r+1,0)]),G[0]);poly(d,translated(x,y,[(0,-r+1),(0,r-1),(-r+1,0)]),G[1]);dot(d,x,y-r+2,G[2])
def metal(im,p,axis=(.35,1)):mat(im,p,M,axis)
def gold(im,p):mat(im,p,T,(.55,1))
def limb(im,a,b,width,rear=False,kind='shin'):
 dx,dy=b[0]-a[0],b[1]-a[1];l=max(.01,math.hypot(dx,dy));nx,ny=-dy/l,dx/l
 def at(t,s):return (a[0]+dx*t+nx*s,b[1]+dy*(t-1)+ny*s)
 w=width/2; d=ImageDraw.Draw(im);p=[at(0,-w*.65),at(.12,-w),at(.78,-w*.85),at(1,-w*.55),at(1,w*.58),at(.78,w),at(.12,w*.92)]
 mat(im,p,M[:-1] if rear else M,(.9,.4));
 # raised fluted ridge / scale bands / fractured ice / lamellar bands
 if style==0:
  metal(im,[at(.12,-w*.55),at(.08,0),at(.22,w*.3),at(.84,w*.2),at(.94,0),at(.76,-w*.48)],(.7,.3));line(d,[at(.22,0),at(.72,0)],M[4]);line(d,[at(.18,-w*.7),at(.82,-w*.52)],T[2])
 elif style==1:
  for k in [.22,.47,.72]:
   metal(im,[at(k-.15,-w*.88),at(k-.19,w*.62),at(k+.11,w*.45),at(k+.21,0),at(k+.1,-w*.7)],(.8,.45));line(d,[at(k+.08,-w*.4),at(k+.2,0),at(k+.08,w*.4)],T[2]);dot(d,*at(k,0),G[1])
 elif style==2:
  metal(im,[at(.04,-w*.65),at(.22,w*.8),at(.69,w*.45),at(.96,-w*.3),at(.4,-w*.45)],(.9,.25));line(d,[at(.16,-w*.2),at(.56,.12),at(.82,-w*.15)],M[5]);line(d,[at(.16,-w*.2),at(.4,w*.55)],G[0])
 else:
  for k in [.22,.48,.74]:
   metal(im,[at(k-.18,-w*.9),at(k-.19,w*.8),at(k+.13,w*.78),at(k+.18,-w*.7)],(.8,.45));line(d,[at(k+.12,-w*.7),at(k+.12,w*.72)],T[3]);dot(d,*at(k-.05,-w*.42),T[4]);dot(d,*at(k-.05,w*.42),T[4])
 line(d,[at(.92,-w*.55),at(.92,w*.52)],T[2]);
def head_art(i,n,state):
 # Four new original head silhouettes, not a palette swap. 39x34 canvas, with safe 112px body bounds.
 im=Image.new('RGBA',(45,38));d=ImageDraw.Draw(im);s=math.sin(i/max(1,n)*math.tau);b=round(s*2) if state in ('Idle','Run') else 0
 if style==0:
  # Open-face winged helm, visible blue hair and expressive face.
  poly(d,[(11,16),(15,11),(30,12),(35,20),(32,25),(35,27),(31,31),(25,33),(15,28)],'#a76b55',M[0]);poly(d,[(20,17),(29,15),(32,21),(30,24),(33,26),(30,29),(25,30),(20,26)],'#f2bd91');poly(d,[(24,17),(30,18),(31,22),(26,22)],'#ffe0ae');line(d,[(27,21),(31,21)],'#19283e',2);dot(d,29,21,'#62d9ff');line(d,[(28,28),(31,27)],'#9d6353')
  poly(d,[(8,13),(4,7+b),(13,9),(17,1+b),(22,7),(30,2),(31,8),(39,8),(35,15),(27,17),(24,13),(17,22),(12,21)],'#122b64',M[0]);poly(d,[(9,12),(9,8+b),(16,11),(18,4+b),(23,9),(30,5),(29,11),(35,10),(28,15),(23,12),(17,19)],'#276eb9');line(d,[(10,9+b),(18,13),(22,8),(26,11),(33,8)],'#6cd4fa');line(d,[(16,17),(19,13),(23,12)],'#a2e8ff')
  metal(im,[(9,19),(14,12),(20,14),(17,22),(20,29),(14,29),(9,25)]);gold(im,[(8,22),(2,14),(12,18),(15,13),(16,23),(12,28)]);line(d,[(6,16),(12,20),(14,17)],T[4]);jewel(d,14,23,2)
 elif style==1:
  # Dragon-visored helmet, backward swept horns and serrated jaw.
  gold(im,[(10,16),(5,11),(1,2+b),(8,7+b),(14,10),(17,16)]);gold(im,[(26,12),(33,8),(40,1+b),(38,11),(31,19)])
  metal(im,[(9,13),(17,7),(29,8),(36,16),(37,24),(33,34),(23,36),(13,30),(8,23)]);metal(im,[(14,13),(23,10),(31,14),(35,20),(28,24),(16,21)]);gold(im,[(15,12),(23,8),(30,13),(26,17),(22,14),(19,17)])
  poly(d,[(13,19),(31,18),(36,21),(30,25),(17,24)],'#210d19',M[0]);line(d,[(18,21),(27,20),(33,21)],G[1],2);line(d,[(24,20),(31,20)],G[2]);metal(im,[(15,25),(23,23),(28,26),(33,24),(30,32),(23,35),(18,31)]);line(d,[(22,26),(22,31)],M[0]);line(d,[(26,27),(25,32)],T[2]);dot(d,29,28,T[3])
 elif style==2:
  # Frost oracle: long hood, crystalline crown, uncovered pale face.
  poly(d,[(7,14),(11,5),(24,2),(36,10),(39,23),(32,32),(26,36),(10,34),(3,27)],C[0],M[0]);mat(im,[(7,14),(13,7),(24,4),(30,8),(22,15),(15,29),(10,31)],C,(.6,1));mat(im,[(24,5),(35,12),(37,25),(32,30),(29,17)],C,(.6,1))
  poly(d,[(18,13),(28,12),(33,19),(31,24),(34,26),(28,32),(21,30),(16,23)],'#7e809e',M[0]);poly(d,[(21,15),(28,14),(31,20),(29,24),(32,26),(27,29),(22,27)],'#dbd9db');line(d,[(25,20),(30,20)],'#244669',2);dot(d,28,20,G[2]);line(d,[(24,27),(29,27)],'#8e8ea6')
  for p in [[(7,14),(5,5),(13,8),(17,16)],[(15,10),(20,0+b),(24,10),(20,16)],[(25,10),(32,3),(36,15),(29,18)]]:metal(im,p);line(d,p[:2],M[5])
  line(d,[(10,18),(13,25),(12,31)],T[3]);jewel(d,21,12,2)
 else:
  # Kabuto with gold crescent crest, asymmetrical mask, articulated neck guards.
  for k in range(3):metal(im,[(7+k,17+k*5),(19,17+k*5),(19,23+k*5),(6+k,24+k*5)]);line(d,[(8+k,22+k*5),(18,22+k*5)],T[3])
  metal(im,[(9,16),(11,9),(20,5),(29,6),(36,13),(37,23),(31,27),(13,25)]);metal(im,[(14,10),(21,7),(29,9),(33,17),(21,17)]);gold(im,[(7,7),(2,1+b),(6,13),(16,17),(23,11),(31,17),(40,9),(44,0+b),(34,6),(29,10),(23,6),(16,11)])
  poly(d,[(17,19),(31,18),(36,22),(31,25),(20,25)],'#140e23',M[0]);line(d,[(21,21),(27,21),(33,20)],G[1],2);dot(d,30,20,G[2]);metal(im,[(17,25),(23,23),(28,26),(35,24),(32,32),(26,35),(18,30)]);gold(im,[(19,25),(23,28),(26,33),(29,27),(33,25),(29,34),(23,35)]);jewel(d,23,12,2)
 return im

def render(h,sh,foot,arms,targets,tilt,wind,lift,state,i,n):
 hx,hy=h;x,y=sh;im=Image.new('RGBA',(112,112));cape=Image.new('RGBA',(112,112));d=ImageDraw.Draw(im);cd=ImageDraw.Draw(cape);p=lambda z:translated(x,y,z);q=lambda z:translated(hx,hy,z)
 # Independently posed textile; silhouette and cut unique, folded light bands and embroidered edges.
 a=(x-11,y-8);b=(x-20-wind*.25,y+6);c=(x-28-wind*.6,y+25-lift*.42);e=(max(2,x-34-wind),min(108,hy+30-lift));r=(max(7,hx-17-wind*.43),min(108,hy+20-lift*.5));end=(hx-5,hy+1)
 if style==0:hem=[e,(e[0]+7,e[1]+1),(r[0]-3,r[1]+4),r]
 elif style==1:hem=[e,(e[0]+4,e[1]-12),(e[0]+9,e[1]+3),(e[0]+14,e[1]-10),(r[0],r[1]+6),r]
 elif style==2:hem=[(e[0]+1,e[1]-5),(e[0]+8,e[1]+3),(r[0]-6,r[1]-9),(r[0]+1,r[1]+10),r]
 else:hem=[e,(e[0]+7,e[1]-7),(r[0]-5,r[1]-15),(r[0]+1,r[1]+9),r]
 poly(cd,[a,b,c,*hem,end,(x+1,y+5)],C[0],M[0]);mat(cape,[a,b,c,*hem,(x-4,y+7)],C,(.8,.3));poly(cd,[(x-10,y-1),(c[0]+5,c[1]-1),(e[0]+3,e[1]-4),(r[0]-2,r[1]-2),(x-7,y+12)],C[1]);line(cd,[b,c,*hem],T[2],2);line(cd,[(b[0]+3,b[1]+3),(c[0]+3,c[1]),(e[0]+3,e[1]-4)],C[3]);line(cd,[(x-8,y+6),(c[0]+13,c[1]+4),(r[0]-2,r[1]-5)],C[2],2)
 if style==2:
  # split ritual coat, translucent ice-blue embroidery down to shin height
  for side in [-1,1]:
   pp=[(hx+side*6,hy-6),(hx+side*15,hy-2),(hx+side*18-wind*.1,min(108,hy+25-lift*.35)),(hx+side*9,min(108,hy+34-lift*.35)),(hx+side*5,hy+10)]
   mat(cape,pp,C,(.7,.6));line(cd,pp[1:4],T[3],2);line(cd,[(hx+side*10,hy+3),(hx+side*12,min(106,hy+22-lift*.35))],C[3])
 # Heraldry stitched onto cloth, in a pose-following position.
 cx,cy=(c[0]+10,c[1]+7);line(cd,[(cx-3,cy),(cx,cy-5),(cx+3,cy),(cx,cy+6),(cx-3,cy)],T[3]);line(cd,[(cx,cy-3),(cx,cy+3)],T[2]);
 # articulated legs with sculpted metal, unique knee shapes and boots.
 for j,side in enumerate((-1,1)):
  base=(hx+side*6,hy);ft=foot[j];k=mix(base,ft,.51);k=(k[0]+(4 if side==1 else -3),k[1]-1);limb(im,base,k,12,j==0,'thigh');limb(im,k,ft,11,j==0)
  kx,ky=k;kp=lambda z:translated(kx,ky,z)
  forms=[[(-6,-5),(0,-8),(6,-4),(7,2),(0,7),(-6,3)],[(-8,-4),(-6,-10),(0,-7),(7,-10),(8,2),(0,8)],[(-7,-3),(-2,-12),(5,-7),(8,2),(0,9),(-5,3)],[(-8,-5),(4,-7),(8,-2),(6,5),(-4,6),(-8,1)]];metal(im,kp(forms[style]));line(d,kp([(-4,-4),(0,-5),(4,-2)]),T[3]);jewel(d,kx,ky,2)
  fx,fy=ft;f=lambda z:translated(fx,fy,z);metal(im,f([(-7,-7),(3,-8),(7,-4),(12,0),(11,4),(-8,4)]));line(d,f([(-6,1),(11,1)]),T[1],2);line(d,f([(0,-5),(4,-4),(9,-1)]),M[4]);dot(d,fx-4,fy-3,T[3])
 # Distinct torso core: articulated breastplate with segmented waist and embossed trim.
 torso=[(x-13,y-5),(x+11,y-6),(x+17,y+8),(hx+11,hy-6),(hx,hy+1),(hx-12,hy-6),(x-17,y+8)]
 metal(im,torso);metal(im,[(x-10,y-2),(x+8,y-3),(x+12,y+5),(x+6,y+13),(x-3,y+16),(x-12,y+9)],(.45,1));
 if style==0:
  gold(im,p([(-10,0),(-6,-2),(0,5),(6,-2),(11,1),(6,10),(0,14),(-6,10)]));metal(im,p([(-8,1),(-5,1),(0,8),(5,1),(8,2),(4,9),(0,11),(-4,8)]));jewel(d,x,y+7,3);line(d,p([(-11,11),(-5,14),(0,16),(6,13),(11,9)]),T[3])
 elif style==1:
  for k in range(3):
   metal(im,p([(-12,k*5-2),(-5,k*5-3),(0,k*5+2),(5,k*5-3),(12,k*5-2),(9,k*5+4),(0,k*5+8),(-9,k*5+4)]));line(d,p([(-8,k*5+1),(0,k*5+6),(8,k*5+1)]),G[0]);
  jewel(d,x,y+8,4);line(d,p([(-10,-1),(-7,3),(-4,0)]),T[3]);line(d,p([(8,1),(4,3)]),T[3])
 elif style==2:
  for z in [[(-12,-1),(-4,-4),(0,3),(-2,13),(-9,10)],[(1,2),(7,-4),(13,2),(7,12),(2,16)]]:metal(im,p(z));line(d,p(z[:3]),M[5]);
  jewel(d,x,y+8,5);line(d,p([(-7,3),(-5,7),(-7,10)]),G[1]);line(d,p([(8,3),(5,8),(8,11)]),G[1])
 else:
  for k in range(4):
   metal(im,p([(-12,k*4-2),(11,k*4-3),(10,k*4+3),(0,k*4+5),(-11,k*4+2)]));line(d,p([(-9,k*4+1),(0,k*4+3),(9,k*4)]),T[2]);dot(d,x-7,y+k*4,T[4]);dot(d,x+7,y+k*4,T[4])
  line(d,p([(2,-1),(-3,7),(4,6),(-1,15)]),G[1],2);dot(d,x+1,y+7,G[2])
 # waist, tassets, tabard. Keep shoulder/hip positions exact.
 gold(im,q([(-13,-10),(12,-10),(11,-4),(-12,-4)]));jewel(d,hx,hy-7,3)
 if style==0:
  for side in [-1,1]:metal(im,q([(side*5,-4),(side*13,-7),(side*16,5),(side*10,13),(side*5,8)]));line(d,q([(side*7,-3),(side*12,0),(side*11,9)]),T[3])
  poly(d,q([(-4,-4),(5,-4),(4,15),(0,19),(-4,15)]),C[2],M[0]);line(d,q([(-3,0),(-3,14),(0,16),(3,14),(3,0)]),T[3]);jewel(d,hx,hy+6,2)
 elif style==1:
  for side in [-1,1]:
   for k in range(2):metal(im,q([(side*5,-6+k*6),(side*15,-9+k*6),(side*19,2+k*6),(side*11,9+k*6),(side*5,4+k*6)]));line(d,q([(side*9,-1+k*6),(side*14,2+k*6),(side*10,6+k*6)]),T[2])
  poly(d,q([(-5,-4),(6,-3),(4,15),(0,10),(-4,19)]),C[2],M[0]);line(d,q([(-3,0),(0,8),(4,3)]),G[1])
 elif style==2:
  for side in [-1,1]:metal(im,q([(side*4,-6),(side*13,-8),(side*18,2),(side*11,18),(side*4,8)]));line(d,q([(side*12,-5),(side*9,7),(side*11,14)]),M[5]);line(d,q([(side*9,7),(side*15,2)]),G[1]);
  poly(d,q([(-4,-3),(5,-3),(6,11),(0,18),(-5,10)]),C[3],M[0]);line(d,q([(0,0),(0,14)]),T[3])
 else:
  for side in [-1,1]:
   for k in range(4):metal(im,q([(side*4,-7+k*4),(side*(15-k),-8+k*4),(side*(17-k),-2+k*4),(side*5,0+k*4)]));line(d,q([(side*6,-1+k*4),(side*(15-k),-3+k*4)]),T[3]);dot(d,hx+side*8,hy-5+k*4,T[4])
  poly(d,q([(-4,-3),(5,-3),(3,16),(-2,20)]),C[2],M[0]);line(d,q([(0,0),(1,13)]),T[3])
 # Sculpted shoulders; rear shoulder first, front shoulder and physical arm anchors unchanged.
 front=(x+10,y+5);back=(x-10,y+5)
 for (px,py),rear in [(back,True),(front,False)]:
  z=lambda c:translated(px,py,c)
  shapes=[[(-12,-5),(-8,-11),(0,-12),(9,-9),(16,-2),(12,5),(4,10),(-10,5)],[(-14,-6),(-16,-18),(-6,-12),(0,-15),(8,-11),(18,-20),(20,-9),(17,3),(7,13),(-12,8)],[(-13,-4),(-13,-17),(-5,-12),(0,-24),(7,-13),(18,-20),(16,-8),(22,-4),(11,8),(2,13),(-12,5)],[(-14,-5),(-10,-13),(0,-17),(13,-13),(22,-7),(15,0),(20,6),(13,12),(4,14),(-13,8)]]
  mat(im,z(shapes[style]),M[:-1] if rear else M,(.65,1))
  if style==0:
   gold(im,z([(-10,-5),(-6,-10),(1,-10),(11,-5),(8,0),(2,5),(-8,1)]));metal(im,z([(-7,-5),(-4,-8),(1,-8),(7,-5),(4,-1),(0,2),(-6,0)]));line(d,z([(-6,-4),(0,-6),(5,-4)]),M[5]);line(d,z([(-7,5),(2,7),(10,3)]),T[3]);jewel(d,px+4,py+1,2)
  elif style==1:
   gold(im,z([(-13,-7),(-15,-17),(-7,-11),(-6,-5)]));gold(im,z([(9,-7),(18,-19),(17,-7),(13,-2)]));
   for k in [0,4,8]:line(d,z([(-8,k-5),(-1,k-7),(7,k-4),(13,k-6)]),T[2],2);line(d,z([(-6,k-4),(-1,k-5),(3,k-3)]),M[4]);
   line(d,z([(-2,-8),(1,-2),(-2,3),(3,7)]),G[1]);
  elif style==2:
   for pp in [[(-11,-6),(-12,-16),(-5,-11),(-3,2)],[(0,-22),(5,-9),(1,5),(-3,-6)],[(8,-7),(18,-18),(15,-5),(20,-3),(8,6)]]:metal(im,z(pp));line(d,z(pp[:2]),M[5]);
   jewel(d,px+1,py+3,3)
  else:
   for k in [0,4,8]:metal(im,z([(-11,k-8),(-4,k-12),(10,k-9),(18,k-5),(10,k-1),(-8,k)]));line(d,z([(-8,k-6),(9,k-5),(15,k-6)]),T[3]);dot(d,px-5,py+k-6,T[4]);dot(d,px+8,py+k-5,T[4]);
   line(d,z([(1,-12),(-2,-7),(5,-8),(1,-2)]),G[1]);
 if arms:
  for j,(a,b) in enumerate(zip((back,front),targets)):
   mid=mix(a,b,.50);mid=(mid[0]+(-4 if j==0 else 4),mid[1]+3);limb(im,a,mid,9,j==0,'arm');limb(im,mid,b,8,j==0,'arm');bx,by=b;metal(im,translated(bx,by,[(-5,-4),(1,-5),(5,-2),(5,2),(1,5),(-5,3)]));line(d,translated(bx,by,[(-2,-2),(2,-2),(3,1)]),T[3])
 # Neck and new head. Use matching pivot of old head, but new helmet/crown silhouette.
 poly(d,p([(-8,-14),(7,-14),(10,-3),(-3,1),(-10,-3)]),C[1],M[0]);line(d,p([(-6,-8),(5,-5)]),C[3],2)
 hd=head_art(i,n,state);hd=hd.rotate(tilt,Image.Resampling.NEAREST,expand=True) if abs(tilt)>.5 else hd
 im.alpha_composite(hd,(round(x+1-hd.width/2),round(y-2-hd.height)))
 return im,cape,front,back

def save(name,im):
 f=A/(name+'.png');m=f.with_suffix('.png.meta');old=hashlib.sha256(f.read_bytes()).hexdigest() if f.exists() else ''
 im.save(f,optimize=True)
 if not m.exists():m.write_text(re.sub(r'(?m)^guid: [a-f0-9]+','guid: '+uuid.uuid5(uuid.NAMESPACE_URL,'BPA/RC5/'+name).hex,(A/'P16HeroIdle0.png.meta').read_text(),count=1))
 rows.append((name,old,hashlib.sha256(f.read_bytes()).hexdigest()))

def fx(i,front):
 # 16 phase-locked loops, no white screen flash; no physics/light dependency.
 im=Image.new('RGBA',(112,112));d=ImageDraw.Draw(im);t=i/16*math.tau
 def col(c,a):return (*ImageColor.getrgb(c),a)
 if not front:
  # Subtle elemental silhouette effects behind the armor, drawn as pixel lines, not full-screen overlays.
  if style==0:
   for j in range(9):
    a=-math.pi*.94+j*math.pi*.095;xx=56+math.cos(a)*27;yy=23+math.sin(a)*17
    if (j+i//2)%4:line(d,[(xx,yy),(xx+math.cos(a)*3,yy+math.sin(a)*3)],col(T[3],100+int(40*(1+math.sin(t+j)))))
  elif style==1:
   for side in [-1,1]:
    for k in range(4):
     bx=56+side*(20+4*k);by=65+2*k;wave=math.sin(t*1.0+k*.9)*3
     pp=[(bx,by),(bx+side*3,by-8),(bx+side*(1+wave),by-15-k),(bx-side*2,by-10),(bx-side*1,by-3)]
     poly(d,pp,col(G[0],85));line(d,pp[1:3],col(G[1],125))
  elif style==2:
   for side in [-1,1]:
    for k in range(3):
     xx=56+side*(20+5*k);yy=63-5*k+math.sin(t+k)*3
     pp=[(xx,yy),(xx+side*(5+k),yy-13-k*3),(xx+side*7,yy-4),(xx+side*2,yy+6)]
     poly(d,pp,col(G[0],100));line(d,pp[:2],col(G[1],160))
  else:
   for side in [-1,1]:
    wave=math.sin(t+side)*4;pp=[(56+side*19,62),(56+side*29,56),(56+side*(25+wave),47),(56+side*40,40)]
    line(d,pp,col(G[0],85),3);line(d,pp,col(G[1],165));dot(d,*pp[2],col(G[2],205))
  if style==0:
   for j in range(9):
    a=t+j*math.tau/9;xx=56+math.cos(a)*34;yy=49+math.sin(a)*42
    if math.sin(a)>-.25:continue
    poly(d,translated(xx,yy,[(0,-3),(1,0),(0,3),(-1,0)]),col(T[3],130));dot(d,xx,yy,col(T[4],220))
  elif style==1:
   for j in range(9):
    f=((i/16+j/9)%1);xx=18+j*5+4*math.sin(t+j);yy=101-f*66
    if abs(xx-56)<14:continue
    poly(d,translated(xx,yy,[(0,-6),(2,-2),(1,1),(-2,3),(-2,-1)]),col(G[0],100));line(d,[(xx,yy),(xx+1,yy-3)],col(G[1],190));dot(d,xx,yy-1,col(G[2],215))
  elif style==2:
   for j in range(8):
    a=t+j*math.tau/8;xx=55+36*math.cos(a);yy=49+41*math.sin(a)
    if math.sin(a)>0:continue
    poly(d,translated(xx,yy,[(0,-5),(3,0),(0,5),(-3,0)]),col(G[0],130));poly(d,translated(xx,yy,[(0,-4),(0,4),(-2,0)]),col(G[1],200));dot(d,xx,yy-2,col(G[2],220))
  else:
   for j in range(3):
    a=t+j*math.tau/3;xx=56+38*math.cos(a);yy=50+35*math.sin(a);sgn=1 if xx>56 else -1
    pp=[(xx,yy),(xx+sgn*4,yy-7),(xx-sgn*2,yy-11),(xx+sgn*5,yy-17)]
    line(d,pp,col(G[0],125),3);line(d,pp,col(G[1],210));dot(d,*pp[1],col(G[2],235))
 else:
  # Small front accents on rim, never obscure face or grip. Independent of weapon element.
  for j in range(5):
   a=t+j*math.tau/5;xx=56+math.cos(a)*35;yy=77+math.sin(a)*18
   if math.sin(a)<0:continue
   if style==0:line(d,[(xx-2,yy),(xx+2,yy)],col(T[3],140));line(d,[(xx,yy-2),(xx,yy+2)],col(T[4],165))
   elif style==1:line(d,[(xx,yy+3),(xx-1,yy),(xx+2,yy-4)],col(G[1],175));dot(d,xx+2,yy-4,col(G[2],205))
   elif style==2:poly(d,translated(xx,yy,[(0,-3),(2,0),(0,3),(-2,0)]),col(G[1],160));dot(d,xx,yy,col(G[2],210))
   else:line(d,[(xx-4,yy+2),(xx,yy-2),(xx+2,yy),(xx+5,yy-4)],col(G[1],180))
 return im

keys=re.findall(r'\{"([^"]+)",new Vector4',(P/'Assets/Scripts/Phase2PoseLibrary.cs').read_text()); anchors={k:tuple(map(float,vs)) for k,*vs in re.findall(r'\{"([^"]+)",new Vector4\(([\d.]+)f,([\d.]+)f,([\d.]+)f,([\d.]+)f\)',(P/'Assets/Scripts/Phase2PoseLibrary.cs').read_text())}
assert len(keys)==285
for style,st in enumerate(STYLES):
 M,T,C,G=(st[k] for k in ['metal','trim','cloth','gem']);pre='P16' if style==0 else f'R1O{style}'
 for key in keys:
  m=re.fullmatch(r'(Sword|Staff|Bow|Spear|Saber|Axe)(Attack|Charged|Special)(\d+)',key)
  if m:w,mode,i=m.groups();body,cape,front,back=frame('Attack',int(i),8,w,mode)
  else:state,i=re.fullmatch(r'(\D+)(\d+)',key).groups();n=sum(bool(re.fullmatch(state+r'\d+',k)) for k in keys);body,cape,front,back=frame(state,int(i),n)
  assert max(abs(a-b) for a,b in zip((*front,*back),anchors[key]))<.001,key
  save(pre+'Hero'+key,body);save(pre+'Cape'+key,cape)
 for part in ['Upper','Fore','Hand']:
  im=Image.new('RGBA',(32,20));d=ImageDraw.Draw(im)
  if part=='Hand':metal(im,[(4,8),(9,3),(22,3),(28,7),(28,13),(22,17),(9,16),(4,12)]);line(d,[(9,7),(24,7)],T[2]);line(d,[(9,11),(24,11)],M[0]);dot(d,22,5,T[4])
  else:limb(im,(4,10),(28,10),14 if part=='Upper' else 12);jewel(d,18,10,2)
  save(('P2Rig' if style==0 else f'RC3Rig{style}')+part,im)
 for i in range(12):
  im=Image.new('RGBA',(64,32));d=ImageDraw.Draw(im);s=math.sin(i/12*math.tau);tip=14+round(s*5)
  p=[(60,7),(43,9),(27,9+round(s*3)),(7,tip),(3,tip+6),(24,18+round(s*3)),(42,16),(60,12)];mat(im,p,C,(.2,1));line(d,p[:5],T[3]);line(d,[(56,11),(39,13),(25,14+round(s*3)),(8,tip+2)],C[3]);save(pre+'Scarf'+str(i),im)
 for i in range(8):
  im=Image.open(A/f'{pre}HeroIdle{i}.png').convert('RGBA');sy=50+round(1.5*math.sin(i/8*math.tau));grip=(80,64+sy-50);el=['Arcane','Flame','Frost','Storm'][style]
  sw=Image.open(A/f'P16MaterialSword{el}.png').convert('RGBA').resize((94,94),Image.Resampling.NEAREST).rotate(68,Image.Resampling.NEAREST,expand=False);im.alpha_composite(sw,(grip[0]-47,grip[1]-47));limb(im,(66,sy),(73,sy+9),9);limb(im,(73,sy+9),grip,8);limb(im,(46,sy),(47,sy+15),9,True);d=ImageDraw.Draw(im);metal(im,translated(grip[0],grip[1],[(-4,-3),(3,-4),(5,0),(2,4),(-4,3)]));save(pre+'MenuBodyIdle'+str(i),im)
 im=Image.open(A/f'{pre}CapeIdle0.png').convert('RGBA');im.alpha_composite(Image.open(A/f'{pre}HeroIdle0.png'));crop=im.crop((12,0,101,79));crop.thumbnail((83,83),Image.Resampling.NEAREST);bg=Image.new('RGBA',(96,96),(13,24,37,255));d=ImageDraw.Draw(bg);d.ellipse((5,5,91,91),fill=(25,40,57,255),outline=T[2],width=2);bg.alpha_composite(crop,((96-crop.width)//2,6));save('R1Portrait'+str(style),bg)
 for i in range(16):
  save(f'RC5Regalia{style}Back{i}',fx(i,False));save(f'RC5Regalia{style}Front{i}',fx(i,True))
 print(st['name'], '285 poses + 32 VFX frames',flush=True)
with (D/'RC5_ART_CHANGES.csv').open('w',newline='') as f:w=csv.writer(f);w.writerow(['name','old_sha256','sha256']);w.writerows(rows)
print('Updated/generated',len(rows),'PNG')
