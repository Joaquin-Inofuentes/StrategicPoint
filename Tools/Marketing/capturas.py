# Capturas de diciembre aclaradas para la ficha de tienda (Docs/Marketing_Final/kit_recomendado/capturas)
# [archivo en Assets/Validacion~, nombre, fraccion superior que se conserva: la vista de mando trae abajo una linea de depuracion]
import os,subprocess
AQUI=os.path.dirname(os.path.abspath(__file__));REPO=os.environ.get('REPO') or os.path.abspath(os.path.join(AQUI,'../..'))
OUT=os.path.join(REPO,'Docs/Marketing_Final/kit_recomendado/capturas');os.makedirs(OUT,exist_ok=True)
for src,name,keep in [('v2_097b_toma','blindado_goliat',1),('v2_101_campanario','vista_de_mando',.88),('r20_zonafinal_general_despues','zona_de_extraccion',1),
                      ('r20_zonafinal_llegada_D_despues','helicoptero',1),('v2_097b_aviso_canon','aviso_de_canon',1),('r19_tutorial_tanque_anillo_despues','tutorial',1)]:
    vf=f'crop=iw*{keep}:ih*{keep}:(iw-ow)/2:0,scale=1280:720:force_original_aspect_ratio=increase,crop=1280:720,eq=saturation=1.22:contrast=1.06:gamma=1.42:gamma_b=0.96,unsharp=5:5:0.6'
    subprocess.run(['ffmpeg','-v','error','-y','-i',os.path.join(REPO,'Assets/Validacion~',src+'.png'),'-vf',vf,'-q:v','3',os.path.join(OUT,name+'.jpg')],check=True)
    print(name)
