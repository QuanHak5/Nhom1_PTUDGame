"""RC4 authored armor geometry on existing 285-pose joint curves. Replaces active assets in place (GUIDs unchanged)."""
from pathlib import Path
from PIL import Image,ImageDraw
import numpy as np, math, re, hashlib, csv
P=Path(__file__).resolve().parents[1]; A=P/'Assets/Resources/Art'; D=P/'docs'
# Reuse pose formulas, not legacy asset outputs. The old generator is source-only.
src=(P/'tools/phase2_character_art.py').read_text()
code=src[src.index("INK='#"):src.index('for state,n in STATES.items():')]
# avoid old save implementation, never execute legacy outputs
code=code[:code.index('def save(')]+code[code.index('def poly('):]
# Replace geometry for shoulder, cuirass, tassets, boots, cape with the per-style drawing functions.
start=code.index(' # Shoulder pads'); end=code.index(' if arms:',start)
code=code[:start]+''' # Shoulder pads stay attached to exact existing arm anchors.
 front=(x+10,y+5);back=(x-10,y+5)
 for (px,py),rear in [(back,True),(front,False)]:
  paul(d,px,py,rear)
 armor_details(d,x,y,hx,hy)
'''+code[end:]
# before neck, add shin geometry on already articulated legs
code=code.replace(' # Neck / cuirass', '  greave(d,kx,ky,fx,fy,j==0)\n # Neck / cuirass')
# independent cape layers with different cut and silhouette
start=code.index(' poly(d,[a,b,c1,end,inner,r,');end=code.index('\n im=Image.new',start)
code=code[:start]+''' cape_shape(d,a,b,c1,end,inner,r,x,y,hx,hy)'''+code[end:]
# keep head crop source and old motion geometry; idle hair separated below
exec(code,globals())
styles=[ # colors are dark, shadow, mid, hi, white, gold, goldhi, cloth, gem
 ('#18283b','#40566e','#829db4','#cbdfe8','#f5faff','#bc8c45','#ffe2a3','#183d86','#7edaff'),
 ('#261c23','#493039','#81544b','#b17d62','#ffe3b3','#c36332','#ffbf68','#71252a','#ffb13c'),
 ('#132c40','#35647d','#6aa3bf','#b4e4f1','#ecffff','#648cae','#b9f9ff','#34718e','#91f4ff'),
 ('#21182f','#4d396e','#8575a4','#c1b0e1','#f8eaff','#c59949','#ffe399','#452966','#dc99ff')]
rows=[]
def save(n,im):
 f=A/(n+'.png'); assert f.exists() and f.with_suffix('.png.meta').exists(),n
 old=hashlib.sha256(f.read_bytes()).hexdigest(); im.save(f,optimize=True);rows.append((n,old,hashlib.sha256(f.read_bytes()).hexdigest()))
def paul(d,x,y,rear):
 # Unique silhouette: heraldic wing, upward horns, ice spear crystals, segmented crescent.
 p=lambda coords:[(x+a,y+b) for a,b in coords]
 if style==0:
  shape=[(-10,-7),(-6,-13),(4,-11),(14,-5),(11,4),(3,10),(-8,5)]
  facets=[(-7,-7),(-3,-10),(9,-5),(7,2),(-1,4)]
 elif style==1:
  shape=[(-15,-7),(-16,-18),(-6,-11),(0,-14),(8,-10),(21,-18),(19,-6),(15,5),(5,13),(-12,7)]
  facets=[(-9,-7),(-3,-10),(6,-7),(11,-4),(6,5),(-3,6)]
 elif style==2:
  shape=[(-15,-6),(-10,-19),(-3,-12),(2,-22),(8,-12),(20,-20),(17,-7),(20,-3),(11,6),(3,12),(-12,5)]
  facets=[(-7,-7),(1,-18),(4,-8),(11,-5),(3,6),(-4,3)]
 else:
  shape=[(-15,-5),(-10,-13),(0,-16),(12,-12),(22,-8),(15,0),(20,5),(13,11),(5,13),(-12,8)]
  facets=[(-9,-5),(-5,-10),(5,-12),(12,-7),(5,-2),(-2,4)]
 poly(d,p(shape),SH);poly(d,p(facets),MID if rear else HI,None);line(d,p(shape[:min(5,len(shape))]),GOLD,2);line(d,p(facets[:4]),GL,1)
 if not rear:
  if style==1:
   poly(d,p([(11,-8),(19,-15),(16,-5),(13,0)]),MID);line(d,p([(12,-6),(18,-13),(15,-4)]),GL,1);line(d,p([(-5,1),(0,-3),(3,1),(7,-5)]),CYAN,2)
  elif style==2:
   poly(d,p([(12,-8),(20,-17),(17,-6),(20,-3),(13,2)]),HI);line(d,p([(20,-17),(15,-4),(13,0)]),WHITE,1);line(d,p([(1,-17),(1,-3),(3,5)]),WHITE,1)
  elif style==3:
   poly(d,p([(12,-9),(20,-7),(15,-1),(19,5),(13,9),(10,3)]),MID);line(d,p([(13,-7),(19,-7),(14,-1),(18,5)]),GL,2);line(d,p([(-6,-4),(2,-6),(0,0),(8,-1),(2,6)]),CYAN,2)
  else:line(d,p([(-6,0),(2,-4),(8,-1),(2,5)]),GL,1)
def armor_details(d,x,y,hx,hy):
 # torso ornament and distinct tassets, anchored to hip; avoid covering hands.
 p=lambda coords:[(x+a,y+b) for a,b in coords]; q=lambda coords:[(hx+a,hy+b) for a,b in coords]
 if style==0:
  poly(d,q([(-13,-6),(-5,-3),(-7,10),(-15,5)]),SH);poly(d,q([(7,-5),(13,-7),(15,6),(6,11)]),MID);line(d,q([(8,-3),(12,1),(11,6)]),GL,2)
  line(d,p([(-9,4),(-3,8),(4,4),(8,1)]),GL,2)
 elif style==1:
  poly(d,q([(-15,-8),(-5,-4),(-9,13),(-17,7),(-14,1)]),SH);poly(d,q([(6,-5),(16,-9),(18,6),(11,14),(6,5)]),MID)
  line(d,p([(-10,3),(-5,10),(0,6),(5,11),(11,3)]),CYAN,2);line(d,q([(12,-5),(10,1),(14,5),(10,10)]),GOLD,2)
 elif style==2:
  poly(d,q([(-14,-7),(-4,-4),(-10,16),(-17,4)]),MID);poly(d,q([(5,-5),(15,-9),(18,3),(10,17),(7,4)]),HI);line(d,q([(14,-5),(11,11)]),WHITE,1)
  poly(d,p([(-7,1),(0,-2),(7,3),(0,16)]),MID);line(d,p([(0,-1),(0,13)]),CYAN,2)
 else:
  for i in range(3):
   poly(d,q([(-15+i,-7+i*4),(-5,-5+i*4),(-8,1+i*4),(-14+i,0+i*4)]),MID)
   poly(d,q([(6,-6+i*4),(15-i,-8+i*4),(15-i,-1+i*4),(7,2+i*4)]),SH);line(d,q([(8,-4+i*4),(13-i,-5+i*4)]),GL)
  line(d,p([(-8,1),(2,0),(-2,8),(7,6),(1,15)]),CYAN,2)
def greave(d,kx,ky,fx,fy,rear):
 if style==0:return
 p=lambda coords:[(kx+a,ky+b) for a,b in coords]
 if style==1:poly(d,p([(-6,-2),(-7,-8),(0,-5),(6,-7),(7,2),(0,7)]),MID)
 elif style==2:poly(d,p([(-7,0),(-3,-10),(4,-5),(7,2),(0,8)]),HI);line(d,p([(-3,-7),(1,5)]),WHITE)
 else:poly(d,p([(-7,-4),(5,-6),(8,0),(4,6),(-6,4)]),SH);line(d,p([(-5,-2),(4,-3),(5,2),(-3,3)]),GL)
def cape_shape(d,a,b,c1,end,inner,r,x,y,hx,hy):
 if style==0: hem=[end,(end[0]+5,end[1]-2),inner]
 elif style==1: hem=[end,(end[0]+4,end[1]-9),(end[0]+8,end[1]+3),(end[0]+12,end[1]-8),inner]
 elif style==2: hem=[(end[0]+3,end[1]-5),(end[0]+6,end[1]+5),(end[0]+13,end[1]-6),inner]
 else: hem=[end,(end[0]+8,end[1]-12),(inner[0]-4,inner[1]+8),inner]
 poly(d,[a,b,c1,*hem,r,(x+2,y+7)],DARK)
 poly(d,[a,b,c1,*hem,(x-5,y+9)],BLUE,None);poly(d,[(x-14,y+1),(c1[0]+6,c1[1]-3),(end[0]+6,end[1]-8),(inner[0]+3,inner[1]-8),(x-6,y+13)],SH,None)
 line(d,[b,c1,*hem],GOLD,2);line(d,[(x-10,y+4),(c1[0]+8,c1[1]+1),(inner[0]-2,inner[1]-5)],GL,1)
 if style:line(d,[(x-14,y+10),(c1[0]+9,c1[1]-2),(c1[0]+5,c1[1]+8),(end[0]+6,end[1]-7)],CYAN,1)
keys=re.findall(r'\{"([^"]+)",new Vector4',(P/'Assets/Scripts/Phase2PoseLibrary.cs').read_text())
meta={k:tuple(map(float,vs)) for k,*vs in re.findall(r'\{"([^"]+)",new Vector4\(([\d.]+)f,([\d.]+)f,([\d.]+)f,([\d.]+)f\)',(P/'Assets/Scripts/Phase2PoseLibrary.cs').read_text())}
for style,palette in enumerate(styles):
 DARK,SH,MID,HI,WHITE,GOLD,GL,BLUE,CYAN=palette;INK='#101522'
 pre='P16' if style==0 else f'R1O{style}'
 for key in keys:
  m=re.fullmatch(r'(Sword|Staff|Bow|Spear|Saber|Axe)(Attack|Charged|Special)(\d+)',key)
  if m: w,mode,i=m.groups(); body,cape,front,back=frame('Attack',int(i),8,w,mode)
  else:
   st,i=re.fullmatch(r'(\D+)(\d+)',key).groups(); n=sum(bool(re.fullmatch(st+r'\d+',k)) for k in keys);body,cape,front,back=frame(st,int(i),n)
  assert max(abs(a-b) for a,b in zip((*front,*back),meta[key]))<.001,key
  if key.startswith('Idle'):
   # same separated hair mask as v0.16, preserve face and animation layers
   arr=np.array(body);yy,xx=np.indices(arr.shape[:2]);r,g,b=arr[:,:,:3].astype(int).transpose(2,0,1);mask=(yy<34)&(b>r+24)&(b>g+5)&(arr[:,:,3]>0)
   # Only head pixels; shoulder horns can reach this band, protect them by copying old head region mask from overlay
   hair=np.zeros((112,112),bool)
   for j in range(12):hair|=np.array(Image.open(A/f'P16Hair{key}_{j}.png'))[:,:,3]>0
   mask &= hair;arr[mask]=0;body=Image.fromarray(arr)
  save(pre+'Hero'+key,body);save(pre+'Cape'+key,cape)
 # segmented arms: armor shape and etched highlights, same existing grip center.
 for part in ('Upper','Fore','Hand'):
  im=Image.new('RGBA',(32,20));d=ImageDraw.Draw(im)
  if part=='Upper':plate(d,(4,10),(27,10),13);poly(d,[(3,5),(9,1),(16,6),(15,14),(8,18),(3,14)],HI);line(d,[(4,5),(9,3),(15,6)],GL,2)
  elif part=='Fore':plate(d,(3,10),(29,10),13 if style==1 else 11);line(d,[(13,5),(21,3 if style==2 else 5),(26,10),(20,15),(14,13)],GL,2);line(d,[(12,9),(21,8)],CYAN,1)
  else:poly(d,[(8,4),(20,3),(26,7),(26,13),(21,17),(8,15),(4,10)],MID);poly(d,[(9,5),(20,5),(23,8),(21,11),(8,10)],HI,None);line(d,[(7,13),(22,13)],GOLD,2)
  save(('P2Rig' if style==0 else f'RC3Rig{style}')+part,im)
 for i in range(8):
  im=Image.open(A/f'{pre}HeroIdle{i}.png').convert('RGBA');sy=50+round(1.5*math.sin(i/8*math.tau));grip=(80,64+sy-50)
  sword=Image.open(A/'P16MaterialSwordArcane.png').convert('RGBA').resize((94,94),Image.Resampling.NEAREST).rotate(68,Image.Resampling.NEAREST,expand=False);im.alpha_composite(sword,(grip[0]-47,grip[1]-47));d=ImageDraw.Draw(im)
  plate(d,(66,sy),(73,sy+9),8);plate(d,(73,sy+9),grip,8);plate(d,(46,sy),(47,sy+15),8,True);d.rectangle((77,sy+12,82,sy+16),fill=GOLD);save(pre+'MenuBodyIdle'+str(i),im)
 im=Image.open(A/f'{pre}CapeIdle0.png').convert('RGBA');im.alpha_composite(Image.open(A/f'{pre}HeroIdle0.png'));im.alpha_composite(Image.open(A/'P16HairIdle0_0.png'));crop=im.crop((18,0,96,76));crop.thumbnail((74,74),Image.Resampling.NEAREST);bg=Image.new('RGBA',(96,96),(13,25,46,255));d=ImageDraw.Draw(bg);d.ellipse((9,9,87,87),fill=(26,45,70,255),outline=GOLD,width=2);bg.alpha_composite(crop,((96-crop.width)//2,10));save('R1Portrait'+str(style),bg)
with (D/'RC4_ARMOR_CHANGES.csv').open('w',newline='') as f:w=csv.writer(f);w.writerow(['name','old_sha256','sha256']);w.writerows(rows)
print('Armor assets replaced:',len(rows))
