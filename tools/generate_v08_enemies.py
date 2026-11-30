from pathlib import Path
from PIL import Image,ImageDraw
import math,uuid,re
root=Path(__file__).resolve().parents[1];art=root/'Assets/Resources/Art'
def rgb(h):return tuple(int(h[i:i+2],16) for i in (1,3,5))
def mix(a,b,t):return tuple(int(x+(y-x)*t) for x,y in zip(rgb(a) if isinstance(a,str) else a,rgb(b) if isinstance(b,str) else b))
def save(im,n):
 p=art/(n+'.png');im.save(p,optimize=True);m=p.with_suffix('.png.meta');
 if not m.exists():m.write_text(re.sub(r'(?m)^guid: \w+','guid: '+uuid.uuid5(uuid.NAMESPACE_URL,'BPA/V08/'+p.name).hex,(art/'DFoeGuardian0.png.meta').read_text(),count=1))
frames=['0','1','2','3','Wind','Hurt','Attack0','Attack1','Attack2']
# All monsters maintain consistent canvas/pivot; bosses have distinct silhouettes, crowns, horns, color, armor.
for name,c,style in [('Fire','#f78144','horn'),('Ice','#75d8ff','crown'),('Storm','#bd8cff','spire'),('Shadow','#ba90df','hood'),('Royal','#ffd178','crown')]:
 for fi,f in enumerate(frames):
  im=Image.new('RGBA',(128,128));d=ImageDraw.Draw(im);ink='#111725';dark=mix(c,'#17202f',.76);mid=mix(c,'#273347',.43);hi=mix(c,'#e7f8ff',.4);white=mix(c,'#ffffff',.75);bob=1 if fi%2 else 0
  def P(ps,col,width=2):
   pts=[(x,y+bob) for x,y in ps];d.polygon(pts,fill=col);d.line(pts+[pts[0]],fill=ink,width=width)
  def L(ps,col,w=2):d.line([(x,y+bob) for x,y in ps],fill=col,width=w)
  # layered cloak and shoulder armor
  P([(39,40),(86,40),(106,75),(117,118),(91,113),(74,123),(49,115),(23,122),(12,117),(26,74)],dark)
  P([(40,47),(54,51),(43,111),(30,115),(36,77)],mid);P([(84,48),(78,62),(88,111),(107,115),(94,76)],mid)
  for x in [34,52,77,94]:L([(x,63),(x-3,86),(x+2,110)],mix(mid,'#0d1728',.5),2)
  # leg plates
  for x,shift in [(45,(-3 if fi%4==0 else 2)),(77,(3 if fi%4==0 else -2))]:
   P([(x-10,82),(x+10,82),(x+9+shift,106),(x+15+shift,115),(x-10+shift,116),(x-10,99)],dark);P([(x-7,85),(x+7,85),(x+7+shift,103),(x-6+shift,107)],mid);L([(x-5,88),(x-4+shift,102)],hi);L([(x-7+shift,111),(x+10+shift,111)],c)
  # chest faceted layers with glowing core
  P([(39,43),(62,36),(86,44),(90,63),(81,87),(47,87),(35,66)],mid)
  P([(43,45),(62,39),(82,46),(85,57),(63,66),(42,57)],hi);P([(44,62),(63,70),(82,62),(78,80),(64,85),(49,80)],dark);L([(46,67),(63,75),(79,67)],mid,3)
  P([(63,50),(74,63),(63,76),(52,63)],c);P([(63,53),(69,63),(63,70),(57,63)],white,1)
  # armor pads, dramatic heavy hands
  for x in [26,91]:
   P([(x-13,42),(x,32),(x+14,42),(x+16,55),(x+5,64),(x-13,58)],mid);P([(x-10,42),(x,35),(x+11,43),(x+5,50),(x-11,50)],hi);L([(x-10,44),(x,37),(x+10,44)],white)
   dx=-5 if x<50 else 5; yy=71 if not f.startswith('Attack') else 61+fi%3*7
   P([(x-9,58),(x+9,58),(x+11+dx,yy+15),(x+2+dx,yy+21),(x-10+dx,yy+16)],dark);P([(x-6+dx,yy+4),(x+8+dx,yy+5),(x+6+dx,yy+15),(x-6+dx,yy+15)],mid);L([(x-5+dx,yy+7),(x+6+dx,yy+7)],hi)
  # head variants
  P([(40,21),(51,12),(77,12),(88,21),(87,38),(77,48),(52,48),(40,36)],dark)
  if style=='horn':
   P([(42,27),(25,17),(14,4),(15,23),(35,38),(46,34)],hi);P([(86,27),(104,17),(116,4),(114,23),(94,38),(82,34)],hi)
  elif style=='hood':
   P([(34,34),(36,15),(63,1),(90,15),(94,36),(83,49),(76,25),(50,25),(43,49)],dark);L([(38,29),(42,15),(63,4),(84,15),(89,29)],c)
  elif style=='spire':
   P([(40,22),(39,4),(51,15),(64,0),(77,15),(89,4),(87,22)],hi)
  else:
   P([(40,23),(34,5),(49,15),(63,0),(77,15),(93,5),(86,23)],mid);L([(39,8),(49,17),(63,4),(77,17),(89,8)],white,2)
  P([(47,24),(57,20),(71,20),(81,24),(81,36),(72,42),(55,42),(47,36)],'#141c2b');L([(49,27),(59,30)],c,3);L([(69,30),(79,27)],c,3);d.point((55,28+bob),fill=white);d.point((74,28+bob),fill=white)
  if f=='Wind':
   for r in [53,58]:d.arc((64-r,64-r,64+r,64+r),15,165,fill=(*rgb(c),190),width=2)
  if f.startswith('Attack'):
   d.line((105,68,123,46,127,18),fill=(*rgb(c),230),width=3);d.line((112,67,122,48),fill=white,width=2)
  save(im,'V08Boss'+name+f)
# Archer: bone mask, leather cowl, distinct emerald bow. Shield: heavy skeleton guard with large tower shield.
for name,c in [('Archer','#76d8a1'),('Shield','#b7c9d6')]:
 for fi,f in enumerate(frames):
  im=Image.new('RGBA',(96,96));d=ImageDraw.Draw(im);ink='#151c28';dark='#29394b';bone='#e5dfc4';sh='#98a5a9';bob=fi%2
  def P(ps,col):
   pts=[(x,y+bob) for x,y in ps];d.polygon(pts,fill=col);d.line(pts+[pts[0]],fill=ink,width=2)
  P([(34,34),(50,31),(64,42),(59,62),(35,62),(27,46)],dark);P([(32,35),(49,34),(59,42),(53,52),(38,50)],mix(c,'#1f3545',.42));
  for x,shift in [(38,-3 if fi%2 else 3),(52,3 if fi%2 else -3)]:P([(x-5,61),(x+5,61),(x+6+shift,82),(x+10+shift,88),(x-6+shift,88)],sh);d.line((x,64,x+shift,82),fill=bone,width=2)
  P([(29,13),(39,6),(56,6),(66,14),(65,31),(55,40),(38,39),(28,29)],dark);P([(35,15),(55,13),(59,25),(55,33),(39,34),(34,25)],bone);d.rectangle((38,20,43,24),fill=ink);d.rectangle((50,20,55,24),fill=ink);d.rectangle((44,26,48,29),fill='#2f3540');d.line((39,30,54,30),fill=ink,width=1)
  P([(57,40),(67,43),(75,52),(69,58),(59,51),(53,46)],sh)
  if name=='Archer':
   d.arc((54,18,88,79),-80,80,fill=c,width=5);d.line((70,19,70,78),fill='#d8f5df',width=1);d.line((55,48,88,48),fill='#d6eee3',width=2);d.polygon([(85,44),(93,48),(85,52)],fill=c)
  else:
   P([(57,31),(78,25),(90,36),(88,65),(75,79),(59,65)],'#526d85');P([(62,34),(77,30),(85,38),(83,62),(75,73),(64,63)],'#7891a5');d.line((75,32,75,70),fill=bone,width=3);d.line((65,47,84,47),fill=bone,width=3)
  if f=='Wind':d.ellipse((20,2,76,58),outline=c,width=2)
  if f=='Hurt':d.line((15,20,82,74),fill='#f8a097',width=2)
  save(im,'DFoe'+name+f)
# Distinct ultimate frames: add short colored arc, no terrain/physics change.
for i,w in enumerate(['Sword','Staff','Bow','Spear','Saber','Axe']):
 c=['#36baff','#a97aff','#52e38f','#68e1df','#ffb451','#ff6b72'][i]
 for f in range(6):
  p=art/f'DHeroP{w}{f}.png';im=Image.open(p).convert('RGBA');layer=Image.new('RGBA',im.size);d=ImageDraw.Draw(layer);rad=33+f*2;d.arc((55-rad,50-rad,55+rad,50+rad),-82+f*12,92+f*9,fill=(*rgb(c),160),width=2)
  if f in [2,3]:d.arc((55-rad-3,50-rad-3,55+rad+3,50+rad+3),-75,85,fill=(*rgb(c),225),width=3)
  im=Image.alpha_composite(layer,im);save(im,p.stem)
print('Generated 45 boss frames, 18 enemy frames, 36 special frame overlays')
