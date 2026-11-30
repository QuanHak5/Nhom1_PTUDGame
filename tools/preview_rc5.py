from pathlib import Path
from PIL import Image,ImageDraw,ImageFont
import sys
P=Path(__file__).resolve().parents[1];A=P/'Assets/Resources/Art';O=Path(sys.argv[1]) if len(sys.argv)>1 else P/'docs'; O.mkdir(exist_ok=True)
font='/usr/share/fonts/truetype/dejavu/DejaVuSans-Bold.ttf';f=ImageFont.truetype(font,28);sm=ImageFont.truetype(font,16)
styles=['P16','R1O1','R1O2','R1O3'];names=['AURELIAN WARDEN','INFERNAL DRAKE','GLACIAL ORACLE','TEMPEST SHOGUN'];colors=['#e8c382','#ff9d52','#9ce9ff','#d9a1ff']
def load(n):return Image.open(A/(n+'.png')).convert('RGBA')
def compose(j,key,fx,menu=False,fxon=True,cape=None):
 pre=styles[j];im=Image.new('RGBA',(112,112));
 if fxon:im.alpha_composite(load(f'RC5Regalia{j}Back{fx}'))
 im.alpha_composite(load(pre+'Cape'+(cape or key)));im.alpha_composite(load(pre+('MenuBody' if menu else 'Hero')+key));
 if fxon:im.alpha_composite(load(f'RC5Regalia{j}Front{fx}'))
 return im
out=Image.new('RGB',(1400,804),'#101722');d=ImageDraw.Draw(out);d.text((30,22),'RC5  /  ELEMENTAL REGALIA',font=f,fill='#f2d7a4');d.text((30,62),'Actual integrated sprites • 3× nearest-neighbor • not Unity gameplay',font=sm,fill='#a8b6c7')
for j in range(4):
 x=18+j*345;d.rounded_rectangle((x,105,x+334,782),radius=12,fill='#1b2939',outline='#3a4e60');d.text((x+16,120),names[j],font=sm,fill=colors[j]);im=compose(j,'Idle0',j*3,True).resize((336,336),Image.Resampling.NEAREST);out.paste(im,(x-1,145),im);d.text((x+16,482),'Idle / equipped sword',font=sm,fill='#aab9cc');
 for k,key in enumerate(['Run3','Carry3']):
  im=compose(j,key,4,False).resize((168,168),Image.Resampling.NEAREST);out.paste(im,(x+k*165,540),im);d.text((x+10+k*165,720),key,font=sm,fill='#aab9cc')
out.save(O/'BPA_RC5_Regalia_Preview.png')
frames=[]
for i in range(32):
 im=Image.new('RGB',(896,276),'#172433');d=ImageDraw.Draw(im);d.text((12,7),'RC5 • actual layered idle frames, not Play Mode',font=sm,fill='#e9d5ac')
 for j in range(4):
  p=compose(j,'Idle'+str((i//2)%8),i%16,True,cape='Idle'+str((i//3)%8)).resize((224,224),Image.Resampling.NEAREST);im.paste(p,(j*224,29),p);d.text((j*224+9,255),names[j],font=sm,fill=colors[j])
 frames.append(im)
frames[0].save(O/'BPA_RC5_Regalia_Animation.gif',save_all=True,append_images=frames[1:],duration=90,loop=0,disposal=2)
