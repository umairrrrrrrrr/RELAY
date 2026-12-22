from music import np, R, times, pi, band, sine, put, drums, save, env, rng
for l in range(4):
 d=24;t=times(d);w=2*pi*t/d
 dst=np.zeros((len(t),2))
 for c in range(2):
  rumble=band(t,43,168)
  hiss=band(t,860,6400)
  breath=band(t,190,770)
  sw=.66+.22*np.sin(w*3+c*.86)+.12*np.sin(w*7)
  if l==0:
   y=.24*rumble+(.36*breath+.16*hiss)*sw
   y+=.18*sine(t,82)*(.6+.4*np.sin(w*3))
  elif l==1:
   y=(.28*rumble+.22*breath+.32*hiss)*(.93+.07*np.sin(w*3))
  elif l==2:
   y=.31*rumble+.21*breath*sw+.085*hiss+.18*sine(t,58)+.11*sine(t,116)*np.sin(w*21)
   y+=.072*np.sin(2*pi*376*t+.7*np.sin(w*4))
  else:
   y=(.29*rumble+.44*breath+.12*hiss)*sw
   y+=.19*np.sin(2*pi*291*t+7*np.sin(w*6)+12*np.sin(w*3+c*.2))*(.5+.5*np.sin(w*2+c))
  # Overlap the noise at the loop boundary instead of fading to silence.
  m=R//2;u=np.linspace(0,1,m)
  y[-m:]=y[:m]*np.sin(u*pi/2)+y[-m:]*np.cos(u*pi/2)
  dst[:,c]=y
 dst=dst[R//2:]
 def event(y,time,pan=0):put(dst,y,time,pan)
 if l==0:
  for offset in [1.1,13.5]:
   t=times(6.4)
   rush=(.7*band(t,64,205)+.29*band(t,470,1680)+.21*np.sin(t*2*pi*139+14*np.sin(.8*t)))*env(t,2.8,3.2)
   dstpan=np.linspace(-.95,.95,len(t))
   event(rush[:,None]*np.sqrt(np.stack([1-dstpan,1+dstpan],axis=1)),offset)
   for j in range(16):
    event(drums[3]*.71,offset+.7+.32*j,j*.1-.8)
    event(drums[3]*.45,offset+.79+.32*j,j*.1-.8)
  for start in [8.1,9.52,20.1]:
   t=times(.29)
   event(.22*env(t,.08,.13)*np.sin(2*pi*(1250*t+14*np.sin(t*20))),start,rng.uniform(-.75,.75))
 elif l==1:
  for k in range(330):
   t=times(.094);h=rng.uniform(570,3310)
   event(.51*np.sin(2*pi*h*(t+.31*t*t))*np.exp(-59*t)*env(t,.002,.03),rng.uniform(0,d),rng.uniform(-.94,.94))
  for s in [3.1,5.7,18.2]:
   t=times(2.3)
   event(.37*(sine(t,110)+.63*sine(t,165)+.23*sine(t,331))*env(t,.32,1.16),s,-.56)
 elif l==2:
  for s in [2,6.8,11.6,16.4,21.2]:
   t=times(1.95)
   event((.45*band(t,500,2400)+.14*band(t,2400,6900))*env(t,.18,1.5),s,.67*np.sin(s))
   event(drums[3]*1.3,s-.23,-.3)
   event(drums[4]*.75,s-.22,-.3)
 elif l==3:
  for s in [1,9,16]:
   t=times(5)
   event((.24*band(t,120,415)+.09*band(t,550,2800))*env(t,2.2,2.65),s,.74*np.cos(s))
  for s in [5,14.8,19.6]:
   t=times(1.87)
   event(.15*(sine(t,740)+.61*sine(t,1110))*env(t,.02,.54)*np.exp(-1.98*t),s,.44)
 save('world'+str(l),dst,-18.4,.68)

def fx(name,y,peak=.72):
 save(name,y*env(np.arange(len(y))/R,.0013,.026),-16,peak)
for l in range(4):
 for i in range(3):
  t=times(.35)
  thump=np.sin(2*pi*((72+i*7)*t+1.4*(1-np.exp(-54*t))))*np.exp(-t*21)
  grain=band(t,200,1140)*np.exp(-30*t)
  toe=np.exp(-abs(t-.052-.006*i)*54)
  y=thump*.66+grain*.33
  if l==0:y+=toe*band(t,1280,4900)*.21
  if l==1:y+=toe*band(t,930,7600)*.42+.14*sine(t,1020+i*60)*np.exp(-abs(t-.074)*51)
  if l==2:y+=sum(sine(t,f+i*4)*np.exp(-t*17)*.23 for f in [268,531,875])+toe*.12*band(t,1150,4990)
  if l==3:y=.45*y+.44*band(t,390,3460)*np.exp(-abs(t-.064)*17)*(.85+.23*sine(t,64))
  fx(f'foot{l}_{i}',y)
 t=times(.71)
 y=band(t,125,1300)*.41+band(t,1800,6100)*[.16,.36,.25,.12][l]
 if l==2:y+=.17*np.sin(2*pi*(433*t-79*t*t))
 fx('skid'+str(l),y*(.81+.15*sine(t,20+l*8))*env(t,.054,.29))
 t=times(.52)
 y=(.68*band(t,40,252)+.35*band(t,400,2010))*np.exp(-t*12)
 y+=np.sin(2*pi*(59*t+1.31*(1-np.exp(-43*t))))*np.exp(-t*9)
 y+=band(t,650,6400)*[.15,.46,.21,.26][l]*np.exp(-abs(t-.065)*20)
 if l==2:y+=.39*(sine(t,226)+.56*sine(t,638))*np.exp(-t*8)
 fx('touch'+str(l),y)
for name,d,hz in [('spring',.25,260),('grasp',.21,1220),('vault',.32,560),('wall',.29,340),('mantle',.38,460),('dive',.43,170),('fly',.31,120)]:
 t=times(d)
 y=band(t,hz*.49,hz*3)*np.exp(-abs(t-.084)*16)*.65
 if name in ['vault','wall','grasp','mantle']:
  y+=.8*drums[3][:len(t)]+.65*drums[1][:len(t)]
  y+=band(t,1750,6500)*np.exp(-abs(t-.056)*76)*.24
 else:y+=.32*band(t,470,3100)*env(t,.047,d*.55)
 fx(name,y)
for i,name in enumerate(['fist','baton','tonfa','wrap']):
 t=times(.24)
 wind=band(t,125,1200)*.8+band(t,1210,4800)*.2
 sweep=np.exp(-((t-.074)/.048)**2)
 y=wind*sweep
 if i==1:y+=np.sin(2*pi*(820*t-1430*t*t))*sweep*.65
 if i==2:y+=.6*band(t,410,3340)*np.exp(-((t-.145)/.032)**2)
 if i==3:y+=np.sin(2*pi*(172*t+1100*t*t))*sweep*.52
 fx(name+'Air',y)
 t=times(.38)
 if i==0:y=(band(t,79,425)+sine(t,96))*np.exp(-t*24)
 if i==1:y=sum(sine(t,f)*np.exp(-t*12) for f in (649,1049,1738))+.65*band(t,1100,7900)*np.exp(-t*86)
 if i==2:y=(sine(t,453)+band(t,700,3110))*(np.exp(-t*51)+.75*np.exp(-abs(t-.068)*56))
 if i==3:y=np.tanh(2*np.sin(2*pi*(79*t+2*(1-np.exp(-28*t)))))*np.exp(-t*11)+.3*sine(t,622)*np.exp(-t*25)
 fx(name+'Tail',y)
