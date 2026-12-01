"""Reference-derived cutout sprites, articulated with existing pose curves. No new gameplay geometry."""
from pathlib import Path
from PIL import Image,ImageDraw,ImageFont
import math,re,numpy as np,sys,csv,hashlib
P=Path(__file__).resolve().parents[1]; A=P/'Assets/Resources/Art';D=P/'docs'
REF=Image.open(D/'RC6_REFERENCE.png').convert('RGB').resize((1408,1056),Image.Resampling.LANCZOS)
# manually traced outlines of the four user-provided main figures. In source coordinates.
S=[
 dict(name='SOLAR PALADIN',sh=(184,394),hip=(202,458),neck=(198,365),head=[(110,297),(119,296),(139,312),(129,270),(151,292),(164,270),(169,266),(184,280),(207,270),(229,275),(219,291),(237,292),(230,307),(221,314),(226,331),(229,342),(219,359),(200,365),(179,357),(169,350),(147,349),(147,341),(129,333),(137,329),(118,318)],torso=[(122,359),(145,356),(177,363),(199,367),(225,364),(244,375),(255,397),(245,420),(232,431),(232,450),(246,472),(260,513),(251,540),(229,550),(213,546),(201,559),(182,540),(153,554),(133,548),(143,502),(158,466),(155,437),(146,431),(127,421),(99,408),(98,388)],cape=[(128,394),(151,405),(139,437),(124,467),(121,558),(101,545),(80,548),(58,580),(44,568),(30,535),(31,508),(53,478),(78,451),(102,420)],legs=[[(165,479),(193,477),(191,518),(174,543),(174,570),(178,583),(119,583),(126,569),(136,547),(142,519)],[(211,479),(240,478),(244,522),(239,539),(247,558),(274,579),(273,584),(207,584),(207,565),(211,543),(207,522)]],joints=[((174,484),(158,525),(150,571)),((224,484),(226,525),(239,571))],arm=[(148,425),(139,452),(136,477)],armp=[[(133,415),(151,414),(151,442),(145,456),(128,456),(124,444)],[(124,447),(145,448),(144,470),(139,480),(122,480),(118,468)],[(121,466),(139,466),(145,476),(142,485),(124,486),(119,479)]],frontarm=[(240,411),(250,434),(270,451)],frontpoly=[(229,400),(244,402),(250,414),(263,423),(268,438),(284,441),(286,459),(276,469),(257,468),(250,450),(236,441),(231,426)],sword=[(267,418),(299,337),(315,305),(320,321),(309,369),(288,428),(300,432),(300,441),(288,446),(277,442),(271,454),(264,451),(265,438),(253,435),(251,425)],fx=(18,188,335,604)),
 dict(name='ASHEN RONIN',sh=(535,402),hip=(555,458),neck=(548,368),head=[(439,315),(456,309),(478,293),(503,282),(510,272),(528,270),(537,277),(552,281),(575,291),(600,308),(630,329),(630,334),(582,334),(580,347),(570,364),(554,370),(530,365),(520,356),(507,356),(493,347),(487,335),(441,322)],torso=[(478,356),(511,353),(542,368),(577,367),(595,379),(609,399),(601,424),(589,437),(588,451),(600,480),(610,518),(586,534),(568,528),(563,545),(547,541),(533,522),(503,533),(468,520),(484,484),(496,455),(493,433),(477,424),(458,410),(460,387)],cape=[(477,387),(501,401),(474,433),(460,466),(451,494),(431,482),(415,528),(412,540),(402,521),(378,527),(377,508),(393,480),(416,449),(381,456),(385,440),(421,416),(448,406),(459,389)],legs=[[(493,496),(530,493),(537,522),(521,544),(519,565),(530,584),(467,584),(474,567),(482,552),(487,524)],[(560,498),(592,495),(600,526),(595,551),(607,567),(625,581),(625,584),(557,584),(560,566),(564,545),(552,522)]],joints=[((512,498),(507,532),(498,572)),((579,498),(579,531),(589,571))],arm=[(489,409),(482,440),(479,469)],armp=[[(476,399),(500,401),(500,424),(490,441),(471,438),(468,423)],[(470,432),(490,432),(492,458),(485,472),(467,471),(465,455)],[(467,460),(487,461),(491,472),(484,481),(468,478),(465,473)]],frontarm=[(594,406),(603,437),(625,455)],frontpoly=[(585,396),(601,396),(610,418),(620,425),(620,435),(636,438),(640,452),(631,466),(613,465),(606,451),(592,443),(585,425)],sword=[(619,421),(652,328),(667,306),(672,319),(662,366),(642,424),(652,431),(650,442),(635,446),(627,439),(621,457),(613,453),(616,438),(604,433),(602,424)],fx=(372,195,690,601)),
 dict(name='FROST SENTINEL',sh=(891,402),hip=(912,462),neck=(915,370),head=[(821,286),(844,290),(868,300),(849,276),(873,281),(884,293),(890,250),(901,268),(908,292),(917,272),(924,288),(938,270),(947,296),(944,311),(939,322),(935,339),(938,349),(931,363),(917,371),(894,365),(884,354),(865,346),(855,335),(838,328),(851,323),(830,312)],torso=[(780,320),(803,340),(826,352),(836,368),(860,354),(885,363),(909,370),(933,362),(945,356),(963,378),(963,397),(950,414),(941,431),(940,455),(953,481),(967,515),(962,540),(941,555),(924,550),(917,563),(903,548),(872,551),(850,537),(852,500),(865,465),(861,439),(848,429),(820,426),(805,411),(781,389),(777,369),(809,377),(793,351)],cape=[(848,400),(868,417),(848,448),(829,478),(815,570),(803,554),(782,540),(757,540),(731,553),(737,529),(757,495),(780,468),(802,442),(820,419)],legs=[[(865,484),(899,481),(899,521),(885,543),(885,569),(884,584),(823,584),(829,571),(841,552),(846,526)],[(926,485),(954,482),(965,522),(958,544),(968,565),(981,580),(981,584),(916,584),(916,568),(924,543),(916,521)]],joints=[((881,488),(870,526),(855,571)),((940,488),(941,526),(949,571))],arm=[(850,414),(842,446),(842,469)],armp=[[(839,407),(860,410),(860,432),(851,449),(832,448),(831,432)],[(832,440),(851,442),(853,467),(846,477),(830,477),(825,462)],[(829,465),(848,465),(853,475),(847,484),(832,484),(826,477)]],frontarm=[(946,410),(955,435),(981,456)],frontpoly=[(936,405),(950,401),(961,416),(971,425),(979,437),(991,440),(994,454),(984,467),(971,470),(961,455),(948,445),(938,431)],sword=[(977,416),(1007,334),(1021,306),(1026,321),(1017,368),(997,428),(1008,432),(1007,441),(995,446),(988,442),(983,456),(975,452),(976,437),(964,435),(962,426)],fx=(719,201,1046,603)),
 dict(name='THUNDER SHOGUN',sh=(1225,402),hip=(1260,458),neck=(1251,376),head=[(1171,245),(1191,246),(1207,257),(1220,280),(1231,271),(1250,273),(1261,283),(1270,294),(1282,278),(1287,250),(1294,244),(1295,264),(1302,282),(1301,301),(1294,317),(1294,340),(1283,350),(1287,363),(1277,378),(1257,380),(1237,370),(1222,365),(1219,354),(1190,353),(1173,343),(1177,332),(1190,310),(1191,290),(1182,267)],torso=[(1176,353),(1203,353),(1228,365),(1249,377),(1277,369),(1297,377),(1309,398),(1305,418),(1294,430),(1292,451),(1308,480),(1321,522),(1304,541),(1285,535),(1270,548),(1255,531),(1227,537),(1194,519),(1206,482),(1212,454),(1207,438),(1185,424),(1161,412),(1139,397),(1138,380),(1152,364)],cape=[(1168,391),(1200,410),(1179,439),(1169,466),(1169,562),(1143,548),(1118,539),(1083,559),(1089,532),(1110,492),(1085,496),(1097,473),(1121,451),(1141,425)],legs=[[(1209,493),(1244,492),(1246,520),(1226,548),(1223,566),(1234,583),(1174,584),(1178,570),(1193,552),(1198,522)],[(1267,493),(1300,491),(1308,526),(1298,545),(1310,567),(1332,581),(1332,584),(1264,584),(1265,566),(1273,543),(1261,520)]],joints=[((1224,498),(1217,530),(1204,571)),((1283,498),(1285,529),(1295,571))],arm=[(1190,413),(1185,445),(1183,470)],armp=[[(1178,405),(1202,408),(1202,433),(1193,447),(1175,446),(1173,430)],[(1174,439),(1193,439),(1196,461),(1190,475),(1172,475),(1168,460)],[(1170,464),(1190,464),(1195,476),(1189,486),(1173,486),(1169,478)]],frontarm=[(1294,408),(1305,437),(1325,456)],frontpoly=[(1284,401),(1300,400),(1311,417),(1320,429),(1325,438),(1341,440),(1343,454),(1335,469),(1320,469),(1311,451),(1296,446),(1286,430)],sword=[(1326,419),(1354,339),(1370,305),(1378,323),(1369,365),(1350,427),(1360,433),(1358,443),(1345,447),(1337,441),(1331,457),(1322,453),(1324,437),(1312,434),(1311,425)],fx=(1074,191,1390,604))]
# crop mask in source space and remove only background-connected matching pixels, not dark armor interiors.
from scipy.ndimage import binary_propagation,binary_erosion
raw=np.array(REF)
def part(poly):
 m=Image.new('L',REF.size); ImageDraw.Draw(m).polygon(poly,fill=255); bbox=m.getbbox(); mask=np.array(m.crop(bbox))>0; rgb=raw[bbox[1]:bbox[3],bbox[0]:bbox[2]].copy();
 # background is dark blue-grey; remove near-flat background contiguous with outline.
 r,g,b=rgb.astype('int16').transpose(2,0,1); bg=(r<39)&(g<53)&(b<68)&(g-r>=3)&(b-g>=3); edge=mask&~binary_erosion(mask); rem=binary_propagation(edge&bg,mask=mask&bg);mask&=~rem
 out=Image.fromarray(np.dstack((rgb,mask.astype('uint8')*255)));return out,np.array(bbox[:2],float)
def axis(a,b):
 v=np.array(b,float)-a;return v,np.array([-v[1],v[0]])/max(.01,np.linalg.norm(v))
def warp(canvas,piece,a,b,c,d,width=.29):
 # longitudinal stretch along articulated joint pair, independent transverse scale.
 im,offset=piece; a=np.array(a,float);b=np.array(b,float);c=np.array(c,float);d=np.array(d,float);v,n=axis(a,b);w,q=axis(c,d); F=np.column_stack([w,q*width])@np.linalg.inv(np.column_stack([v,n]));inv=np.linalg.inv(F); trans=a-offset-inv@c; M=(*inv[0],trans[0],*inv[1],trans[1]); canvas.alpha_composite(im.transform(canvas.size,Image.Transform.AFFINE,M,Image.Resampling.BICUBIC))
def rigid(canvas,piece,a,c,scale=.29,deg=0):
 a=np.array(a,float);c=np.array(c,float);r=math.radians(deg); delta=np.array([math.sin(r),math.cos(r)])*100*scale;warp(canvas,piece,a,a+[0,100],c,c+delta,scale)
def cut(poly,y,upper):
 # clip polygon along horizontal split
 out=[]
 for a,b in zip(poly,poly[1:]+poly[:1]):
  ia=(a[1]<=y if upper else a[1]>=y);ib=(b[1]<=y if upper else b[1]>=y)
  if ia:out.append(a)
  if ia!=ib:out.append((a[0]+(b[0]-a[0])*(y-a[1])/(b[1]-a[1]),y))
 return out
for s in S:
 s['parts']={k:part(s[k]) for k in ['head','torso','cape','frontpoly','sword']};s['legparts']=[(part(cut(p,j[1][1]+4,True)),part(cut(p,j[1][1]-4,False))) for p,j in zip(s['legs'],s['joints'])];s['arms']=list(map(part,s['armp']));s['wholeparts']=[part(q) for q in s['legs']]+[s['parts']['torso'],s['parts']['head']];s['menuarms']=[*s['arms'],s['parts']['frontpoly'],s['parts']['sword']];s['hip']=(sum(j[0][0] for j in s['joints'])/2,sum(j[0][1] for j in s['joints'])/2)
# Directly isolate the aura from the supplied poster, outside the traced character.
from scipy.ndimage import binary_dilation,label
for j,s in enumerate(S):
 x0,y0,x1,y1=s['fx'];rgb=raw[y0:y1,x0:x1].copy();mask=Image.new('L',(x1-x0,y1-y0));dr=ImageDraw.Draw(mask)
 for poly in [s[k] for k in ['head','torso','cape','frontpoly','sword']]+s['legs']+s['armp']:
  dr.polygon([(x-x0,y-y0) for x,y in poly],fill=255)
 removed=binary_dilation(np.array(mask)>0,iterations=7)
 r,g,b=rgb.astype(float).transpose(2,0,1)
 if j==0:sel=(r>85)&(r>g*.95)&(g>b*1.18)
 elif j==1:sel=(r>43)&(r>g*1.12)&(r>b*1.25)
 elif j==2:sel=(b>70)&(g>r*1.13)&(b>r*1.2)
 else:sel=(b>65)&(r>g*1.20)&(b>g*1.27)
 # Gold and purple accents remain intact; dark outer panel and stray antialiased edges are suppressed.
 sel&=~removed; inten=np.maximum.reduce([r,g,b]);alpha=np.clip((inten-40)*3,0,255)*sel
 # Preserve only connected nontrivial pieces; scattered ember points are retained.
 s['fxpiece']=(Image.fromarray(np.dstack((rgb,alpha.astype('uint8')))),np.array([x0,y0],float))
# Reuse the existing joint curves exactly; never generate a face from primitive shapes.
src=(P/'tools/phase2_character_art.py').read_text(); code=src[src.index('def add('):src.index('def plate(')]+src[src.index('def frame('):src.index('for state,n in STATES.items():')];code=code[:code.index(' # clamp to the existing')]+''' return render(tuple(hip),tuple(shoulder),foot,arms,arm_targets,headtilt,capeWind,capeLift,state,i,n)\n''';exec(code,globals())

def render(h,sh,feet,arms,targets,tilt,wind,lift,state,i,n):
 x,y=sh;hx,hy=h; s=S[style];p=s['parts'];im=Image.new('RGBA',(112,112));cape=Image.new('RGBA',(112,112));front=(x+10,y+5);back=(x-10,y+5)
 scale=[.30,.30,.289,.273][style]
 if state=='Idle':
  for pc in s['wholeparts'][:-1]:rigid(im,pc,s['sh'],(x,y),.30)
  nd=(x+(s['neck'][0]-s['sh'][0])*.30,y+(s['neck'][1]-s['sh'][1])*.30);rigid(im,p['head'],s['neck'],nd,scale)
  ca=np.array(s['sh'],float);cb=ca+[-55,150];da=np.array([x,y]);db=da+(cb-ca)*.30+[-wind*.6,0];warp(cape,p['cape'],ca,cb,da,db,.30)
  return im,cape,front,back
 # Cape separate, with actual original embroidery. Swing the tail as the original motion curves request.
 ca=(s['sh'][0]-36,s['sh'][1]+4);cb=(s['sh'][0]-75,558);da=(x-8,y+2);db=(x-21-wind*.7,hy+24-lift*.65);warp(cape,p['cape'],ca,cb,da,db,.29)
 for j,side in enumerate((-1,1)):
  a=(hx+side*6,hy);b=feet[j];k=mix(a,b,.51);k=(k[0]+(4 if side==1 else -3),k[1]-1);sa,sk,sb=s['joints'][j];up,lo=s['legparts'][j];warp(im,up,sa,sk,a,k,.29);warp(im,lo,sk,sb,k,b,.29)
 # Preserve torso length and original plate shapes; translate with the shoulder.
 rigid(im,p['torso'],s['sh'],sh,.30)
 # actual face/helmet is translated or rigidly rotated, no nonuniform stretch.
 neck_dst=(x+(s['neck'][0]-s['sh'][0])*.30,y+(s['neck'][1]-s['sh'][1])*.30);rigid(im,p['head'],s['neck'],neck_dst,scale,tilt)
 if arms:
  for j,(a,b) in enumerate(zip((back,front),targets)):
   k=mix(a,b,.50);k=(k[0]+(-4 if j==0 else 4),k[1]+3);sa,sk,sb=s['arm'];up,lo,hand=s['arms'];warp(im,up,sa,sk,a,k,.29);warp(im,lo,sk,sb,k,b,.29);rigid(im,hand,sb,b,.29)
 return im,cape,front,back

def save(name,im):
 f=A/(name+'.png'); assert f.exists(),name; im.save(f,optimize=True)

def effect(style,i,front):
 # Match the reference aura vocabulary: solar ring and starbursts, ember smoke, frost wind, violet arcs.
 im=Image.new('RGBA',(112,112));d=ImageDraw.Draw(im);t=i/16*math.tau
 if not front:
  s=S[style]; x0,y0,x1,y1=s['fx'];center=((x0+x1)/2,(y0+y1)/2); rigid(im,s['fxpiece'],center,(56+math.sin(t)*1.1,55+math.cos(t)*.8),.265+math.sin(t)*.003,math.sin(t)*1.5);return im
 def ln(pts,c,w=1):d.line([(round(x),round(y)) for x,y in pts],fill=c,width=w)
 def star(x,y,r,c):
  x,y,r=round(x),round(y),max(1,round(r));d.polygon([(x,y-r),(x+1,y-1),(x+r,y),(x+1,y+1),(x,y+r),(x-1,y+1),(x-r,y),(x-1,y-1)],fill=c)
 if style==0:
  if not front:
   d.arc((21,3,85,66),195,345,fill=(204,148,61,160),width=1);d.arc((21,3,85,66),195,345,fill=(255,220,143,235),width=1);d.arc((20,2,86,67),202,335,fill=(163,110,40,95),width=1)
   for j in range(8):
    a=math.radians(195+j*150/7);x=53+32*math.cos(a);y=34+31*math.sin(a);ln([(x,y),(x+5*math.cos(a),y+5*math.sin(a))],(255,205,112,180))
   star(53,4,7+(math.sin(t)*1.5),(255,227,153,255))
  for j,(x,y) in enumerate([(13,25),(21,46),(85,20),(91,57),(9,72),(29,91),(95,87)]):
   if (j%2==0)!=front:continue
   star(x,y+math.sin(t+j)*2,2+1.6*(1+math.sin(t+j)),(255,218,132,220))
 elif style==1:
  if not front:
   for j in range(3):
    a=t+j;pts=[(17+q*3+5*math.sin(q*.5+a),45-q*3+j*5) for q in range(11)];ln(pts,(120,64,49,80),3);ln(pts,(179,96,54,90))
  for j in range(13):
   if (j%2==0)!=front:continue
   f=(i/16+j*.137)%1;x=(12+((j*23)%87))+4*math.sin(t+j);y=103-f*94
   if 37<x<75 and 25<y<97:continue
   star(x,y,1+((j+1)%3)*.65,(255,119,36,210));d.point((round(x),round(y)),fill=(255,229,127,245))
 elif style==2:
  if not front:
   for j in range(4):
    x=18 if j%2==0 else 91;y=27+j*20;sgn=1 if j%2==0 else -1;pts=[(x+sgn*(q*2+7*math.sin(q*.55+t+j)),y+q*1.2) for q in range(12)];ln(pts,(98,165,201,100),3);ln(pts,(174,225,244,145))
  for j,(x,y) in enumerate([(19,18),(90,15),(11,60),(93,74),(24,95),(89,94)]):
   if (j%2==0)!=front:continue
   y+=math.sin(t+j)*3
   for a in range(0,360,60):
    a=math.radians(a);ln([(x,y),(x+3*math.cos(a),y+3*math.sin(a))],(199,247,255,210))
 else:
  if not front:
   for start,end in [(192,270),(280,350),(0,65),(75,150)]:d.arc((12,3,99,103),start,end,fill=(104,47,151,125),width=2)
  for j in range(6):
   if (j%2==0)!=front:continue
   a=t*.25+j*math.tau/6;x=56+43*math.cos(a);y=54+44*math.sin(a);dx=math.sin(a);dy=-math.cos(a);p=[(x,y),(x+dx*5+3,y+dy*5),(x+dx*7-3,y+dy*7+1),(x+dx*13,y+dy*13)];ln(p,(129,49,210,110),4);ln(p,(199,123,255,220),2);ln(p,(248,213,255,250))
 return im
keys=re.findall(r'\{"([^"]+)",new Vector4',(P/'Assets/Scripts/Phase2PoseLibrary.cs').read_text()); assert len(keys)==285
for style,s in enumerate(S):
 pre='P16' if style==0 else f'R1O{style}';p=s['parts']
 for key in keys:
  m=re.fullmatch(r'(Sword|Staff|Bow|Spear|Saber|Axe)(Attack|Charged|Special)(\d+)',key)
  if m:w,mode,i=m.groups();body,cape,fr,ba=frame('Attack',int(i),8,w,mode)
  else:state,i=re.fullmatch(r'(\D+)(\d+)',key).groups();n=sum(bool(re.fullmatch(state+r'\d+',k)) for k in keys);body,cape,fr,ba=frame(state,int(i),n)
  save(pre+'Hero'+key,body);save(pre+'Cape'+key,cape)
 # Arms are source-derived, horizontal and aligned with runtime segment pivots.
 for partname,ix in [('Upper',0),('Fore',1),('Hand',2)]:
  im=Image.new('RGBA',(32,20));sa,sk,sb=s['arm'];a,b=(sa,sk) if ix==0 else (sk,sb) if ix==1 else (np.array(sb)-[0,8],np.array(sb)+[0,8]);warp(im,s['arms'][ix],a,b,(4,10),(28,10),.55 if ix<2 else .58);save(('P2Rig' if style==0 else f'RC3Rig{style}')+partname,im)
 # The original scarf/cape is already included in the cutout; no generic extra scarf.
 for i in range(8):
  im=Image.new('RGBA',(112,112));sy=45+1.5*math.sin(i/8*math.tau)
  for pc in s['wholeparts'][:-1]+s['menuarms']:rigid(im,pc,s['sh'],(56,sy),.30)
  nd=(56+(s['neck'][0]-s['sh'][0])*.30,sy+(s['neck'][1]-s['sh'][1])*.30);rigid(im,p['head'],s['neck'],nd,[.30,.30,.289,.273][style])
  save(pre+'MenuBodyIdle'+str(i),im)
 im=Image.open(A/f'{pre}CapeIdle0.png').convert('RGBA');im.alpha_composite(Image.open(A/f'{pre}HeroIdle0.png'));crop=im.crop((12,0,101,79));crop.thumbnail((83,83),Image.Resampling.NEAREST);bg=Image.new('RGBA',(96,96),(13,24,37,255));bg.alpha_composite(crop,((96-crop.width)//2,6));save('R1Portrait'+str(style),bg)
 for i in range(16):save(f'RC5Regalia{style}Back{i}',effect(style,i,False));save(f'RC5Regalia{style}Front{i}',effect(style,i,True))
 # Reference sword only: same 192x192 canvas and centre grip as existing game sword.
 grip,tip=[((271,445),(316,306)),((624,445),(668,307)),((986,445),(1022,307)),((1334,445),(1373,307))][style];sw=Image.new('RGBA',(192,192));warp(sw,p['sword'],grip,tip,(96,96),(184,96),.62);save('P16MaterialSword'+['Arcane','Flame','Frost','Storm'][style],sw)
 print(s['name'],len(keys),'poses',flush=True)
