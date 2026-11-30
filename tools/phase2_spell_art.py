"""Pixel-art spell textures, directional flames / crystalline floor / branched lightning."""
from pathlib import Path
from PIL import Image,ImageDraw,ImageFilter
import math,random,re,uuid,csv,hashlib
P=Path(__file__).resolve().parents[1];A=P/'Assets/Resources/Art';D=P/'docs';meta=(A/'CFImpactFlame0.png.meta').read_text();rows=[]
def save(n,i):
 p=A/(n+'.png');i.save(p,optimize=True);m=p.with_suffix('.png.meta');m.write_text(re.sub(r'(?m)^guid: [a-f0-9]+','guid: '+uuid.uuid5(uuid.NAMESPACE_URL,'BPA/phase2/spell/'+n).hex,meta,count=1));rows.append([n,str(p.relative_to(P)),*i.size,hashlib.sha256(p.read_bytes()).hexdigest(),'spell'])
def poly(d,p,c):d.polygon([(round(x),round(y)) for x,y in p],fill=c)
def line(d,p,c,w=1):d.line([(round(x),round(y)) for x,y in p],fill=c,width=w)
def glow(im,color):
 a=im.getchannel('A').filter(ImageFilter.GaussianBlur(4)).point(lambda a:min(125,int(a*.7)));b=Image.new('RGBA',im.size,color+(0,));b.putalpha(a);return Image.alpha_composite(b,im)
for e in ('Flame','Frost','Storm'):
 for f in range(8):
  im=Image.new('RGBA',(192,112));d=ImageDraw.Draw(im);t=f/7;envelope=math.sin(math.pi*(.15+.79*t));r=random.Random(29+f*17)
  if e=='Flame':
   # Expanding tongues: long taper, jagged hot rim, inner bright body, drifting embers.
   for j in range(11):
    x=14+j*15;h=(17+44*math.sin(j*.41+.35))*(.40+.60*envelope)*(.80+.20*math.sin(f*.8+j));y=86-(j%3)*4;lean=10+8*t+j*.5
    p=[(x-14,y+6),(x-9,y-6),(x-5,y-h*.5),(x+lean*.2,y-h*.72),(x+lean,y-h),(x+lean*.65,y-h*.30),(x+12,y-h*.45),(x+22,y+1),(x+9,y+9)]
    poly(d,p,'#8d251b');poly(d,[(x-8,y+3),(x-3,y-h*.36),(x+lean*.83,y-h*.86),(x+lean*.5,y-h*.25),(x+12,y-6),(x+17,y+4)],'#f96b1d');poly(d,[(x-4,y+4),(x+2,y-h*.26),(x+lean*.59,y-h*.64),(x+7,y-h*.13),(x+12,y+3)],'#ffc83f');line(d,[(x,y+3),(x+5,y-h*.18),(x+lean*.53,y-h*.48)],'#fff8cc',2)
    for z in range(3):
     xx=x+r.randint(-12,15)+8*t;yy=y-h*r.uniform(.3,1.35);d.rectangle((xx,yy,xx+r.randint(1,2),yy+2),fill='#ffb335')
   line(d,[(4,91),(42,94),(83,91),(129,96),(182,90)],'#ffb747',3);im=glow(im,(255,98,25))
  elif e=='Frost':
   for j in range(12):
    x=12+j*15;y=87+(j%2)*5;h=(20+42*(.5+.5*math.sin(j*1.2)))*min(1,.22+t*2.5);lean=(-1 if j%2 else 1)*(5+j%4*4);w=9+j%4
    poly(d,[(x-w,y),(x-w*.68,y-h*.45),(x+lean,y-h),(x+w*.65,y-h*.28),(x+w,y)],'#12508a');poly(d,[(x-w+2,y-1),(x-w*.5,y-h*.45),(x+lean,y-h),(x+2,y-h*.33),(x+1,y-2)],'#3cb8ed');poly(d,[(x+lean,y-h),(x+w*.65,y-h*.28),(x+w-2,y-1),(x+1,y-2)],'#9beafa');line(d,[(x+lean,y-h),(x+2,y-h*.33),(x+1,y-3)],'#efffff',2);line(d,[(x-w+1,y-1),(x+w,y-1)],'#a4edff',1)
    for z in range(3):
     xx=x+r.randint(-12,12);yy=y-h*r.uniform(.3,1.4);poly(d,[(xx-2,yy),(xx,yy-5),(xx+3,yy),(xx,yy+4)],'#9ceaff')
   line(d,[(5,92),(45,95),(91,91),(141,95),(185,91)],'#3bcfff',2);im=glow(im,(65,203,255))
  else:
   # branch paths with non-collinear segments, bright narrow discharge, secondary forks
   pts=[(6,63)]+[(j*21,57+12*math.sin(j*1.9+f*.6)+r.randint(-9,9)) for j in range(1,9)]+[(186,56)]
   line(d,pts,'#5b258b',13);line(d,pts,'#a448ff',8);line(d,pts,'#d8b4ff',4);line(d,pts,'#fff7ff',2)
   for j,(x,y) in enumerate(pts[1:-1]):
    for sign in (-1,1):
     path=[(x,y),(x+7,y+sign*13),(x-1,y+sign*23),(x+13,y+sign*(30+7*envelope))];line(d,path,'#8435e2',4);line(d,path,'#ead1ff',1);line(d,[path[2],(x-10,y+sign*31),(x-4,y+sign*40)],'#b877ff',1)
    d.rectangle((x-1,y-1,x+2,y+2),fill='#fff6ff')
   im=glow(im,(169,75,255))
  save('P2Spell'+e+'_'+str(f),im)
for f in range(4):
 im=Image.new('RGBA',(160,48));d=ImageDraw.Draw(im);r=random.Random(70+f);pts=[(1,24)]+[(j*20,24+r.randint(-9,9)) for j in range(1,8)]+[(158,24)];line(d,pts,'#762ac4',9);line(d,pts,'#c080ff',4);line(d,pts,'#fffaff',1)
 for x,y in pts[1:-1]:line(d,[(x,y),(x+6,y+r.choice([-1,1])*9),(x+13,y+r.choice([-1,1])*14)],'#d5a0ff',1)
 save('P2ChainStorm'+str(f),glow(im,(178,86,255)))
with (D/'PHASE2_SPELL_ASSETS.csv').open('w',newline='') as f:w=csv.writer(f);w.writerow(['name','path','width','height','sha256','kind']);w.writerows(rows)
sheet=Image.new('RGB',(820,360),'#101a30');d=ImageDraw.Draw(sheet);d.text((8,7),'ELEMENT SPELLS | actual runtime PNG frames',fill='white')
for j,e in enumerate(('Flame','Frost','Storm')):
 d.text((8,35+j*105),e,fill='white')
 for k,f in enumerate((0,2,4,6)):
  im=Image.open(A/f'P2Spell{e}_{f}.png');im.thumbnail((181,100));sheet.paste(im,(75+k*185,23+j*105),im)
sheet.save(D/'PHASE2_SPELL_PREVIEW.png');print(len(rows),'spell and chain sprites')
