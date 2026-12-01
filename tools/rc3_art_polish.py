"""RC3 one-time procedural production pass. Run on RC2 art with RC3 code, not twice.
Preserves all edited PNG dimensions and alpha masks; extra vine/rig files get stable GUIDs.
"""
from pathlib import Path
from PIL import Image,ImageDraw
import numpy as np, random, math, uuid,re,hashlib,csv
root=Path(__file__).resolve().parents[1]; art=root/'Assets/Resources/Art'; rows=[]
def open_(n):return Image.open(art/(n+'.png')).convert('RGBA')
def save(n,im,source=None):
 f=art/(n+'.png');old=hashlib.sha256(f.read_bytes()).hexdigest() if f.exists() else ''
 if source:
  m=(art/(source+'.png.meta')).read_text();m=re.sub(r'^guid: \w+', 'guid: '+uuid.uuid5(uuid.NAMESPACE_URL,'BPA/RC3/'+n).hex,m,count=1,flags=re.M);(art/(n+'.png.meta')).write_text(m)
 im.save(f,optimize=True);rows.append([n,old,hashlib.sha256(f.read_bytes()).hexdigest(),*im.size])
def tone(rgb,f):return tuple(max(0,min(255,round(a*f))) for a in rgb)
# Distinct material profiles; use tiling 64x64 cells and modular edge textures.
profiles={
 'Crypt':((61,66,79),(151,140,111),'brick'), 'Moss':((56,77,64),(111,151,67),'stone'), 'Crystal':((43,80,102),(88,183,195),'crystal'),
 'Ember':((83,48,51),(233,109,43),'basalt'), 'Ice':((61,100,130),(159,224,245),'ice'), 'Storm':((58,52,79),(155,126,213),'metal'),
 'Temple':((42,83,87),(95,168,147),'temple'), 'Blood':((75,46,57),(148,78,81),'gothic'), 'Void':((49,43,84),(127,98,196),'void'), 'Royal':((65,58,67),(186,150,79),'royal')}
def tile(b,seed):
 base,accent,style=profiles[b];r=random.Random(seed); im=Image.new('RGBA',(64,64),tone(base,.41)+(255,)); d=ImageDraw.Draw(im)
 # Draw periodic blocks with offset pattern and consistent mortar.
 h=16 if style in ('brick','royal','metal','temple','gothic') else 16
 for row in range(4):
  y=row*h;offset=(row%2)*16 if style not in ('metal','royal') else 0
  for x in range(-32+offset,64,32):
   # use deterministic periodic coordinates (x mod 64)
   rr=random.Random(seed*101+row*71+(x%64)*7); c=tone(base,rr.uniform(.88,1.12)); hi=tone(c,1.29);lo=tone(c,.63)
   if style in ('basalt','stone','crystal','ice','void'):
    pts=[(x+1,y+3),(x+5,y+1),(x+28,y+1),(x+31,y+5),(x+30,y+12),(x+27,y+14),(x+4,y+14),(x+1,y+11)]
   else:pts=[(x+1,y+1),(x+30,y+1),(x+30,y+14),(x+1,y+14)]
   d.polygon(pts,fill=c+(255,));d.line(pts[:3],fill=hi+(255,),width=1);d.line([(x+30,y+5),(x+30,y+13),(x+27,y+14),(x+4,y+14)],fill=lo+(255,))
   # Small texture flecks, not random white noise.
   for j in range(16):
    xx=x+rr.randint(3,28); yy=y+rr.randint(3,12);d.point((xx,yy),fill=tone(c,rr.choice([.85,.92,1.10,1.18]))+(255,))
   if style in ('metal','royal'):
    d.rectangle((x+4,y+4,x+27,y+11),outline=tone(c,.72)+(255,));d.line((x+6,y+5,x+25,y+5),fill=tone(c,1.16)+(255,))
    for xx in (x+3,x+28):d.point((xx,y+3),fill=tone(accent,.78)+(255,));d.point((xx,y+12),fill=tone(accent,.48)+(255,))
    if (row+x//32)%2==0:
     d.line([(x+13,y+7),(x+16,y+4),(x+19,y+7),(x+16,y+10),(x+13,y+7)],fill=tone(accent,.66)+(255,))
   elif style in ('crystal','ice','void','basalt'):
    if rr.random()<.68:
     xx=x+rr.randint(7,23);yy=y+rr.randint(4,6);pts=[(xx,yy),(xx+3,yy+3),(xx+1,yy+5),(xx+6,yy+8)];d.line(pts,fill=tone(c,.48)+(255,));d.line([(a,b+1) for a,b in pts[:3]],fill=tone(accent,.42 if style!='ice' else .66)+(255,))
    if style in ('crystal','ice','void') and (row+x//32)%2==0:
     xx=x+24;yy=y+9;d.polygon([(xx-2,yy),(xx,yy-4),(xx+2,yy-1),(xx,yy+2)],fill=tone(accent,.76)+(255,));d.point((xx,yy-3),fill=tone(accent,1.08)+(255,))
   elif style=='stone':
    for j in range(8):
     xx=x+rr.randint(2,29);yy=y+rr.randint(1,4);d.line((xx,yy,xx+rr.choice([1,2]),yy),fill=tone(accent,rr.uniform(.38,.78))+(255,))
   elif style in ('temple','gothic'):
    if row%2==0:d.line((x+5,y+5,x+25,y+5),fill=tone(accent,.52)+(255,));d.line((x+5,y+6,x+25,y+6),fill=tone(c,.62)+(255,))
    if style=='temple':
     for j in range(4):xx=x+rr.randint(3,28);d.point((xx,y+rr.randint(10,13)),fill=tone(accent,.48)+(255,))
   else:
    if rr.random()<.7:d.line([(x+9,y+3),(x+11,y+7),(x+10,y+10),(x+14,y+12)],fill=tone(c,.66)+(255,))
 return im
def edge(b,seed):
 base,accent,style=profiles[b];r=random.Random(seed+93);im=Image.new('RGBA',(64,12));d=ImageDraw.Draw(im)
 for x in range(64):
  v=r.choice([0,0,1,1,2]);bot=9+r.choice([0,1,1,2]);d.line((x,v,x,bot),fill=tone(base,1.13)+(255,));d.point((x,v),fill=tone(accent,.85)+(255,));d.point((x,bot),fill=tone(base,.48)+(255,));
  if style in ('stone','temple','crystal','ice','basalt') and x%7 in (2,3):d.line((x,v+1,x,min(bot,v+4+r.randrange(3))),fill=tone(accent,.62)+(255,))
  elif x%16==0:d.line((x,2,x,9),fill=tone(base,.52)+(255,))
 return im
for i,b in enumerate(profiles):
 # Primary tile and surface are replacements (same GUID and dimensions). One alternate per biome.
 n='P16Tile'+b;save(n,tile(b,100+i*13));save('RC3Tile'+b+'B',tile(b,300+i*13),n)
 # edge is a replacement preserving existing transparency envelope to avoid expanding silhouettes
 n='P16Edge'+b;old=open_(n);new=edge(b,400+i);new.putalpha(old.getchannel('A'));save(n,new)
# Outfit trim: differentiate visual materials with etched flame, crystalline facets, circuit stitching.
# Work on existing poses in place; preserve pixels outside existing alpha and gold/skin/hair.
for idx in (1,2,3):
 accent=[None,(247,183,93),(186,247,251),(243,205,125)][idx]
 for f in sorted(art.glob(f'R1O{idx}*.png')):
  n=f.stem
  if not any(k in n for k in ('Hero','Cape','MenuBody')):continue
  im=open_(n); arr=np.array(im);rgb=arr[:,:,:3].astype(int);r,g,b=rgb.transpose(2,0,1); y,x=np.indices(r.shape);a=arr[:,:,3]
  if idx==1:mask=(r>g*1.65)&(g>b*1.4)&(r>67)&(r<230)
  elif idx==2:mask=(b>r*1.65)&(g>r*1.65)&(b>=g)&(g>65)&(b<246)
  else:mask=(b>g*1.65)&(r>g*1.6)&(b>75)&(b<245)
  mask&=a>220
  if 'Cape' in n:
   # Thin inset embroidered trim following opaque cape shape; does not alter outline.
   opaque=a>220;inner=opaque&np.roll(opaque,1,axis=1)&np.roll(opaque,-1,axis=1)&np.roll(opaque,1,axis=0)&np.roll(opaque,-1,axis=0)
   border=inner&(~np.roll(inner,2,axis=1)|~np.roll(inner,-2,axis=1))&mask
   motif=border&((y%5!=0) if idx==1 else (y%4<2) if idx==2 else ((x+y)%5<3))
  else:
   motif=mask&(((x+y)%11==0)&(y%4!=0) if idx==1 else ((x-y)%9==0)&(y%5<3) if idx==2 else (x%7==0)&(y%7<3))
  arr[:,:,:3][motif]=np.round(rgb[motif]*.42+np.array(accent)*.58).astype('uint8');save(n,Image.fromarray(arr))
 # Match independent arms and hands with each outfit's armor material; keep metallic trim.
 for part in ('Upper','Fore','Hand'):
  src='P2Rig'+part; im=open_(src);ar=np.array(im);rgb=ar[:,:,:3].astype(float);r,g,b=rgb.transpose(2,0,1);mask=(b>=g)&(g>=r)&(b-r<70)&(r>50)&(ar[:,:,3]>0)
  col=np.array([(0,0,0),(1.12,.52,.28),(.54,1.10,1.23),(1.0,.58,1.23)][idx]); ar[:,:,:3][mask]=np.clip(rgb[mask]*col,0,255).astype('uint8');save(f'RC3Rig{idx}{part}',Image.fromarray(ar),src)
# Weapon metal: preserve all anchors/alpha; apply restrained luminance curve for contrast.
for f in sorted(art.glob('P16Material*.png')):
 im=open_(f.stem);a=np.array(im);rgb=a[:,:,:3].astype(float);l=rgb.mean(axis=2);fac=np.where(l>145,1.04,np.where(l>30,.94,1.0));a[:,:,:3]=np.clip(rgb*fac[:,:,None],0,255).astype('uint8');save(f.stem,Image.fromarray(a))
# Vine animation: move leaves sideways by 1px with fixed central core and seam rows.
base=open_('RC2Vine');a=np.array(base);h,w=a.shape[:2]
for i in range(8):
 out=a.copy()
 for y in range(2,h-2):
  shift=round(math.sin(i*math.tau/8+y*.24)*1.4)
  for x in range(w):
   if 8<=x<=15:continue
   xx=x-shift
   if (0<=xx<8 if x<8 else 16<=xx<w):out[y,x]=a[y,xx]
   else:out[y,x]=0
 save('RC3Vine'+str(i),Image.fromarray(out),'RC2Vine')
# Current art manifest tracks replacements and additions, not historic hashes.
with (root/'docs/RC3_ART_CHANGES.csv').open('w') as f:
 w=csv.writer(f);w.writerow(['name','old_sha256','sha256','width','height']);w.writerows(rows)
print('Art written:',len(rows),'new:',sum(not x[1] for x in rows))
