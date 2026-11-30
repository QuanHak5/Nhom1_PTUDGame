"""Original note sequences, rendered to Ogg with GM instrument synthesis via FluidSynth.
The source soundfont is not included; only our new compositions/recordings are shipped.
Requires libfluidsynth, a GM soundfont and ffmpeg to regenerate."""
import ctypes as C, ctypes.util, subprocess, tempfile, random, uuid, re, os, wave
from pathlib import Path
import numpy as np
from mido import MidiFile,MidiTrack,Message,MetaMessage,bpm2tempo
P=Path(__file__).resolve().parents[1];A=P/'Assets/Resources/Audio';M=P/'docs/music_scores';M.mkdir(exist_ok=True)
RATE=22050
lib=C.CDLL(ctypes.util.find_library('fluidsynth') or 'libfluidsynth.so.3')
def api(n,ret,args):
 f=getattr(lib,n);f.restype=ret;f.argtypes=args;return f
ptr=C.c_void_p;I=C.c_int;D=C.c_double;S=C.c_char_p
newset=api('new_fluid_settings',ptr,[]);delset=api('delete_fluid_settings',None,[ptr]);setnum=api('fluid_settings_setnum',I,[ptr,S,D]);setint=api('fluid_settings_setint',I,[ptr,S,I]);newsyn=api('new_fluid_synth',ptr,[ptr]);delsyn=api('delete_fluid_synth',None,[ptr]);sfload=api('fluid_synth_sfload',I,[ptr,S,I]);prog=api('fluid_synth_program_select',I,[ptr,I,I,I,I]);on=api('fluid_synth_noteon',I,[ptr,I,I,I]);off=api('fluid_synth_noteoff',I,[ptr,I,I]);cc=api('fluid_synth_cc',I,[ptr,I,I,I]);write=api('fluid_synth_write_s16',I,[ptr,I,ptr,I,I,ptr,I,I]);alloff=api('fluid_synth_all_sounds_off',I,[ptr,I]);
settings=newset();setnum(settings,b'synth.sample-rate',RATE);setnum(settings,b'synth.gain',.42);setint(settings,b'synth.polyphony',64);syn=newsyn(settings)
sf=os.environ.get('BPA_SOUNDFONT','/usr/share/sounds/sf2/TimGM6mb.sf2');sid=sfload(syn,sf.encode(),1);assert sid>=0
# Different scales, tempo, lead and accompaniment; all melodies generated here from original motifs.
# Chords encoded as modal scale degrees, not borrowed songs.
THEMES=[('Forgotten Gate',62,76,46,48,[0,2,3,5,7,8,10],[0,5,3,4]),('Moss Ruins',57,82,73,46,[0,2,3,5,7,9,10],[0,3,5,4]),('Crystal Cavern',64,72,10,8,[0,2,3,5,7,8,10],[0,2,5,4]),('Ember Prison',50,94,61,45,[0,1,3,5,7,8,10],[0,1,5,4]),('Frozen Abyss',59,66,8,48,[0,2,3,5,7,8,10],[0,3,6,4]),('Storm Engine',55,100,11,50,[0,2,3,5,7,9,10],[0,4,1,5]),('Sunken Temple',60,70,9,74,[0,2,3,5,7,9,10],[0,5,3,4]),('Red Crypt',53,88,19,48,[0,1,3,5,7,8,11],[0,3,1,4]),('Arcane Abyss',61,90,14,52,[0,2,3,6,7,8,11],[0,3,5,4]),('Void Throne',57,92,60,49,[0,2,3,5,7,8,11],[0,5,3,4])]

def compose(index,mode):
 name,key,bpm,lead,arp,scale,progress=THEMES[index];r=random.Random(15000+index*131+{'explore':0,'combat':1,'boss':2,'menu':3}[mode]);
 if mode=='combat':bpm+=22;lead=lead if index in (2,4,5,6,8) else 60;arp=45
 if mode=='boss':bpm+=36;lead=61;arp=48
 if mode=='menu':bpm=78;key=62;lead=46;arp=48;scale=[0,2,3,5,7,8,10];progress=[0,5,3,4]
 active=mode in ('combat','boss');bars=16;beats=bars*4;ev=[]
 def note(ch,n,b,length,vel):
  n=int(n);start=round(b*480);end=round(min(beats-.08,b+length)*480)
  if end>start and 0<=n<=127:ev.extend([(start,1,ch,n,vel),(end,0,ch,n,0)])
 def pitch(deg,oct=0):return key+scale[deg%7]+12*(deg//7+oct)
 # four-channel harmonic beds, bass, ostinato, recurring motifs, counterline, percussion.
 programs=[48,arp,lead,43,68 if index in (1,6) else 14,47];pans=[64,39,80,58,88,42]
 for bar in range(bars):
  b=bar*4;d=progress[bar%4];sec=bar//4
  chord=[d,d+2,d+4];
  for j,k in enumerate(chord):note(0,pitch(k,-1 if j else -2),b+.02,3.88,41 if not active else 51)
  for j in range(4 if active else 2):note(3,pitch(d if j%2==0 else d+4,-2),b+j*(1 if active else 2),.76 if active else 1.7,63 if active else 48)
  steps=8 if active else 4
  motif=[0,2,4,2,1,4,2,1] if (bar+index)%2 else [0,4,2,4,1,2,4,2]
  for j in range(steps):
   n=pitch(chord[motif[j]%3],0 if j%3==0 else 1);note(1,n,b+j*4/steps,.34 if active else .68,42+r.randrange(16)+(10 if active else 0))
  phrase=[0,2,4,3,2,0,1,2] if index%2 else [4,2,1,0,2,4,5,2]
  if bar%2==0 or active:
   rhythm=[(0,.8), (1, .45),(1.5,.45),(2.25,1.2)] if active else [(0,1.4),(1.65,.8),(2.6,1.15)]
   for j,(t,l) in enumerate(rhythm):
    k=phrase[(bar//2+j+index+sec)%len(phrase)];note(2,pitch(d+k%4,1),b+t,l,66+r.randrange(9)+(8 if active else 0))
  if sec in (1,3):note(4,pitch(d+4,1),b+2,.92,45)
  if active:
   for j in [0,2]:note(9,36,b+j,.12,74 if mode=='boss' else 59)
   for j in [1,3]:note(9,38,b+j,.1,47)
   for j in range(8):note(9,42,b+j*.5,.09,32+8*(j%2==0))
   if mode=='boss' and bar%4==0:note(5,pitch(d,-2),b,.5,83);note(9,49,b,.2,58)
  elif bar%4==0:note(5,pitch(d,-2),b,1.2,45)
 ev.sort(key=lambda e:(e[0],e[1]));return bpm,beats,programs,pans,ev

def render(index,mode,stem):
 bpm,beats,programs,pans,ev=compose(index,mode)
 for ch in range(16):alloff(syn,ch)
 for ch,pr in enumerate(programs):prog(syn,ch,sid,0,pr);cc(syn,ch,10,pans[ch]);cc(syn,ch,7,100);cc(syn,ch,91,33)
 prog(syn,9,sid,128,0);cc(syn,9,7,92)
 size=round(beats*60/bpm*RATE);out=np.zeros((size,2),dtype=np.int16);prev=0
 def emit(to):
  nonlocal prev
  to=min(size,to);n=to-prev
  if n>0:
   dest=out[prev:to].ctypes.data;write(syn,n,dest,0,2,dest,1,2);prev=to
 for tick,typ,ch,n,v in ev:
  emit(round(tick/480*60/bpm*RATE));(on(syn,ch,n,v) if typ else off(syn,ch,n))
 emit(size)
 # Loop boundary short fade prevents clicks; retain reverb and audible continuity.
 mix=out.astype(np.float32)/32768;fade=int(RATE*.045);mix[:fade]*=np.linspace(0,1,fade)[:,None];mix[-fade:]*=np.linspace(1,0,fade)[:,None];peak=np.max(np.abs(mix));mix*=min(.72/max(peak,1e-5),5.0)
 f=A/(stem+'.ogg');subprocess.run(['ffmpeg','-hide_banner','-loglevel','error','-y','-f','s16le','-ar',str(RATE),'-ac','2','-i','pipe:0','-c:a','libvorbis','-q:a','5',str(f)],input=(mix*32767).astype('<i2').tobytes(),check=True)
 template=(A/'V08Menu.wav.meta').read_text();template=re.sub(r'^guid: \w+','guid: '+uuid.uuid5(uuid.NAMESPACE_URL,'BPA-v015/'+stem).hex,template,flags=re.M);template=template.replace('loadType: 0','loadType: 2').replace('compressionFormat: 0','compressionFormat: 1').replace('3D: 1','3D: 0');Path(str(f)+'.meta').write_text(template)
 # MIDI scores are retained for editability (no soundfont redistribution).
 mid=MidiFile(ticks_per_beat=480);track=MidiTrack();mid.tracks.append(track);track.append(MetaMessage('set_tempo',tempo=bpm2tempo(bpm)));track.append(MetaMessage('track_name',name=stem));
 for ch,pr in enumerate(programs):track.append(Message('program_change',channel=ch,program=pr,time=0));track.append(Message('control_change',channel=ch,control=10,value=pans[ch],time=0))
 last=0
 for tick,typ,ch,n,v in ev:
  track.append(Message('note_on' if typ else 'note_off',channel=ch,note=n,velocity=v,time=tick-last));last=tick
 track.append(MetaMessage('end_of_track',time=beats*480-last));mid.save(M/(stem+'.mid'))
 print(stem,round(size/RATE,1),'sec',round(peak,3),flush=True)
render(9,'menu','P15MenuMusic')
for i in range(10):
 render(i,'explore','P15Explore'+str(i));render(i,'combat','P15Combat'+str(i))
 if i in (4,6,7,8,9):render(i,'boss','P15Boss'+str(i))
delsyn(syn);delset(settings)
