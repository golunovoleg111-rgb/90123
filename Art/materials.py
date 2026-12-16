import numpy as np, scipy.ndimage as nd, wave
from pathlib import Path
out=Path(__file__).resolve().parents[1]/'Project/Assets/TheEmpire/Resources'
rng=np.random.default_rng(411)
n=2048
def layer(k):
 a=rng.standard_normal((k,k)).astype('f')
 return nd.zoom(a,n/k,mode='grid-wrap',grid_mode=True,order=1)
def field(*keys):
 a=sum(layer(k)*v for k,v in keys)
 return (a-a.mean())/a.std()
y,x=np.indices((n,n),dtype='f')
chips=field((2048,1),(1024,.8),(512,.7),(128,.5),(32,.4))
cracks=abs(field((8,1),(32,.18),(128,.05),(512,.016)))
road=141+chips*24+field((8,1),(64,.5))*13-80*np.exp(-cracks*44)-30*(chips<-1.35)
grass=125+field((8,1),(32,.65),(128,.65),(512,.74),(1024,.5))*33+np.maximum(0,layer(1024))*17
wall=145+field((16,1),(128,.58),(1024,.71))*20+nd.gaussian_filter(layer(2048),(21,1),mode='wrap')*140
cloth=129+28*np.sin(x*np.pi/2)*np.cos(y*np.pi/2)+11*chips
np.clip(np.stack([road,grass,wall,cloth],-1),0,255).astype('uint8').tofile(out/'Surfaces.bytes')
for name,d in [('Dawn',29),('Crickets',27),('Rain',17),('Step',.26),('Build',.42),('Relay',1.8)]:
 t=np.arange(int(24000*d))/24000
 a=rng.normal(size=len(t))
 def tone(f):return np.sin(t*2*np.pi*f)
 if name=='Rain':a=.14*a+.28*nd.gaussian_filter(a,4)
 elif name=='Step':a=(.35*nd.gaussian_filter(a,2)+.18*tone(88))*np.exp(-22*t)+.06*a*np.exp(-31*abs(t-.09))
 elif name=='Build':a=(.4*tone(291)+.32*tone(876)+.38*a)*np.exp(-21*t)
 elif name=='Relay':a=.065*a+.23*tone(810)*(np.cos(t*20)>.45)
 else:
  a*=.001
  for i in range(13 if name=='Dawn' else 28):
   u=t-rng.uniform(.25,d-.65)
   f=rng.uniform(1400,2700) if name=='Dawn' else rng.uniform(3700,4450)
   a+=.095*np.sin(6.283*u*(f+(220*np.sin(u*29) if name=='Dawn' else 20)))*np.exp(-90*u*u)*(.58+.42*np.cos(u*(43 if name=='Dawn' else 230)))
 a*=np.minimum(1,np.minimum(t*90,(d-t)*70))
 with wave.open(str(out/(name+'.wav')),'wb') as w:
  w.setparams((1,2,24000,0,'NONE','NONE'));w.writeframes((np.clip(a,-1,1)*32000).astype('<i2').tobytes())
