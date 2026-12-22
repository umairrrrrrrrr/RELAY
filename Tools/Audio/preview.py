from pathlib import Path
from scipy.io.wavfile import read,write
import numpy as np
p=Path(__file__).parent
def clip(n):
 r,x=read(p/'Audio'/(n+'.wav'))
 assert r==32000
 return x.astype(float)/32768.
out=[]
for i in range(4):
 s,b,w=[clip(k+str(i)) for k in ('score','drive','world')]
 print(i,len(s),len(b),len(s)-4*len(b),[round(np.max(abs(x[0]-x[-1])),4) for x in (s,b,w)])
 t=np.arange(320000)/32000.
 y=.36*s[288000:608000]+.23*w[:320000]+.205*b[:320000,None]*np.clip((t-4)*2,0,1)[:,None]
 def fx(time,key,gain):
  a=round(time*32000);f=clip(key)
  if f.ndim==1:f=f[:,None]
  y[a:a+len(f)]+=gain*f[:len(y)-a]
 for k in range(5):fx(1+k*.235,f'foot{i}_{k%3}',.29)
 fx(2.2,'spring',.41);fx(3.09,'touch'+str(i),.49);fx(3.72,'skid'+str(i),.42)
 weapon=['fist','tonfa','baton','wrap'][i]
 for hit in [5,5.34,6.22]:
  fx(hit,weapon+'Air',.39);fx(hit+.09,weapon+'Tail',.35)
 fx(7.2,'fly',.47);fx(7.4,'fistTail',.4)
 y*=np.minimum(1,np.minimum(t,10-t)*3)[:,None]
 print('peak',round(abs(y).max(),3),'rms dB',round(10*np.log10((y*y).mean()),2))
 out.append(y)
write(p/'Preview.wav',32000,(np.concatenate(out)*30000).clip(-32767,32767).astype('int16'))
