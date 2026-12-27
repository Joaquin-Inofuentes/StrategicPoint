# pone el arte de tienda optimizado como propuestas 20, 40, 60 y 80
import json,os
from PIL import Image,ImageDraw
os.chdir(os.path.dirname(os.path.abspath(__file__)))
M=json.load(open('meta.json'))
def put(src,dst,size): Image.open(src).convert('RGB').resize(size,Image.LANCZOS).save(dst,quality=93)
# el logo va sobre el arte de campana desenfocado, igual que en la placa del trailer
from PIL import ImageFilter,ImageEnhance
h=Image.open('final/hero.png').convert('RGB');h=h.crop(((h.width-h.height*2)//2,0,(h.width+h.height*2)//2,h.height)).resize((1200,600),Image.LANCZOS)
bg=ImageEnhance.Brightness(h.filter(ImageFilter.GaussianBlur(9))).enhance(.42);d=ImageDraw.Draw(bg)
lg=Image.open('final/logo.png').convert('RGBA');lg=lg.crop(lg.getbbox());w=1000;lg=lg.resize((w,round(lg.height*w/lg.width)),Image.LANCZOS)
bg.paste(lg,((1200-lg.width)//2,(600-lg.height)//2),lg);bg.save('out/logo19.jpg',quality=93)
put('final/icon.png','out/icon19.jpg',(512,512));put('final/library.png','out/vert19.jpg',(600,900));put('final/main.png','out/horz19.jpg',(1232,706))
N={'logo':('LOGOTIPO FINAL','Stencil con relieve: crema arriba, ámbar abajo. Sin adornos ni frases, se lee en miniatura. Acá va sobre el arte de campaña; el archivo suelto tiene fondo transparente. Recomendado.'),
 'icon':('ÍCONO FINAL','Un solo soldado apuntando, con la cara a la vista, borde ámbar y fondo cálido contra uniforme azul. Reconocible a 32 px. Recomendado.'),
 'vert':('VERTICAL FINAL','El héroe dispara de tres cuartos con la cara a la vista, la escuadra seleccionada detrás y solo el nombre del juego, como piden las cápsulas de Steam. Recomendada.'),
 'horz':('HORIZONTAL FINAL','Nombre a la izquierda, héroe disparando a la derecha. Ningún personaje toca el título y los anillos verdes muestran la parte de estrategia. Recomendada.')}
for k,(t,n) in N.items(): M[k+'19'].update(title=t,note=n)
json.dump(M,open('meta.json','w'))
