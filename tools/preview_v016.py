"""Offline asset visualization only. Not a captured Unity play session."""
from pathlib import Path
from PIL import Image,ImageDraw,ImageFont
import math
R=Path(__file__).resolve().parents[1]; A=R/'Assets/Resources/Art'; D=R/'docs'
FONT='/usr/share/fonts/truetype/dejavu/DejaVuSans.ttf'; BOLD='/usr/share/fonts/truetype/dejavu/DejaVuSans-Bold.ttf'
def font(n,bold=False):return ImageFont.truetype(BOLD if bold else FONT,n)
def art(n):return Image.open(A/(n+'.png')).convert('RGBA')
def paste(im,src,pos,size=None):
 if size:src=src.resize(size,Image.Resampling.NEAREST)
 im.alpha_composite(src,pos)
def label(im,text,x,y,n=16,col='#b4c8d8',bold=False):ImageDraw.Draw(im).text((x,y),text,font=font(n,bold),fill=col)
# Independent runtime sprite clocks replicated in a diagram. No gameplay claim.
frames=[]
for f in range(48):
 t=f/12;im=Image.new('RGBA',(960,420),'#101a2c');d=ImageDraw.Draw(im)
 label(im,'BOX PUSHER  /  v0.16',22,15,22,'#e8d59e',True);label(im,'OFFLINE ANIMATION ASSET PREVIEW  •  NOT UNITY PLAY MODE',22,47,13,'#93aabf')
 for x in (20,250,484,718):d.rounded_rectangle((x,88,x+218,380),radius=9,fill='#1a2b40',outline='#3b5670')
 p=int(t*5)%8;c=int(t*4.1)%8;h=int(t*9)%12
 hero=Image.new('RGBA',(112,112));paste(hero,art('P16CapeIdle'+str(c)),(0,0));paste(hero,art('P16Scarf'+str(int(t*7)%12)),(27,36),(42,21));paste(hero,art('P16MenuBodyIdle'+str(p)),(0,0));paste(hero,art('P16HairIdle'+str(p)+'_'+str(h)),(0,0))
 eye=(t+.7)%8.7
 if eye<.11 or 4.1<eye<4.22:paste(hero,art('P16BlinkIdle'+str(p)),(0,0))
 paste(im,hero,(23,92),(212,212));d.line((48,296,210,296),fill='#546078',width=2);label(im,'HERO • IDLE',39,319,15,'#f3dc9c',True);label(im,'Hair / cape / scarf',39,343,12)
 for i,(w,e,display) in enumerate([('Sword','Flame','LỬA'),('Spear','Frost','BĂNG'),('Staff','Storm','SÉT')]):
  x=250+234*i;v=art('P16Material'+w+e);v.alpha_composite(art('P16Aura'+w+e+str(int(t*12)%12)));v=v.rotate(65 if w!='Staff' else 75,Image.Resampling.NEAREST,expand=False);paste(im,v,(x+5,94),(208,208));label(im,display+' • '+w.upper(),x+16,319,15,'#f3dc9c',True);label(im,'12-frame aura',x+16,343,12)
 label(im,'Actual project PNG layers  /  loop timing illustrated',22,394,12,'#91a6bc')
 frames.append(im.convert('RGB'))
frames[0].save(D/'V016_LIVING_PREVIEW.gif',save_all=True,append_images=frames[1:],duration=83,loop=0,optimize=True)
# Art module presentation: no false gameplay layout.
canvas=Image.new('RGBA',(1280,860),'#101a2b');d=ImageDraw.Draw(canvas)
label(canvas,'CRYSTAL DUNGEON  /  ENVIRONMENT ART PASS',32,18,27,'#ecd79e',True);label(canvas,'Asset composition • not a Unity screenshot',34,55,16,'#a9bdcc')
# background and decorative layers
scene=art('P16FarCrystal').resize((960,540),Image.Resampling.NEAREST);scene.alpha_composite(art('P15MidCrystal').resize((960,540),Image.Resampling.NEAREST));paste(scene,art('P16CrystalLandmark0'),(250,55),(310,285));paste(scene,art('P16FallWater5'),(205,30),(95,300));paste(scene,art('P16CrystalLandmark1'),(610,110),(250,230))
# a short visual platform sample assembled from original tiles; geometry illustrative only
for x in range(0,960,64):paste(scene,art('P16TileCrystal'),(x,452));paste(scene,art('P16EdgeCrystal'),(x,445),(64,12))
for x,y in [(85,342),(490,345),(818,340)]:paste(scene,art('P16CrystalCluster0' if x<600 else 'P16CrystalCluster1'),(x,y),(126,126))
for x in (290,740):paste(scene,art('P16Torch5'),(x,245),(50,87))
paste(scene,art('P16ForeCrystal'),(0,0),(960,540));paste(canvas,scene,(32,86))
# side columns: actual tile, edge, cluster, foreground details
for y,n,name in [(96,'P16TileCrystal','Terrain'),(255,'P16CrystalCluster1','Crystal cluster'),(427,'P16Torch5','Torch frame')]:
 d.rounded_rectangle((1020,y,1248,y+150),radius=8,fill='#17273b',outline='#41576a');src=art(n);src.thumbnail((120,120),Image.Resampling.NEAREST);paste(canvas,src,(1030,y+12));label(canvas,name,1150 if n=='P16Torch5' else 1033,y+126,13,'#d8dfe5')
for i,(n,lab) in enumerate([('P16CrystalLandmark0','Gate'),('P16CrystalLandmark1','Orrery'),('P16CrystalLandmark2','Vault'),('P16CrystalLandmark3','Basin'),('P16CrystalLandmark4','Exit shrine')]):
 x=32+244*i;d.rounded_rectangle((x,655,x+226,833),radius=8,fill='#192b3e',outline='#3c5567');src=art(n);src.thumbnail((180,142),Image.Resampling.NEAREST);paste(canvas,src,(x+(226-src.width)//2,664));label(canvas,lab,x+13,806,14,'#e1d6ab')
canvas.convert('RGB').save(D/'V016_CRYSTAL_ART_PREVIEW.png')
print('Preview files written (offline asset composites)')
