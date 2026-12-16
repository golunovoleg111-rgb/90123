import os,math,random,wave,struct
random.seed(48)
for name,length in [('Contact',.28),('Salvage',.95),('Signal',1.9)]:
 samples=bytearray()
 prev=0
 for i in range(int(length*24000)):
  t=i/24000
  prev=.79*prev+.21*random.uniform(-1,1)
  def tone(f,d,at=0):
   u=t-at
   return 0 if u<=0 else math.sin(math.tau*f*u)*math.exp(-u*d)*min(1,u*190)
  if name=='Contact':v=(prev*2.7+tone(94,16)*.8)*math.exp(-t*14)
  elif name=='Signal':v=.41*tone(184,2.4)+.24*tone(273,3)+.35*tone(140,2.8,.52)+.16*prev
  else:v=.26*tone(938,9)+.25*tone(626,8,.112)+.3*tone(353,11,.16)+prev*math.exp(-t*5)
  samples+=struct.pack('<h',int(max(-1,min(1,v))*30000*min(1,(length-t)*15)))
 with wave.open(os.path.join(os.path.dirname(__file__),'../Project/Assets/TheEmpire/Resources/'+name+'.wav'),'wb') as out:
  out.setparams((1,2,24000,0,'NONE','not compressed'));out.writeframes(samples)
