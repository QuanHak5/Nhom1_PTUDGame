from pathlib import Path
from PIL import Image, ImageDraw, ImageFont, ImageFilter
import numpy as np, random, math, uuid, re, shutil, csv
from scipy.ndimage import binary_propagation, label
ROOT=Path(__file__).resolve().parents[1]; A=ROOT/'Assets/Resources/Art'; D=ROOT/'docs'; source=D/'V012_ITEM_SOURCE.png'; entries=[]
if not source.exists(): shutil.copy('/mnt/data/a_clean_high_detail_pixel_art_sprite_sheet_on_a_s.png',source)
def save(im,name,method,template='DBoxWood'):
 p=A/(name+'.png'); p.parent.mkdir(exist_ok=True); im=im.convert('RGBA'); im.save(p,optimize=True)
 m=Path(str(p)+'.meta')
 if not m.exists(): m.write_text(re.sub(r'(?m)^guid: \w+','guid: '+uuid.uuid5(uuid.NAMESPACE_URL,'BPA/v012art/'+name).hex,(A/(template+'.png.meta')).read_text(),count=1))
 entries.append((name,str(p.relative_to(ROOT)),im.width,im.height,method))
def cut(im):
 a=np.array(im.convert('RGB')).astype('int16'); r,g,b=a[:,:,0],a[:,:,1],a[:,:,2]; candidate=(r>150)&(b>140)&(g<115)&(r-g>80)&(b-g>75)
 edge=np.zeros(candidate.shape,bool); edge[0]=candidate[0];edge[-1]=candidate[-1];edge[:,0]=candidate[:,0];edge[:,-1]=candidate[:,-1];bg=binary_propagation(edge,mask=candidate) | ((r>225)&(b>210)&(g<65)&(r-g>170)&(b-g>155))
 # select non-background component, retaining detached connected details near main object
 lab,nn=label(~bg); sizes=np.bincount(lab.ravel());sizes[0]=0
 if nn: bg |= (lab!=0)&(sizes[lab]<max(20,sizes.max()*.0015))
 al=np.where(bg,0,255).astype('uint8'); out=np.dstack([a.astype('uint8'),al]);out[bg]=0
 o=Image.fromarray(out);return o.crop(o.getbbox())
def fit(im,size,pad=3):
 w,h=size; s=min((w-2*pad)/im.width,(h-2*pad)/im.height); o=im.resize((max(1,round(im.width*s)),max(1,round(im.height*s))),Image.Resampling.LANCZOS); canvas=Image.new('RGBA',size);canvas.alpha_composite(o,((w-o.width)//2,(h-o.height)//2));return canvas
im=Image.open(source);names=['Sword','Bow','Staff','Spear','Axe','Saber','Wood','Stone','Flame','Frost','Storm','Wind','Light','Shadow','Magnet','Chest']
items={}
for i,n in enumerate(names):
 c=i%4;r=i//4;items[n]=cut(im.crop((round(c*im.width/4),round(r*im.height/4),round((c+1)*im.width/4),round((r+1)*im.height/4))))
for n in names[:6]:
 o=items[n]; grip={'Sword':(.17,.50),'Staff':(.33,.48),'Bow':(.77,.50),'Spear':(.31,.40),'Axe':(.31,.48),'Saber':(.25,.50)}[n]
 # Canvas center is grip. Maintain weapon's original proportions, pixel distances calibrated to 2.42 world-unit canvas.
 scale=min(118/o.width,118/o.height,91/(o.width*(1-grip[0])+1),91/(o.height*max(grip[1],1-grip[1])+1))
 w,h=round(o.width*scale),round(o.height*scale); rot=o.resize((w,h),Image.Resampling.LANCZOS); canvas=Image.new('RGBA',(192,192));canvas.alpha_composite(rot,(round(96-w*grip[0]),round(96-h*grip[1])));save(canvas,'V09Grip'+n,'ImageGen, keyed, centered at authored grip')
 icon=o if n=='Bow' else o.rotate(45,expand=True,resample=Image.Resampling.BICUBIC)
 save(fit(icon,(96,96),4),'DShop'+n,'ImageGen, keyed, icon');save(fit(icon,(80,100),3),'V07Held'+n,'ImageGen, keyed, reserve slot')
for n in names[6:15]:save(fit(items[n],(72,72),2),'DBox'+n,'ImageGen, keyed, 9 material-specific silhouettes')
save(fit(items['Chest'],(80,72),2),'V11ChestLegend','ImageGen, keyed, chest');
# existing common and rare chest variants retained for rarity. New portrait, derived from existing hero art.
hero=Image.open(A/'V10DHeroIdle0.png').convert('RGBA'); portrait=hero.crop((42,0,91,51));save(fit(portrait,(96,96),4),'V12Portrait','Existing ImageGen hero, portrait crop')
# Elaborate modular environment art. Each biome has distinct architectural motifs, material accents and atmosphere.
B='Crypt Moss Crystal Ember Ice Storm Temple Blood Void Royal'.split(); C=[(108,137,180),(102,175,120),(70,180,240),(245,105,48),(160,221,255),(150,120,238),(67,183,179),(211,75,105),(150,106,242),(230,185,105)]
night=(7,12,24)
def mix(a,b,t):return tuple(round(x+(y-x)*t) for x,y in zip(a,b))
def stone(d,x,y,w,h,base,accent,rng):
 x,y,w,h=map(int,(x,y,w,h));p=[(x+2,y),(x+w-3,y),(x+w-1,y+2),(x+w-1,y+h-3),(x+w-3,y+h-1),(x+2,y+h-1),(x,y+h-3),(x,y+2)];d.polygon(p,fill=base);d.line(p[:3],fill=mix(base,accent,.5),width=1);d.line(p[3:7],fill=mix(base,night,.65),width=2);d.line([p[-1],p[0]],fill=mix(base,accent,.32));
 for _ in range(max(2,w*h//28)):
  xx=rng.randrange(x+2,max(x+3,x+w-2));yy=rng.randrange(y+2,max(y+3,y+h-2));d.point((xx,yy),fill=mix(base,accent,rng.uniform(.02,.25)))
 if w>16 and rng.random()<.45:
  xx=x+rng.randrange(5,w-6);d.line([(xx,y+1),(xx+2,y+4),(xx-1,y+7),(xx+2,y+h-1)],fill=mix(base,night,.7))
def crystal(d,x,y,w,h,c):
 p=[(x-w,y),(x-w,y-h+w),(x,y-h),(x+w,y-h+w),(x+w,y)];d.polygon(p,fill=mix(night,c,.4));d.polygon([p[2],p[3],p[4],(x,y)],fill=mix(night,c,.65));d.line(p[1:4],fill=mix(c,(255,255,255),.45),width=1);d.line([(x,y-h),(x,y-2)],fill=mix(c,(255,255,255),.18));d.point((x+1,y-h+3),fill=(240,255,255))
def arch(d,x,y,w,h,c,base,rng):
 # Segmented stone arch with inset voussoirs; bottom open.
 cx=x+w/2; rad=w/2; top=y+rad; thick=max(4,int(w*.12));bot=y+h
 d.rectangle((x,top,x+thick,bot),fill=base);d.rectangle((x+w-thick,top,x+w,bot),fill=base)
 d.arc((x,y,x+w,y+w),180,360,fill=base,width=thick);d.arc((x,y,x+w,y+w),180,360,fill=mix(base,c,.48),width=2)
 for k in range(1,10):
  a=math.pi+k*math.pi/10;d.line([(cx+rad*math.cos(a),top+rad*math.sin(a)),(cx+(rad-thick)*math.cos(a),top+(rad-thick)*math.sin(a))],fill=night,width=1)
 for yy in range(int(top),int(bot),11):
  stone(d,x,yy,thick+1,min(11,int(bot-yy)+1),mix(base,c,rng.uniform(.0,.12)),c,rng);stone(d,x+w-thick,yy,thick+1,min(11,int(bot-yy)+1),base,c,rng)
def glow(im,x,y,r,c,alpha=.45):
 xx,yy=np.meshgrid(np.arange(im.width),np.arange(im.height));v=np.maximum(0,1-np.hypot(xx-x,yy-y)/r)**2*255*alpha;a=np.zeros((im.height,im.width,4),np.uint8);a[:,:,:3]=c;a[:,:,3]=v.astype(np.uint8);im.alpha_composite(Image.fromarray(a))
for i,(b,c) in enumerate(zip(B,C)):
 rng=random.Random(12040+i); w,h=640,360;yy,xx=np.mgrid[:h,:w];l=np.maximum(0,1-np.hypot((xx-w*.55)/(w*.8),(yy-h*.15)/(h*1.1)));noise=np.random.default_rng(42+i).integers(-2,3,(h,w));a=np.zeros((h,w,4),np.uint8)
 for k in range(3):a[:,:,k]=np.clip(night[k]+c[k]*(.05+.20*l)+noise,0,255)
 a[:,:,3]=255;bg=Image.fromarray(a);d=ImageDraw.Draw(bg)
 # Complex cavern silhouettes or masonry, receding to dark central space.
 for layer in range(3):
  step=48-layer*8; points=[(-step,h)];
  for x in range(-step,w+step,step):
   y=rng.randint(170-layer*16,300-layer*22);points.extend([(x,y+18),(x+step//2,y),(x+step,y+16)])
  points.append((w,h));d.polygon(points,fill=mix(night,c,.09+layer*.04))
 if b in ('Crypt','Moss','Storm','Temple','Blood','Royal'):
  for y in range(0,h,15):
   for x in range(-28*(y//15%2),w,56):stone(d,x,y,55,14,mix(night,c,.09+rng.random()*.035),mix(night,c,.4),rng)
  for j,x in enumerate(range(-25,w,132)):
   top=rng.randrange(20,85);arch(d,x,top,112,h-top,c,mix(night,c,.24),rng)
   d.rectangle((x+13,top+57,x+100,h),fill=mix(night,c,.045));arch(d,x+13,top+20,88,h-top-20,c,mix(night,c,.12),rng)
   if b in ('Royal','Blood','Storm','Temple'):
    cx=x+56;d.polygon([(cx-11,top+70),(cx,top+55),(cx+11,top+70),(cx+11,top+128),(cx,top+143),(cx-11,top+128)],fill=mix(night,c,.22),outline=mix(night,c,.5));d.line([(cx,top+62),(cx,top+135)],fill=mix(night,c,.75));
   if j%2==0:glow(bg,x+4,top+105,80,(255,150,65),.19);d=ImageDraw.Draw(bg)
 else:
  for j in range(34):
   x=rng.randrange(w);y=rng.randrange(235,365);crystal(d,x,y,rng.randrange(5,22),rng.randrange(25,105),mix(night,c,.55))
  for x in range(0,w,29):
   hh=rng.randrange(14,82);d.polygon([(x,0),(x+15,0),(x+7,hh)],fill=mix(night,c,.18),outline=mix(night,c,.26))
  if b=='Ember':
   for x in (60,315,570):
    pts=[(x,0),(x-8,78),(x+14,168),(x-4,245),(x+12,h)];d.line(pts,fill=(73,23,16),width=24);d.line(pts,fill=(188,59,18),width=9);d.line(pts,fill=(255,173,58),width=2);glow(bg,x,200,90,c,.21);d=ImageDraw.Draw(bg)
  if b=='Void':
   for j in range(14):
    x=rng.randrange(w);y=rng.randrange(30,260);ww=rng.randrange(10,26);d.polygon([(x-ww,y),(x+ww,y),(x+ww//2,y+18),(x,y+27),(x-ww//2,y+18)],fill=mix(night,c,.3),outline=mix(night,c,.47))
 # Ambient particles and colored highlights are far background only.
 for j in range(230):
  x,y=rng.randrange(w),rng.randrange(h);d.point((x,y),fill=mix(night,c,rng.uniform(.15,.5)))
 save(bg,'V10BG'+b,'Hand-authored pixel architecture/atmosphere')
 mid=Image.new('RGBA',(w,h));m=ImageDraw.Draw(mid)
 for j,x in enumerate(range(-20,w+20,83)):
  y=rng.randint(235,330)
  if b in ('Crystal','Ice','Void'):crystal(m,x,360,rng.randrange(10,24),rng.randrange(50,115),mix(night,c,.65));
  elif b=='Ember':m.polygon([(x-26,360),(x-15,y),(x+11,y-12),(x+34,360)],fill=mix(night,c,.27),outline=mix(night,c,.43))
  else:
   for k in range(y,360,12):stone(m,x,k,28,12,mix(night,c,.2),c,rng)
   m.rectangle((x-4,y-4,x+32,y+1),fill=mix(night,c,.35))
   if b in ('Moss','Temple'):m.line([(x,y),(x+4,y+25),(x-7,y+48),(x,y+75)],fill=mix(night,c,.5),width=2)
 save(mid,'V10Mid'+b,'Hand-authored transparent midground')
 # Seamless 64px foreground, detailed blockwork with gold/silver rim and biome motifs.
 tile=Image.new('RGBA',(64,64),mix(night,c,.12));t=ImageDraw.Draw(tile)
 for row in range(4):
  for x in range(-16*(row%2),64,32):
   base=mix(night,c,.37+rng.random()*.10);stone(t,x,row*16,31,15,base,c,rng)
   if b=='Moss':t.line([(x+3,row*16+2),(x+10,row*16+2),(x+12,row*16+6)],fill=(77,126,59),width=2)
   elif b=='Ember':t.line([(x+10,row*16+2),(x+13,row*16+7),(x+10,row*16+10)],fill=(173,63,26),width=1)
   elif b in ('Storm','Royal','Temple'):t.point((x+15,row*16+7),fill=mix(c,(255,255,255),.25))
 save(tile,'V10Tile'+b,'Hand-authored modular brick texture')
 edge=Image.new('RGBA',(64,12));e=ImageDraw.Draw(edge);e.rectangle((0,0,63,11),fill=mix(night,c,.25));
 for x in range(0,64,16):stone(e,x,0,15,9,mix(night,c,.62),mix(c,(255,235,180),.35),rng)
 e.line((0,0,63,0),fill=mix(c,(255,240,195),.45));e.line((0,10,63,10),fill=mix(night,c,.36))
 save(edge,'V10Edge'+b,'Hand-authored terrain surface trim')
 col=Image.new('RGBA',(40,256));d=ImageDraw.Draw(col);base=mix(night,c,.35)
 for y in range(14,242,16):stone(d,7,y,26,15,base,c,rng);d.line((11,y+1,11,y+13),fill=mix(base,c,.3));d.line((28,y+2,28,y+13),fill=mix(base,night,.5))
 for y in (0,239):stone(d,1,y,38,17,mix(night,c,.5),c,rng);d.line((2,y+2,37,y+2),fill=mix(c,(255,226,173),.25))
 save(col,'V10Column'+b,'Hand-authored column, bevel and capital')
 archim=Image.new('RGBA',(128,128));ad=ImageDraw.Draw(archim);arch(ad,5,4,118,124,c,mix(night,c,.45),rng);save(archim,'V12Arch'+b,'Hand-authored biome arch')
 # ornamental platform braces, separate collision-free sprites.
 brace=Image.new('RGBA',(64,64));bd=ImageDraw.Draw(brace);bd.polygon([(2,3),(61,3),(52,14),(36,20),(31,59),(25,59),(18,22),(4,14)],fill=mix(night,c,.33),outline=mix(c,night,.27));bd.line([(4,4),(59,4),(47,12),(31,18),(29,53)],fill=mix(c,(240,215,166),.22),width=2);bd.polygon([(28,20),(33,25),(28,31),(23,25)],fill=c);save(brace,'V12Brace'+b,'Hand-authored platform bracket')
 # Foreground ornament hanging greenery/crystals etc with silhouette and translucent highlights.
 prop=Image.new('RGBA',(96,96));pd=ImageDraw.Draw(prop)
 if b in ('Crystal','Ice','Void','Storm'):
  for x,y,w1,h1 in [(22,88,13,37),(44,88,16,70),(66,88,11,49),(79,88,8,27)]:crystal(pd,x,y,w1,h1,c)
 elif b in ('Moss','Temple'):
  for x in (12,30,48,66,84):
   pts=[(x,5),(x+3,25),(x-5,44),(x+3,68),(x-4,88)];pd.line(pts,fill=(53,100,56),width=3)
   for j in range(6):
    y=9+j*13;pd.polygon([(x,y),(x-10,y-5),(x-15,y+2),(x-6,y+7)],fill=mix(night,c,.65));pd.polygon([(x,y+5),(x+9,y),(x+15,y+5),(x+7,y+11)],fill=mix(c,(150,215,100),.25))
 else:
  pd.polygon([(11,8),(85,8),(75,63),(48,91),(21,63)],fill=mix(night,c,.35),outline=mix(c,(255,212,150),.3));pd.line([(17,13),(79,13),(70,60),(48,82),(26,60),(17,13)],fill=mix(c,night,.1),width=2);pd.polygon([(48,22),(63,43),(48,65),(33,43)],outline=mix(c,(255,240,200),.5),width=2)
 save(prop,'V12Prop'+b,'Hand-authored biome-specific scenery')
# Make an actual asset sheet (not gameplay mockup) for user inspection.
fonts='/usr/share/fonts/truetype/dejavu/DejaVuSans.ttf';font=ImageFont.truetype(fonts,13);big=ImageFont.truetype(fonts,21)
preview=Image.new('RGB',(1240,1050),(10,17,31));dr=ImageDraw.Draw(preview);dr.text((20,13),'V0.12 ART OVERHAUL — ACTUAL RUNTIME ASSETS',font=big,fill=(230,205,148))
artnames=['DShop'+n for n in names[:6]]+['DBox'+n for n in names[6:15]]+['V11ChestLegend','V12Portrait']
for j,n in enumerate(artnames):
 x=20+(j%8)*153;y=55+(j//8)*125;o=Image.open(A/(n+'.png'));o.thumbnail((110,96),Image.Resampling.NEAREST);preview.paste(o,(x+(110-o.width)//2,y),o);dr.text((x,y+100),n,font=font,fill=(205,216,232))
for j,b in enumerate(B):
 x=20+(j%5)*244;y=440+(j//5)*280;o=Image.open(A/('V10BG'+b+'.png')).resize((230,130),Image.Resampling.NEAREST);preview.paste(o,(x,y));dr.text((x,y+133),b,font=font,fill=(205,216,232))
 for k,n in enumerate(['V10Tile','V12Arch','V12Brace','V12Prop']):
  o=Image.open(A/(n+b+'.png'));o.thumbnail((53,66),Image.Resampling.NEAREST);preview.paste(o,(x+k*58,y+158),o)
preview.save(D/'ART_PREVIEW_V012_ART.png')
with (D/'ASSET_MANIFEST_V012_ART.csv').open('w',newline='',encoding='utf-8') as f:
 wr=csv.writer(f);wr.writerow(['asset','runtime path','width','height','method']);wr.writerows(entries)
print('Generated/replaced',len(entries),'runtime sprites')
