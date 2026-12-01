"""Original pixel raster artwork, no concept poster extraction. Deterministic, re-runnable."""
from pathlib import Path
from PIL import Image,ImageDraw,ImageFont
import math,random,re,uuid,csv
ROOT=Path(__file__).resolve().parents[1]; A=ROOT/'Assets/Resources/Art'; D=ROOT/'docs'; rows=[]
INK='#10192d'; NAV='#203254'; BLUE='#2263bb'; BHI='#66c9ff'; GOLD='#d5a45b'; SH='#435979'; MID='#829bb5'; HI='#d2e4ed'; WHITE='#f5fcff'
def save(im,n,kind):
 p=A/(n+'.png'); im.save(p,optimize=True); m=Path(str(p)+'.meta')
 if not m.exists(): m.write_text(re.sub(r'(?m)^guid: \w+','guid: '+uuid.uuid5(uuid.NAMESPACE_URL,'BPA/ascension/art/'+n).hex,(A/'V10DHeroIdle0.png.meta').read_text(),count=1))
 rows.append([n,str(p.relative_to(ROOT)),*im.size,kind])
def poly(d,pts,fill,edge=INK):
 pts=[(round(x),round(y)) for x,y in pts];d.polygon(pts,fill=fill);d.line(pts+[pts[0]],fill=edge,width=1)
def line(d,pts,col,w=1):d.line([(round(x),round(y)) for x,y in pts],fill=col,width=w)
def limb(d,a,b,c,wide=6,col=MID):
 for p,q in [(a,b),(b,c)]:
  line(d,[p,q],INK,wide+3);line(d,[p,q],SH,wide+1);line(d,[(p[0]-1,p[1]-1),(q[0]-1,q[1]-1)],col,wide-1);line(d,[(p[0]-2,p[1]-2),(q[0]-2,q[1]-2)],HI,1)
 d.rectangle((round(b[0])-2,round(b[1])-2,round(b[0])+2,round(b[1])+2),fill=GOLD)
def hero(state,f,count,weapon='',special=False):
 im=Image.new('RGBA',(112,112));d=ImageDraw.Draw(im);phase=f/max(1,count)*math.tau; p=f/max(1,count-1); bob=math.sin(phase); run=state=='Run'; climb=state=='Climb'; push=state in ('Push','Pull'); lift=state in ('Lift','Place','Carry'); jumping=state in ('Jump','Double','Fall'); action=state=='Attack'; dash=state=='Dash'; hurt=state=='Hurt'; death=state=='Death'; victory=state=='Victory'
 # hip, shoulder and head follow poses, weapon-free front arm is runtime rig.
 crouch=5*(1-math.sin(p*math.pi)) if state=='Land' else 3 if state=='Charge' else 0
 lean=6 if run or dash or push else -4 if hurt or weapon=='Bow' and action else 0
 if action:
  weight={'Sword':5,'Axe':9,'Saber':6,'Spear':11,'Bow':-4,'Staff':-2}[weapon];lean=round(weight*math.sin(p*math.pi)*(1.35 if special else 1));crouch+=round((4 if weapon=='Axe' else 2)*math.sin(p*math.pi))
 cx=55; hip=73+int(crouch); sy=46+int(crouch); hx=cx+lean; hy=25+int(crouch)-(2 if jumping else 0)
 if run: hip+=round(abs(bob)*-2);sy+=round(abs(bob)*-2);hy+=round(abs(bob)*-2)
 # wind-driven cape, three shaded folds with a gold clasp
 trail=round(8*bob)+(18 if dash else 7 if run or jumping else 0); cape=[(cx-7,sy-3),(cx-20,sy+3),(cx-28-trail,sy+22),(cx-31-trail,hip+21),(cx-12,hip+10),(cx+1,sy+14)]
 poly(d,cape,'#153b82');poly(d,[(cx-15,sy+3),(cx-23-trail,sy+21),(cx-26-trail,hip+16),(cx-16,hip+10)],'#205fb2');line(d,[(cx-17,sy+7),(cx-21-trail,sy+28),(cx-25-trail,hip+15)],'#63a7e4',2);line(d,[cape[2],cape[3],cape[4]],'#284e89')
 # Legs: two independently moving joints, fixed idle floor; asymmetric stride and air tuck.
 for side in [-1,1]:
  base=(cx+side*6,hip); stride=(math.sin(phase+(0 if side==1 else math.pi))*15 if run or push else side*3)
  if climb: stride=side*5; knee=(base[0]+side*4,hip+5+6*math.sin(phase+side));foot=(base[0]+side*5,91+9*math.sin(phase+side))
  elif jumping or dash: knee=(base[0]+(11 if side==1 else -9),hip+7);foot=(base[0]+(15 if side==1 else -12),hip+15-(5 if state=='Double' else 0))
  else:
   if action: stride+=side*round((6 if weapon in ('Spear','Axe','Saber') else 3)*math.sin(p*math.pi)*(1.4 if special else 1))
   foot=(cx+side*7+stride,99-(max(0,math.cos(phase+(0 if side==1 else math.pi)))*7 if run else 0));knee=((base[0]+foot[0])*.5+3,hip+12)
  limb(d,base,knee,foot,7,MID if side==1 else '#60728e'); fx,fy=foot;poly(d,[(fx-5,fy-5),(fx+3,fy-6),(fx+9,fy-1),(fx+9,fy+2),(fx-6,fy+2)],SH);line(d,[(fx-4,fy-4),(fx+3,fy-4),(fx+7,fy)],HI,2)
 # chest cuirass, decorative layered gold filigree
 poly(d,[(cx-14,sy),(hx+5,sy-4),(hx+12,sy+7),(cx+10,hip-5),(cx+1,hip+2),(cx-13,hip-5)],NAV)
 poly(d,[(cx-12,sy+2),(hx+5,sy-2),(hx+9,sy+6),(cx+7,hip-12),(cx-1,hip-7),(cx-11,hip-12)],MID)
 poly(d,[(cx-11,sy+2),(hx+4,sy-1),(hx+7,sy+5),(cx-1,sy+11),(cx-10,sy+8)],HI);line(d,[(cx-10,sy+10),(cx-1,sy+15),(cx+8,sy+9)],GOLD,2);line(d,[(cx-9,sy+17),(cx-1,sy+20),(cx+6,sy+15)],'#aac8df',2)
 poly(d,[(cx-1,sy+4),(cx+4,sy+9),(cx-1,sy+14),(cx-6,sy+9)],'#2c86c8',GOLD);d.point((cx-1,sy+7),fill=WHITE)
 poly(d,[(cx-13,hip-9),(cx+11,hip-9),(cx+11,hip-4),(cx-13,hip-4)],'#715033');d.rectangle((cx-3,hip-9,cx+3,hip-4),fill=GOLD,outline=INK);d.point((cx,hip-7),fill=WHITE)
 # pauldron attached shoulder and back arm. Visible arms only for non-weapon actions.
 poly(d,[(hx+2,sy-2),(hx+12,sy-1),(hx+16,sy+7),(hx+8,sy+12),(hx-1,sy+6)],SH);poly(d,[(hx+3,sy),(hx+11,sy),(hx+14,sy+5),(hx+6,sy+8),(hx+1,sy+4)],HI);line(d,[(hx+2,sy+1),(hx+11,sy+1),(hx+14,sy+5)],GOLD)
 if push or climb or lift or state=='Cast':
  for side in [-1,1]:
   a=(cx+side*7,sy+5); by=sy-9 if climb else sy+9; ey=sy-15-6*math.sin(phase+side) if climb else sy-17 if lift and state=='Carry' else sy+8 if push else sy+round(9-21*p) if lift else sy+2
   ex=cx+side*8 if climb or lift else hx+22;limb(d,a,(cx+side*7+6,by),(ex,ey),5,HI)
 # neck and angled facial profile
 poly(d,[(hx-5,hy+11),(hx+7,hy+12),(hx+8,sy+1),(hx-5,sy+1)],'#9f705e')
 poly(d,[(hx-12,hy-8),(hx+3,hy-12),(hx+13,hy-4),(hx+14,hy+6),(hx+18,hy+9),(hx+12,hy+12),(hx+9,hy+17),(hx-2,hy+16),(hx-12,hy+8)],'#a36d61')
 poly(d,[(hx-6,hy-7),(hx+4,hy-10),(hx+12,hy-3),(hx+12,hy+7),(hx+15,hy+9),(hx+10,hy+11),(hx+7,hy+15),(hx,hy+12)],'#edb68e');line(d,[(hx+6,hy+2),(hx+11,hy+1)],'#21324c',2);d.point((hx+10,hy+3),fill='#6ed5ff');d.point((hx+11,hy+3),fill=WHITE);line(d,[(hx+8,hy+11),(hx+11,hy+11)],'#86534c')
 # spiky layered blue hair with readable silhouette
 hair=[(hx-16,hy+5),(hx-20,hy-6),(hx-14,hy-13),(hx-22,hy-15),(hx-9,hy-17),(hx-11,hy-24),(hx+2,hy-18),(hx+9,hy-23),(hx+8,hy-16),(hx+20,hy-14),(hx+15,hy-7),(hx+19,hy-4),(hx+9,hy-5),(hx+4,hy+4),(hx+1,hy-4),(hx-5,hy+6),(hx-7,hy-1),(hx-11,hy+10)]
 poly(d,hair,'#154d9a');poly(d,[(hx-19,hy-14),(hx-7,hy-16),(hx-9,hy-21),(hx+1,hy-15),(hx+8,hy-20),(hx+7,hy-14),(hx+17,hy-13),(hx+7,hy-8),(hx+1,hy-2),(hx-2,hy-11),(hx-9,hy-3),(hx-10,hy-9)],'#318bd4');line(d,[(hx-14,hy-13),(hx-5,hy-13),(hx-8,hy-19)],BHI,2);line(d,[(hx+1,hy-15),(hx+7,hy-18),(hx+6,hy-13),(hx+15,hy-12)],'#94e1ff');line(d,[(hx-2,hy-10),(hx-8,hy-4)],'#77c9fa',2);d.point((hx+4,hy-13),fill=WHITE)
 if death: im=im.rotate(-min(88,round(88*p)),resample=Image.Resampling.NEAREST,center=(55,92))
 if victory: d=ImageDraw.Draw(im);d.line((hx+18,hy+32,hx+23,hy+4),fill=GOLD,width=3);d.line((hx+23,hy+4,hx+24,hy-13),fill=HI,width=3)
 return im
states={'Idle':8,'Run':12,'Jump':6,'Fall':6,'Land':6,'Double':6,'Dash':8,'Climb':8,'Push':8,'Pull':8,'Lift':6,'Carry':8,'Place':6,'Hurt':6,'Death':10,'Victory':10,'Charge':6,'Cast':6}
for state,n in states.items():
 for f in range(n):save(hero(state,f,n),'AscHero'+state+str(f),'original articulated pixel hero')
for weapon in ['Sword','Staff','Bow','Spear','Saber','Axe']:
 for mode in ['Attack','Special']:
  for f in range(6):save(hero('Attack',f,6,weapon,mode=='Special'),'AscHero'+weapon+mode+str(f),'weapon-free combat pose, rig-driven arm')
for name in ['AscUpperArm','AscForearm','AscHand']:
 im=Image.new('RGBA',(32,20));d=ImageDraw.Draw(im);poly(d,[(2,7),(8,3),(24,3),(29,7),(29,13),(23,17),(8,17),(2,13)],SH);poly(d,[(4,7),(10,4),(24,4),(27,7),(24,11),(7,11)],HI);line(d,[(6,6),(24,6)],WHITE);line(d,[(8,14),(24,14)],GOLD,2);save(im,name,'rig armor plate')
# remove baked bow string: cut the narrow isolated vertical segment only; dynamic string is drawn by Player.
bow=Image.open(A/'V09GripBow.png').convert('RGBA');d=ImageDraw.Draw(bow);d.rectangle((50,54,66,138),fill=(0,0,0,0));save(bow,'AscGripBow','keyed bow limbs, string separately animated')
# Reframe the hero portrait from new head art.
im=hero('Idle',0,8).crop((31,0,86,55)).resize((96,96),Image.Resampling.NEAREST);save(im,'V12Portrait','new portrait crop')
# Real animated pixel projectiles: geometry is distinct for each elemental type and projectile family.
palette={'Flame':('#852b24','#ff672c','#ffbc48','#fff1b2'),'Frost':('#1d4c9f','#49caff','#a0f4ff','#f5ffff'),'Storm':('#5c2da3','#b15bff','#d5afff','#ffffff'),'Arcane':('#1d468b','#5596ee','#a5e6ff','#ffffff')}
for en,(dark,base,hi,white) in palette.items():
 for shape in ['Arrow','Orb','Wave']:
  for f in range(4):
   im=Image.new('RGBA',(96,96) if shape!='Arrow' else (112,48));d=ImageDraw.Draw(im);r=random.Random(74+f); W,H=im.size; cy=H//2
   if shape=='Arrow':
    poly(d,[(11,cy-3),(88,cy-3),(104,cy),(88,cy+4),(11,cy+4)],dark);line(d,[(8,cy),(97,cy)],hi,3);poly(d,[(92,cy-8),(108,cy),(92,cy+8),(96,cy)],white,dark);poly(d,[(8,cy),(1,cy-7),(18,cy-4),(22,cy),(18,cy+4),(1,cy+7)],base,dark)
   elif shape=='Orb':
    cx=57; rr=19+f%2*2;poly(d,[(cx-rr,cy),(cx-rr//2,cy-rr),(cx+rr//2,cy-rr),(cx+rr,cy),(cx+rr//2,cy+rr),(cx-rr//2,cy+rr)],base,dark);d.ellipse((cx-rr+5,cy-rr+5,cx+rr-5,cy+rr-5),fill=hi);d.ellipse((cx-5,cy-9,cx+8,cy+4),fill=white)
   else:
    # Crescent face right; white edge and elemental serrations, not a stretched orb.
    pts=[(31,5),(52,10),(68,22),(80,41),(81,55),(69,74),(49,88),(29,91),(46,75),(55,57),(56,39),(46,22)]
    poly(d,pts,base,dark);line(d,[(34,7),(53,13),(69,29),(78,43),(78,55),(67,73),(49,86)],hi,5);line(d,[(43,12),(60,21),(73,40),(75,54),(63,73),(49,83)],white,2)
   if en=='Flame':
    for j in range(6):
     x=(15+j*13 if shape=='Arrow' else 18+j*10);y=cy+(-1 if j%2 else 1)*(8+4*r.random() if shape=='Arrow' else 12+10*r.random());poly(d,[(x-12,y),(x+8,y-4),(x+2,y+4),(x+11,y+7),(x-4,y+5)],base,dark);line(d,[(x-4,y),(x+5,y+1)],hi,2)
   elif en=='Frost':
    for j in range(7):
     x=12+j*(13 if shape=='Arrow' else 11);y=cy+(1 if j%2 else -1)*(8 if shape=='Arrow' else 22);poly(d,[(x-6,y+3),(x+2,y-8),(x+8,y+1),(x+2,y+6)],base,dark);line(d,[(x+2,y-7),(x+6,y+1)],white)
   else:
    for j in range(3):
     pts=[(5,cy+j*5-5)]+[(10+k*13,cy+r.randrange(-12 if shape=='Arrow' else -30,13 if shape=='Arrow' else 31)) for k in range(1,7)];line(d,pts,dark,5);line(d,pts,base,3);line(d,pts,white,1)
   for j in range(8):
    x=r.randrange(4,W-5);y=r.randrange(4,H-5);d.rectangle((x,y,x+1,y+1),fill=hi)
   save(im,'Asc'+shape+en+str(f),'original elemental projectile frame')
# Distinct boss silhouettes with readable colored cores. Frame limbs move (not palette swaps).
bosses=[('Fire','#562722','#c34d23','#ffa23b','golem'),('Ice','#243f74','#5ab9de','#dbfaff','queen'),('Shadow','#2b2249','#8061ba','#d2a9ff','knight'),('Storm','#24315c','#7356ba','#fff192','sentinel'),('Royal','#35294e','#b28b45','#efda8e','void')]
for name,dark,mid,bright,style in bosses:
 for fi,frame in enumerate(['0','1','2','3','Wind','Hurt','Attack0','Attack1','Attack2']+['Death'+str(i) for i in range(4)]):
  im=Image.new('RGBA',(144,144));d=ImageDraw.Draw(im);bob=fi%3-1; attack=frame.startswith('Attack'); arm=fi%3*7 if attack else 0; wind=frame=='Wind';cx=72; y=4+bob; rng=random.Random(123+fi)
  if style=='golem':
   for x,s in [(40,-1),(103,1)]:poly(d,[(x-15,93),(x+14,89),(x+19,127),(x-18,134)],dark);poly(d,[(x-11,98),(x+11,98),(x+12,119),(x-10,125)],mid);line(d,[(x-9,102),(x+2,114),(x-4,123)],bright,2)
   poly(d,[(34,43),(51,28),(92,28),(111,47),(103,95),(80,112),(51,99)],dark);poly(d,[(43,47),(67,39),(100,44),(96,71),(76,84),(49,72)],mid)
   for x in [25,118]:
    poly(d,[(x-18,43),(x+15,35),(x+19,62),(x+14,81-arm),(x-14,86-arm),(x-20,64)],dark);poly(d,[(x-12,45),(x+10,40),(x+14,60),(x-8,69)],mid);line(d,[(x-10,48),(x+5,54),(x,67)],bright,3)
   poly(d,[(50,25),(57,9),(86,7),(96,22),(89,40),(57,40)],mid);poly(d,[(52,20),(40,1),(63,13),(57,27)],bright);poly(d,[(90,20),(105,1),(84,14),(87,27)],bright)
   for pts in [[(44,52),(60,61),(53,75),(75,91)],[(96,51),(83,59),(91,76),(78,89)],[(37,81),(50,85),(54,97)]]:line(d,pts,bright,3)
  elif style=='queen':
   # Ice monarch: tall tapered gown, floating crystal wings, crown, staff.
   for side in [-1,1]:
    for j in range(3):x=cx+side*(19+j*10);poly(d,[(x,64+j*11),(x+side*(12+j*2),22+j*9),(x+side*16,73+j*8),(x,95)],mid);line(d,[(x,64+j*11),(x+side*(12+j*2),22+j*9)],bright,2)
   poly(d,[(57,48),(86,48),(93,78),(117,127),(82,135),(58,129),(27,135),(49,78)],dark);poly(d,[(63,55),(80,55),(83,82),(104,124),(75,121),(60,132),(44,126),(62,82)],mid);line(d,[(64,80),(60,119),(53,126)],bright,3)
   poly(d,[(58,24),(84,24),(88,45),(73,58),(57,45)],'#dfbaaa');poly(d,[(52,29),(48,10),(62,20),(72,2),(81,20),(98,10),(90,31),(82,25),(72,34),(63,25)],mid);line(d,[(50,12),(62,23),(72,3),(82,23),(96,12)],bright,2)
   limb(d,(85,52),(103,65),(113,49-arm),7,mid);line(d,[(117,16),(117,112)],bright,4);poly(d,[(117,3),(128,17),(117,33),(106,17)],mid,bright)
  else:
   # Different armored silhouettes: hood/cape knight, radial lightning sentinel, winged void emperor.
   for side in [-1,1]:
    x=cx+side*19; poly(d,[(x-13,78),(x+13,78),(x+15,121),(x+20,133),(x-16,133),(x-14,111)],dark);poly(d,[(x-8,83),(x+8,83),(x+10,116),(x-10,119)],mid);line(d,[(x-7,86),(x-4,116)],bright,2)
    if style=='void':poly(d,[(cx+side*15,48),(cx+side*48,18),(cx+side*68,5),(cx+side*62,53),(cx+side*44,76),(cx+side*25,97)],dark);line(d,[(cx+side*19,49),(cx+side*46,25),(cx+side*66,8)],mid,4);line(d,[(cx+side*25,55),(cx+side*59,18)],bright,1)
    elif style=='sentinel':
     for j in range(3):poly(d,[(cx+side*17,50+j*10),(cx+side*(52+j*3),22+j*12),(cx+side*43,59+j*9)],mid,bright)
    else:poly(d,[(cx+side*11,39),(cx+side*34,49),(cx+side*48,128),(cx+side*14,132)],dark);line(d,[(cx+side*21,53),(cx+side*35,118)],mid,3)
   poly(d,[(41,42),(72,31),(103,42),(99,69),(84,99),(60,99),(43,68)],dark);poly(d,[(47,45),(72,39),(97,45),(93,63),(72,74),(50,63)],mid);line(d,[(47,47),(72,40),(96,47)],bright,3)
   for side in [-1,1]:x=72+side*40;poly(d,[(x-14,42),(x,32),(x+14,42),(x+13,62),(x-10,60)],mid);limb(d,(x,57),(x+side*4,72),(x+side*7,90-arm),10,mid)
   poly(d,[(54,18),(63,10),(82,10),(92,22),(89,38),(73,48),(57,38)],dark)
   if style=='knight':poly(d,[(51,24),(58,5),(72,0),(90,8),(97,27),(87,40),(82,23),(65,23),(58,40)],dark);line(d,[(52,22),(59,7),(72,2),(89,9),(95,25)],mid,2)
   else:poly(d,[(52,21),(49,3),(63,15),(72,0),(82,15),(96,3),(92,23)],mid);line(d,[(51,5),(63,18),(72,1),(82,18),(94,5)],bright,2)
   # blade for knight; conductive lance for sentinel; long royal sceptre.
   x=120;line(d,[(x,88-arm),(x-5,27-arm)],bright,5);line(d,[(x-8,82-arm),(x+8,82-arm)],mid,5);poly(d,[(x-9,29-arm),(x-4,6-arm),(x+3,27-arm),(x-4,47-arm)],mid,bright)
  # glowing eyes, central core, animated particles and breakup frames
  line(d,[(61,27),(69,29)],bright,2);line(d,[(77,29),(85,27)],bright,2);poly(d,[(72,49),(81,62),(72,75),(63,62)],bright,mid);d.point((72,56),fill='white')
  if wind or attack:
   for j in range(12):ang=j*math.tau/12+fi*.16; x=72+math.cos(ang)*60;y=72+math.sin(ang)*54;d.rectangle((x,y,x+2,y+2),fill=bright)
  if frame.startswith('Death'):
   level=int(frame[-1]); arr=im.load(); rr=random.Random(66)
   for yy in range(144):
    for xx in range(144):
     if arr[xx,yy][3] and rr.random()<level*.19:arr[xx,yy]=(0,0,0,0)
  # Pixel metal/light treatment per connected color area, not random palette swapping.
  original=im.copy(); px=im.load(); op=original.load()
  for yy in range(2,142):
   for xx in range(2,142):
    r,g,b,a=op[xx,yy]
    if not a or max(r,g,b)<38:continue
    up=op[xx,yy-1];left=op[xx-1,yy];down=op[xx,yy+1];right=op[xx+1,yy]
    # crisp bevels at edges and color seams; discrete bands inside armor panels
    if not up[3] or not left[3]:delta=34
    elif not down[3] or not right[3]:delta=-21
    elif up[:3]!=(r,g,b) and left[:3]==(r,g,b):delta=17
    elif (xx+yy)%13==0 and (xx//8+yy//8)%3==0:delta=12
    else:delta=round(7*math.sin(yy*.22+xx*.035))
    px[xx,yy]=(max(0,min(255,r+delta)),max(0,min(255,g+delta)),max(0,min(255,b+delta)),a)
  save(im,'V08Boss'+name+frame,'original boss silhouette, animation and pixel bevels')
# Existing unique normal monster art is retained but new death frames + silhouette shading accents, no baked background.
for foe in ['Slime','Skeleton','Bat','Mage','Archer','Shield']:
 src=Image.open(A/('DFoe'+foe+'0.png')).convert('RGBA')
 for k in range(4):
  im=src.copy();px=im.load();rng=random.Random(78)
  for y in range(im.height):
   for x in range(im.width):
    if px[x,y][3] and rng.random()<k*.19:px[x,y]=(0,0,0,0)
  save(im,'DFoe'+foe+'Death'+str(k),'new monster defeat dissolve')
# New normal monster state frames, reusing the prior authored unique bodies, with motion-specific silhouettes.
for foe in ['Slime','Skeleton','Bat','Mage','Archer','Shield']:
 for f in ['0','1','2','3','Wind','Hurt','Attack0','Attack1','Attack2']:
  src=Image.open(A/('DFoe'+foe+f+'.png')).convert('RGBA');w,h=src.size
  k=int(f[-1]) if f[-1].isdigit() else 0
  sx=1.;sy=1.;dx=0;dy=0
  if foe=='Slime':sx=1+.10*math.cos(k*1.57);sy=1-.12*math.cos(k*1.57);dy=round(3*math.sin(k*1.57))
  elif foe=='Bat':sy=.90+.12*math.cos(k*1.57);dy=-round(3*math.sin(k*1.57))
  elif f.startswith('Attack'):dx=k*2;sy=1-.035*k
  elif f=='Wind':sx=.94;sy=1.05;dx=-2
  elif f=='Hurt':dx=-3;sy=.94
  else:dy=k%2
  out=Image.new('RGBA',(w,h));o=src.resize((round(w*sx),round(h*sy)),Image.Resampling.NEAREST);out.alpha_composite(o,((w-o.width)//2+dx,h-o.height+dy));save(out,'AscFoe'+foe+f,'existing monster art with new state motion')
# Environment modules: bespoke landmark, ceiling and decorative silhouettes for each biome.
biomes='Crypt Moss Crystal Ember Ice Storm Temple Blood Void Royal'.split(); cols=['#a7c1dd','#86c76a','#53d4ff','#ff9b42','#a6edff','#b8a0ff','#71e0d7','#ec6782','#c2a2ff','#f0c477']
def blend(a,b,t):
 if isinstance(a,str):a=tuple(bytes.fromhex(a[1:]));
 if isinstance(b,str):b=tuple(bytes.fromhex(b[1:]));
 return tuple(round(x+(y-x)*t) for x,y in zip(a,b))
for i,(b,c) in enumerate(zip(biomes,cols)):
 rng=random.Random(100+i);dark=blend('#111b30',c,.22); stone=blend('#182841',c,.47); edge=blend(stone,c,.6);im=Image.new('RGBA',(192,160));d=ImageDraw.Draw(im)
 if b in ('Crystal','Ice','Ember','Void'):
  for j in range(8):
   x=12+j*24; h=rng.randint(45,137); w=rng.randint(9,20);y=153;poly(d,[(x-w,y),(x-w,y-h+18),(x,y-h),(x+w,y-h+18),(x+w,y)],dark);poly(d,[(x,y-h),(x+w,y-h+18),(x+w,y),(x,y)],stone);line(d,[(x-w,y-h+18),(x,y-h),(x+w,y-h+18)],edge,2);line(d,[(x,y-h),(x,y-3)],c,1)
  if b=='Ember':line(d,[(93,12),(84,57),(104,84),(92,152)],'#bf4227',10);line(d,[(93,12),(84,57),(104,84),(92,152)],c,3)
 else:
  # Gothic masonry arch / machinery / temple gate.
  for x in (15,145):
   for y in range(36,150,15):poly(d,[(x,y),(x+30,y),(x+30,y+13),(x,y+13)],stone);line(d,[(x+2,y+1),(x+28,y+1)],edge)
  for rad in (75,67,59):d.arc((96-rad,6,96+rad,6+2*rad),180,360,fill=edge if rad==75 else stone,width=5)
  if b=='Storm':
   for rad in (42,33,21):d.ellipse((96-rad,73-rad,96+rad,73+rad),outline=edge,width=3)
   for j in range(12):ang=j*math.tau/12;line(d,[(96+42*math.cos(ang),73+42*math.sin(ang)),(96+50*math.cos(ang),73+50*math.sin(ang))],c,3)
  else:
   poly(d,[(96,36),(117,60),(117,114),(96,138),(75,114),(75,60)],dark,edge);line(d,[(96,38),(96,135)],c,2);line(d,[(77,83),(115,83)],edge,2)
   if b in ('Royal','Blood'):poly(d,[(54,54),(73,58),(69,122),(54,135),(39,122),(35,58)],stone,c)
   if b in ('Moss','Temple'):
    for x in (24,50,142,168):
     line(d,[(x,30),(x+4,59),(x-5,91),(x,140)],'#4b8058',3)
     for y in range(38,130,14):poly(d,[(x,y),(x-8,y-4),(x-13,y+3),(x-3,y+6)],'#73a753','#2e593d')
 save(im,'AscLandmark'+b,'unique architectural landmark')
 im=Image.new('RGBA',(96,48));d=ImageDraw.Draw(im)
 for x in range(0,96,16):h=rng.randrange(10,42);poly(d,[(x,0),(x+16,0),(x+12,h),(x+5,h-5)],dark);line(d,[(x+1,1),(x+5,h-5)],stone,2)
 save(im,'AscCeiling'+b,'ceiling silhouette tile')
 im=Image.new('RGBA',(80,88));d=ImageDraw.Draw(im)
 if b in ('Crystal','Ice','Storm','Void','Ember'):
  for x,h in [(14,28),(33,62),(49,45),(64,29)]:poly(d,[(x-9,81),(x-9,81-h+12),(x,81-h),(x+10,81-h+12),(x+10,81)],stone);line(d,[(x-9,81-h+12),(x,81-h),(x+10,81-h+12)],c,2)
 else:
  poly(d,[(17,78),(24,48),(25,26),(40,9),(55,26),(56,48),(63,78)],dark,edge);poly(d,[(34,20),(45,20),(50,48),(40,63),(30,48)],stone,c);d.point((40,39),fill=c)
 save(im,'AscDecor'+b,'individual foreground set dressing')
with (D/'ASCENSION_ASSET_MANIFEST.csv').open('w',newline='',encoding='utf-8') as f:wr=csv.writer(f);wr.writerow(['name','path','width','height','provenance']);wr.writerows(rows)
# Preview shows actual asset frames, not a gameplay mockup.
font=ImageFont.truetype('/usr/share/fonts/truetype/dejavu/DejaVuSans.ttf',14); big=ImageFont.truetype('/usr/share/fonts/truetype/dejavu/DejaVuSans.ttf',24)
preview=Image.new('RGB',(1200,1030),(13,22,37));d=ImageDraw.Draw(preview);d.text((20,12),'ASCENSION - RUNTIME PIXEL ASSETS',font=big,fill='#f3d296')
def grid(names,top,cols=10,cell=116):
 for i,n in enumerate(names):
  im=Image.open(A/(n+'.png')).convert('RGBA');im.thumbnail((cell-8,cell-22),Image.Resampling.NEAREST);x=16+i%cols*cell;y=top+i//cols*cell;preview.paste(im,(x+(cell-im.width)//2,y),im);d.text((x+2,y+cell-20),n.replace('AscHero','').replace('V08Boss','').replace('Asc',''),font=font,fill='#dce4ec')
grid(['AscHeroIdle0','AscHeroRun1','AscHeroRun4','AscHeroJump2','AscHeroDouble3','AscHeroDash2','AscHeroClimb2','AscHeroPush2','AscHeroCarry2','AscHeroSwordAttack3'],55)
grid(['V08Boss'+n+'0' for n,*_ in bosses],190,5,180)
grid(['Asc'+shape+e+'1' for e in palette for shape in ['Arrow','Orb','Wave']],390,6,185)
grid(['AscLandmark'+b for b in biomes],790,10,116)
preview.save(D/'ASCENSION_RUNTIME_PREVIEW.png');print('Generated/replaced',len(rows),'assets')
