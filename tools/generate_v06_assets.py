from pathlib import Path
from PIL import Image, ImageDraw
import math, random, wave, struct, hashlib,re
root=Path(__file__).resolve().parents[1]; art=root/'Assets/Resources/Art'; audio=root/'Assets/Resources/Audio'
def meta(path,template):
 s=template.read_text(); guid=hashlib.md5(('bpa-v06-'+path.name).encode()).hexdigest(); s=re.sub(r'^guid: [a-f0-9]+', 'guid: '+guid,s,flags=re.M); Path(str(path)+'.meta').write_text(s)
def save(im,name):
 p=art/(name+'.png'); im.save(p);meta(p,art/'DCoin.png.meta')
def icon(name, fn):
 im=Image.new('RGBA',(48,48)); d=ImageDraw.Draw(im);d.rounded_rectangle((1,1,46,46),radius=6,fill='#171d30',outline='#a77b45',width=2);d.rectangle((5,5,42,42),outline='#423e56');fn(d);save(im,'DShop'+name)
def line(d,p,c,w=4):d.line(p,fill=c,width=w)
def poly(d,p,c,outline='#241f2d'):d.polygon(p,fill=c,outline=outline)
def sword(d):
 poly(d,[(12,34),(31,8),(39,5),(37,15),(19,38)],'#e3edf7');line(d,[(17,31),(34,10)],'#84accb',3);line(d,[(9,27),(24,38)],'#efb348',5);line(d,[(16,34),(8,43)],'#aa7047',5)
def staff(d):
 line(d,[(11,41),(30,17)],'#a96c44',6);line(d,[(11,38),(29,16)],'#d8a06b',2);poly(d,[(26,6),(35,4),(42,12),(37,23),(28,23),(23,15)],'#a472f3');poly(d,[(28,8),(35,7),(38,12),(32,18),(27,14)],'#e7d3ff');line(d,[(24,22),(36,28)],'#ecbb62',3)
def bow(d):
 d.arc((8,5,39,43),-90,90,fill='#e1b370',width=5);line(d,[(23,6),(23,42)],'#b2daf0',1);line(d,[(10,25),(40,16)],'#dce8f5',3);poly(d,[(36,13),(43,15),(38,22)],'#7ce6a5')
def spear(d):
 line(d,[(8,43),(33,15)],'#9f693b',5);line(d,[(10,40),(34,14)],'#d5a66a',2);poly(d,[(27,16),(40,4),(37,23),(33,19)],'#c2f5f6')
def saber(d):
 poly(d,[(11,30),(21,24),(33,13),(39,5),(42,17),(34,28),(19,36)],'#e9e6db');line(d,[(10,28),(23,38)],'#ebae54',5);line(d,[(16,33),(9,42)],'#b97b43',5)
def axe(d):
 line(d,[(13,43),(33,11)],'#a4774c',7);poly(d,[(17,8),(34,7),(42,16),(36,28),(24,24),(27,15)],'#cfdae6');line(d,[(18,9),(28,15),(25,24)],'#f3f5fa',3)
def dash(d):
 for y in (12,24,36):poly(d,[(8,y-3),(26,y-3),(26,y-8),(40,y),(26,y+8),(26,y+3),(8,y+3)],'#6fddff')
def jump(d):
 for y in (14,30):poly(d,[(9,y+8),(24,y-6),(39,y+8),(34,y+12),(24,y+2),(14,y+12)],'#75e8a8')
def armor(d):poly(d,[(24,6),(40,12),(37,30),(24,42),(11,30),(8,12)],'#91b1c9');poly(d,[(24,12),(34,16),(31,29),(24,35),(17,29),(14,16)],'#324a6b');line(d,[(24,13),(24,34)],'#d9edf8',3)
def heart(d):poly(d,[(24,40),(7,22),(7,13),(13,8),(21,8),(24,13),(28,8),(36,8),(41,13),(41,22)],'#ed647e');line(d,[(12,15),(12,20),(17,24)],'#ffc1ca',3)
def focus(d):
 d.ellipse((7,7,41,41),outline='#d2a7ff',width=3);d.ellipse((15,15,33,33),outline='#76ceff',width=3);poly(d,[(24,12),(29,24),(24,36),(19,24)],'#fff2b3')
for n,f in [('Sword',sword),('Staff',staff),('Bow',bow),('Spear',spear),('Saber',saber),('Axe',axe),('Dash',dash),('Jump',jump),('Armor',armor),('Heart',heart),('Focus',focus)]:icon(n,f)
for n in ['Ring','Flash']:
 im=Image.new('RGBA',(64,64));d=ImageDraw.Draw(im)
 if n=='Ring':
  d.ellipse((4,4,59,59),outline=(255,255,255,230),width=3);d.ellipse((10,10,53,53),outline=(255,255,255,110),width=2)
  for k in range(12):
   a=k*math.pi/6;x=32+math.cos(a)*27;y=32+math.sin(a)*27;d.rectangle((x-1,y-1,x+1,y+1),fill='white')
 else:
  d.polygon([(32,1),(36,24),(51,13),(42,29),(63,32),(42,36),(51,51),(36,41),(32,63),(28,41),(13,51),(22,36),(1,32),(22,28),(13,13),(28,24)],fill=(255,255,255,230));d.ellipse((22,22,42,42),fill='white')
 save(im,'DV06'+n)
# Short synthetic impact, no borrowed audio.
p=audio/'ImpactPower.wav';rng=random.Random(61);sr=22050
with wave.open(str(p),'wb') as w:
 w.setparams((1,2,sr,0,'NONE','not compressed'))
 for i in range(int(sr*.28)):
  t=i/sr;v=(.58*math.sin(2*math.pi*(150*t-180*t*t))+.30*rng.uniform(-1,1))*math.exp(-t*17);w.writeframesraw(struct.pack('<h',int(max(-1,min(1,v))*26000)))
meta(p,audio/'Hit.wav.meta')
# Distinct projectile silhouettes and impact motifs, white core + translucent white for runtime tint.
for n in ['Arcane','Fire','Thunder','ArrowHit','FrostHit','ArcaneHit','FireHit','ThunderHit','EarthHit']:
 im=Image.new('RGBA',(64,64));d=ImageDraw.Draw(im)
 bright=(255,255,255,255); soft=(255,255,255,115); mid=(255,255,255,195)
 if n=='Arcane':
  d.ellipse((6,6,57,57),fill=soft);d.ellipse((12,12,51,51),outline=bright,width=3);d.ellipse((20,20,43,43),fill=mid);d.ellipse((26,25,37,36),fill=bright)
  for i in range(4):
   a=i*math.pi/2+.6;x=32+22*math.cos(a);y=32+22*math.sin(a);d.rectangle((x-2,y-2,x+2,y+2),fill=bright)
 elif n=='Fire':
  d.polygon([(2,30),(14,20),(11,14),(30,18),(32,8),(45,16),(57,24),(63,32),(55,45),(43,53),(23,44),(7,48),(13,38)],fill=soft)
  d.polygon([(12,32),(33,20),(31,13),(48,23),(57,33),(45,43),(26,42)],fill=mid);d.ellipse((32,23,52,41),fill=bright)
 elif n=='Thunder':
  d.polygon([(2,36),(22,14),(18,30),(42,12),(35,28),(63,21),(44,42),(47,29),(24,50),(29,36),(4,46)],fill=soft)
  d.line([(5,36),(23,21),(21,35),(43,19),(37,34),(59,25)],fill=bright,width=4)
 else:
  for i in range(8):
   a=i*math.pi/4;v=(math.cos(a),math.sin(a));p=(-v[1],v[0]);length=28 if i%2==0 else 23
   if n=='FrostHit':
    d.polygon([(32+v[0]*8+p[0]*3,32+v[1]*8+p[1]*3),(32+v[0]*length,32+v[1]*length),(32+v[0]*8-p[0]*3,32+v[1]*8-p[1]*3)],fill=bright)
   elif n=='ThunderHit':
    d.line([(32,32),(32+v[0]*12+p[0]*6,32+v[1]*12+p[1]*6),(32+v[0]*17-p[0]*3,32+v[1]*17-p[1]*3),(32+v[0]*length,32+v[1]*length)],fill=bright,width=3)
   elif n=='FireHit':
    d.ellipse((32+v[0]*18-6,32+v[1]*18-6,32+v[0]*18+6,32+v[1]*18+6),fill=mid)
    d.line([(32+v[0]*23,32+v[1]*23),(32+v[0]*length,32+v[1]*length)],fill=bright,width=3)
   elif n=='EarthHit':
    d.polygon([(32+v[0]*12+p[0]*5,32+v[1]*12+p[1]*5),(32+v[0]*length,32+v[1]*length),(32+v[0]*17-p[0]*6,32+v[1]*17-p[1]*6)],fill=mid)
   elif n=='ArrowHit':
    d.line([(32+v[0]*7,32+v[1]*7),(32+v[0]*length,32+v[1]*length)],fill=bright,width=2)
   else:
    d.ellipse((32+v[0]*22-3,32+v[1]*22-3,32+v[0]*22+3,32+v[1]*22+3),fill=bright)
  d.ellipse((21,21,43,43),fill=soft);d.ellipse((27,27,37,37),fill=bright)
  if n=='ArcaneHit':d.ellipse((8,8,55,55),outline=mid,width=2)
 save(im,'DV06'+n)
