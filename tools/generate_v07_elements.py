from pathlib import Path
from PIL import Image,ImageDraw
import math,re,uuid
root=Path(__file__).resolve().parents[1];a=root/'Assets/Resources/Art';meta=(a/'DBoxWood.png.meta').read_text()
def save(im,n):
 p=a/(n+'.png');im.save(p);p.with_suffix('.png.meta').write_text(re.sub(r'guid: [a-f0-9]+','guid: '+uuid.uuid5(uuid.NAMESPACE_URL,'bpa-v07-element/'+n).hex,meta))
colors={'Wind':'#64dcb0','Light':'#ffe07a','Shadow':'#a28bd2','Magnet':'#f27885'}
def glyph(d,rune,x,y,k,c):
 def line(coords,w=2):d.line([(x+int(px*k),y+int(py*k)) for px,py in coords],fill=c,width=max(1,int(w*k)))
 if rune=='Wind':
  for yy in (-5,0,5):line([(-8,yy),(3,yy),(7,yy-3),(5,yy-6),(2,yy-6)])
 elif rune=='Light':
  d.ellipse((x-4*k,y-4*k,x+4*k,y+4*k),outline=c,width=max(1,int(2*k)))
  for t in range(0,360,45):line([(5*math.cos(math.radians(t)),5*math.sin(math.radians(t))),(9*math.cos(math.radians(t)),9*math.sin(math.radians(t)))])
 elif rune=='Shadow':d.polygon([(x-2*k,y-9*k),(x+6*k,y-6*k),(x+9*k,y+1*k),(x+4*k,y+8*k),(x-5*k,y+7*k),(x+1*k,y+1*k)],fill=c)
 else:line([(-7,-7),(-7,4),(-4,8),(4,8),(7,4),(7,-7)],3);line([(-8,-7),(-4,-7)],3);line([(4,-7),(8,-7)],3)
for rune,c in colors.items():
 im=Image.new('RGBA',(32,32));d=ImageDraw.Draw(im);d.rectangle((0,0,31,31),fill='#172333');d.rectangle((2,2,29,29),fill=c);d.rectangle((5,5,26,26),fill='#263349',outline='#d9c5a0',width=1);glyph(d,rune,16,16,.86,c)
 for x,y in [(3,3),(28,3),(3,28),(28,28)]:d.rectangle((x-1,y-1,x+1,y+1),fill='#e9e3c9')
 save(im,'DBox'+rune)
 im=Image.new('RGBA',(32,32));d=ImageDraw.Draw(im);d.ellipse((1,1,30,30),fill='#243044',outline=c,width=2);glyph(d,rune,16,16,1,c);save(im,'DIcon'+rune)
 im=Image.new('RGBA',(48,12));d=ImageDraw.Draw(im);d.rectangle((0,1,47,11),fill='#202b3a',outline=c,width=2);d.rectangle((5,3,42,6),fill=c);save(im,'DSeal'+rune)
 im=Image.new('RGBA',(24,56));d=ImageDraw.Draw(im);d.rectangle((3,1,21,54),fill='#30394d',outline=c,width=2)
 for y in (12,29,46):glyph(d,rune,12,y,.65,c)
 save(im,'V07Barrier'+rune)
im=Image.new('RGBA',(24,56));d=ImageDraw.Draw(im);d.polygon([(1,0),(22,0),(19,18),(24,35),(20,55),(0,55),(3,31)],fill='#6caad4',outline='#d4f4ff');d.line((5,3,13,18,9,30,17,45,15,53),fill='#d4f4ff',width=2);save(im,'V07BarrierMelt')
