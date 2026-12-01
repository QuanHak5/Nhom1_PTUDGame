from PIL import Image,ImageDraw
from pathlib import Path
import random,re,uuid,csv,hashlib,math
root=Path(__file__).resolve().parents[1]; art=root/'Assets/Resources/Art'; rng=random.Random(1302); records=[]
template=(art/'V10TileCrystal.png.meta').read_text()
def save(name,im):
 p=art/(name+'.png');im.save(p); m=Path(str(p)+'.meta');m.write_text(re.sub(r'guid: [0-9a-f]+','guid: '+uuid.uuid5(uuid.NAMESPACE_URL,'bpa.phase3/'+name).hex,template,count=1));records.append((name,im.width,im.height,hashlib.sha256(p.read_bytes()).hexdigest()))
def canvas(w,h):
 im=Image.new('RGBA',(w,h));return im,ImageDraw.Draw(im)
def brick(d,x,y,w,h,base):
 r,g,b=base;d.rectangle((x,y,x+w-1,y+h-1),fill=(r,g,b));d.line((x+1,y+1,x+w-2,y+1),fill=(r+29,g+30,b+34));d.line((x+1,y+1,x+1,y+h-2),fill=(r+14,g+15,b+21));d.line((x+1,y+h-2,x+w-1,y+h-2),fill=(max(0,r-15),max(0,g-15),max(0,b-15)));d.line((x+w-1,y+2,x+w-1,y+h-2),fill=(max(0,r-20),max(0,g-20),max(0,b-20)))
 for _ in range(max(1,w*h//60)):
  xx=x+rng.randrange(2,max(3,w-2));yy=y+rng.randrange(2,max(3,h-2));d.point((xx,yy),fill=(r+12,g+13,b+18))
im,d=canvas(64,64);d.rectangle((0,0,63,63),fill=(17,23,42))
for y in range(0,64,16):
 for x in range(-16 if (y//16)%2 else 0,64,32):
  q=rng.randrange(-6,12);brick(d,x,y,31,15,(40+q,48+q,77+q))
save('P3Stone',im)
im,d=canvas(64,8);d.rectangle((0,0,63,7),fill=(24,37,58))
for x in range(0,64,16):
 brick(d,x,0,15,7,(66+rng.randrange(12),83,111));d.line((x+1,0,x+13,0),fill=(111,155,176));
 if x%32==0:d.line((x+2,1,x+6,1),fill=(49,122,110))
save('P3Edge',im)
im,d=canvas(48,128);d.rectangle((14,8,33,120),fill=(21,29,48));
for y in range(10,119,13):brick(d,15,y,18,12,(43,54,85));d.line((17,y+2,18,y+9),fill=(73,93,123))
for y in [0,8,114,121]:brick(d,3 if y in [0,121] else 8,y,42 if y in [0,121] else 32,7,(69,84,110))
save('P3Column',im)
im,d=canvas(128,100)
# voussoirs defined as individual wedge polygons, transparent arch opening
for j in range(14):
 t0=math.pi*j/14+.015;t1=math.pi*(j+1)/14-.015;mid=(t0+t1)/2
 def pt(t,r):return (round(64+math.cos(t)*r),round(67-math.sin(t)*r))
 poly=[pt(t0,61),pt(t1,61),pt(t1,43),pt(t0,43)];q=rng.randrange(-5,14);d.polygon(poly,fill=(48+q,58+q,91+q));d.line([pt(t0,60),pt(t1,60)],fill=(91+q,108+q,137+q),width=2);d.line([pt(t0,43),pt(t1,43)],fill=(22,31,56),width=2)
for x in [3,107]:
 for y in range(67,100,11):brick(d,x,y,18,11,(44,54,83))
save('P3Arch',im)
def crystals(n):
 im,d=canvas(64,80)
 for cx,cy,w,h in ([(13,72,10,37),(31,73,19,63),(47,74,12,42),(53,75,8,24)] if n==0 else [(18,72,15,50),(39,72,13,42),(29,72,8,26),(50,73,9,32)]):
  tip=(cx+rng.randrange(-4,5),cy-h);p=[(cx-w//2,cy-8),(cx-w//2,cy-h//2),tip,(cx+w//2,cy-h//2-3),(cx+w//2,cy-8),(cx,cy)];d.polygon(p,fill=(17,74,130));d.polygon([p[1],tip,(cx,cy-8),p[0]],fill=(38,139,184));d.polygon([tip,p[3],p[4],(cx,cy-8)],fill=(22,86,153));d.line([p[1],tip,p[3]],fill=(112,219,240),width=2);d.line([tip,(cx,cy-8)],fill=(162,237,249));d.point((tip[0],tip[1]),fill=(231,251,255))
 return im
for i in range(2):save('P3Crystal'+str(i),crystals(i))
im,d=canvas(96,20)
for i in range(260):
 x=rng.randrange(96);y=rng.randrange(2,18);d.rectangle((x,y,x+rng.randrange(1,4),y+rng.randrange(1,3)),fill=rng.choice([(17,58,58),(34,84,73),(55,111,83),(83,140,96)]))
save('P3Moss',im)
im,d=canvas(96,20);brick(d,0,0,96,19,(49,58,79));d.rectangle((3,3,92,7),fill=(109,139,148));d.rectangle((8,10,87,15),fill=(16,28,43))
for x in range(10,88,12):d.polygon([(x,10),(x+6,10),(x+2,15),(x-4,15)],fill=(185,141,68));
save('P3Lift',im)
im,d=canvas(48,72);d.polygon([(7,69),(10,52),(38,52),(41,69)],fill=(57,67,91));d.rectangle((14,30,34,55),fill=(83,91,113));d.polygon([(24,2),(40,26),(24,46),(8,26)],fill=(140,185,205));d.polygon([(24,2),(24,46),(8,26)],fill=(222,244,255));d.polygon([(24,2),(40,26),(24,46)],fill=(74,130,166));d.line((24,2,40,26,24,46,8,26,24,2),fill=(244,255,255),width=1);save('P3Station',im)
# Five architecturally different room landmarks, all independent transparent props.
for i in range(5):
 im,d=canvas(192,176);col=(25,35,66);accent=(38,54,87)
 if i in [0,2,4]:
  for x in [17,145]:
   for y in range(34,172,13):brick(d,x,y,29,12,(29,42,73))
  for k in range(16):
   t0=math.pi*k/16+.012;t1=math.pi*(k+1)/16-.012
   def pt(t,r):return(round(96+math.cos(t)*r),round(91-math.sin(t)*r))
   d.polygon([pt(t0,79),pt(t1,79),pt(t1,59),pt(t0,59)],fill=(36,48,79));d.line([pt(t0,78),pt(t1,78)],fill=(59,78,112),width=2)
 if i==1:
  for x,y,w in [(25,40,30),(76,13,40),(137,54,24)]:
   d.polygon([(x,y+16),(x+w//2,y),(x+w,y+16),(x+w,171),(x,171)],fill=col);d.line((x+w//2,y+2,x+w//2,167),fill=accent,width=2)
   for yy in range(y+32,169,24):d.rectangle((x+5,yy,x+w-6,yy+5),fill=(18,28,51))
 if i==2:
  for x in [48,75,103,130]:d.rectangle((x,78,x+4,170),fill=(55,66,94));d.rectangle((x,78,x+1,170),fill=(80,91,116))
  d.rectangle((42,79,151,85),fill=accent);d.rectangle((42,145,151,151),fill=accent)
 if i==3:
  for x,h in [(12,95),(41,73),(81,110),(127,80),(157,102)]:d.polygon([(x,0),(x+20,0),(x+10,h)],fill=col);d.line((x+2,0,x+10,h),fill=accent)
  for x in [9,52,112,154]:d.polygon([(x,175),(x+16,115),(x+35,175)],fill=(31,51,84));d.line((x+16,115,x+35,175),fill=(47,80,113))
 if i==4:
  for y in range(106,174,12):d.rectangle((51-(y-106)//3,y,141+(y-106)//3,y+9),fill=(32,45,73));d.line((51-(y-106)//3,y,141+(y-106)//3,y),fill=accent)
 save('P3Landmark'+str(i),im)
with (root/'docs/PHASE3_ASSETS.csv').open('w',newline='') as f:
 w=csv.writer(f);w.writerow(['name','width','height','sha256']);w.writerows(records)
print('Generated',len(records),'original PNG modules')
