from PIL import Image,ImageDraw,ImageFont
from pathlib import Path
import json
p=Path(__file__).resolve().parents[1];a=p/'Assets/Resources/Art';data=json.loads((p/'docs/PHASE4_CAMPAIGN_GRAPH.json').read_text())
W,H=1400,1050;im=Image.new('RGB',(W,H),'#10182a');d=ImageDraw.Draw(im)
font='/usr/share/fonts/truetype/dejavu/DejaVuSans.ttf';bold='/usr/share/fonts/truetype/dejavu/DejaVuSans-Bold.ttf'
def f(n,b=False):return ImageFont.truetype(bold if b else font,n)
def t(x,y,txt,n=18,c='#d9e5f5',b=False):d.text((x,y),txt,font=f(n,b),fill=c)
def asset(name,x,y,w,h):
 v=Image.open(a/(name+'.png')).convert('RGBA').resize((max(1,int(w)),max(1,int(h))),Image.Resampling.NEAREST);im.paste(v,(int(x),int(y)),v)
t(36,22,'BOX PUSHER ADVENTURE  /  PHASE 4',29,b=True);t(36,65,'v0.13.3  ·  Sơ đồ blockout và tài nguyên thật, không phải ảnh gameplay Unity',18,'#9cb7cc')
for i,m in enumerate(data):
 top=120+i*345;baseline=top+218;X=54;scale=29 if i else 36
 def xp(x):return X+x*scale
 def yp(y):return baseline-y*scale
 def tile(l,r,y,texture):
  x=int(xp(l));end=int(xp(r));py=int(yp(y));v=Image.open(a/(texture+'.png')).convert('RGBA').resize((32,32),Image.Resampling.NEAREST)
  for x0 in range(x,end,32):im.paste(v.crop((0,0,min(32,end-x0),22)),(x0,py),v.crop((0,0,min(32,end-x0),22)))
 d.rounded_rectangle((28,top,1372,top+320),radius=10,fill='#19233a',outline='#394e66',width=2)
 t(48,top+12,'01  CỔNG LÃNG QUÊN  /  34 units' if i==0 else '02  TÀN TÍCH RÊU PHONG  /  44 units',22,b=True)
 for x in ([4.8,25] if i==0 else [5.3,31.5]):asset('P4CryptShrine' if i==0 else 'P4MossRoot',xp(x-2.75),yp(5.7),5.5*scale,5.7*scale)
 for l,r,y in m['floor']:tile(l,r,y,'V10TileCrypt' if i==0 else 'V10TileMoss')
 for x,lo,hi in ([(7.5,0,1.7),(11.5,0,1.7)] if i==0 else [(8.6,-1.35,0),(12.4,-1.35,0),(28.6,0,1.9),(34.4,0,1.9)]):asset('V12Ladder',xp(x)-6,yp(hi),12,(hi-lo)*scale)
 if i==0:
  asset('P4Bridge',xp(15),yp(0),2.4*scale,12);t(xp(15),baseline+25,'Cầu sau B01',14,'#e9bf79')
  d.ellipse((xp(10.1)-5,yp(1.7)-12,xp(10.1)+5,yp(1.7)-2),fill='#f5c46d');t(xp(9.3),yp(1.7)-30,'R01',14)
 else:
  t(xp(18),baseline+25,'Dash 3,2m',14,'#e9bf79');t(xp(8.4),yp(-1.35)+23,'Hầm R01',14,'#e9bf79');asset('DKey',xp(32)-12,yp(2.6),24,19);asset('DCage',xp(25.4)-20,yp(1.45),40,44)
 for b in m['box_positions']:
  x,y=b['spawn'];sx,sy=b['seal'];asset('DBoxWood',xp(x)-14,yp(y)-28,28,28);asset('DSealWood',xp(sx)-16,yp(sy)-5,32,9);t(xp(x)-15,yp(y)-48,b['id'][-3:],14,'#ffe2a4',True)
 for x in ([14.3,30] if i==0 else [17.3,40]):asset('DGate',xp(x)-9,yp(3.8),18,3.8*scale)
 asset('DPortal',xp(32 if i==0 else 42)-18,yp(2.25),36,2.25*scale)
 t(48,top+292,'Spawn → công tắc → Box → cầu/cửa → phòng 2 → Exit' if i==0 else 'Spawn → hầm rêu → Box → Dash → kho chìa → lồng → Box → Exit',16,'#9fc6d8')
t(36,820,'BOSS  /  ĐÒN THỨ BA MỚI',22,b=True)
for i,(label,art) in enumerate([('Golem Lửa','P4FireBurst'),('Nữ hoàng Băng','P4IceBurst'),('Kỵ sĩ Bóng tối','P4ShadowCut'),('Vệ binh Sấm','P4StormStrike'),('Chúa Tể Hư Vô','P4VoidBurst')]):
 x=50+i*270;d.rounded_rectangle((x,858,x+248,1018),radius=8,fill='#19233a',outline='#394e66');v=Image.open(a/(art+'.png'));w,h=v.size;sc=min(180/w,110/h);asset(art,x+124-w*sc/2,873,w*sc,h*sc);t(x+10,985,label,16,'#d9e5f5',True)
im.save(p/'docs/PHASE4_CAMPAIGN_PREVIEW.png')
