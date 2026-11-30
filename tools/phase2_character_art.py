"""Layered pixel animation production. Authored joint curves, original armor/cape raster, head from existing V011 asset sheet."""
from pathlib import Path
from PIL import Image, ImageDraw
import math, csv, hashlib, re, uuid, collections
P=Path(__file__).resolve().parents[1]; A=P/'Assets/Resources/Art'; D=P/'docs'; S=P/'Assets/Scripts'
W=['Sword','Staff','Bow','Spear','Saber','Axe']; STATES={'Idle':8,'Run':12,'Dash':8,'Jump':6,'Apex':3,'Fall':6,'Land':6,'Double':6,'Climb':8,'Push':8,'Pull':8,'Lift':6,'Carry':8,'Place':6,'Hurt':6,'Death':10,'Victory':10,'Charge':8,'Cast':8}
meta=(A/'AscHeroIdle0.png.meta').read_text(); rows=[]; anchors=[]
INK='#10142a'; DARK='#262a46'; SH='#4c536e'; MID='#8a97ad'; HI='#d8e7ed'; WHITE='#f9f8ec'; GOLD='#be8745'; GL='#ffdb8a'; BLUE='#2248a8'; CYAN='#6cd8fa'
def save(name,im,kind):
 p=A/(name+'.png');im.save(p,optimize=True);m=p.with_suffix('.png.meta')
 if not m.exists():m.write_text(re.sub(r'(?m)^guid: [a-f0-9]+','guid: '+uuid.uuid5(uuid.NAMESPACE_URL,'BPA/phase2/character/'+name).hex,meta,count=1))
 rows.append([name,str(p.relative_to(P)),*im.size,hashlib.sha256(p.read_bytes()).hexdigest(),kind])
def poly(d,pts,c,edge=INK):
 pts=[(round(x),round(y)) for x,y in pts];d.polygon(pts,fill=c)
 if edge:d.line(pts+[pts[0]],fill=edge,width=1)
def line(d,pts,c,w=1):d.line([(round(x),round(y)) for x,y in pts],fill=c,width=w)
def add(a,b):return (a[0]+b[0],a[1]+b[1])
def mix(a,b,t):return (a[0]+(b[0]-a[0])*t,a[1]+(b[1]-a[1])*t)
def plate(d,a,b,width,back=False):
 dx=b[0]-a[0];dy=b[1]-a[1];l=max(.01,math.hypot(dx,dy));nx=-dy/l;ny=dx/l
 def point(t,w):return (a[0]+dx*t+nx*w,a[1]+dy*t+ny*w)
 poly(d,[point(0,-width*.48),point(.12,-width*.62),point(.80,-width*.55),point(1,-width*.34),point(1,width*.34),point(.76,width*.56),point(.1,width*.56)],SH if back else MID)
 poly(d,[point(.10,-width*.37),point(.78,-width*.42),point(.90,-width*.15),point(.69,width*.10),point(.18,width*.19)],MID if back else HI,None)
 line(d,[point(.16,-width*.38),point(.72,-width*.39)],HI if back else WHITE,1);line(d,[point(.75,-width*.45),point(.78,width*.46)],GOLD,1)
# The existing source sheet is a real alpha sprite atlas, not a poster. Extract only head art; discard stray disconnected pixels.
raw=Image.open(D/'V011_HERO_SPRITESHEET.png').convert('RGBA').crop((40,0,89,36)); px=raw.load(); seen=set(); groups=[]
for y in range(raw.height):
 for x in range(raw.width):
  if (x,y) in seen or px[x,y][3]<45:continue
  stack=[(x,y)];seen.add((x,y));g=[]
  while stack:
   a,b=stack.pop();g.append((a,b))
   for u,v in [(a+1,b),(a-1,b),(a,b+1),(a,b-1)]:
    if 0<=u<raw.width and 0<=v<raw.height and (u,v) not in seen and px[u,v][3]>=45:seen.add((u,v));stack.append((u,v))
  groups.append(g)
keep=set(max(groups,key=len));head=Image.new('RGBA',raw.size)
for x,y in keep:head.putpixel((x,y),px[x,y])
head=head.crop(head.getbbox());head=head.resize((39,34),Image.Resampling.NEAREST)
# Each animation uses independent authored joint coordinates; cape has a separate trajectory and renderer.
def frame(state,i,n,weapon='',mode=''):
 t=i/max(1,n-1); loop=i/n*math.tau; s=math.sin(loop); c=math.cos(loop); peak=math.sin(math.pi*t); hip=[55.,72.]; shoulder=[56.,45.]; lean=0.; foot=[(45,98),(65,98)]; knees=None; arms=False; arm_targets=[]; headtilt=0; capeWind=0.; capeLift=0.
 if state=='Idle':hip[1]+=s*1.3;shoulder[1]+=s*1.5;capeWind=2*s
 elif state=='Run':
  hip[1]-=abs(c)*3;shoulder[0]+=7;shoulder[1]-=abs(c)*3;capeWind=11+3*s;capeLift=8
  foot=[(55+side*17*s,98-max(0,side*c)*13) for side in (-1,1)]
 elif state=='Dash':
  hip[0]-=3;hip[1]+=5;shoulder[0]+=14+3*peak;shoulder[1]+=8;foot=[(34-5*peak,91),(69+5*peak,89)];capeWind=20+5*peak;capeLift=28
 elif state in ('Jump','Apex','Fall','Double'):
  v=peak if state=='Double' else t; shoulder[0]+=3+3*v;shoulder[1]+=(-3+5*v if state=='Fall' else -2);hip[1]+=3*v;capeWind=6+7*v;capeLift=12+8*peak
  if state=='Jump':foot=[(41+5*t,95-10*t),(75-7*t,91-12*t)]
  elif state=='Apex':foot=[(42+2*i,88-i),(69-i,84+i)]
  elif state=='Fall':foot=[(43-3*t,88+10*t),(68+3*t,86+12*t)]
  else:foot=[(38+11*t,94-17*peak),(73-12*t,86-10*peak)];headtilt=8*math.sin(math.tau*t)
 elif state=='Land':hip[1]+=8*(1-t)**2;shoulder[1]+=13*(1-t)**2;shoulder[0]+=8*(1-t);foot=[(38,98),(73,98)];capeLift=11*(1-t)
 elif state=='Climb':
  arms=True;hip[1]+=2*s;shoulder[1]+=2*s;foot=[(44,94+8*s),(66,94-8*s)];arm_targets=[(45,33-9*s),(67,33+9*s)];capeWind=2*c
 elif state in ('Push','Pull'):
  arms=True;shoulder[0]+=9 if state=='Push' else -5;shoulder[1]+=6;hip[0]-=3;foot=[(42-7*s,98-max(0,c)*3),(69+6*s,98-max(0,-c)*3)];arm_targets=[(84,57),(84,65)];capeWind=5+3*s
 elif state in ('Lift','Carry','Place'):
  arms=True;k=1 if state=='Carry' else t if state=='Lift' else 1-t;hip[1]+=6*(1-k);shoulder[1]+=9*(1-k);foot=[(41+3*s,98),(69-3*s,98)];arm_targets=[(42+17*(1-k),32-8*k+34*(1-k)),(72+12*(1-k),32-8*k+30*(1-k))];capeWind=2*s
 elif state=='Charge':hip[1]+=4*t;shoulder[0]-=4*t;shoulder[1]+=5*t;foot=[(39,98),(73,98)];capeWind=3+10*t;capeLift=8*t
 elif state=='Cast':arms=True;shoulder[0]+=4*peak;arm_targets=[(72+13*peak,58-13*peak),(77+7*peak,46-16*peak)];capeWind=8*peak;capeLift=7*peak
 elif state=='Hurt':shoulder[0]-=11*peak;shoulder[1]+=4*peak;hip[0]-=4*peak;foot=[(38-5*peak,98),(70,98)];headtilt=15*peak;capeWind=12*peak
 elif state=='Victory':arms=True;shoulder[1]-=3*peak;arm_targets=[(40,67),(73,21-7*peak)];capeWind=5*peak;capeLift=7*peak
 elif state=='Death':
  # Collapse via articulated hip, shoulder, legs and arms, not a whole-frame rotation.
  k=min(1,t*1.3);hip=[55-10*k,72+17*k];shoulder=[56-34*k,45+42*k];foot=[(45+15*k,98),(65+21*k,98-4*k)];arms=True;arm_targets=[(41-13*k,68+28*k),(70-23*k,62+36*k)];headtilt=80*k;capeWind=-5*k;capeLift=-7*k
 elif state=='Attack':
  weights={'Sword':(9,4,10),'Staff':(3,2,5),'Bow':(-7,2,3),'Spear':(14,3,16),'Saber':(11,5,14),'Axe':(12,9,15)};lx,cy,stride=weights[weapon]; strength={'Attack':1,'Charged':1.22,'Special':1.35}[mode]
  # negative anticipation and positive follow-through: active pose is frame 4.
  drive=[0,-.30,-.70,-.36,1,.80,.40,0][i]; recoil=[0,.25,.55,.6,.1,.5,.3,0][i]
  shoulder[0]+=lx*drive*strength;shoulder[1]+=cy*recoil*strength;hip[0]+=lx*drive*.28;hip[1]+=cy*recoil*.4
  foot=[(42-stride*.28*max(0,drive),98),(65+stride*.55*max(0,drive),98-2*recoil)];capeWind=5+12*abs(drive)*strength;capeLift=6+10*max(0,drive);headtilt=-4*drive
 # clamp to the existing 112 canvas and draw background cape separately
 h=tuple(hip); sh=tuple(shoulder); cimg=Image.new('RGBA',(112,112));d=ImageDraw.Draw(cimg);x,y=sh;hx,hy=h
 a=(x-10,y-7);b=(x-20-capeWind*.26,y+6);c1=(x-27-capeWind*.63,y+26-capeLift*.42);end=(max(2,x-29-capeWind),min(105,hy+24-capeLift));inner=(max(6,hx-17-capeWind*.42),min(105,hy+16-capeLift*.50));r=(hx-5,hy+3)
 poly(d,[a,b,c1,end,inner,r,(x+2,y+7)],'#101b4b');poly(d,[a,b,c1,end,(end[0]+6,end[1]-4),(inner[0]+3,inner[1]-7),(x-5,y+9)],'#244aa7',None);poly(d,[(x-14,y+1),(c1[0]+6,c1[1]-3),(end[0]+8,end[1]-7),(inner[0]+4,inner[1]-10),(x-6,y+13)],'#286cdb',None);line(d,[b,c1,end,inner],GOLD,2);line(d,[(b[0]+2,b[1]),(c1[0]+3,c1[1]),(end[0]+3,end[1]-2)],GL);line(d,[(x-11,y+3),(c1[0]+8,c1[1]+1),(inner[0]-2,inner[1]-5)],'#579df2',1)
 im=Image.new('RGBA',(112,112));d=ImageDraw.Draw(im)
 for j,side in enumerate((-1,1)):
  base=(hx+side*6,hy);ft=foot[j]; knee=mix(base,ft,.51);knee=(knee[0]+(4 if side==1 else -3),knee[1]-1)
  plate(d,base,knee,11,j==0);plate(d,knee,ft,10,j==0);kx,ky=knee;poly(d,[(kx-6,ky-4),(kx+3,ky-6),(kx+6,ky),(kx+2,ky+5),(kx-5,ky+3)],MID if j==0 else HI);line(d,[(kx-3,ky-3),(kx+2,ky-4),(kx+4,ky)],GOLD)
  fx,fy=ft;poly(d,[(fx-6,fy-6),(fx+4,fy-6),(fx+10,fy-1),(fx+10,fy+3),(fx-7,fy+3)],SH);poly(d,[(fx-4,fy-5),(fx+3,fy-5),(fx+8,fy),(fx-4,fy)],HI,None);line(d,[(fx-5,fy+1),(fx+9,fy+1)],GOLD)
 # Neck / cuirass, articulated by shoulder/hip centers, multiple facets and gold rim.
 x,y=sh;hx,hy=h
 poly(d,[(x-13,y-4),(x+10,y-5),(x+16,y+7),(hx+10,hy-7),(hx,hy+1),(hx-12,hy-7),(x-17,y+6)],DARK)
 poly(d,[(x-11,y-2),(x+9,y-3),(x+13,y+6),(hx+7,hy-11),(hx,hy-7),(hx-10,hy-11),(x-13,y+7)],MID)
 poly(d,[(x-11,y),(x+2,y-1),(x+9,y+4),(x+6,y+10),(x-1,y+13),(x-10,y+8)],HI,None);line(d,[(x-9,y+1),(x+1,y),(x+8,y+4)],WHITE,2)
 for k in range(3):
  a=mix((x,y+11),(hx,hy-8),k/3);ax,ay=a;line(d,[(ax-8,ay-2),(ax,ay+3),(ax+7,ay-2)],GOLD if k==0 else SH,2);line(d,[(ax-7,ay-3),(ax,ay+1),(ax+6,ay-3)],GL if k==0 else HI)
 poly(d,[(x-2,y+4),(x+4,y+9),(x-2,y+14),(x-7,y+9)],GOLD);poly(d,[(x-2,y+6),(x+2,y+9),(x-2,y+12),(x-5,y+9)],CYAN,None);d.point((round(x-2),round(y+7)),fill=WHITE)
 poly(d,[(hx-13,hy-10),(hx+12,hy-10),(hx+11,hy-4),(hx-12,hy-4)],'#614338');poly(d,[(hx-4,hy-11),(hx+3,hy-11),(hx+5,hy-5),(hx-4,hy-4)],GOLD);d.rectangle((round(hx-2),round(hy-9),round(hx+1),round(hy-6)),fill=DARK)
 poly(d,[(hx-3,hy-4),(hx+7,hy-5),(hx+6,hy+12),(hx+1,hy+16),(hx-4,hy+11)],BLUE);line(d,[(hx-3,hy-3),(hx-4,hy+11),(hx+1,hy+16),(hx+6,hy+12)],GL)
 # Shoulder pads remain visible, arms omitted in weapon-ready states. Exact anchor is recorded.
 front=(x+10,y+5);back=(x-10,y+5)
 for (px,py),rear in [(back,True),(front,False)]:
  poly(d,[(px-7,py-6),(px+3,py-8),(px+10,py-3),(px+10,py+3),(px+2,py+8),(px-7,py+3)],SH);poly(d,[(px-5,py-5),(px+3,py-6),(px+8,py-2),(px+5,py+3),(px-5,py+1)],MID if rear else HI,None);line(d,[(px-5,py-5),(px+3,py-7),(px+8,py-3)],GL,2);line(d,[(px-4,py-3),(px+3,py-4)],WHITE)
 if arms:
  for j,(a,b) in enumerate(zip((back,front),arm_targets)):
   mid=mix(a,b,.50);mid=(mid[0]+(-4 if j==0 else 4),mid[1]+3);plate(d,a,mid,8,j==0);plate(d,mid,b,7,j==0);bx,by=b;poly(d,[(bx-4,by-4),(bx+3,by-4),(bx+5,by),(bx+2,by+4),(bx-4,by+3)],HI)
 # Head, neck, scarf. Head is a reusable articulated layer; no claim of separately hand-painted frames.
 poly(d,[(x-7,y-10),(x+7,y-10),(x+9,y-3),(x-3,y+1),(x-10,y-3)],'#243f91');line(d,[(x-7,y-8),(x+6,y-5)],'#4b9ae5',2)
 hd=head.rotate(headtilt,Image.Resampling.NEAREST,expand=True) if abs(headtilt)>.5 else head
 im.alpha_composite(hd,(round(x+1-hd.width/2),round(y-8-hd.height)))
 return im,cimg,front,back
for state,n in STATES.items():
 for i in range(n):
  key=state+str(i);body,cape,f,b=frame(state,i,n);save('P2Hero'+key,body,'body');save('P2Cape'+key,cape,'cape');anchors.append((key,*f,*b))
for w in W:
 for mode in ['Attack','Charged','Special']:
  for i in range(8):
   key=w+mode+str(i);body,cape,f,b=frame('Attack',i,8,w,mode);save('P2Hero'+key,body,'body');save('P2Cape'+key,cape,'cape');anchors.append((key,*f,*b))
# distinct upper / lower / hand assets; 32x20 kept, runtime segment dimensions preserved.
for name in ['Upper','Fore','Hand']:
 im=Image.new('RGBA',(32,20));d=ImageDraw.Draw(im)
 if name=='Upper':plate(d,(4,10),(27,10),13);poly(d,[(3,5),(10,2),(16,6),(16,14),(8,18),(3,14)],HI);line(d,[(4,5),(10,3),(15,6)],GL,2)
 elif name=='Fore':plate(d,(3,10),(29,10),11);line(d,[(18,5),(24,5),(25,15),(19,15)],GOLD,2)
 else:
  poly(d,[(8,4),(20,3),(26,7),(26,13),(21,17),(8,15),(4,10)],MID);poly(d,[(9,5),(20,5),(23,8),(21,11),(8,10)],HI,None);line(d,[(13,6),(13,10)],SH);line(d,[(17,6),(17,10)],SH);line(d,[(7,13),(22,13)],GOLD)
 save('P2Rig'+name,im,'rig')
# Weapon material overlay, only recolor blade/crystal surfaces, not grip. Existing alpha geometry retained.
for w in W:
 src=Image.open(A/(('AscGripBow' if w=='Bow' else 'V09Grip'+w)+'.png')).convert('RGBA');pix=src.load()
 for e,col in [('Flame',(255,104,24)),('Frost',(68,208,255)),('Storm',(182,96,255))]:
  im=src.copy();pp=im.load()
  for y in range(src.height):
   for x in range(src.width):
    r,g,b,a=pix[x,y]
    if not a:continue
    # avoid copper/gold and brown handles; only bright silver/colored material in tip region
    zone=(x>111 if w in ('Sword','Saber','Spear','Staff','Axe') else (y<67 or y>126) and x>64)
    metallic=(b>=r*.85 and b>=g*.80 and max(r,g,b)>65) or (w=='Staff' and x>144 and b>r*.7)
    if zone and metallic:
     v=max(r,g,b)/255;f=.35+.65*v;new=tuple(round(min(255,k*f+max(0,v-.78)*260)) for k in col);pp[x,y]=(*new,a)
  save('P2Material'+w+e,im,'material')
# Output anchors in C# source from exact drawing coords. All positions stored in pixel coordinates, converted by Player.
cs='''using UnityEngine;\nusing System.Collections.Generic;\nnamespace BoxPusher {\n public static class Phase2PoseLibrary {\n  private static readonly Dictionary<string,Vector4> Anchors=new() {\n'''
for k,fx,fy,bx,by in anchors:cs+=f'   {{"{k}",new Vector4({fx:.4f}f,{fy:.4f}f,{bx:.4f}f,{by:.4f}f)}},\n'
cs+='''  };\n  public static int Count=>Anchors.Count;\n  public static bool Has(string key)=>Anchors.ContainsKey(key);\n  public static Vector2 Shoulder(string key,float facing,bool support){\n   if(!Anchors.TryGetValue(key,out var p))p=new Vector4(66,50,46,50);\n   return new Vector2(((support?p.z:p.x)-56f)*1.62f/112f*facing,(56f-(support?p.w:p.y))*1.56f/112f);\n  }\n }\n}\n'''
f=S/'Phase2PoseLibrary.cs';f.write_text(cs);f.with_suffix('.cs.meta').write_text('fileFormatVersion: 2\nguid: '+uuid.uuid5(uuid.NAMESPACE_URL,'BPA/phase2/PoseLibrary').hex+'\n')
with (D/'PHASE2_CHARACTER_ASSETS.csv').open('w',newline='') as f:wr=csv.writer(f);wr.writerow(['name','path','width','height','sha256','kind']);wr.writerows(rows)
with (D/'PHASE2_POSE_ANCHORS.csv').open('w',newline='') as f:wr=csv.writer(f);wr.writerow(['pose','front_x','front_y','support_x','support_y']);wr.writerows(anchors)
# contact sheet of actual layers composited at pixel scale
sheet=Image.new('RGB',(920,1080),'#101a30');d=ImageDraw.Draw(sheet);d.text((12,12),'PHASE 2 | HERO + CAPE | runtime asset layers (not gameplay)',fill='white')
sel=[('Idle',[0,2,4,6]),('Run',[0,3,6,9]),('Dash',[0,2,4,6]),('Jump',[0,2,4,5]),('Climb',[0,2,4,6]),('Carry',[0,2,4,6]),('SwordSpecial',[0,2,4,6]),('SpearCharged',[0,2,4,6]),('AxeSpecial',[0,2,4,6])]
for j,(st,idx) in enumerate(sel):
 row=j//2;col=j%2;x=col*460;y=36+row*205;d.text((x+10,y),st,fill='#c8e2ff')
 for z,i in enumerate(idx):
  k=st+str(i);im=Image.alpha_composite(Image.open(A/f'P2Cape{k}.png'),Image.open(A/f'P2Hero{k}.png'));sheet.paste(im,(x+z*112,y+20),im);d.text((x+z*112+42,y+139),str(i),fill='#9badc8')
sheet.save(D/'PHASE2_CHARACTER_PREVIEW.png');print(len(rows),'assets',len(anchors),'poses')
