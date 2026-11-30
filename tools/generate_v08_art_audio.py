"""Original procedural pixel assets and synthesized music. No third party media.
Re-run from project root; existing .meta GUIDs preserved. Requires Pillow/numpy.
"""
from pathlib import Path
import math,random,re,uuid,wave
import numpy as np
from PIL import Image, ImageDraw, ImageFilter, ImageEnhance
root=Path(__file__).resolve().parents[1]; art=root/'Assets/Resources/Art'; audio=root/'Assets/Resources/Audio'
biomes='Crypt Moss Crystal Ember Ice Storm Temple Blood Void Royal'.split()
colors=['#647d9e','#5aa47e','#5ec9e8','#ef794a','#82dfff','#a58de9','#56c9b5','#de607e','#a08cdd','#dfb879']
def rgb(v): return tuple(int(v[i:i+2],16) for i in (1,3,5)) if isinstance(v,str) else tuple(v[:3])
def mix(a,b,f):return tuple(round(x+(y-x)*f) for x,y in zip(rgb(a),rgb(b)))
def meta(p,src):
 m=Path(str(p)+'.meta')
 if not m.exists(): m.write_text(re.sub(r'(?m)^guid: \w+', 'guid: '+uuid.uuid5(uuid.NAMESPACE_URL,'BPA/V08/'+p.name).hex,Path(str(src)+'.meta').read_text(),count=1))
def save(im,n):
 p=art/(n+'.png');im.save(p,optimize=True);meta(p,art/'DShopSword.png')
def poly(d,points,fill,outline='#12192b',width=1):
 d.polygon(points,fill=fill);d.line(points+[points[0]],fill=outline,width=width)
def glow(im,xy,r,c,alpha=.65):
 # small texture light, alpha composited behind solid pixel art
 x,y=xy;rr=max(2,int(r)); left=max(0,int(x-rr)); top=max(0,int(y-rr)); right=min(im.width,int(x+rr+1)); bottom=min(im.height,int(y+rr+1));
 if right<=left or bottom<=top:return
 yy,xx=np.mgrid[top:bottom,left:right];a=np.maximum(0,1-np.sqrt((xx-x)**2+(yy-y)**2)/rr)**2*255*alpha
 arr=np.empty((bottom-top,right-left,4),dtype=np.uint8);arr[:,:,:3]=rgb(c);arr[:,:,3]=a.astype('uint8');im.alpha_composite(Image.fromarray(arr),(left,top))
# Environment paintings: layered silhouettes, actual stone arches, deep atmospheric light, crystals, rubble and distinct biome features.
def backdrop(name,accent,seed,menu=False):
 W,H=(768,432) if menu else (640,360);r=random.Random(seed);a=rgb(accent);night=(8,13,25);dusk=mix(night,a,.28);arr=np.zeros((H,W,4),np.uint8)
 for y in range(H):
  for x in range(W):
   v=max(0,1-math.hypot((x-W*.55)/(W*.63),(y-H*.34)/(H*.85)))
   t=.18+.57*v+.12*math.sin(y/H*math.pi);g=mix(night,dusk,t);z=r.choice([-2,-1,0,0,0,1,2]);arr[y,x]=[max(0,min(255,k+z)) for k in g]+[255]
 im=Image.fromarray(arr);d=ImageDraw.Draw(im)
 # far mountain/ruin silhouettes at staggered depths
 for layer in range(3):
  step=70-layer*14; base=H*(.82+layer*.065);pts=[(-10,H),(-10,base)]
  for x in range(-10,W+step,step):
   y=base-r.randint(25,100+layer*35);pts += [(x,y+15),(x+step*.24,y),(x+step*.50,y-7),(x+step*.75,y+12)]
  pts += [(W+30,H)];d.polygon(pts,fill=mix(night,a,.20-layer*.045))
 # distant architecture: cathedral recesses, carved capitals, masonry shadow/detail.
 for k,x in enumerate(range(-40,W+60,130)):
  off=r.randint(-12,12);x+=off;w=96;top=45+r.randint(-16,15);foot=H-27
  dark=mix(night,a,.12);stone=mix(night,a,.32);lite=mix(night,a,.42);deep=mix(night,a,.06)
  d.rectangle((x-9,top+62,x+w+9,foot),fill=dark);d.polygon([(x-9,top+62),(x+11,top+21),(x+w//2,top-7),(x+w-11,top+21),(x+w+9,top+62)],fill=dark)
  shape=[(x,foot),(x,top+65),(x+12,top+32),(x+w//2,top),(x+w-12,top+32),(x+w,top+65),(x+w,foot)]
  d.polygon(shape,fill=stone);inner=[(x+10,foot),(x+10,top+70),(x+21,top+39),(x+w//2,top+13),(x+w-21,top+39),(x+w-10,top+70),(x+w-10,foot)];d.polygon(inner,fill=deep)
  d.line(shape[:-1],fill=lite,width=2);d.line(inner[:-1],fill=mix(night,a,.23),width=2)
  for y in range(top+77,foot,16):
   d.line((x,y,x+9,y),fill=deep);d.line((x+w-9,y,x+w,y),fill=deep)
  # window ribs and thin light on interior
  d.line((x+w//2,top+30,x+w//2,foot-12),fill=mix(night,a,.17),width=2)
  if name in ['Crypt','Royal','Blood','Storm','Void','Temple']:
   for z in range(3):
    yy=top+96+z*33;d.line((x+19,yy,x+w-19,yy),fill=mix(night,a,.13),width=1)
   d.polygon([(x+w//2,top+34),(x+w//2+12,top+58),(x+w//2,top+79),(x+w//2-12,top+58)],outline=mix(night,a,.38))
 # light shafts + atmosphere; warm lava underlight or cool cavern backlight
 layer=Image.new('RGBA',(W,H));ld=ImageDraw.Draw(layer)
 for k in range(5):
  x=int(W*.20)+k*int(W*.19)+r.randint(-40,40); yy=r.randint(5,45);ld.polygon([(x,yy),(x+9,yy),(x+100,H),(x+40,H)],fill=(*a,13 if name!='Ember' else 9))
 im=Image.alpha_composite(im,layer);glow(im,(W*.60,H*.24),int(H*.68),accent,.27);d=ImageDraw.Draw(im)
 # close cave edges rough silhouettes and hanging rock formations
 top=[(0,0),(W,0),(W,22)];
 for x in reversed(range(0,W+1,16)):
  y=r.randint(10,42)+int(12*math.sin(x*.035));top.append((x,max(4,y)))
 top += [(0,22)];d.polygon(top,fill=mix(night,a,.10));d.line(top[3:],fill=mix(night,a,.23),width=2)
 # accent objects at bottom; deliberately dimmer than interactive foreground
 for k in range(22):
  x=r.randrange(6,W-6);y=r.randint(H-60,H-15);height=r.randint(14,62);ww=r.randint(5,15)
  if name in ['Crystal','Ice','Storm','Void','Royal']:
   c=mix(night,a,.40);d.polygon([(x-ww,y),(x-ww,y-height+12),(x,y-height),(x+ww,y-height+12),(x+ww,y)],fill=c);d.polygon([(x,y-height),(x+ww,y-height+12),(x+ww,y),(x,y-5)],fill=mix(night,a,.26));d.line((x-ww,y-height+12,x,y-height,x+ww,y-height+12),fill=mix(night,a,.66),width=1);d.line((x,y-height+2,x,y-5),fill=mix(night,a,.53))
  elif name in ['Moss','Temple']:
   d.line((x,y,x+ww,y-height),fill=mix(night,a,.39),width=2)
   for j in range(4):d.polygon([(x+j*2,y-j*7),(x+j*2-7,y-j*7-9),(x+j*2+2,y-j*7-5)],fill=mix(night,a,.43))
  elif name in ['Ember','Blood']:
   d.polygon([(x-ww,y),(x-ww//2,y-height//2),(x,y-height),(x+ww,y-height//3),(x+ww,y)],fill=mix(night,a,.29));d.line((x-ww//2,y-height//2,x,y-height,x+ww,y-height//3),fill=mix(night,a,.57),width=1)
  else:
   d.polygon([(x-ww,y),(x-ww,y-height//3),(x+ww//2,y-height//2),(x+ww,y)],fill=mix(night,a,.22))
 # tiny luminous dust, not a noisy wall
 for j in range(125):
  x=r.randrange(W);y=r.randrange(15,H-12);d.point((x,y),fill=mix(night,a,r.uniform(.25,.55)))
 return im
for i,(b,c) in enumerate(zip(biomes,colors)):
 save(backdrop(b,c,804+i),'DBG'+b)
 # detailed modular stone tile, matched color with cracks, highlights and subtle grain
 r=random.Random(200+i);base=mix('#1a2638',c,.26);im=Image.new('RGBA',(64,64),mix(base,'#111a29',.4));d=ImageDraw.Draw(im)
 for row in range(4):
  for x in range(-32 if row%2 else 0,64,32):
   y=row*16;k=mix(base,c,r.uniform(.02,.20));d.rectangle((x+1,y+1,x+30,y+14),fill=k);d.line((x+1,y+1,x+30,y+1),fill=mix(k,'#e3e8e8',.24));d.line((x+1,y+2,x+1,y+13),fill=mix(k,'#e3e8e8',.12));d.line((x+1,y+14,x+30,y+14),fill=mix(k,'#050b15',.54));d.line((x+30,y+2,x+30,y+14),fill=mix(k,'#050b15',.48));
   for _ in range(17):
    px=x+r.randint(3,29);py=y+r.randint(3,12)
    if 0<=px<64:d.point((px,py),fill=mix(k,'#d7e7ee' if r.random()>.5 else '#0e1422',.14))
   if r.random()>.45:d.line((x+9,y+2,x+11,y+6,x+15,y+8,x+14,y+13),fill=mix(k,'#101725',.45))
 save(im,'DTile'+b)
 edge=Image.new('RGBA',(64,16));de=ImageDraw.Draw(edge);de.rectangle((0,2,63,14),fill=base);de.rectangle((0,2,63,4),fill=mix(c,'#e1f5fc',.25));de.rectangle((0,5,63,7),fill=mix(base,c,.55));de.rectangle((0,13,63,15),fill=mix(base,'#0d1221',.5));
 for x in range(1,64,16):de.line((x,5,x,13),fill=mix(base,'#101522',.45))
 save(edge,'DEdge'+b)
 # carved pillar with shadow and chipped masonry
 col=Image.new('RGBA',(40,256));dc=ImageDraw.Draw(col);dc.rectangle((7,0,32,255),fill=mix(base,'#0a1120',.30));dc.rectangle((10,0,14,255),fill=mix(base,c,.16));dc.rectangle((23,0,31,255),fill=mix(base,'#0a1120',.48));
 for y in range(0,256,32):
  dc.rectangle((5,y,34,y+4),fill=mix(base,'#080e1a',.4));dc.line((6,y+5,33,y+5),fill=mix(base,c,.28));dc.line((14,y+8,14,y+27),fill=mix(base,c,.12));
 save(col,'DColumn'+b)
save(backdrop('Royal','#73bce9',997,True),'V08MenuArt')
# Weapon sprites: distinctive silhouettes, sculpted metal, inlaid gems, colored edge.
weapons=['Sword','Staff','Bow','Spear','Saber','Axe'];wc=['#36baff','#a97aff','#52e38f','#68e1df','#ffb451','#ff6b72']
def weapon(n,c):
 im=Image.new('RGBA',(80,100));d=ImageDraw.Draw(im);ink='#0b1426';metal=mix(c,'#cfebff',.5);hi=mix(c,'#ffffff',.7);sh=mix(c,'#152133',.65);gold='#c79d59'
 if n=='Sword':
  poly(d,[(39,3),(48,18),(46,65),(40,72),(33,65),(31,18)],sh,ink,2);poly(d,[(39,7),(40,66),(34,62),(34,19)],c,ink);d.polygon([(40,9),(45,20),(44,60),(41,67)],fill=metal);d.line((39,13,39,58),fill=hi,width=2);poly(d,[(20,65),(31,62),(39,67),(48,62),(59,65),(55,74),(43,73),(43,89),(49,92),(44,96),(35,96),(30,92),(36,89),(36,73),(24,74)],gold,ink,2);d.rectangle((38,75,41,90),fill='#394d62');d.point((40,69),fill=hi)
 elif n=='Staff':
  poly(d,[(37,30),(43,30),(45,90),(41,96),(35,90)],'#9174ad',ink,2);d.line((40,38,40,85),fill=hi,width=2);poly(d,[(21,26),(24,13),(32,7),(35,20),(39,3),(45,19),(50,6),(58,13),(60,26),(52,37),(40,40),(27,36)],sh,ink,2);poly(d,[(40,5),(52,22),(40,35),(28,22)],c,ink,2);d.polygon([(40,8),(47,21),(40,29),(34,22)],fill=hi);d.line((26,29,32,35,40,37,48,35,54,29),fill=metal,width=2)
 elif n=='Bow':
  poly(d,[(18,5),(31,7),(53,25),(60,48),(56,67),(37,88),(18,95),(23,84),(39,68),(47,49),(43,32),(29,16)],sh,ink,2);d.line((22,9,44,27,53,48,47,68,27,89),fill=c,width=5);d.line((24,10,46,28,55,48,49,66,28,90),fill=hi,width=1);d.line((20,9,18,92),fill='#d9f9f2',width=1);poly(d,[(45,44),(59,43),(60,53),(46,57)],gold,ink,1)
 elif n=='Spear':
  poly(d,[(39,2),(50,18),(44,39),(42,94),(36,97),(34,92),(37,39),(29,18)],sh,ink,2);d.polygon([(39,5),(47,19),(39,34),(33,19)],fill=c);d.line((39,7,39,33),fill=hi,width=2);d.line((40,42,40,89),fill='#c5c0a2',width=2);d.rectangle((33,35,45,40),fill=gold)
 elif n=='Saber':
  poly(d,[(57,5),(64,18),(58,39),(48,56),(33,68),(40,76),(37,81),(29,76),(20,91),(13,94),(9,89),(24,70),(17,63),(22,59),(29,64),(44,44),(52,21)],sh,ink,2);d.polygon([(58,9),(61,19),(55,37),(45,53),(31,65),(37,54),(49,38),(54,20)],fill=c);d.line((59,12,58,24,49,45,34,61),fill=hi,width=2);d.line((23,64,37,75),fill=gold,width=4);d.line((29,74,16,89),fill='#936248',width=3)
 else:
  poly(d,[(36,22),(45,22),(47,92),(40,96),(35,90)],'#94634f',ink,2);d.line((40,48,41,88),fill='#e9b178',width=2);poly(d,[(39,15),(23,6),(8,13),(5,32),(13,44),(27,39),(38,30),(49,38),(64,43),(74,31),(70,12),(55,6),(43,15)],sh,ink,2);d.polygon([(9,15),(8,30),(15,39),(23,35),(19,16)],fill=c);d.polygon([(69,15),(71,30),(63,38),(56,35),(60,16)],fill=c);d.line((9,15,8,31,15,39),fill=hi,width=2);d.line((68,15,71,31,63,39),fill=hi,width=2);poly(d,[(40,12),(48,24),(40,36),(32,24)],c,ink);d.line((40,15,40,31),fill=hi,width=2)
 return im
for n,c in zip(weapons,wc):
 im=weapon(n,c);save(im,'V07Held'+n)
 icon=Image.new('RGBA',(96,96),'#18243a');dd=ImageDraw.Draw(icon);dd.rounded_rectangle((2,2,93,93),radius=11,fill='#18243a',outline=mix(c,'#334764',.25),width=2);glow(icon,(48,48),46,c,.44);dd=ImageDraw.Draw(icon);dd.rectangle((6,6,89,89),outline=mix(c,'#152132',.67));
 it=im.copy();it.thumbnail((70,81),Image.Resampling.NEAREST);icon.alpha_composite(it,((96-it.width)//2,(96-it.height)//2));save(icon,'DShop'+n)
# New higher-resolution character, fully coherent armor palette. Frame-specific movement & weapon pose.
def hero(state='Idle',frame=0,w=None,power=False):
 im=Image.new('RGBA',(112,112));d=ImageDraw.Draw(im);ink='#101a2b';shade='#304760';metal='#7c9eb5';silver='#c3d9e4';white='#edfaff';gold='#c9a462';deep='#203752';blue='#286ab4';bright='#56c5ff';skin='#e6b17b';light='#ffd39e'
 bob=(1 if frame in [1,3,5,7] else 0) if state in ['Run','Idle','Push','Carry'] else 0; bx=0;by=bob
 if state=='Dash':bx=4;by=-5
 if state=='Hurt':bx=-3;by=2
 def P(a,c,o=ink,width=1):poly(d,[(x+bx,y+by) for x,y in a],c,o,width)
 def L(a,c,width=1):d.line([(x+bx,y+by) for x,y in a],fill=c,width=width)
 # cape silhouette, highlighted folds, sweep changes by stride
 wave=frame%4*2 if state in ['Run','Dash'] else frame%2
 P([(37,34),(25,39),(14-wave,64),(10-wave,91),(21,97),(34,91),(43,66)],'#163b73',ink,2);P([(34,39),(24,47),(16-wave,82),(21,91),(32,82),(37,59)],'#245da1');L([(25,49),(21-wave,69),(18-wave,87)],'#4286c1',2);L([(29,51),(27,73),(24,88)],'#132e56',2)
 # legs: running poses, crouch/jump body silhouette
 stride=[-10,-6,1,8,10,5,-1,-7][frame%8] if state=='Run' else 0
 if state in ['Jump','Fall','Dash']:stride=6 if state=='Jump' else -7
 if state=='Land':by+=3
 def leg(x,dx,far=False):
  hip=(x,69);knee=(x+dx//2,82 if state!='Jump' else 79);foot=(x+dx,97 if state not in ['Jump','Dash'] else 91);col=shade if far else metal
  P([(hip[0]-6,hip[1]),(hip[0]+6,hip[1]),(knee[0]+6,knee[1]),(foot[0]+6,foot[1]),(foot[0]-6,foot[1]),(knee[0]-6,knee[1])],deep,ink,2)
  P([(hip[0]-4,hip[1]+2),(hip[0]+4,hip[1]+2),(knee[0]+4,knee[1]),(knee[0]-4,knee[1]+3)],col);P([(knee[0]-5,knee[1]),(knee[0]+5,knee[1]-1),(foot[0]+5,foot[1]-2),(foot[0]-5,foot[1]-2)],col);L([(knee[0]+3,knee[1]+2),(foot[0]+3,foot[1]-4)],silver if not far else metal,2)
  P([(foot[0]-7,foot[1]-4),(foot[0]+4,foot[1]-4),(foot[0]+10,foot[1]),(foot[0]+10,foot[1]+3),(foot[0]-7,foot[1]+3)],col,ink,2);L([(foot[0]-4,foot[1]-2),(foot[0]+7,foot[1])],silver,2)
 leg(39,-stride,True);leg(54,stride)
 # torso with angular segmented plate armor
 P([(34,36),(55,34),(65,42),(63,58),(56,67),(36,67),(29,52)],shade,ink,2);P([(35,39),(46,37),(56,39),(60,47),(56,58),(47,62),(36,57),(32,47)],metal);P([(36,40),(46,38),(55,40),(58,46),(48,50),(36,46)],silver);L([(36,42),(45,40),(55,42)],white,2);P([(36,49),(48,53),(58,49),(56,56),(47,59),(38,55)],'#597c98');L([(39,52),(47,55),(55,52)],'#a8c5d5',1)
 P([(33,61),(59,61),(60,69),(34,70)],'#513d3a');P([(43,62),(52,62),(53,69),(43,69)],gold);d.rectangle((46+bx,64+by,50+bx,67+by),fill=deep);P([(36,69),(43,70),(42,76),(34,76)],blue);P([(53,70),(58,69),(60,76),(53,76)],blue)
 # pauldron, gauntlet poses
 P([(27,39),(34,35),(42,39),(43,47),(35,51),(27,48)],metal,ink,2);P([(29,39),(34,36),(40,40),(36,44),(28,45)],silver);L([(29,39),(34,37),(39,40)],white,2)
 P([(30,48),(35,50),(34,60),(29,64),(25,61),(26,53)],shade);L([(27,52),(27,59)],silver,2)
 # neck + face, pointed hair with highlights
 P([(42,31),(57,31),(58,38),(47,42),(40,36)],shade);L([(43,36),(50,39),(56,36)],silver,2)
 P([(34,13),(49,9),(61,15),(64,23),(63,28),(67,31),(62,34),(58,37),(44,36),(35,29)],skin,ink,2);P([(50,16),(61,18),(61,28),(65,31),(59,33),(53,33)],light);L([(56,22),(61,22)],ink,2);d.rectangle((57+bx,24+by,59+bx,27+by),fill='#111e38');d.point((58+bx,24+by),fill=white);L([(57,33),(61,33)],'#a36b54')
 P([(31,22),(26,12),(36,14),(30,3),(46,9),(53,2),(55,11),(68,6),(65,15),(75,15),(65,22),(59,21),(58,29),(54,23),(49,16),(44,24),(38,26),(38,34),(32,29)],'#154478',ink,2)
 P([(31,13),(36,16),(35,7),(46,13),(52,5),(53,15),(64,10),(60,18),(69,17),(60,21),(52,16),(43,22),(36,25)],blue,'#1e5188');L([(36,11),(43,14),(49,11),(53,13)],bright,2);L([(56,14),(63,12)],'#77d5ff',2);L([(34,18),(39,19),(46,16)],'#3b9bd9',2)
 # eye guard at jaw & arm over torso
 P([(56,38),(64,36),(70,41),(70,48),(63,52),(57,48)],metal,ink,2);P([(58,39),(64,37),(68,41),(65,45),(58,45)],silver);L([(60,39),(64,38),(67,41)],white,2)
 if state in ['Attack','Cast','Push','Carry']:
  if state=='Carry':hand=(58,18);elbow=(69,33)
  elif state=='Push':hand=(78,49);elbow=(66,52)
  elif state=='Attack':
   poses=[(55,27),(70,34),(80,48),(73,58),(63,63),(59,53)] if w not in ['Bow','Staff','Spear'] else [(62,40),(67,43),(77,45),(77,48),(68,52),(60,53)]
   hand=poses[frame%6];elbow=((hand[0]+63)//2+2,(hand[1]+48)//2+2)
  else:hand=(76,36+frame*3);elbow=(66,47)
 else:hand=(65,59);elbow=(68,51)
 P([(62,47),(69,47),(elbow[0]+5,elbow[1]),(hand[0]+4,hand[1]-3),(hand[0]+4,hand[1]+5),(hand[0]-4,hand[1]+6),(elbow[0]-5,elbow[1]+3),(60,50)],shade,ink,1)
 P([(elbow[0]-3,elbow[1]-3),(elbow[0]+4,elbow[1]-2),(hand[0]+3,hand[1]-2),(hand[0]+1,hand[1]+3),(hand[0]-4,hand[1]+3)],metal,ink);L([(elbow[0],elbow[1]-2),(hand[0],hand[1]-2)],silver,2)
 if state=='Attack' and w:
  wi=weapon(w,wc[weapons.index(w)]);wi=wi.resize((35,47),Image.Resampling.NEAREST)
  # rotate around visual center, align near hand; ranged arm stays forward.
  angles=[-50,-25,55,105,140,10] if w in ['Sword','Saber','Axe'] else [0,0,0,0,0,0] if w=='Bow' else [65,75,90,90,80,65]
  wi=wi.rotate(angles[frame%6],Image.Resampling.NEAREST,expand=True)
  xx=int(hand[0]+bx+(5 if w=='Bow' else 8)-wi.width/2);yy=int(hand[1]+by-(10 if w=='Bow' else 12)-wi.height/2);im.alpha_composite(wi,(xx,yy))
 if state=='Cast':
  c={'Flame':'#ff7840','Frost':'#75ddff','Storm':'#bc82ff'}.get(w,'#a97aff');glow(im,(hand[0]+bx+3,hand[1]+by-6),16,c,.85);dd=ImageDraw.Draw(im);dd.ellipse((hand[0]+bx,hand[1]+by-10,hand[0]+bx+7,hand[1]+by-3),fill=c,outline='#ffffff')
 return im
for i in range(4):save(hero('Idle',i),'V07DHeroIdle'+str(i));save(hero('Carry',i),'DHeroCarry'+str(i));save(hero('Push',i),'DHeroPush'+str(i))
for i in range(8):save(hero('Run',i),'V07DHeroRun'+str(i))
for st in ['Jump','Fall','Land','Dash','Hurt']:save(hero(st),'V07DHero'+st)
for w in weapons:
 for f in range(6):
  save(hero('Attack',f,w),'DHeroW'+w+str(f));save(hero('Attack',f,w,True),'DHeroP'+w+str(f))
for el in ['Flame','Frost','Storm']:
 for f in range(4):save(hero('Cast',f,el),'DHeroCast'+el+str(f))
# Menu hero composition with dramatic circular rune and glowing lam sword. It is a real UI asset.
menu=Image.new('RGBA',(416,416));glow(menu,(203,212),201,'#378fd4',.47);d=ImageDraw.Draw(menu)
for rad in [147,153,163]:d.ellipse((208-rad,206-rad,208+rad,206+rad),outline=(80,167,224,120),width=2)
for k in range(12):
 a=2*math.pi*k/12; x=208+157*math.cos(a);y=206+157*math.sin(a);d.polygon([(x,y-7),(x+5,y),(x,y+7),(x-5,y)],fill=(119,216,255,180))
heroim=hero('Attack',1,'Sword').resize((336,336),Image.Resampling.NEAREST);menu.alpha_composite(heroim,(48,41));save(menu,'V08MenuHero')
# Reworked elemental boxes and locks. Icons remain recognizable at gameplay scale.
runes=['Wood','Stone','Flame','Frost','Storm','Wind','Light','Shadow','Magnet'];rc=['#d6a16a','#a5afc5','#ff7344','#76d9ff','#b98aff','#71e3ba','#ffdc80','#b49be6','#ff738a']
for n,c in zip(runes,rc):
 im=Image.new('RGBA',(72,72));d=ImageDraw.Draw(im);edge=mix(c,'#0e1829',.63);d.rectangle((3,3,68,68),fill='#0e1826');d.rectangle((6,6,65,65),fill=edge);d.rectangle((9,9,62,62),outline=c,width=3);d.rectangle((16,16,55,55),fill='#1b2a40',outline=mix(c,'#c8dcec',.42),width=2);d.line((8,8,63,8),fill=mix(c,'#ffffff',.55),width=2);d.line((8,8,8,63),fill=mix(c,'#ffffff',.33),width=2);d.line((64,64,10,64),fill='#0d1522',width=3)
 for x,y in [(10,10),(60,10),(10,60),(60,60)]:d.rectangle((x-3,y-3,x+3,y+3),fill='#e5d4a5',outline='#3a3b3c');d.point((x-1,y-1),fill='white')
 old=Image.open(art/('DIcon'+n+'.png')).convert('RGBA');old=old.crop(old.getbbox());old.thumbnail((32,32),Image.Resampling.NEAREST);glow(im,(36,36),21,c,.46);im.alpha_composite(old,((72-old.width)//2,(72-old.height)//2));save(im,'DBox'+n)
# Bright green physical archery target + metal cage, visible silhouettes.
im=Image.new('RGBA',(72,72));d=ImageDraw.Draw(im);glow(im,(36,36),35,'#62f8a0',.75);d.ellipse((7,7,65,65),fill='#172c39',outline='#88f8bf',width=4);d.ellipse((16,16,56,56),fill='#245848',outline='#b0ffcc',width=2);d.ellipse((26,26,46,46),fill='#63ea96',outline='#e5fff0',width=2);d.ellipse((33,33,39,39),fill='#ffffff');save(im,'V08Target')
im=Image.new('RGBA',(64,72));d=ImageDraw.Draw(im);d.rectangle((2,2,61,69),outline='#131c2e',width=4);d.rectangle((5,5,58,66),outline='#91adc5',width=5);d.rectangle((7,7,56,64),outline='#e0ebf1',width=1)
for x in [14,25,36,47]:d.rectangle((x,8,x+5,62),fill='#536c89',outline='#203349');d.line((x+1,9,x+1,61),fill='#b8d6e8',width=1)
d.rectangle((24,35,40,51),fill='#c7a157',outline='#2d2933',width=2);d.ellipse((30,39,34,43),fill='#152131');d.rectangle((31,42,33,47),fill='#152131');save(im,'DCage')
# VFX: detailed rings/slashes with color-neutral alpha (runtime tint), new blue slash and arrow.
for name in ['Sword','Spear','Saber','Axe']:
 im=Image.new('RGBA',(192,128));d=ImageDraw.Draw(im);r=random.Random(11+weapons.index(name))
 if name in ['Sword','Saber']:
  for k in range(6):
   d.arc((14+k*2,3+k*2,177-k*2,124-k*2),-76,78,fill=(235,249,255,40+k*30),width=3+k//2)
  d.arc((27,14,164,113),-75,75,fill=(255,255,255,240),width=3)
 elif name=='Spear':
  d.polygon([(10,64),(144,46),(185,64),(144,82)],fill=(210,242,255,130));d.polygon([(29,64),(160,57),(185,64),(160,70)],fill=(255,255,255,255))
 else:
  for k in range(5):d.arc((10+k*4,50+k*5,180-k*4,122+k*2),185,355,fill=(255,238,228,70+k*30),width=4)
 for k in range(35):
  x=r.randrange(25,178);y=r.randrange(15,115);d.rectangle((x,y,x+r.randrange(1,4),y+1),fill=(235,250,255,r.randint(50,190)))
 save(im,'DWFX'+name)
for name in ['Ring','Flash','Arcane','Fire','Thunder','ArrowHit','FrostHit','ArcaneHit','FireHit','ThunderHit','EarthHit']:
 im=Image.new('RGBA',(128,128));d=ImageDraw.Draw(im);r=random.Random(98+len(name));
 if name=='Ring':
  for rad in [43,49,55]:d.ellipse((64-rad,64-rad,64+rad,64+rad),outline=(255,255,255,110 if rad!=49 else 235),width=2)
  for a in range(0,360,30):
   x=64+49*math.cos(math.radians(a));y=64+49*math.sin(math.radians(a));d.polygon([(x,y-4),(x+4,y),(x,y+4),(x-4,y)],fill=(255,255,255,240))
 elif name in ['Arcane','Fire']:
  glow(im,(64,64),58,'#ffffff',.9);d.ellipse((33,33,95,95),outline=(255,255,255,200),width=4);d.ellipse((44,44,84,84),fill=(255,255,255,230));d.ellipse((53,53,75,75),fill='white')
 elif name=='Thunder':
  pts=[(7,67),(31,47),(42,70),(70,35),(62,59),(99,51),(120,62),(93,80),(74,71),(43,92),(45,73),(22,81)];d.polygon(pts,fill=(255,255,255,190));d.line((9,67,31,53,44,75,67,47,63,65,100,58,118,62),fill='white',width=3)
 else:
  glow(im,(64,64),45,'#ffffff',.58)
  for k in range(18):
   a=r.random()*math.tau;rad=r.randint(30,60);x=64+rad*math.cos(a);y=64+rad*math.sin(a);x0=64+12*math.cos(a);y0=64+12*math.sin(a);d.line((x0,y0,x,y),fill=(255,255,255,r.randint(110,250)),width=r.randint(1,4))
  d.ellipse((55,55,73,73),fill=(255,255,255,230))
 save(im,'DV06'+name)
im=Image.new('RGBA',(64,32));d=ImageDraw.Draw(im);d.line((5,16,55,16),fill='#d4f9e2',width=3);d.polygon([(48,8),(63,16),(48,24),(52,16)],fill='#f1fff6',outline='#4a9e7a');d.polygon([(2,9),(15,14),(15,18),(2,23),(8,16)],fill='#86dba0');save(im,'DArrow')
# Add texture and highlights to enemy frames while preserving motion and hitbox dimensions.
for p in art.glob('DFoe*.png'):
 im=Image.open(p).convert('RGBA').resize((96,96),Image.Resampling.NEAREST);a=np.array(im);r=random.Random(p.stem);rgb0=a[:,:,:3].copy();opaque=a[:,:,3]>0
 for y in range(1,95):
  for x in range(1,95):
   if not opaque[y,x]:continue
   col=rgb0[y,x].astype(int)
   if max(col)<45:continue
   # narrow highlight on upper/left edges, pixel dithering elsewhere
   v=19 if not opaque[y-1,x] or not opaque[y,x-1] else -10 if not opaque[y+1,x] else r.choice([-5,0,0,0,6,10]);a[y,x,:3]=np.clip(col+v,0,255)
 save(Image.fromarray(a),p.stem)
# Audio: original, synthesized with distinct timbre for each weapon and cue. 24 kHz mono.
SR=24000
def wav(name,x):
 p=audio/(name+'.wav');x=np.nan_to_num(x);x=np.tanh(x*.95);a=(x*30000).astype('<i2');
 with wave.open(str(p),'wb') as f:f.setnchannels(1);f.setsampwidth(2);f.setframerate(SR);f.writeframes(a.tobytes())
 meta(p,audio/'WSword.wav')
def env(t,attack=.012,release=.18):return np.minimum(1,t/max(.001,attack))*np.exp(-t/max(.01,release))
def tone(t,f,kind='bell'):
 if kind=='bass':return np.sin(2*np.pi*f*t)+.18*np.sin(2*np.pi*f*2*t)
 if kind=='pad':return .64*np.sin(2*np.pi*f*t)+.18*np.sin(2*np.pi*(f*1.003)*t)+.16*np.sin(2*np.pi*f*2*t)+.06*np.sin(2*np.pi*f*3*t)
 if kind=='harp':return .75*np.sin(2*np.pi*f*t)+.19*np.sin(2*np.pi*f*2*t)+.12*np.sin(2*np.pi*f*3*t)
 return .7*np.sin(2*np.pi*f*t)+.25*np.sin(2*np.pi*f*2.01*t)+.12*np.sin(2*np.pi*f*3.01*t)
def music(name,seed,bpm,rootm,combat=False,boss=False):
 r=np.random.default_rng(seed);beat=60/bpm;N=int(SR*beat*32);x=np.zeros(N);prog=[(0,3,7),(-4,-1,3),(-2,2,5),(-5,-2,2),(0,3,7),(-4,-1,3),(-2,2,5),(-5,-2,2)];scale=[0,2,3,5,7,8,10,12,14];freq=lambda m:440*2**((m-69)/12)
 def add(at,y,gain):
  i=int(at*SR); idx=(i+np.arange(len(y)))%N;np.add.at(x,idx,y*gain)
 for bar,ch in enumerate(prog):
  t=np.arange(int(beat*4.35*SR))/SR;e=np.minimum(1,t/.23)*np.minimum(1,np.maximum(0,(beat*4.35-t)/.32));
  for note in ch:add(bar*4*beat,tone(t,freq(rootm+note),'pad')*e,.053 if not boss else .07)
  for step in range(4 if combat else 2):
   t=np.arange(int(beat*.82*SR))/SR;add((bar*4+step*(1 if combat else 2))*beat,tone(t,freq(rootm+ch[0]-12),'bass')*env(t,.018,.32),.18 if combat else .11)
  for k in range(8):
   if not combat and k in [3,7]:continue
   n=ch[k%3]+12+(12 if k in [2,5] else 0);t=np.arange(int(beat*1.4*SR))/SR;add((bar*4+k*.5)*beat,tone(t,freq(rootm+n),'harp')*env(t,.008,.28),.07 if combat else .09)
  if combat:
   for k in range(4):
    t=np.arange(int(.25*SR))/SR;drum=np.sin(2*np.pi*(65*t+8*(1-np.exp(-t*18))))*np.exp(-t*17);add((bar*4+k)*beat,drum,.20 if boss else .12)
    if k%2==1:add((bar*4+k+.5)*beat,r.normal(0,1,len(t))*np.exp(-t*40),.055)
 # soft echo and limiter, loop wrap avoids discontinuity from note tails
 x+=np.roll(x,int(.21*SR))*.13+np.roll(x,int(.37*SR))*.07;wav(name,x)
for i in range(5):music('DungeonMusic'+str(i),800+i,78+i*7,45+i%3*2)
music('V08Menu',810,76,50);music('V08Combat',811,123,45,True);music('V08Boss',812,140,43,True,True)
# per-weapon swing, projectile and special cue
for i,n in enumerate(weapons):
 for prefix in ['W','P','V07Hit']:
  r=np.random.default_rng(200+i*31+len(prefix));dur=.65 if prefix=='P' else .30 if prefix=='W' else .24;t=np.arange(int(SR*dur))/SR;noise=r.normal(0,1,len(t));high=noise-np.roll(noise,1);high[0]=0
  f=[390,240,640,515,290,95][i];sweep=np.sin(2*np.pi*(f*t+f*.55*(1-np.exp(-t*7))/7));e=env(t,.014,.15 if prefix!='P' else .26)
  if n=='Bow':x=(np.sin(2*np.pi*(930*t+380*(1-np.exp(-18*t))/18))*.23+high*.12)*e
  elif n=='Staff':x=(tone(t,260,'bell')*.24+tone(t,390,'bell')*.13+sweep*.10)*e
  elif n=='Axe':x=(np.sin(2*np.pi*(72*t+8*(1-np.exp(-t*20))))*.48+noise*.13)*e
  else:x=(sweep*.17+high*.14+tone(t,f,'bell')*.11)*e
  if prefix=='P':x=x+np.roll(x,int(.09*SR))*.34+np.roll(x,int(.19*SR))*.22;x[:int(.008*SR)]*=np.linspace(0,1,int(.008*SR))
  if prefix=='V07Hit':x+=tone(t,f*.52,'bell')*np.exp(-t*24)*.22
  wav(prefix+n,x)
# Spell / gameplay sounds, each a distinct pitch pattern and duration.
cue={'Coin':(880,.18),'KeyPickup':(740,.45),'Chest':(392,.60),'ChestReveal':(523,.5),'Rune':(660,.65),'CageOpen':(180,.48),'MirrorTurn':(410,.15),'Door':(100,.65),'Jump':(390,.19),'Dash':(240,.34),'Grab':(125,.18),'Hit':(220,.18),'Hurt':(120,.35),'FoeDeath':(95,.4),'FoeSwing':(200,.24),'FoeCast':(330,.40),'Warn':(700,.38),'BossStrike':(75,.65),'ImpactPower':(95,.5),'CastFlame':(180,.55),'CastFrost':(790,.48),'CastStorm':(420,.50),'Sword':(340,.23),'Spell':(400,.45),'Defeat':(146,.95),'Victory':(392,1.55)}
for j,(n,(f,dur)) in enumerate(cue.items()):
 t=np.arange(int(SR*dur))/SR;r=np.random.default_rng(500+j);e=env(t,.012,dur*.38);noise=r.normal(0,1,len(t));freq=f*(1+.4*np.sin(t/dur*math.pi));x=tone(t,f,'bell')*.21*e+np.sin(2*np.pi*np.cumsum(freq)/SR)*.12*e
 if n in ['Door','CageOpen','Grab','BossStrike','ImpactPower','Hurt','FoeDeath','Hit','FoeSwing','Dash','CastFlame','CastStorm']:x+=noise*.13*e
 if n in ['Coin','KeyPickup','Chest','ChestReveal','Rune','Victory']:
  for k,ratio in enumerate([1.25,1.5,2]):
   delay=int(dur*.17*(k+1)*SR);z=t[:len(t)-delay];x[delay:]+=tone(z,f*ratio,'bell')*env(z,.008,dur*.25)*.13
 wav(n,x)
print('v08 original graphics and audio saved; existing GUIDs preserved')
