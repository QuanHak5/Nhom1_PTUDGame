from pathlib import Path
from PIL import Image,ImageDraw
import hashlib,uuid,csv,re,math
root=Path(__file__).resolve().parents[1]; a=root/'Assets/Resources/Art'
meta=(a/'V12Ladder.png.meta').read_text(); rows=[]
def save(im,name):
 f=a/(name+'.png');im.save(f);guid=uuid.uuid5(uuid.NAMESPACE_URL,'boxpusher/rc2/'+name).hex
 (a/(name+'.png.meta')).write_text(re.sub(r'(?m)^guid: .*$', 'guid: '+guid,meta,count=1));rows.append([str(f.relative_to(root)),hashlib.sha256(f.read_bytes()).hexdigest(),guid])
# Seamless double vine strand with staggered leaves. Original 24x32 dimensions/PPU preserve repeat scale.
im=Image.new('RGBA',(24,32));d=ImageDraw.Draw(im)
for x,phase in [(8,0),(15,math.pi)]:
 pts=[(int(round(x+2.4*math.sin(2*math.pi*y/32+phase))),y) for y in range(32)]
 d.line(pts,fill='#182e20',width=5);d.line(pts,fill='#48743b',width=3);d.line([(x-1,y) for x,y in pts],fill='#7d9c4a',width=1)
 for y in ([4,14,24] if phase==0 else [8,18,28]):
  px=pts[y][0];sign= -1 if (y//10)%2==0 else 1
  poly=[(px,y),(px+sign*5,y-3),(px+sign*8,y-2),(px+sign*7,y+2),(px+sign*3,y+4)]
  d.polygon(poly,fill='#385d36',outline='#203f2a');d.line([(px,y+1),(px+sign*6,y-1)],fill='#8aad59')
save(im,'RC2Vine')
colors={'Wood':(241,190,100),'Stone':(190,190,205),'Flame':(255,103,63),'Frost':(85,213,255),'Storm':(201,118,255),'Wind':(102,230,178),'Light':(255,225,107),'Shadow':(147,113,192),'Magnet':(255,113,125)}
for n,c in colors.items():
 for on in [False,True]:
  im=Image.new('RGBA',(32,40));d=ImageDraw.Draw(im)
  d.polygon([(3,32),(8,28),(24,28),(29,32),(29,37),(3,37)],fill='#141b28',outline='#ae9471');d.rectangle((5,33,26,35),fill='#4c5869');d.line((5,36,26,36),fill='#263648')
  d.polygon([(8,28),(8,21),(12,17),(20,17),(24,21),(24,28)],fill='#303b4e',outline='#b49b70');d.ellipse((12,18,20,26),fill='#141c27',outline='#91a2b6');d.ellipse((14,20,18,24),fill='#5b6b7f')
  end=(25,7) if on else (7,7)
  d.line([(16,22),end],fill='#172130',width=6);d.line([(16,22),end],fill='#a4afbe',width=3);d.line([(16,22),(end[0]-1,end[1])],fill='#edf0d7',width=1)
  x,y=end;d.polygon([(x,y-5),(x+5,y),(x,y+5),(x-5,y)],fill=c,outline='#202433');d.point((x-1,y-2),fill='#ffffff')
  d.rectangle((11,30,20,33),fill='#172130');d.rectangle((12,31,19,32),fill=c if on else tuple(int(v*.35) for v in c))
  if on:d.point((10,31),fill=c);d.point((21,31),fill=c)
  save(im,'RC2Lever'+n+('On' if on else 'Off'))
with (root/'docs/RC2_ASSETS.csv').open('w',newline='') as f:
 w=csv.writer(f);w.writerow(['path','sha256','guid']);w.writerows(rows)
