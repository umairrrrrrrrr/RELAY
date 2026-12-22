"""RELAY original instrumental cues. Render with NumPy and SciPy, no sampled music."""
from pathlib import Path
import numpy as np
from scipy.signal import butter,sosfilt
from scipy.io.wavfile import write
P=Path(__file__).resolve().parent/'Audio'
P.mkdir(exist_ok=True)
R=32000
rng=np.random.default_rng(243369)
pi=np.pi
def times(d):return np.arange(round(d*R))/R
def band(t,low,high):
 n=rng.standard_normal(t.shape)
 y=sosfilt(butter(2,[low,high],fs=R,btype='bandpass',output='sos'),n)
 return y/max(.001,y.std())
def env(t,a,r):
 return np.minimum(1,t/a)**1.4*np.minimum(1,(t[-1]-t)/r)**1.5
def sine(t,h):return np.sin(2*pi*t*h)
def norm(y,db,peak):
 x=y*(10**(db/20)/np.sqrt((y*y).mean()))
 return peak*np.tanh(x/peak)
def save(key,y,db=-18,peak=.78):
 y=norm(y,db,peak)
 write(P/(key+'.wav'),R,np.round(y*32767).astype('<i2'))
 print(key,round(len(y)/R,2),round(20*np.log10(np.mean(y*y)**.5),2),round(abs(y).max(),3),flush=True)
def put(dst,y,time,pan=0):
 start=round(time*R)%len(dst)
 if dst.ndim==2 and y.ndim==1:y=y[:,None]*np.sqrt([1-pan,1+pan])
 n=min(len(y),len(dst)-start)
 dst[start:start+n]+=y[:n]
 if n<len(y):dst[:len(y)-n]+=y[n:]
def note(m,d,voice):
 f=440*2**((m-69)/12);t=times(d);w=t*2*pi*f
 if voice=='air':
  y=sum(np.sin(w*(1+j*.003)+.07*sine(t,.24+j*.07))for j in (-1,0,1))/3+.16*np.sin(w*2.003)
  return y*env(t,.39,.62)
 if voice=='sub':
  return np.tanh(1.2*np.sin(w)+.34*np.sin(2*w)+.12*np.sin(w*3))*env(t,.014,.076)
 if voice=='glass':
  y=np.sin(w+2.35*np.exp(-t*8)*np.sin(w*2))+.22*np.sin(3.01*w)*np.exp(-t*3)
  return y*np.exp(-t*2.55)*env(t,.004,.13)
 if voice=='wire':
  y=sum(np.sin(w*k)*np.exp(-t*(3+k*1.25))/k for k in range(1,8))
  return y*env(t,.005,.12)
 if voice=='reed':
  return np.sin(w+.14*sine(t,5.1)+.61*np.sin(w))*env(t,.099,.17)
 if voice=='iron':
  return np.tanh(1.6*np.sin(w+.87*np.sin(w*1.997))+.44*np.sin(w*.997))*env(t,.008,.08)*np.exp(-t*3)
def kit(kind):
 t=times(.54)
 if kind==0:y=(np.sin(2*pi*(48*t+2.7*(1-np.exp(-40*t))))+.27*band(t,1700,7100)*np.exp(-t*350))*np.exp(-t*11)
 if kind==1:y=.36*band(t,880,7100)*np.exp(-t*16)+sine(t,183)*np.exp(-t*33)*.58
 if kind==2:y=band(t,6700,13100)*np.exp(-t*51)
 if kind==3:y=(sine(t,105)+.21*sine(t,169))*np.exp(-t*10)+band(t,700,1420)*np.exp(-t*33)*.22
 if kind==4:y=band(t,3600,9400)*np.exp(-t*12)*.26+sum(sine(t,h)*.18*np.exp(-t*13)for h in (987,1640,2013,3167))
 return y*env(t,.001,.04)
drums=[kit(k) for k in range(5)]
# MIDI roots, upper harmony, melodic degrees and syncopation for each route
charts=[
 [(38,[53,57,60,64]),(34,[53,57,60,62]),(41,[53,57,60,67]),(36,[52,55,60,62])],
 [(33,[52,55,59,60]),(29,[52,57,60,64]),(36,[52,55,60,64]),(31,[50,55,59,62])],
 [(30,[49,54,57,61]),(30,[49,52,57,61]),(38,[50,54,57,62]),(28,[47,52,55,59])],
 [(35,[50,54,57,61]),(31,[50,54,59,62]),(38,[50,54,57,64]),(33,[49,52,57,59])]]

if __name__=='__main__':
 for l,bpm in enumerate([120,100,144,96]):
  beat=60/bpm;seconds=beat*4
  size=round(8*seconds*R)
  music=np.zeros((size*4,2));action=np.zeros(size*4)
  echo=np.zeros_like(music)
  for j in range(32):
   row=j%8;part=j//8;start=j*seconds
   root,ch=charts[l][[0,0,1,1,2,2,3,3][row] if part!=2 else [1,1,2,2,0,0,3,3][row]]
   if row%2==0:
    for i,n in enumerate(ch):
     put(music,note(n,2*seconds+.58,'air')*[.108,.121,.074,.146][l],start-.16+i*.027,(-1)**i*.54)
   def hit(dst,pos,kind,vol,pan=0):put(dst,drums[kind]*vol,start+pos*beat,pan)
   breakbar=part==2 and row<4
   if not breakbar:
    for b in [[0,1.5,2.75],[0,1.75,3.25],[0,1,2,3],[0,2.5]][l]:
     hit(music,b,0,.61 if l!=3 else .43)
    for b in ([2] if l in [1,3] else [1,3]):hit(music,b,1,.36)
    for i in range(8):
     hit(music,i*.5+.027*(i%2),2,.052 if i%2 else .026,(-1)**i*.35)
   for b in [0,.75,2,2.75,3.5]:hit(action,b,3,.53 if b in [0,2] else .27)
   for b in [1,3]:hit(action,b,1,.53)
   for i in range(16):
    if i%4==2 or (i>11 and row%2):hit(action,i*.25,4 if l==2 else 2,.12 if l==2 else .066)
   if row in [3,7]:
    for i in range(3):hit(action,3.25+i*.25,3,.22+i*.09)
   for i,b in enumerate([[0,1.5,2,3.25],[0,2.75],[0,.75,1.5,2,2.75,3.5],[0,2.5]][l]):
    duration=[.62,1.21,.46,1.6][l]
    n=root+(12 if i==2 or (row==7 and i==1) else 0)
    put(music,note(n,duration*beat,'sub')*(.19 if breakbar else .32),start+b*beat)
   pattern=[[0,1,2,1,3,2,1,2],[1,3,2,0,1,2,3,2],[0,2,0,1,0,3,1,0],[2,1,3,0,2,1,0,3]][l]
   for i,idx in enumerate(pattern):
    if l==3 and i not in (0,3,6):continue
    if l==1 and i in (0,2,5):continue
    if breakbar and i%3:continue
    n=ch[idx]+(12 if (row%2 and i in [2,6]) or l==3 else 0)
    voice=['wire','glass','iron','glass'][l]
    put(echo,note(n,.9,voice)*[.16,.118,.093,.104][l],start+(i*.5+(.044 if i%2 and l==1 else 0))*beat,.43*np.sin(i))
   if part in (1,3) or row in (3,7):
    for i,b in enumerate([[.5,1.25,2.5],[0,1.75,3],[.5,2,3.5],[0,1.5,2.75]][l]):
     n=ch[[2,1,3,0,2,1][i+row%2*3]]+12
     if row%4==3 and i==2:continue
     put(echo,note(n,[.65,.87,.51,1.14][l],['glass','reed','wire','reed'][l])*.099,start+beat*b,.25*(-1)**i)
  for i in range(5):music+=np.roll(echo[:,::(-1 if i%2 else 1)],round(beat*.75*i*R),axis=0)*(.43**i)
  save('score'+str(l),music,-16.6,.77)
  save('drive'+str(l),action[:size],-17,.72)
