from pathlib import Path
import subprocess,hashlib,re,json
from PIL import Image
p=Path(__file__).resolve().parents[1];a=p/'Assets/Resources/Art';audio=p/'Assets/Resources/Audio';s=p/'Assets/Scripts'
biomes='Crypt Moss Crystal Ember Ice Storm Temple Blood Void Royal'.split()
arts=[f'P15{t}{b}' for t in ['Far','Mid','Tile','Edge','Column','Prop'] for b in biomes]+['P15Menu','P15MenuPedestal','P15MenuTitle']
for n in arts:
 f=a/(n+'.png');im=Image.open(f);assert im.mode=='RGBA';im.verify();m=Path(str(f)+'.meta').read_text();assert 'filterMode: 0' in m and 'enableMipMap: 0' in m
assert len({hashlib.sha256((a/(n+'.png')).read_bytes()).hexdigest() for n in arts})==63
print('PASS: 63 distinct RGBA sprites, point filtering and metadata')
clips=['P15MenuMusic']+[f'P15{mode}{i}' for i in range(10) for mode in ['Explore','Combat']]+[f'P15Boss{i}' for i in [4,6,7,8,9]]
for n in clips:
 f=audio/(n+'.ogg');assert f.stat().st_size>40000;assert 'loadType: 2' in Path(str(f)+'.meta').read_text();assert (p/'docs/music_scores'/(n+'.mid')).exists()
 data=json.loads(subprocess.check_output(['ffprobe','-v','error','-show_entries','format=duration:stream=codec_name,channels','-of','json',str(f)]));assert 29<float(data['format']['duration'])<60 and data['streams'][0]['channels']==2 and data['streams'][0]['codec_name']=='vorbis'
assert len({hashlib.sha256((audio/(n+'.ogg')).read_bytes()).hexdigest() for n in clips})==26
print('PASS: 26 distinct Ogg Vorbis stereo loops, 26 editable MIDI scores')
factory=(s/'DungeonFactory.cs').read_text();run=(s/'DungeonRun.cs').read_text();enemy=(s/'DungeonEnemy.cs').read_text();diff=(s/'DungeonDifficulty.cs').read_text();aud=(s/'DemoAudio.cs').read_text();menu=(s/'DungeonRun.V08.cs').read_text()
assert all(x in factory for x in ['"R1Far"+biome','"P15Mid"+biome','"P15MenuMusic"','"P15Explore"+level','EnvironmentArt(sprite)'])
assert all(x in run for x in ['"P15Explore"+Level','"P15Combat"+Level','"P15Boss"+Level','DungeonDifficulty.ProjectileSpeed','DungeonDifficulty.ProjectileDamage','BPA.Dungeon.v012.'])
assert all(x in enemy for x in ['DungeonDifficulty.Health','DungeonDifficulty.MoveSpeed','DungeonDifficulty.AttackInterval','DungeonDifficulty.MeleeDamage','lockedTarget=hero'])
assert '1.25f,1.25f,1.40f' in diff and '2.00f' in diff and 'Mathf.Min(1.8f' in diff and 'Mathf.Max(.84f' in diff
assert '1.25f' in aud and 'P15MenuMusic' in aud and 'outgoingStart' in aud
assert all(x in menu for x in ['P15MenuPedestal','P16MenuBodyIdle','P16CapeIdle','HÀNH TRÌNH MỚI','CHỌN ẢI / THỬ THÁCH','CÀI ĐẶT'])
assert not any('GetInstanceID(' in f.read_text() for f in s.glob('*.cs'))
print('PASS: renderer routing, 10 level-specific music pairs, boss cues, difficulty wiring and legacy save namespace, menu actions, hotfix retained')
print('NOT RUN: Unity import/compile, visual fidelity, actual crossfade audio, gameplay difficulty and all ten playthroughs')
