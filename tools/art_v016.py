"""Original pixel raster art pass. Preserves the Phase2 pose canvas and anchors.
New art derives only from project-owned art, never reference screenshot pixels."""
from pathlib import Path
from PIL import Image,ImageDraw
import numpy as np, math, random, re, uuid
R=Path(__file__).resolve().parents[1]; A=R/'Assets/Resources/Art'
def save(im,n,template='P2HeroIdle0'):
    p=A/(n+'.png'); im.save(p,optimize=True)
    s=(A/(template+'.png.meta')).read_text(); s=re.sub(r'(?m)^guid: \w+','guid: '+uuid.uuid5(uuid.NAMESPACE_URL,'BPA-v016/'+n).hex,s); p.with_suffix('.png.meta').write_text(s)
# Material refinements preserve silhouette, transparency, and all authored anchors.
colors={'4c536e':'394e68','8a97ad':'778fa8','d8e7ed':'cde7f0','f9f8ec':'f5ffff','be8745':'c78f49','ffdb8a':'ffe6a5','2248a8':'193f96','6cd8fa':'93edff','262a46':'1d2840','10142a':'101929'}
def rgb(s):return tuple(bytes.fromhex(s))
for p in sorted(A.glob('P2Hero*.png')):
    im=Image.open(p).convert('RGBA'); ar=np.array(im); original=ar.copy()
    for a,b in colors.items():
        m=(original[:,:,:3]==rgb(a)).all(2)&(original[:,:,3]>0); ar[m,:3]=rgb(b)
    # Local bevels on metal: a small amount of deliberate edge emphasis, never expand silhouette.
    for y in range(1,111):
        for x in range(1,111):
            if not ar[y,x,3]:continue
            c=tuple(original[y,x,:3]); up=tuple(original[y-1,x,:3]); left=tuple(original[y,x-1,:3]);
            if c==rgb('8a97ad') and (up==rgb('4c536e') or left==rgb('262a46')): ar[y,x,:3]=(153,183,201)
            elif c==rgb('d8e7ed') and (x+2*y)%23==0:ar[y,x,:3]=(232,248,251)
    key=p.stem[6:]
    if key.startswith('Idle'):
        # Separate saturated blue head pixels in the upper portion; leave face/armor unchanged.
        yy,xx=np.indices(ar.shape[:2]); rr,gg,bb=original[:,:,0].astype(int),original[:,:,1].astype(int),original[:,:,2].astype(int)
        mask=(yy<34)&(bb>rr+24)&(bb>gg+5)&(original[:,:,3]>0)
        hair=np.zeros_like(ar);hair[mask]=ar[mask]; ar[mask]=0
        # Row-dependent hair tip deformation, root pinned near center and bottom.
        for j in range(12):
            h=Image.new('RGBA',im.size); t=j/12*math.tau
            for y in range(34):
                for x in range(112):
                    if not mask[y,x]:continue
                    weight=min(1,max(0,(32-y)/21))*min(1,abs(x-61)/17)
                    dx=round(2.6*weight*math.sin(t+y*.16));dy=round(1.5*weight*math.cos(t+x*.12))
                    if 0<=x+dx<112 and 0<=y+dy<112:h.putpixel((x+dx,y+dy),tuple(hair[y,x]))
            save(h,'P16Hair'+key+'_'+str(j))
    save(Image.fromarray(ar),'P16Hero'+key)
# Cape material with stitched edge retained. New independent scarf tail (root at right, free end left).
for p in A.glob('P2Cape*.png'):
    ar=np.array(Image.open(p).convert('RGBA'));orig=ar.copy()
    for a,b in {'101b4b':'101f42','244aa7':'234d9f','286cdb':'3476c4','579df2':'75c4ef','be8745':'c58c4f','ffdb8a':'ffe0a0'}.items():
        ar[(orig[:,:,:3]==rgb(a)).all(2)&(orig[:,:,3]>0),:3]=rgb(b)
    save(Image.fromarray(ar),'P16Cape'+p.stem[6:])
for j in range(12):
    im=Image.new('RGBA',(64,32));d=ImageDraw.Draw(im);t=j/12*math.tau
    pts=[(58,8),(47,8),(36,12+round(2*math.sin(t))),(23,13+round(4*math.sin(t-.7))),(8,11+round(5*math.sin(t-1.4))),(13,19+round(5*math.sin(t-1.4))),(25,21+round(4*math.sin(t-.7))),(39,19+round(2*math.sin(t))),(54,15)]
    d.polygon(pts,fill='#133a72',outline='#101929');d.line(pts[1:5],fill='#63a9df',width=2);d.line(pts[5:8],fill='#d6a960',width=1);save(im,'P16Scarf'+str(j))
# Pixel ambient animation modules, intentionally simple/small, with separate frames.
for typ in ['Ember','Snow','Leaf','Mote','Bubble','Fish','Rune','Spark','Dust','Wisp']:
  for k in range(8):
    im=Image.new('RGBA',(32,32));d=ImageDraw.Draw(im);t=k/8*math.tau
    if typ=='Ember':
      d.polygon([(15,7),(19,13),(18,19),(14,23),(11,18),(13,13)],fill=(240,92,32,160));d.polygon([(15,10),(17,16),(15,19),(13,16)],fill=(255,219,117,255));d.point((21,9+k%3),fill=(255,173,65,180))
    elif typ=='Snow':
      d.line((16,9,16,23),fill=(188,234,255,210));d.line((10,12,22,20),fill=(188,234,255,210));d.line((10,20,22,12),fill=(188,234,255,210));d.point((16,16),fill='white')
    elif typ=='Leaf':
      d.polygon([(8,16),(15,10+round(2*math.sin(t))),(24,12),(20,20),(13,22)],fill=(95,145,67,220));d.line((8,16,21,14),fill=(187,211,113,230));im=im.rotate(k*45,Image.Resampling.NEAREST)
    elif typ=='Fish':
      tail=round(3*math.sin(t));d.polygon([(5,16),(1,11+tail),(1,21-tail)],fill=(65,137,154,220));d.polygon([(5,16),(12,11),(22,12),(27,16),(22,20),(12,21)],fill=(103,185,193,220));d.line((9,14,22,14),fill=(185,235,224,230));d.point((23,15),fill=(11,45,63,255))
    elif typ=='Bubble':
      r=5+(k//4);d.ellipse((16-r,16-r,16+r,16+r),outline=(151,226,244,175));d.point((13,13),fill=(224,250,255,235))
    elif typ=='Rune':
      r=8;d.ellipse((8,8,24,24),outline=(189,143,255,160));d.polygon([(16,5),(27,16),(16,27),(5,16)],outline=(218,179,255,200));d.line((16,10,16,22),fill=(238,215,255,255));im=im.rotate(k*45,Image.Resampling.NEAREST)
    elif typ=='Spark':
      pts=[(10,4),(19,11),(14,16),(23,22),(15,29)];pts=[(x+round(2*math.sin(t+i)),y) for i,(x,y) in enumerate(pts)];d.line(pts,fill=(167,104,255,125),width=3);d.line(pts,fill=(237,217,255,255),width=1)
    elif typ=='Wisp':
      d.ellipse((8,10,24,25),fill=(130,84,180,52));d.polygon([(16,6),(22,15),(19,24),(12,23),(9,16)],fill=(190,114,235,120));d.ellipse((14,12,18,17),fill=(247,204,255,210))
    else:
      c=(243,199,117) if typ=='Dust' else (100,232,224);r=2+(k//4);d.ellipse((16-r,16-r,16+r,16+r),fill=(*c,200));d.point((16,16),fill=(255,255,255,255))
    save(im,'P16'+typ+str(k))
# Original crystal-specific scene enrichment: separate ruined arches, strata, clusters, and foreground silhouettes.
# Use previous project assets as base, never import references. Keep gameplay silhouette distinct from background.
import runpy
# Import helper definitions without executing the old generator's outputs.
src=(R/'tools/art_v015.py').read_text();exec(src[:src.index('def tile(')].replace('ROOT=Path(__file__).resolve().parents[1]','ROOT=R'),globals())
# restore save overwritten by helper, no old output touched
old_save=save
def save(im,n,template='P15FarCrystal'):
    p=A/(n+'.png');im.save(p,optimize=True);s=(A/(template+'.png.meta')).read_text();s=re.sub(r'(?m)^guid: \w+','guid: '+uuid.uuid5(uuid.NAMESPACE_URL,'BPA-v016/'+n).hex,s);p.with_suffix('.png.meta').write_text(s)
for i,(name,dark,rock,accent) in enumerate(P):
    r=random.Random(640+i);im=Image.open(A/f'P15Far{name}.png').convert('RGBA');layer=Image.new('RGBA',im.size);d=ImageDraw.Draw(layer)
    # Ruined architecture with staggered shapes; place at varied heights, avoid bright gameplay center.
    c=col(dark,rock,.40)
    if name in ('Crystal','Ice','Void'):
        for x,y,w,h in [(75,335,115,160),(435,365,146,185),(625,320,98,126)]:
            arch(d,x,y-h,w,h,c,r,12);d.rectangle((x+w*.52,y-12,x+w+10,y+5),fill=shift(c,-8))
        for j in range(18):
            x=r.randrange(0,W);y=r.randrange(320,430);spire(d,x,y,r.randrange(8,30),r.randrange(18,80),col(c,accent,.24),r)
    elif name=='Ember':
        for x in [80,325,590]:
            column(d,x,110+r.randint(-15,25),28,220,c,r);d.polygon([(x-15,330),(x+14,291),(x+45,330)],fill=shift(c,5));d.line((x+14,120,x+14,294),fill=col(c,accent,.38),width=2)
    elif name=='Storm':
        for x in [100,350,615]:
            d.ellipse((x-24,115,x+24,163),outline=col(c,accent,.45),width=3);d.polygon([(x,120),(x+17,139),(x,158),(x-17,139)],outline=col(c,accent,.45));d.line((x,163,x,315),fill=c,width=4)
    else:
        for x,y,w,h in [(60,345,105,170),(310,365,138,150),(570,330,115,145)]:
            arch(d,x,y-h,w,h,c,r,11)
            if name in ('Moss','Temple'):vines(d,x+w-16,y-h+w//2,65,col(c,accent,.29),r)
    layer.putalpha(layer.getchannel('A').point(lambda a:int(a*.72)));im=Image.alpha_composite(im,layer);save(im,'P16Far'+name,'P15Far'+name)
    # Foreground silhouette, noncolliding perimeter accents. Different materials by biome.
    fg=Image.new('RGBA',(W,H));d=ImageDraw.Draw(fg);cc=col(dark,rock,.27)
    for x in [0,18,45,W-45,W-18,W-1]:
        if name in ('Crystal','Ice','Void'):spire(d,x,H+10, r.randint(25,65),r.randint(48,100),col(cc,accent,.15),r)
        elif name in ('Moss','Temple'):
            for j in range(3):
                pts=[(x,H),(x+r.randint(-10,10),H-20),(x+r.randint(-20,20),H-55-r.randrange(20))];d.line(pts,fill=cc,width=3);d.line((pts[1],(pts[1][0]+r.randint(-22,22),pts[1][1]-16)),fill=cc,width=2)
        else:d.polygon([(x-18,H),(x-15,H-25),(x,H-43-r.randrange(20)),(x+20,H-22),(x+24,H)],fill=cc)
    save(fg,'P16Fore'+name,'P15Mid'+name)
print('v016 original art written')
# Six weapons: keep exact source alpha and grip geometry; enrich materials and generate 12-frame silhouette-aware auras.
weapons=['Sword','Staff','Bow','Spear','Saber','Axe']; elements=['Flame','Frost','Storm']
for w in weapons:
    base='AscGripBow' if w=='Bow' else 'V09Grip'+w
    for e in ['Arcane']+elements:
        original=base if e=='Arcane' else 'P2Material'+w+e
        ar=np.array(Image.open(A/(original+'.png')).convert('RGBA')); src=ar.copy(); h,wid=ar.shape[:2]
        yy,xx=np.indices((h,wid)); lum=src[:,:,:3].mean(2)
        # Preserve every source alpha; brighter metal facets, richer darks, slight warm/cool glints.
        for c in range(3):
            ar[:,:,c]=np.clip(src[:,:,c].astype(float)*(1.04+0.06*np.sin((xx+yy)*.11))+np.where(lum>170,4,0),0,255).astype('uint8')
        ar[:,:,3]=src[:,:,3];save(Image.fromarray(ar),'P16Material'+w+e,original)
    src=Image.open(A/(base+'.png')).convert('RGBA');m=np.array(src)[:,:,3];edge=(m>200)&((np.roll(m,1,0)<100)|(np.roll(m,-1,0)<100)|(np.roll(m,1,1)<100)|(np.roll(m,-1,1)<100));yy,xx=np.indices(m.shape);edge &= xx>(65 if w=='Bow' else 112)
    points=list(zip(*np.where(edge))); r=random.Random(300+weapons.index(w));anchors=r.sample(points,min(30,len(points)))
    for e in elements:
      for f in range(12):
        t=f/12*math.tau;im=Image.new('RGBA',(192,192));d=ImageDraw.Draw(im)
        for j,(y,x) in enumerate(anchors):
          s=math.sin(t+j*.73);k=math.cos(t+j*.49)
          if e=='Flame':
            height=7+round(5*(.5+.5*s));dx=round(4*k);d.polygon([(x-3,y+2),(x-4,y-3),(x+dx,y-height),(x+dx+2,y-height+5),(x+4,y-2),(x+3,y+2)],fill=(239,66,19,205));d.polygon([(x-1,y+2),(x+dx*.5,y-height*.64),(x+2,y-2)],fill=(255,193,58,245));d.point((x+1,y-2),fill=(255,245,189,255));
            if j%3==0:d.rectangle((x+dx,y-height-4,x+dx+1,y-height-3),fill=(255,148,55,180))
          elif e=='Frost':
            z=round(5+3*s);d.polygon([(x-3,y),(x+round(k*4),y-z),(x+4,y-1),(x+1,y+3)],fill=(74,182,236,200));d.line((x-1,y,x+round(k*4),y-z),fill=(208,251,255,255));
            if j%4==0:d.point((x+round(k*6),y-z-4),fill=(216,251,255,180))
          else:
            pts=[(x-1,y+2),(x+round(3*k),y-3),(x+round(-4*s),y-8),(x+round(5*k),y-12)];d.line(pts,fill=(152,75,250,155),width=3);d.line(pts,fill=(250,231,255,255));
            if j%4==0:d.line((pts[1],(pts[1][0]+5,pts[1][1]-4)),fill=(198,140,255,230))
        # Low alpha local glow behind crisp animation.
        glow=Image.new('RGBA',im.size,(255,108,29,0) if e=='Flame' else (65,191,246,0) if e=='Frost' else (153,83,255,0));glow.putalpha(im.getchannel('A').filter(ImageFilter.GaussianBlur(2)).point(lambda a:round(a*.42)));glow.alpha_composite(im);save(glow,'P16Aura'+w+e+str(f),'CFAura'+w+e+'0')
# Five authored crystal landmark silhouettes, hand-positioned architectural forms in original project palette.
for i in range(5):
    r=random.Random(1610+i);im=Image.new('RGBA',(384,352));d=ImageDraw.Draw(im)
    c=(35,69,88);light=(71,127,144);green=(38,94,85)
    if i in (0,2,4):
        aw=[270,220,310][[0,2,4].index(i)];x=(384-aw)//2;y=40 if i!=4 else 12
        arch(d,x,y,aw,340-y,c,r,24);column(d,x+18,y+aw//2,24,340-y-aw//2,shift(c,6),r);column(d,x+aw-42,y+aw//2,24,340-y-aw//2,shift(c,6),r)
        # broken frieze on the sides, glyphs on columns, moss drape.
        for side in [x+16,x+aw-24]:
            for z in range(y+aw//2+22,315,44):
                d.polygon([(side,z-9),(side+6,z),(side,z+9),(side-6,z)],outline=light);d.line((side,z-5,side,z+5),fill=light)
            vines(d,side,y+aw//2+6,75,green,r)
        if i==4:
            for x2 in [80,305]:spire(d,x2,326,42,95,(44,126,137),r)
    elif i==1:
        # Orrery: a broad carved pedestal, suspended rings, four vertical stone supports.
        for x in [45,112,248,315]:column(d,x,130,19,195,c,r)
        for rad in [63,78,96]:d.ellipse((192-rad,125-rad,192+rad,125+rad),outline=shift(c,20),width=4)
        for j in range(8):
            a=j*math.tau/8;cx=192+int(90*math.cos(a));cy=125+int(90*math.sin(a));d.polygon([(cx,cy-5),(cx+5,cy),(cx,cy+5),(cx-5,cy)],fill=light)
        d.polygon([(192,77),(215,125),(192,174),(169,125)],fill=(40,100,121),outline=light);d.line((192,77,192,174),fill=(90,170,181),width=2)
    else:
        # Broken submerged shrine and tall pillars surrounding the safe basin.
        for x,y,h in [(45,124,200),(104,181,143),(257,155,169),(319,82,242)]:column(d,x,y,26,h,c,r)
        arch(d,107,168,158,158,shift(c,-5),r,14)
    for j in range(17):
        x=r.randrange(25,360);y=r.randrange(306,350);ww=r.randrange(11,35);hh=r.randrange(5,14);stone(d,(x,y,ww,hh),shift(c,r.randrange(-10,10)),r)
    for x in [38,92,290,348]:
        for j in range(3):spire(d,x+r.randrange(-14,15),345-r.randrange(0,13),r.randrange(9,24),r.randrange(17,46),(35,102+r.randrange(15),119+r.randrange(15)),r)
    save(im,'P16CrystalLandmark'+str(i),'P3Landmark'+str(i))
# High-detail individual crystal cluster, with bright inner face and stone rubble.
for k in range(2):
    im=Image.new('RGBA',(128,128));d=ImageDraw.Draw(im);r=random.Random(919+k)
    for x,y,w,h in [(15,116,29,54),(40,118,34,86),(69,119,38,105),(99,120,28,57),(116,121,17,33)]:
        tip=x+r.randrange(-12,13);pts=[(x-w//2,y-5),(x-w//3,y-h*2//3),(tip,y-h),(x+w//2,y-h//3),(x+w//2,y-4)]
        d.polygon(pts,fill='#183d54',outline='#142b40');d.polygon([pts[0],pts[1],pts[2],(x+3,y-10)],fill='#247f9c');d.polygon([pts[2],pts[3],pts[4],(x+3,y-10)],fill='#15586f');d.polygon([pts[1],pts[2],(x+3,y-10)],fill='#46b9c7');d.line((pts[1],pts[2],pts[3]),fill='#9ff5eb',width=2);d.line((pts[2],(x+3,y-10)),fill='#c5fff3',width=1)
    for j in range(15):
        x=r.randrange(0,119);y=r.randrange(111,124);stone(d,(x,y,r.randrange(5,13),r.randrange(4,8)),(39,64,72),r)
    save(im,'P16CrystalCluster'+str(k),'P3Crystal'+str(k))
# An authored 12-frame torch flame on a wall bracket. Independent flame geometry, not color flicker alone.
for f in range(12):
    im=Image.new('RGBA',(64,112));d=ImageDraw.Draw(im);t=f/12*math.tau
    d.polygon([(22,62),(42,62),(39,83),(33,104),(28,104),(25,82)],fill='#4a2d31',outline='#1a1a2b');d.polygon([(23,65),(41,65),(38,73),(26,73)],fill='#9b7249');d.line((24,65,39,65),fill='#f6c87f',width=2);d.rectangle((22,75,42,79),fill='#c39760');
    q=round(5*math.sin(t));r=round(4*math.cos(t));outer=[(23,64),(18,52),(21,43),(16+q,24),(27,31),(31+q,8+r),(36,28),(45+r,17),(43,39),(49,49),(42,63)]
    d.polygon(outer,fill=(208,59,27,255));d.polygon([(25,63),(22,49),(28,36),(31+q,18),(36,41),(43,37),(44,53),(37,62)],fill=(255,139,31,255));d.polygon([(28,63),(27,53),(32+q//2,38),(37,49),(39,58),(34,64)],fill=(255,223,97,255));d.polygon([(30,62),(32,51),(36,62)],fill='#fff2c4');d.point((42+q,10+f%5),fill='#ffb65b');save(im,'P16Torch'+str(f),'DTorch0')
print('v016 aura, landmarks, crystals and torch generated')
# Terrain art with different surface treatments for each biome; same texture dimensions/PPU.
for i,(name,dark,rock,accent) in enumerate(P):
    r=random.Random(416+i);im=Image.new('RGBA',(64,64),(*shift(rock,-32),255));d=ImageDraw.Draw(im)
    if name in ('Ember','Void','Crystal','Moss','Ice','Temple'):
        # Offset polygonal blocks rather than identical rectangular courses.
        for row,y in enumerate(range(-12,64,16)):
            x=-18 if row%2 else -4
            while x<64:
                w=r.choice([17,21,25,30]);h=16;cc=shift(rock,r.randint(-18,10));pts=[(x+1,y+3),(x+4,y+1),(x+w-4,y+1),(x+w-1,y+4),(x+w-2,y+h-3),(x+w-5,y+h-1),(x+2,y+h-2),(x,y+8)];d.polygon(pts,fill=cc,outline=shift(cc,-20));d.line((pts[0],pts[1],pts[2],pts[3]),fill=shift(cc,23),width=1);d.line((pts[4],pts[5],pts[6]),fill=shift(cc,-18),width=1)
                for j in range(w//2):
                    px=x+r.randint(4,w-4);py=y+r.randint(4,h-4);d.point((px,py),fill=shift(cc,r.choice([-9,11,17])))
                if name in ('Crystal','Ice','Ember','Void') and r.random()<.55:
                    px=x+w//2;py=y+3;d.line((px,py,px-3,py+4,px+1,py+6,px-2,py+12),fill=col(cc,accent,.22),width=1)
                if name in ('Moss','Temple') and r.random()<.75:
                    for px in range(x+2,x+w-2,3):
                        py=y+2+r.randint(0,3);d.rectangle((px,py,px+2,py+1),fill=col(cc,accent,.25))
                x+=w
    else:
        for row,y in enumerate(range(-2,64,16)):
            x=-20*(row%2)
            while x<64:
                w=r.choice([21,32,39]);cc=shift(rock,r.randint(-16,9));stone(d,(x,y,w,16),cc,r)
                if name in ('Storm','Royal','Blood') and r.random()<.38:
                    px=x+w//2;py=y+7;d.polygon([(px,py-4),(px+4,py),(px,py+4),(px-4,py)],outline=col(cc,accent,.34));d.point((px,py),fill=col(cc,accent,.50))
                x+=w
    save(im,'P16Tile'+name,'P15Tile'+name)
    edge=Image.open(A/f'P15Edge{name}.png').convert('RGBA');d=ImageDraw.Draw(edge)
    for x in range(0,64,3):
        if name in ('Moss','Temple'):d.line((x,0,x+1,r.randrange(2,7)),fill=col(rock,accent,.48),width=1)
        elif name in ('Crystal','Ice','Ember','Storm','Void'):d.point((x,r.randint(1,4)),fill=col(rock,accent,.64))
        else:d.point((x,r.randint(1,5)),fill=shift(rock,28))
    save(edge,'P16Edge'+name,'P15Edge'+name)
# Menu portrait: same hero pose, but the arm and short display sword are anchored, not floating.
for i in range(8):
    im=Image.open(A/f'P16HeroIdle{i}.png').convert('RGBA');d=ImageDraw.Draw(im);b=round(1.5*math.sin(i/8*math.tau));sy=50+b;grip=(80,64+b)
    sword=Image.open(A/'P16MaterialSwordArcane.png').convert('RGBA').resize((94,94),Image.Resampling.NEAREST).rotate(68,Image.Resampling.NEAREST,expand=False)
    im.alpha_composite(sword,(grip[0]-47,grip[1]-47));d=ImageDraw.Draw(im)
    # elbow and gauntlet connecting grip and shoulder.
    d.polygon([(63,sy-1),(72,sy),(76,sy+7),(71,sy+12),(66,sy+9),(62,sy+5)],fill='#71869f',outline='#101929');d.line((64,sy+1,71,sy+2,74,sy+7),fill='#dceff3',width=2)
    d.polygon([(71,sy+7),(77,sy+9),(83,sy+11),(83,sy+16),(77,sy+17),(70,sy+12)],fill='#a0b5c5',outline='#101929');d.line((72,sy+9,79,sy+11),fill='#e0f0f3');d.rectangle((77,sy+12,82,sy+16),fill='#c89955');
    d.polygon([(44,sy),(49,sy+1),(52,sy+12),(47,sy+17),(42,sy+13)],fill='#526a85',outline='#101929');d.line((44,sy+2,47,sy+11),fill='#a1b9ce');save(im,'P16MenuBodyIdle'+str(i))
# Original flowing waterfall animation, decorative layer only. No water collision or swimming implied.
for f in range(12):
    im=Image.new('RGBA',(96,192));d=ImageDraw.Draw(im);r=random.Random(830);t=f/12
    d.polygon([(31,0),(59,0),(66,39),(55,90),(68,151),(79,191),(16,191),(28,148),(23,95),(36,43)],fill=(33,104,132,72))
    for j in range(11):
        x=32+j*3;ph=r.random();yy=int((t+ph)%1*192);length=22+r.randrange(17,46);c=(92,193,210,105+j%3*22);d.line((x,yy-length,x+int(3*math.sin(j)),yy),fill=c,width=1+j%2);d.line((x,yy-length+192,x,yy+192),fill=c,width=1+j%2)
    for j in range(12):
        a=(f+j*3)%12/12; x=48+int(math.sin(j*4.3)*a*39);y=181-int(a*18);d.ellipse((x,y,x+2,y+1),fill=(165,230,236,round(145*(1-a))))
    save(im,'P16FallWater'+str(f),'P3Landmark0')
print('terrain, menu body, and waterfall frames written')
# Action VFX polish. Each prior authored frame is retained as its silhouette/timing baseline.
# New inner-energy trails and accents are visual only, constrained to near the existing effect.
for p in sorted(list(A.glob('CFX*.png'))+list(A.glob('CFImpact*.png'))+[p for kind in ('Arrow','Orb','Wave') for p in A.glob('CF'+kind+'*.png')]):
    src=Image.open(p).convert('RGBA');arr=np.array(src);alpha=arr[:,:,3];yy,xx=np.where(alpha>210)
    if len(xx)==0:continue
    n=p.stem;e=next((e for e in ['Flame','Frost','Storm','Arcane'] if e in n),'Arcane');t=int(n[-1]);seed=int.from_bytes(n.encode()[:8],'little')%100000
    r=random.Random(seed);im=src.copy();d=ImageDraw.Draw(im);colors16={'Flame':((255,181,64,225),(255,247,192,255)),'Frost':((92,205,245,215),(220,255,255,255)),'Storm':((193,115,255,225),(250,235,255,255)),'Arcane':((104,191,247,215),(231,249,255,255))};c,hi=colors16[e]
    # Accent clusters follow the frame's opaque silhouette. No full-screen flashes.
    for j in range(12):
        k=(r.randrange(len(xx))+t*17)%len(xx);x=int(xx[k]);y=int(yy[k]);phase=t*.9+j*1.7
        if e=='Storm':
            pts=[(x,y),(x-2,y+int(3*math.sin(phase))),(x+2,y+int(4*math.cos(phase)))];d.line(pts,fill=c,width=1);d.point(pts[-1],fill=hi)
        elif e=='Frost':
            d.polygon([(x,y-3),(x+2,y),(x,y+2),(x-1,y)],fill=c);d.point((x,y-1),fill=hi)
        else:
            d.line((x-3,y+1,x+1,y-1),fill=c,width=1);d.point((x,y),fill=hi)
    save(im,'P16'+n,n)
print('action, projectile and impact effect variants written')
# Small closing-eye layer; its position follows the original idle head pose.
for i in range(8):
    im=Image.new('RGBA',(112,112));d=ImageDraw.Draw(im);b=round(1.5*math.sin(i/8*math.tau));d.rectangle((65,24+b,68,26+b),fill='#eac19f');d.line((65,25+b,68,25+b),fill='#544054',width=1);save(im,'P16BlinkIdle'+str(i),'P2HeroIdle0')
