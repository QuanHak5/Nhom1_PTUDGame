from pathlib import Path
from PIL import Image,ImageDraw
import hashlib,uuid,re,csv,wave,random,math,struct
p=Path(__file__).resolve().parents[1];a=p/'Assets/Resources/Art';aud=p/'Assets/Resources/Audio';rows=[]
weapons=['Sword','Staff','Bow','Spear','Saber','Axe']
for i,w in enumerate(weapons):
 im=Image.new('RGBA',(96,96));d=ImageDraw.Draw(im);col=[(113,211,255),(187,138,253),(126,218,161),(156,224,249),(244,127,232),(255,168,86)][i];d.polygon([(12,2),(84,2),(94,12),(94,84),(84,94),(12,94),(2,84),(2,12)],fill=(12,23,44,255),outline=col+(255,),width=2);d.rectangle((7,7,88,88),outline=(58,76,100,255));
 fx=Image.open(a/f'CFX{w}Arcane2_4.png').convert('RGBA');fx=fx.crop(fx.getbbox());fx.thumbnail((80,66),Image.Resampling.NEAREST);im.alpha_composite(fx,((96-fx.width)//2,(82-fx.height)//2));
 obj=Image.open(a/f'DShop{w}.png').convert('RGBA');obj=obj.crop(obj.getbbox());obj.thumbnail((38,38),Image.Resampling.NEAREST);im.alpha_composite(obj,(5,53));d.polygon([(76,80),(84,72),(91,80),(84,88)],fill=col+(255,));out=a/f'P5Special{w}.png';im.save(out);meta=(a/f'DShop{w}.png.meta').read_text();out.with_suffix('.png.meta').write_text(re.sub(r'guid: [0-9a-f]+','guid: '+uuid.uuid5(uuid.NAMESPACE_URL,'BPA.Phase5.'+w).hex,meta,count=1));rows.append((out.relative_to(p).as_posix(),hashlib.sha256(out.read_bytes()).hexdigest()))
# short original synthetic stone footstep, low amplitude, deterministic
rng=random.Random(701);rate=22050;out=aud/'P5Step.wav';samples=[];low=0
for i in range(int(rate*.105)):
 t=i/rate;low=.82*low+.18*rng.uniform(-1,1);env=math.exp(-t*42)*min(1,t/.002);sample=(.42*low+.14*math.sin(2*math.pi*(112*t-180*t*t)))*env;samples.append(int(32767*sample))
with wave.open(str(out),'wb') as f:f.setparams((1,2,rate,0,'NONE','not compressed'));f.writeframes(struct.pack('<'+'h'*len(samples),*samples))
meta=(aud/'Grab.wav.meta').read_text();out.with_suffix('.wav.meta').write_text(re.sub(r'guid: [0-9a-f]+','guid: '+uuid.uuid5(uuid.NAMESPACE_URL,'BPA.Phase5.Step').hex,meta,count=1));rows.append((out.relative_to(p).as_posix(),hashlib.sha256(out.read_bytes()).hexdigest()))
with (p/'docs/PHASE5_ASSETS.csv').open('w') as f:writer=csv.writer(f);writer.writerow(['path','sha256']);writer.writerows(rows)
