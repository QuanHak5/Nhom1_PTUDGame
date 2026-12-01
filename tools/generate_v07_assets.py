from pathlib import Path
from PIL import Image,ImageDraw
import math,random,re,uuid,wave
import numpy as np
root=Path(__file__).resolve().parents[1]; art=root/'Assets/Resources/Art'; audio=root/'Assets/Resources/Audio'
meta=(art/'DHeroIdle0.png.meta').read_text(); ameta=(audio/'Jump.wav.meta').read_text()
def save(im,n):
 p=art/(n+'.png');im.save(p);p.with_suffix('.png.meta').write_text(re.sub(r'guid: [a-f0-9]+','guid: '+uuid.uuid5(uuid.NAMESPACE_URL,'bpa-v07-art/'+n).hex,meta))
def img(w,h):return Image.new('RGBA',(w,h),(0,0,0,0))
# Reuse the original character geometry, strip baked idle sword, keep all animation anchors unchanged.
source=(root/'tools/generate_dungeon_assets.py').read_text();part=source[source.index('ink=(19,22,40,255); hair='):source.index("for n,count in [('Idle',4)")]
part=part[:part.index(' elif not push:')]+' save(im,"V07"+name)\n'
def rect(d,box,c):d.rectangle(tuple(map(int,box)),fill=c)
def poly(d,pts,c):d.polygon([(int(x),int(y)) for x,y in pts],fill=c)
exec(part)
for n,count in [('Idle',4),('Run',8)]:
 for f in range(count):hero('DHero'+n+str(f),f)
for n in ('Jump','Hurt','Fall','Land','Dash'):hero('DHero'+n,0)
# Six hand-held weapon sprites anchored around lower-middle grip. No UI icon framing.
for name in ['Sword','Staff','Bow','Spear','Saber','Axe']:
 im=img(40,48);d=ImageDraw.Draw(im);ink='#11182a';gold='#e3ae56';steel='#d5e5ef';shade='#708ba7';wood='#875a3e';cx=19
 if name=='Bow':
  d.arc((4,3,34,44),-95,95,fill=ink,width=6);d.arc((4,3,34,44),-95,95,fill=gold,width=3);d.line((18,4,13,24,18,43),fill=steel,width=1);d.line((11,24,35,24),fill=wood,width=2);d.polygon([(37,24),(32,20),(32,28)],fill=steel)
 elif name=='Staff':
  d.line((cx,43,cx,9),fill=ink,width=7);d.line((cx,42,cx,9),fill=wood,width=4);d.rectangle((16,13,22,17),fill=gold);d.polygon([(19,0),(26,7),(23,14),(15,14),(12,7)],fill='#a35af5',outline=ink);d.polygon([(19,2),(22,7),(19,11),(16,7)],fill='#e5c8ff')
 elif name=='Spear':
  d.line((cx,46,cx,12),fill=ink,width=5);d.line((cx,46,cx,12),fill=wood,width=3);d.polygon([(19,0),(25,12),(19,16),(13,12)],fill=steel,outline=ink);d.line((19,2,19,13),fill=shade,width=1)
 elif name=='Axe':
  d.line((cx,46,cx,10),fill=ink,width=7);d.line((cx,45,cx,10),fill=wood,width=4);d.polygon([(19,7),(32,3),(37,9),(37,22),(30,26),(19,19)],fill=steel,outline=ink);d.line((32,7,34,19,29,22),fill=shade,width=2);d.rectangle((16,10,22,17),fill=gold)
 else:
  if name=='Sword':d.polygon([(19,0),(24,7),(24,27),(14,27),(14,7)],fill=steel,outline=ink);d.line((19,5,19,25),fill=shade,width=2)
  else:d.polygon([(9,3),(23,0),(30,8),(26,19),(20,28),(12,26),(17,17),(19,8)],fill=steel,outline=ink);d.line((24,6,25,10,19,23),fill=shade,width=2)
  d.rectangle((9,27,28,30),fill=gold,outline=ink);d.rectangle((16,30,21,41),fill=wood,outline=ink);d.rectangle((14,41,23,44),fill=gold,outline=ink)
 save(im,'V07Held'+name)
# New hand-authored wall murals and silhouette motifs, varying by biome, not repeated flat squares.
biomes=['Crypt','Moss','Crystal','Ember','Ice','Storm','Temple','Blood','Void','Royal']; palette=['#9ba9b8','#9ebc79','#89cfee','#f39b60','#a5dcf6','#bea4fa','#72e2bb','#eb809a','#c6a4f9','#edc675']
for ix,(name,col) in enumerate(zip(biomes,palette)):
 im=img(96,112);d=ImageDraw.Draw(im);r=random.Random(ix+71)
 # recessed arch, layered stone frame, etched runes
 d.rounded_rectangle((5,6,90,109),radius=38,fill='#172030',outline=col,width=2);d.rounded_rectangle((11,12,84,103),radius=33,outline='#526074',width=3);d.rounded_rectangle((16,17,79,98),radius=28,outline='#354253',width=2)
 for x in [18,77]:
  for y in range(39,91,12):d.rectangle((x-4,y,x+4,y+1),fill=col)
 cx,cy=48,56
 if name in ['Crystal','Ice']: 
  for x,y,h in [(29,75,34),(48,80,51),(65,74,28)]:d.polygon([(x-7,y),(x-7,y-h+9),(x,y-h),(x+7,y-h+9),(x+7,y)],fill=col,outline='#dbe7ed');d.line((x,y-h+3,x,y-2),fill='#506d9b',width=2)
 elif name in ['Moss','Temple']:
  for a in range(0,360,45):
   x=cx+23*math.cos(math.radians(a));y=cy+23*math.sin(math.radians(a));d.line((cx,cy,x,y),fill=col,width=3);d.ellipse((x-6,y-3,x+6,y+3),fill=col)
 elif name in ['Ember','Blood']:
  d.polygon([(48,25),(57,48),(70,64),(62,85),(34,85),(26,65),(40,48)],fill=col);d.polygon([(48,53),(56,70),(48,81),(40,70)],fill='#fff1b7')
 else:
  d.ellipse((25,33,71,79),outline=col,width=3);d.polygon([(48,25),(69,56),(48,87),(27,56)],outline=col,width=2);d.line((48,32,48,80),fill=col,width=2);d.line((30,56,66,56),fill=col,width=2)
 for j in range(34):
  x=r.randrange(8,88);y=r.randrange(14,102)
  if im.getpixel((x,y))[3] and r.random()<.4:d.point((x,y),fill='#66768a')
 save(im,'V07Mural'+name)
 # Replace background with enhanced original (same GUIDs); subtle dithering, near cave silhouette, glowing crystals and vines.
 p=art/('DBG'+name+'.png');bg=Image.open(p).convert('RGBA');w,h=bg.size;d=ImageDraw.Draw(bg);r=random.Random(700+ix)
 for _ in range(650):
  x=r.randrange(w);y=r.randrange(30,h-12);c=bg.getpixel((x,y));v=r.choice([-6,-3,3,6]);d.point((x,y),fill=tuple(max(0,min(255,c[i]+v)) for i in range(3))+(255,))
 for x in range(14,w,33):
  y=r.randint(145,188);length=r.randint(9,28)
  if name in ['Crystal','Ice','Void','Storm']:
   d.polygon([(x-3,y),(x-3,y-length+4),(x,y-length),(x+4,y-length+5),(x+4,y)],fill=col);d.line((x,y-length+2,x,y-2),fill='#edf8ff')
  elif name in ['Moss','Temple']:
   yy=r.randint(10,36);d.line((x,yy,x+3,yy+length),fill='#4c7955',width=2)
   for k in range(4):d.ellipse((x-4,yy+k*5,x+2,yy+k*5+3),fill='#6c9863')
  elif name in ['Ember','Blood']:
   for k in range(3):d.rectangle((x+k*4,y-k*7,x+k*4+1,y-k*7+1),fill=col)
 bg.save(p)
 # detail old tile faces without changing tiling, collision, or meta
 p=art/('DTile'+name+'.png');tile=Image.open(p).convert('RGBA');d=ImageDraw.Draw(tile)
 for _ in range(50):
  x=r.randrange(1,31);y=r.randrange(1,31);c=tile.getpixel((x,y));v=r.choice([-9,-5,5,10]);d.point((x,y),fill=tuple(max(0,min(255,c[i]+v)) for i in range(3))+(c[3],))
 tile.save(p)
for rune in ['Flame','Frost','Storm']:
 im=img(24,56);d=ImageDraw.Draw(im)
 if rune=='Flame':
  for x in (5,12,19):
   pts=[(x+int(3*math.sin(y*.19+x)),y) for y in range(1,55)];d.line(pts,fill='#466b38',width=4)
   for y in range(5,50,10):d.ellipse((x-5,y,x+3,y+6),fill='#8aac4d',outline='#253e24')
 elif rune=='Frost':
  for y in range(9,56,12):d.polygon([(2,y+9),(3,y-2),(8,y+3),(12,y-9),(17,y+2),(21,y-4),(22,y+9)],fill='#ed633c',outline='#f9b35e');d.polygon([(7,y+8),(12,y-1),(16,y+8)],fill='#ffe6a2')
 else:
  d.rectangle((5,2,18,53),fill='#454567',outline='#b7a3e5',width=2);d.line((12,2,12,53),fill='#8de4ff',width=2)
  for y in range(5,50,9):d.rectangle((2,y,21,y+2),fill='#c99c55')
 save(im,'V07Barrier'+rune)
for i in (1,2):
 im=img(32,32);d=ImageDraw.Draw(im);d.ellipse((1,1,30,30),fill='#242c3c',outline='#e7c97d',width=2);d.rectangle((10,7,13,25),fill='#ffdc93');
 if i==2:d.rectangle((18,7,21,25),fill='#ffdc93')
 save(im,'V07Plate'+('I' if i==1 else 'II'))
# New original SFX, add separate hit impacts per weapon (short layered envelopes).
for i,n in enumerate(['Sword','Staff','Bow','Spear','Saber','Axe']):
 rate=22050;dur=.13+i*.015;t=np.arange(int(rate*dur))/rate;rng=np.random.default_rng(100+i);env=np.minimum(1,t/.004)*np.maximum(0,1-t/dur)**2;f=[570,460,850,700,380,145][i];phase=np.cumsum(f*(1-.70*t/dur))*2*np.pi/rate;y=(np.sin(phase)*.24+np.sin(phase*2.1)*.10+rng.uniform(-1,1,len(t))*.13)*env
 path=audio/('V07Hit'+n+'.wav')
 with wave.open(str(path),'wb') as w:w.setnchannels(1);w.setsampwidth(2);w.setframerate(rate);w.writeframes((np.clip(y,-1,1)*32767).astype('<i2').tobytes())
 path.with_suffix('.wav.meta').write_text(re.sub(r'guid: [a-f0-9]+','guid: '+uuid.uuid5(uuid.NAMESPACE_URL,'bpa-v07-audio/'+n).hex,ameta))
print('Generated independent hero idle/run/jump art, six held weapons, ten murals, three elemental blockers, two plate icons and six original hit sounds.')
