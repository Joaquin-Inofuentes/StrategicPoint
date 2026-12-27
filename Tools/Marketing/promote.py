# pone el arte de tienda optimizado como propuestas 20, 40, 60 y 80
import json,os
from PIL import Image,ImageDraw
os.chdir(os.path.dirname(os.path.abspath(__file__)))
M=json.load(open('meta.json'))
def put(src,dst,size): Image.open(src).convert('RGB').resize(size,Image.LANCZOS).save(dst,quality=93)
bg=Image.new('RGB',(1200,600));d=ImageDraw.Draw(bg)
for r in range(700,0,-4):
    k=1-r/700;d.ellipse((600-r,300-r*.7,600+r,300+r*.7),fill=(int(14+52*k),int(6+20*k),int(10+4*k)))
lg=Image.open('final/logo.png').convert('RGBA');lg=lg.crop(lg.getbbox());w=1000;lg=lg.resize((w,round(lg.height*w/lg.width)),Image.LANCZOS)
bg.paste(lg,((1200-lg.width)//2,(600-lg.height)//2),lg);bg.save('out/logo19.jpg',quality=93)
put('final/icon.png','out/icon19.jpg',(512,512));put('final/library.png','out/vert19.jpg',(600,900));put('final/main.png','out/horz19.jpg',(1232,706))
N={'logo':('LOGOTIPO FINAL','Stencil con relieve: crema arriba, ámbar abajo. Sin adornos ni frases, se lee en miniatura. Recomendado.'),
 'icon':('ÍCONO FINAL','Un solo soldado, borde ámbar, fondo cálido contra uniforme azul. Reconocible a 32 px. Recomendado.'),
 'vert':('VERTICAL FINAL','Héroe con la escuadra seleccionada y solo el nombre del juego, como piden las cápsulas de Steam. Recomendada.'),
 'horz':('HORIZONTAL FINAL','Nombre a la izquierda, escuadra a la derecha. Los anillos verdes muestran la parte de estrategia. Recomendada.')}
for k,(t,n) in N.items(): M[k+'19'].update(title=t,note=n)
json.dump(M,open('meta.json','w'))
