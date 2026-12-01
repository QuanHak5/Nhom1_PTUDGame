from pathlib import Path
from PIL import Image,ImageDraw,ImageFont
import sys
p=Path(__file__).resolve().parents[1];A=p/'Assets/Resources/Art';o=Path(sys.argv[1]) if len(sys.argv)>1 else p/'docs';o.mkdir(exist_ok=True)
font='/usr/share/fonts/truetype/dejavu/DejaVuSans-Bold.ttf';f=ImageFont.truetype(font,24);sm=ImageFont.truetype(font,15)
styles=['P16','R1O1','R1O2','R1O3'];names=['ROYAL GUARD','DRAGON PLATE','CRYSTAL GUARD','THUNDER LORD']
def compose(pre,k,hair=0,menu=False,cape=None):
 im=Image.open(A/f'{pre}Cape{cape or k}.png').convert('RGBA');im.alpha_composite(Image.open(A/f'{pre}{"MenuBody" if menu else "Hero"}{k}.png'))
 if k.startswith('Idle'):im.alpha_composite(Image.open(A/f'P16Hair{k}_{hair}.png'))
 return im
out=Image.new('RGB',(1000,676),'#131c2a');d=ImageDraw.Draw(out);d.text((24,18),'RC4 | FOUR ARMOR SILHOUETTES',font=f,fill='#f6dfae');d.text((24,50),'Actual source sprites, nearest-neighbor preview; not Unity gameplay',font=sm,fill='#a9bace')
for idx,pre in enumerate(styles):
 x=20+idx*245;d.rounded_rectangle((x,84,x+226,650),radius=12,fill='#1e2b3b',outline='#44536a');d.text((x+12,98),names[idx],font=sm,fill='#e3d0a0')
 for row,(k,menu,label) in enumerate([('Idle0',True,'Menu / sword'),('Run3',False,'Run pose'),('Carry3',False,'Carry pose')]):
  im=compose(pre,k,menu=menu).resize((168,168),Image.Resampling.NEAREST);out.paste(im,(x+28,116+row*173),im);d.text((x+12,270+row*173),label,font=sm,fill='#a9bace')
out.save(o/'BPA_RC4_Armor_Preview.png')
frames=[]
for i in range(48):
 im=Image.new('RGB',(896,278),'#151e2d');d=ImageDraw.Draw(im);d.text((12,8),'RC4 | ARMOR IDLE LOOPS • source frames, not Play Mode',font=sm,fill='#e3d0a0')
 for j,pre in enumerate(styles):
  p0=compose(pre,'Idle'+str((i//2)%8),i%12,True,'Idle'+str((i//3)%8)).resize((224,224),Image.Resampling.NEAREST);im.paste(p0,(j*224,32),p0);d.text((j*224+12,255),names[j],font=sm,fill='#e3d0a0')
 frames.append(im)
frames[0].save(o/'BPA_RC4_Armor_Animation.gif',save_all=True,append_images=frames[1:],duration=90,loop=0,disposal=2)
