# Copia lo generado a Docs/Marketing_Final/kit_recomendado (arte de tienda, piezas recomendadas, icono .ico y GIF)
import os,shutil,glob
from PIL import Image
AQUI=os.path.dirname(os.path.abspath(__file__));os.chdir(AQUI)
REPO=os.environ.get('REPO') or os.path.abspath(os.path.join(AQUI,'../..'))
K=os.path.join(REPO,'Docs/Marketing_Final/kit_recomendado')
for d in ('steam','gif'):os.makedirs(os.path.join(K,d),exist_ok=True)
for f in glob.glob('final/[!_]*.png'):shutil.copy(f,os.path.join(K,'steam',os.path.basename(f)))
for a,b in [('out/horz19.jpg','arte_horizontal.jpg'),('out/vert19.jpg','arte_vertical.jpg'),('out/desc19.jpg','descripcion.jpg'),('out/logo19.jpg','logo_final.jpg'),('final/icon.png','icono.png')]:shutil.copy(a,os.path.join(K,b))
Image.open('final/icon.png').convert('RGBA').save(os.path.join(K,'icono.ico'),sizes=[(16,16),(24,24),(32,32),(48,48),(64,64),(128,128),(256,256)])
for f in glob.glob('gif/*.gif'):shutil.copy(f,os.path.join(K,'gif',os.path.basename(f)))
print('kit en',K)
