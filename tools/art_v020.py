from pathlib import Path
from PIL import Image, ImageDraw, ImageEnhance
import random, math, re, uuid, hashlib, csv
P=Path(__file__).resolve().parents[1]; A=P/'Assets/Resources/Art'; D=P/'docs'; rows=[]
def save(name,im,template):
 f=A/(name+'.png');im.save(f);m=(A/(template+'.png.meta')).read_text();m=re.sub(r'(?m)^guid: .*$', 'guid: '+uuid.uuid5(uuid.NAMESPACE_URL,'BPA-v020/'+name).hex,m);Path(str(f)+'.meta').write_text(m);rows.append([name,str(f.relative_to(P)),im.width,im.height,hashlib.sha256(f.read_bytes()).hexdigest()])
# Preserve silhouette and pivot while enhancing the inherited pixel shading. No replacement of collision geometry.
for base in sorted(A.glob('*.png')):
 n=base.stem
 if not (re.fullmatch(r'AscFoe(?:Slime|Skeleton|Bat|Mage|Archer|Shield)(?:[0-3]|Wind|Hurt|Attack[0-2])',n) or re.fullmatch(r'DFoe(?:Slime|Skeleton|Bat|Mage|Archer|Shield)Death[0-3]',n) or re.fullmatch(r'V08Boss(?:Fire|Ice|Shadow|Storm|Royal)(?:[0-3]|Wind|Hurt|Attack[0-2]|Death[0-3])',n) or re.fullmatch(r'DBox(?:Wood|Stone|Flame|Frost|Storm|Wind|Light|Shadow|Magnet)',n)):continue
 im=Image.open(base).convert('RGBA');src=im.load();out=im.copy();px=out.load()
 for y in range(im.height):
  for x in range(im.width):
   r,g,b,a=src[x,y]
   if not a:continue
   lum=(r*3+g*5+b*2)/10; edge= y>0 and src[x,y-1][3]<a//3
   factor=1.0+(lum-100)*.0012+(0.08 if edge and lum>48 else 0)
   px[x,y]=(min(255,int(r*factor+3)),min(255,int(g*factor+3)),min(255,int(b*factor+5)),a)
 save('P20'+n,out,n)
# Seven architecture landmarks. Drawn at 192x176 and nearest-neighbor doubled, distinct geometry and palette.
pal={ 'Ember':((52,28,37),(103,46,39),(245,111,39)), 'Ice':((26,54,75),(53,105,133),(149,226,244)), 'Storm':((35,28,68),(77,59,125),(179,111,255)), 'Temple':((18,63,72),(45,111,112),(95,211,201)), 'Blood':((53,22,42),(95,45,63),(211,74,86)), 'Void':((35,26,64),(74,54,115),(172,101,238)), 'Royal':((45,37,56),(102,81,66),(238,188,82))}
def shade(c,f):return tuple(max(0,min(255,int(v*f))) for v in c)+(255,)
for k,(dark,mid,light) in pal.items():
 rng=random.Random(k+'20'); im=Image.new('RGBA',(192,176));d=ImageDraw.Draw(im)
 def rect(x,y,w,h,c):d.rectangle((x,y,x+w-1,y+h-1),fill=c)
 def masonry(x,y,w,h):
  rect(x,y,w,h,shade(dark,.8))
  for yy in range(y+1,y+h-1,7):
   for xx in range(x+1-(3 if (yy//7)%2 else 0),x+w-1,11):
    l=max(x+1,xx);r=min(x+w-2,xx+9)
    if l>r:continue
    d.rectangle((l,yy,r,min(yy+5,y+h-2)),fill=shade(mid,rng.uniform(.56,1.10)))
    d.line((l,yy,r,yy),fill=shade(mid,1.18))
 def pillar(x,y,w,h):
  masonry(x,y,w,h);rect(x-2,y,w+4,5,shade(mid,1.1));rect(x-4,y+h-8,w+8,8,shade(mid,.9));d.line((x+2,y+6,x+2,y+h-12),fill=shade(mid,1.4),width=2)
 def arch(cx,base,rx,ry):
  for a in range(0,181,10):
   t=math.radians(a);x=cx+rx*math.cos(t);y=base-ry*math.sin(t)
   d.ellipse((x-7,y-6,x+7,y+6),fill=shade(mid,rng.uniform(.72,1.13)),outline=shade(dark,.8));d.line((x-4,y-5,x+3,y-5),fill=shade(mid,1.35))
 def crystal(x,y,h,dx=0):
  q=[(x-6,y),(x-8,y-h*.55),(x+dx,y-h),(x+8,y-h*.55),(x+6,y)];d.polygon(q,fill=shade(light,.62),outline=shade(dark,.8));d.polygon([q[0],q[1],q[2],(x+1,y-2)],fill=shade(light,.93));d.line((x+dx,y-h,x+1,y-2),fill=shade(light,1.25))
 masonry(20,153,152,16)
 if k=='Ember':
  for x in (25,147):pillar(x,24,18,129)
  arch(95,59,61,43);masonry(62,62,68,91)
  d.polygon([(65,152),(71,96),(81,85),(87,40),(104,38),(112,85),(124,101),(128,152)],fill=shade(dark,.7));d.polygon([(81,151),(87,91),(97,65),(102,91),(110,151)],fill=shade(light,.8));d.line((97,66,96,143),fill=shade(light,1.5),width=3)
  for x in (46,132):d.line((x,6,x,110),fill=shade(mid,.8),width=3);[d.ellipse((x-3,y,x+3,y+7),outline=shade(mid,1.25)) for y in range(9,110,8)]
 elif k=='Ice':
  for x,y,h,dx in [(32,153,94,-5),(48,153,61,2),(139,153,103,4),(153,153,70,4),(94,145,115,0),(111,151,74,8),(74,152,80,-6)]:crystal(x,y,h,dx)
  arch(95,75,72,50)
  for x in (17,161):pillar(x,72,12,81)
 elif k=='Storm':
  for x in (27,143):pillar(x,24,22,129)
  for cx,cy,r in [(96,69,39),(96,69,26),(96,69,12)]:
   d.ellipse((cx-r,cy-r,cx+r,cy+r),outline=shade(mid,1.5),width=4);d.ellipse((cx-r+3,cy-r+3,cx+r-3,cy+r-3),outline=shade(light,.65))
  for j in range(12):
   a=j*math.tau/12;d.line((96+math.cos(a)*29,69+math.sin(a)*29,96+math.cos(a)*39,69+math.sin(a)*39),fill=shade(light,1.1),width=2)
  for x in (48,144):d.line((x,75,96,69,x,120),fill=shade(light,.82),width=2)
  masonry(69,111,54,42)
 elif k=='Temple':
  for x,y,h in [(14,30,123),(63,62,91),(116,30,123),(163,57,96)]:pillar(x,y,14,h)
  arch(71,64,50,37);arch(141,74,40,38);masonry(53,135,72,18)
  for x in range(25,172,13):
   yy=154-rng.randint(8,25);d.line((x,154,x-4,yy+5,x+3,yy),fill=shade(light,.65),width=2)
 elif k=='Blood':
  for x in (26,145):pillar(x,27,18,126)
  d.polygon([(50,150),(50,71),(96,14),(142,71),(142,150)],fill=shade(mid,.55));d.polygon([(65,147),(65,75),(96,35),(127,75),(127,147)],fill=shade(dark,.65));d.line((96,34,96,148),fill=shade(light,.7),width=3)
  for x in (53,137):rect(x-3,121,6,15,shade(light,.7));d.polygon([(x-3,122),(x,110),(x+3,122)],fill=shade(light,1.45))
 elif k=='Void':
  for x,y,w,h in [(28,128,36,16),(126,110,39,16),(60,151,73,14),(20,58,32,12),(144,43,29,14)]:masonry(x,y,w,h);d.polygon([(x,y+h),(x+w,y+h),(x+w*.55,y+h+13)],fill=shade(dark,.85))
  for r in (43,35,27):d.ellipse((96-r,76-r,96+r,76+r),outline=shade(light,.5+r/120),width=2)
  for j in range(8):
   a=j*math.tau/8;crystal(int(96+math.cos(a)*39),int(76+math.sin(a)*39),10,int(math.cos(a)*3))
 elif k=='Royal':
  for x in (15,45,132,162):pillar(x,27,12,126)
  arch(96,57,48,44);masonry(70,88,52,65);d.polygon([(73,89),(73,49),(85,62),(96,39),(108,62),(120,49),(120,89)],fill=shade(mid,1.05),outline=shade(light,1.25));rect(79,91,34,32,shade(dark,.6));d.line((96,66,96,117),fill=shade(light,1.2),width=3)
  for x in (31,150):d.polygon([(x,35),(x+12,35),(x+12,88),(x+6,82),(x,88)],fill=shade(light,.55))
 for _ in range(95):
  x=rng.randrange(192);y=rng.randrange(176)
  if im.getpixel((x,y))[3] and rng.random()<.75:d.point((x,y),fill=shade(light,rng.uniform(.45,.8)))
 save('P20Landmark'+k,im.resize((384,352),Image.Resampling.NEAREST),'P16CrystalLandmark0')
# High contrast alert, original non-font pixel shape.
im=Image.new('RGBA',(32,32));d=ImageDraw.Draw(im);d.polygon([(16,1),(30,16),(16,30),(2,16)],fill=(72,24,32,255),outline=(255,240,187,255),width=2);d.rectangle((14,8,17,18),fill=(255,247,218,255));d.rectangle((14,21,17,24),fill=(255,247,218,255));save('P20Warning',im,'P4WarningRing')
# Phase-impact sprites with independent geometry and frame timing, not an enlarged static sprite.
for kind,col in [('Fire',(255,118,44)),('Ice',(109,222,255)),('Shadow',(185,106,233)),('Storm',(205,143,255)),('Royal',(251,204,112))]:
 for frame in range(8):
  im=Image.new('RGBA',(96,96));d=ImageDraw.Draw(im);r=9+frame*4.6
  for j in range(12):
   a=j*math.tau/12+frame*.12;x=48+math.cos(a)*r;y=48+math.sin(a)*r;rad=7 if kind in ('Fire','Ice') else 4
   if kind=='Ice':d.polygon([(x,y-rad*1.6),(x+rad*.7,y),(x,y+rad),(x-rad*.7,y)],fill=col+(220,),outline=(225,250,255,255))
   elif kind=='Storm':d.line((48,48,48+math.cos(a+.3)*r*.5,48+math.sin(a+.3)*r*.5,x,y),fill=col+(200,),width=3);d.point((x,y),fill=(255,255,255,255))
   elif kind=='Fire':d.polygon([(x-rad,y+rad),(x+math.cos(a)*rad*2,y+math.sin(a)*rad*2),(x+rad,y+rad),(x,y)],fill=col+(220,),outline=(255,215,112,255))
   else:d.arc((x-rad*2,y-rad*2,x+rad*2,y+rad*2),frame*25+j*30,frame*25+j*30+145,fill=col+(220,),width=3)
  d.ellipse((48-r,48-r,48+r,48+r),outline=col+(max(40,220-frame*20),),width=2)
  save('P20Phase'+kind+str(frame),im,'P4WarningRing')
with (D/'V020_ASSETS.csv').open('w',newline='') as f:w=csv.writer(f);w.writerow(['name','path','width','height','sha256']);w.writerows(rows)
print('generated',len(rows),'PNG assets')
