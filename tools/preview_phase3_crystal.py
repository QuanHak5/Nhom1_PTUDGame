from PIL import Image,ImageDraw,ImageFont
from pathlib import Path
import json
p=Path(__file__).resolve().parents[1];a=p/'Assets/Resources/Art';g=json.loads((p/'docs/PHASE3_CRYSTAL_GRAPH.json').read_text());W,H=1840,560;im=Image.new('RGBA',(W,H),(11,19,37,255));d=ImageDraw.Draw(im);f='/usr/share/fonts/truetype/dejavu/DejaVuSans.ttf';fb='/usr/share/fonts/truetype/dejavu/DejaVuSans-Bold.ttf';font=lambda n,b=False:ImageFont.truetype(fb if b else f,n)
S=29;OX=50;OY=377;X=lambda x:round(OX+x*S);Y=lambda y:round(OY-y*S)
def sprite(n,x,y,w,h):
 src=Image.open(a/(n+'.png')).convert('RGBA').resize((max(1,round(w*S)),max(1,round(h*S))),Image.Resampling.NEAREST);im.alpha_composite(src,(X(x-w/2),Y(y+h/2)))
def floor(l,r,y,depth):
 tex=Image.open(a/'P3Stone.png').convert('RGBA').resize((29,29),Image.Resampling.NEAREST);ww=X(r)-X(l);hh=max(1,round(depth*S));b=Image.new('RGBA',(ww,hh));
 for u in range(0,ww,29):
  for v in range(0,hh,29):b.paste(tex,(u,v))
 im.alpha_composite(b,(X(l),Y(y)));d.line((X(l),Y(y),X(r),Y(y)),fill=(111,165,185),width=3)
def text(x,y,t,fill='#d9efff',n=13):d.text((X(x),Y(y)),t,font=font(n,True),fill=fill,anchor='mm')
d.text((48,25),'HANG PHA LÊ  /  LEVEL 03',font=font(29,True),fill='#e6f5ff');d.text((50,65),'v0.13.2   •   Sơ đồ bố cục theo tọa độ source + PNG thực   •   Không phải ảnh Unity',font=font(16),fill='#8da8be')
for i,x in enumerate([4.7,14.5,28.8,40,51.2]):
 base=-1.4 if i==3 else 0;sprite('P3Landmark'+str(i),x,base+3.35,6,5.6)
 for j in range(3):sprite('P3Crystal'+str(j%2),x-2.8+j*2.8,base+.55,.95,1.2)
 sprite('DTorch',x-1.6,base+2.9,.4,.8)
for l,r,y in g['surfaces']:
 if y>0:
  for j in range(int(l)+1,int(r),3):sprite('P3Arch',j,y-1.1,2.65,2)
 floor(l,r,y,.22 if y>0 else .8 if y<0 else 1)
for x,lo,hi in [(8.6,0,2.4),(16.4,0,2.4),(26.6,0,2.4),(31.4,0,2.4),(36.65,-1.4,0),(43.35,-1.4,0),(54.1,0,2.4)]:
 for j in range(round((hi-lo)*4)+1):
  yy=Y(lo+j*.25);d.line((X(x-.2),yy,X(x+.2),yy),fill='#b89a66',width=2)
 for dx in [-.2,.2]:d.line((X(x+dx),Y(lo),X(x+dx),Y(hi)),fill='#b89a66',width=2)
for b in g['boxes']:
 x,y=b['spawn'];tx,ty=b['seal'];sprite('DBox'+b['rune'],x,y+.48,.96,.96);sprite('DSeal'+b['rune'],tx,ty,1.25,.32);text(x,y+1.18,b['id']);d.line((X(x+.6),Y(y+.23),X(tx-.6),Y(ty+.23)),fill='#66b6d4',width=1)
sprite('DCage',28.5,.7,1.38,1.5);sprite('DKey',30.1,3.05,.47,.38);sprite('DMirror',31.2,.92,.58,.58);sprite('DMirror',33.1,.92,.58,.58);sprite('V08Target',17.6,1.35,.66,.66);sprite('P3Station',30,.56,.72,1.12);sprite('P3Station',39.8,-.84,.72,1.12);sprite('P3Lift',45.9,.1,2.15,.2);sprite('DPortal',58,1.1,1.7,2.25)
for x in [23.4,55.4]:d.line((X(x),Y(0),X(x),Y(5.8)),fill='#b99b67',width=4)
for x in range(X(36),X(44),13):d.line((x,Y(0),min(x+8,X(44)),Y(0)),fill='#77dfff',width=3)
for x,y,t in [(12.5,4.45,'KHO THIÊN VĂN'),(29,4.45,'KHO CHÌA'),(40,1.5,'CẦU BĂNG (khóa)'),(45.9,3.4,'LIFT'),(51,4.45,'SẢNH CỔNG'),(40,-2.65,'HỒ NGẦM')]:text(x,y,t,'#90c8de',14)
d.text((50,510),'B01/B02 mở phòng 2   •   K01 + gương mở B03   •   Sét cấp điện lift   •   Băng tạo cầu   •   B05 mở lối tắt và cổng cuối',font=font(17),fill='#cbdbe8')
im.convert('RGB').save(p/'docs/PHASE3_CRYSTAL_LAYOUT.png')
