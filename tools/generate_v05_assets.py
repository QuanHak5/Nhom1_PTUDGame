from pathlib import Path
from PIL import Image,ImageDraw
import math,random,re,uuid,wave
import numpy as np
root=Path(__file__).resolve().parents[1]; art=root/'Assets/Resources/Art'; audio=root/'Assets/Resources/Audio'
meta=(art/'DHeroIdle0.png.meta').read_text(); ameta=(audio/'Jump.wav.meta').read_text()
def guid(n):return uuid.uuid5(uuid.NAMESPACE_URL,'bpa-v05-art/'+n).hex
def save(im,n):
 p=art/(n+'.png');im.save(p);p.with_suffix('.png.meta').write_text(re.sub(r'guid: [a-f0-9]+','guid: '+guid(n),meta))
def blank(w,h):return Image.new('RGBA',(w,h),(0,0,0,0))
ink='#172238'; steel='#cbdce8'; gold='#e8b651'; colors={'Sword':'#ffe0a0','Staff':'#bd83ff','Bow':'#8ce2a2','Spear':'#a3e1f6','Saber':'#ff9d6b','Axe':'#ff7066'}
for name,col in colors.items():
 for f in range(6):
  im=Image.open(art/f'DHeroPush{f%4}.png').convert('RGBA');d=ImageDraw.Draw(im); h=(40,25); angle=[-1.5,-1.1,-.5,.05,.65,1.0][f] if name not in ['Bow','Staff','Spear'] else [-.55,-.25,0,0,.1,.25][f]
  if name=='Bow':
   d.arc((37,9,54,42),-90,90,fill=gold,width=3);d.line((45,10,40-(2 if f<3 else 0),26,45,41),fill=steel,width=1);d.line((40,25,55,25),fill=col,width=2);d.polygon([(55,25),(51,23),(51,27)],fill=steel)
  else:
   L=15 if name in ['Sword','Saber'] else 18; tx=h[0]+L*math.cos(angle);ty=h[1]+L*math.sin(angle);nx=-math.sin(angle);ny=math.cos(angle)
   if name=='Spear':
    d.line((h[0]-10,h[1],tx,ty),fill=ink,width=4);d.line((h[0]-10,h[1],tx,ty),fill=gold,width=2);d.polygon([(tx+4*math.cos(angle),ty+4*math.sin(angle)),(tx-4*nx,ty-4*ny),(tx+4*nx,ty+4*ny)],fill=steel)
   elif name=='Staff':
    d.line((h[0]-4,h[1]+12,tx-8,ty-10),fill=gold,width=3);cx,cy=tx-8,ty-10;d.ellipse((cx-4,cy-4,cx+4,cy+4),fill=col,outline=ink);d.ellipse((cx-2,cy-2,cx+2,cy+2),fill='white')
   elif name=='Axe':
    d.line((h[0]-5,h[1]+4,tx,ty),fill=gold,width=3);d.polygon([(tx-6*nx,ty-6*ny),(tx+4*math.cos(angle)-6*nx,ty+4*math.sin(angle)-6*ny),(tx+5*math.cos(angle)+6*nx,ty+5*math.sin(angle)+6*ny),(tx+6*nx,ty+6*ny)],fill=steel,outline=ink)
   else:
    w=3 if name=='Saber' else 2;d.polygon([(h[0]-w*nx,h[1]-w*ny),(tx-w*nx,ty-w*ny),(tx+2*math.cos(angle),ty+2*math.sin(angle)),(tx+w*nx,ty+w*ny),(h[0]+w*nx,h[1]+w*ny)],fill=steel,outline=ink);d.line((h[0]-4*nx,h[1]-4*ny,h[0]+4*nx,h[1]+4*ny),fill=gold,width=2)
  if 2<=f<=3:
   if name not in ['Bow','Staff','Spear']:d.arc((23,2,55,50),-70,72,fill=col,width=2)
   else:d.line((45,24,55,24),fill=col,width=2)
  save(im,'DHeroW'+name+str(f))
 if name not in ['Bow','Staff']:
  im=blank(96,64);d=ImageDraw.Draw(im)
  if name=='Spear':
   for y in (25,32,39):d.polygon([(3,y),(86,y-2),(95,y),(86,y+2)],fill=col)
  elif name=='Axe':
   d.arc((3,3,93,60),0,180,fill=col,width=6);d.arc((12,8,84,54),5,175,fill='#fff1be',width=2)
   for x in range(12,90,16):d.polygon([(x,50),(x+4,33),(x+7,50)],fill=col)
  else:
   d.arc((2,1,93,61),-80,84,fill=col,width=7);d.arc((12,8,87,56),-72,74,fill='#fff7d7',width=2)
   if name=='Saber':d.arc((2,1,93,61),95,265,fill=col,width=6)
  save(im,'DWFX'+name)
for f in range(4):
 im=Image.open(art/f'DHeroRun{f*2}.png').convert('RGBA');d=ImageDraw.Draw(im);d.line((18,27,15,10),fill=steel,width=4);d.line((34,27,37,10),fill=steel,width=4);d.rectangle((13,7,18,12),fill=gold);d.rectangle((34,7,39,12),fill=gold);save(im,'DHeroCarry'+str(f))
for name in ['Slime','Skeleton','Bat','Mage','Guardian']:
 for state in ['Wind','Attack','Hurt']:
  base=Image.open(art/f'DFoe{name}0.png').convert('RGBA');im=blank(48,48)
  if state=='Wind':base=base.resize((44,42),Image.Resampling.NEAREST);im.alpha_composite(base,(2,6))
  elif state=='Attack':base=base.resize((48,46),Image.Resampling.NEAREST);im.alpha_composite(base,(0,1))
  else:im.alpha_composite(base,(-2,0))
  d=ImageDraw.Draw(im)
  if state=='Wind':d.line((12,4,24,1,36,4),fill='#fbd36b',width=2)
  if state=='Attack':d.arc((25,8,47,39),-75,85,fill='#f6a06e',width=3)
  if state=='Hurt':d.line((7,8,13,14,7,18),fill='#fff6d9',width=2)
  save(im,'DFoe'+name+state)
for n in ['DCoin','DKey','DCage','DMirror','DReceiver','DLiftMark','DChain','DArrow','DWarning']:
 im=blank(32,32);d=ImageDraw.Draw(im)
 if n=='DCoin':d.ellipse((5,3,26,28),fill='#8c4a1c');d.ellipse((7,4,24,26),fill=gold,outline='#fff19a',width=2);d.line((15,8,15,23),fill='#aa651c',width=3)
 elif n=='DKey':d.ellipse((2,8,14,20),outline=gold,width=4);d.line((12,14,29,14),fill=gold,width=4);d.line((23,14,23,22),fill=gold,width=3);d.line((28,14,28,19),fill=gold,width=3)
 elif n=='DCage':
  d.rectangle((1,1,30,30),outline=ink,width=4);d.rectangle((2,2,29,29),outline='#8595a8',width=2)
  for x in [7,13,19,25]:d.line((x,4,x,29),fill='#8595a8',width=2)
  d.rectangle((12,17,19,23),fill=gold,outline=ink)
 elif n=='DMirror':d.ellipse((3,3,29,29),fill=ink,outline=gold,width=2);d.line((8,24,24,8),fill='#c6f7ff',width=5);d.polygon([(25,5),(31,5),(31,11)],fill=gold)
 elif n=='DReceiver':d.polygon([(16,2),(29,16),(16,30),(3,16)],fill='#6dbad3',outline=gold);d.polygon([(16,5),(21,16),(16,27),(11,16)],fill='#c8fcff')
 elif n=='DLiftMark':d.polygon([(16,2),(29,15),(21,15),(21,29),(11,29),(11,15),(3,15)],fill=gold,outline=ink)
 elif n=='DChain':
  for y in range(0,32,8):d.ellipse((11,y,20,y+9),outline='#8792a1',width=2)
 elif n=='DArrow':d.line((1,16,28,16),fill='#e5cfad',width=3);d.polygon([(31,16),(23,10),(23,22)],fill=steel);d.polygon([(0,10),(7,16),(0,22)],fill=gold)
 else:
  for x in range(0,32,8):d.polygon([(x,29),(x+4,6),(x+8,29)],fill='#ff754f')
 save(im,n)
# Original synthesized SFX: differentiated envelopes, timbres and pitch curves.
profiles={'WSword':(.18,780,180),'WStaff':(.32,420,1050),'WBow':(.13,1250,420),'WSpear':(.16,980,260),'WSaber':(.24,640,160),'WAxe':(.32,190,65),'WeaponPower':(.58,260,1150),'BossStrike':(.53,100,42),'FoeSwing':(.18,420,130),'FoeDeath':(.27,340,95),'KeyPickup':(.28,620,1450),'ChestReveal':(.42,440,1320),'CageOpen':(.36,170,90),'MirrorTurn':(.19,540,820)}
for n,(dur,a,b) in profiles.items():
 rate=22050;t=np.arange(int(rate*dur))/rate;freq=a+(b-a)*t/dur;phase=np.cumsum(freq)*2*np.pi/rate;rng=np.random.default_rng(sum(map(ord,n)));env=np.minimum(1,t/.009)*np.maximum(0,1-t/dur)**1.6;noise=.12 if n in ['WAxe','BossStrike','FoeSwing','CageOpen'] else .045
 y=(np.sin(phase)*.30+np.sin(phase*1.99)*.095+rng.uniform(-1,1,len(t))*noise)*env;p=audio/(n+'.wav')
 with wave.open(str(p),'wb') as w:w.setnchannels(1);w.setsampwidth(2);w.setframerate(rate);w.writeframes((np.clip(y,-1,1)*32767).astype('<i2').tobytes())
 p.with_suffix('.wav.meta').write_text(re.sub(r'guid: [a-f0-9]+','guid: '+guid(n),ameta))
print('Created v0.5 weapon, carry, enemy, loot, mechanism sprites and original SFX.')
for name in ['Slime','Skeleton','Bat','Mage','Guardian']:
 for frame in range(3):
  im=Image.open(art/f'DFoe{name}Attack.png').convert('RGBA');d=ImageDraw.Draw(im);d.arc((15+frame*3,5,47,43),-85+frame*28,38+frame*33,fill=['#ffe38b','#ffaf72','#ff6b5c'][frame],width=2+frame);save(im,f'DFoe{name}Attack{frame}')
for i,name in enumerate(colors):
 rate=22050;dur=.48+i*.04;t=np.arange(int(rate*dur))/rate;f=180+i*120;freq=f+(800-i*80)*np.sin(np.pi*t/dur);phase=np.cumsum(freq)*2*np.pi/rate;env=np.minimum(1,t/.012)*np.maximum(0,1-t/dur)**1.2;rng=np.random.default_rng(i+800);y=(.3*np.sin(phase)+.12*np.sin(phase*.5)+.07*rng.uniform(-1,1,len(t)))*env;p=audio/('P'+name+'.wav')
 with wave.open(str(p),'wb') as w:w.setnchannels(1);w.setsampwidth(2);w.setframerate(rate);w.writeframes((np.clip(y,-1,1)*32767).astype('<i2').tobytes())
 p.with_suffix('.wav.meta').write_text(re.sub(r'guid: [a-f0-9]+','guid: '+guid('P'+name),ameta))
for name,col in colors.items():
 for f in range(6):
  im=Image.open(art/f'DHeroW{name}{f}.png').convert('RGBA');d=ImageDraw.Draw(im)
  if f in (1,2,3,4):
   d.arc((1,1,54,54),-85+f*12,120+f*12,fill=col,width=2)
   for j in range(3):
    x=42+j*4;y=9+((j*11+f*7)%35);d.rectangle((x,y,x+1,y+1),fill='#fff5bd')
  save(im,f'DHeroP{name}{f}')
for name,col in [('Flame','#ff823d'),('Frost','#78dcff'),('Storm','#cf9aff')]:
 for f in range(4):
  im=Image.open(art/f'DHeroCast{f}.png').convert('RGBA');d=ImageDraw.Draw(im);r=[3,5,8,4][f];cx,cy=46,19
  d.ellipse((cx-r,cy-r,cx+r,cy+r),fill=col,outline='#fff4c9',width=1)
  if name=='Flame':d.polygon([(cx-3,cy),(cx-1,cy-r-5),(cx+2,cy-r),(cx+4,cy),(cx,cy+3)],fill='#fff2a0')
  elif name=='Frost':
   for a in range(0,360,60):d.line((cx,cy,cx+r*math.cos(math.radians(a)),cy+r*math.sin(math.radians(a))),fill='white',width=1)
  else:d.line((cx-3,cy-r,cx+2,cy-2,cx-2,cy+1,cx+4,cy+r),fill='white',width=2)
  save(im,f'DHeroCast{name}{f}')
for i,name in enumerate(['CastFlame','CastFrost','CastStorm']):
 rate=22050;dur=.42;t=np.arange(int(rate*dur))/rate;rng=np.random.default_rng(i+910);freq=[240,850,420][i]+[180,-490,890][i]*t/dur;phase=np.cumsum(freq)*2*np.pi/rate;env=np.minimum(1,t/.01)*np.maximum(0,1-t/dur)**1.2;y=(.28*np.sin(phase)+.12*np.sin(phase*2.5)+[.12,.04,.17][i]*rng.uniform(-1,1,len(t)))*env;p=audio/(name+'.wav')
 with wave.open(str(p),'wb') as w:w.setnchannels(1);w.setsampwidth(2);w.setframerate(rate);w.writeframes((np.clip(y,-1,1)*32767).astype('<i2').tobytes())
 p.with_suffix('.wav.meta').write_text(re.sub(r'guid: [a-f0-9]+','guid: '+guid(name),ameta))
