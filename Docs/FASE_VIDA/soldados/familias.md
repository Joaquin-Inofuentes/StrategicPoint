# Soldados: los 60 tipos (PLAN_FASE_VIDA §6.3, §8.3)

Códigos SOL-01 a SOL-60. SOL-01..06 (apoyo) ya están construidos; su línea es la de `Resources/Vida/Soldados/fichas/apoyo.txt`.

Cómo leerlo:
- Cada familia trae su bloque en formato de ficha (copiable a `fichas/<familia>.txt`) y después el detalle por tipo.
- Proporciones: multiplicadores sobre el cuerpo base en el orden pierna, torso, brazo, cuello, cabeza, hombros, cadera, encorvado.
- Equipo, animales y vehículos pequeños son mallas colgadas de huesos o del piso (`Equipo`); las medidas son orientativas.
- Los hechos de arena usan `Arena` (maniquíes, muros, `Disparale`, `Obra`). Lo que `Arena` no tiene lo monta el propio `HechoDeArena`, sin tocar archivos comunes (línea `Montaje:` de cada tipo):
  - Tirador real: `var arma = new ArmaDeTropa(maniqui, EspecDeArma.Fusil)` con `Dispersion = 0`; en `Paso`, `arma.FactorDeDispersion = ObrasDeTropa.FactorDeDispersion(maniqui)`, `arma.Tick(dt)` y `arma.TryFire(boca, arma.Apuntar(boca, blanco))`. Las balas paran en muros; `Disparale` no.
  - Maniquí que se puede frenar: `Caminar` ignora muros y `Motor.Atado`; el hecho mueve su `transform` en `Paso` y lo deja quieto si está atado o bajo la `Obra` del caso.
  - Los maniquíes no apuntan, no obedecen ni se alertan: la conducta deja una `Obra` (orden, parte, alarma) y el hecho la ejecuta en `Paso`; la vista o el cono de un enemigo se calculan ahí.
  - Agua, maleza, gas, minas: `ObrasDeTropa.Crear(tipo, null, pos, radio, s)` con su efecto en `AlAvanzar`; se consultan con `ObrasDeTropa.Buscar` (`a.Obras` cuenta solo las del sujeto).
  - Alturas y trepa: en edición no corre `Motor.Update` (ni `IniciarTrepaVertical` ni caída) y `Ir` va en línea recta; la conducta interpola `transform.position` y elige sus puntos de paso.
- Todo hecho exige una acción del sujeto; en todos se pide además que el sujeto siga vivo.

## Apoyo de fuego (hecho)

```
# id|codigo|nombre|indicativo|semilla|arma+distancia+tactica+habilidad+debilidad|pierna,torso,brazo,cuello,cabeza,hombros,cadera,encorvado (x base)|clip|vida|alcance|aviso|color|malla|rasgo|contra|etiquetas
apoyo-01|SOL-01|Ametrallador pesado con tripode|YUNQUE|101|ametralladora_pesada+media+puesto_fijo+suprime+tarda_en_montar|0.95,1.15,1.0,0.7,1.0,1.3,1.2,1.0|montar_tripode|220|30|0.8|c8a03c|Pesado|Planta el tripode y barre en rafagas largas que desordenan la punteria enemiga|Flanquearlo mientras monta el tripode|apoyo,pesado
apoyo-02|SOL-02|Morterista|PARABOLA|102|mortero_ligero+larga+tiro_indirecto+area_con_arco+no_dispara_cerca|0.82,1.1,1.0,1.0,1.2,1.0,1.15,2.0|cargar_mortero|130|40|1.2|d07030|Fusilero|Deja caer granadas en arco por encima de todo, nunca a menos de 8 m|Acercarse a menos de 8 m|apoyo,area
apoyo-03|SOL-03|Antitanque|PUAS|103|cohete_pesado+media+caza_blindados+perfora+un_tiro_y_reubica|1.18,1.0,1.18,1.0,0.9,1.1,1.0,1.0|hombrear_tubo|140|34|1.0|a0c040|Asalto|Elige al mas blindado, tira un cohete y cambia de sitio|Rodearlo con infanteria suelta: recarga muy lento|apoyo,antiblindaje
apoyo-04|SOL-04|Granadero rotativo|REPIQUE|104|lanzagranadas_rotativo+corta_media+limpia_coberturas+rafaga_de_tres+impreciso_lejos|1.0,0.85,1.15,1.3,1.1,1.15,0.85,1.0|girar_tambor|150|22|0.6|40b060|Asalto|Descarga tres granadas en arco por encima de los muros|Mantenerse a mas de 22 m|apoyo,area
apoyo-05|SOL-05|Antiaereo de hombro|CENIT|105|misil_antiaereo+muy_larga+vigila_el_cielo+misil_guiado+indefenso_en_tierra|1.15,0.9,1.0,1.4,1.0,0.85,0.85,0.3|barrer_cielo|120|60|1.0|4090d0|Francotirador|Solo mira hacia arriba: misil guiado contra todo lo que vuela|Atacarlo por tierra, casi no se defiende|apoyo,antiaereo
apoyo-06|SOL-06|Observador de artilleria|TRUENO|106|prismaticos_y_radio+extrema+observa_de_lejos+artilleria_diferida+sin_fuego_propio|1.0,1.0,0.85,1.2,1.15,0.85,1.0,1.6|pedir_fuego|100|55|1.5|b060c0|Francotirador|Marca un punto y tres segundos despues cae una salva|Moverse cuando suena el silbido|apoyo,mando
```

### SOL-01 YUNQUE — Ametrallador pesado con tripode
- Firma: `ametralladora_pesada+media+puesto_fijo+suprime+tarda_en_montar`. Proporciones: `0.95,1.15,1.0,0.7,1.0,1.3,1.2,1.0`.
- Equipo (silueta): Trípode plegado de patas largas en la espalda, tambor de cinta en la cadera y ametralladora larga; trípode desplegado en el piso.
- Porte: Ametralladora baja con las dos manos, torso algo inclinado.
- Clip `montar_tripode`: 2,4 s: rodilla en tierra, descarga el trípode de la espalda, lo clava delante y alimenta la cinta a tirones.
- Decisión: Planificador acercarse, montar (2,2 s), barrer; desmonta si no hay enemigo.
- Habilidad: Ráfaga que multiplica x2,2 la dispersión de los enemigos a 6 m del blanco.
- Hecho de arena: Con tres enemigos a 24 m monta el trípode sin moverse después y les multiplica la dispersión.
- Contra: Flanquearlo mientras monta el tripode.

### SOL-02 PARABOLA — Morterista
- Firma: `mortero_ligero+larga+tiro_indirecto+area_con_arco+no_dispara_cerca`. Proporciones: `0.82,1.1,1.0,1.0,1.2,1.0,1.15,2.0`.
- Equipo (silueta): Tubo grueso en diagonal y placa base redonda a la espalda, granadas al pecho; tubo emplazado.
- Porte: Mano derecha al tubo, izquierda baja, encorvado.
- Clip `cargar_mortero`: 2,2 s: rodilla en tierra, sube la granada, la deja caer en la boca y se tapa los oídos.
- Decisión: Se aparta de los enemigos a <8 m y bombardea al grupo más apretado fuera de ese radio.
- Habilidad: Proyectil en arco de radio 3,5 m que pasa por encima de muros.
- Hecho de arena: Se aparta del enemigo pegado sin tirarle cerca y bombardea en arco (>3 m de alto) al grupo lejano.
- Contra: Acercarse a menos de 8 m.

### SOL-03 PUAS — Antitanque
- Firma: `cohete_pesado+media+caza_blindados+perfora+un_tiro_y_reubica`. Proporciones: `1.18,1.0,1.18,1.0,0.9,1.1,1.0,1.0`.
- Equipo (silueta): Tubo gordo al hombro con dos cohetes de repuesto parados a la espalda.
- Porte: Tubo hombreado con las dos manos, torso ladeado.
- Clip `hombrear_tubo`: 2,0 s: hombrea el tubo, comprueba la mira y la zona de atrás girando torso y cabeza.
- Decisión: Elige al de más vida máxima, tira y se reubica 6 m de costado.
- Habilidad: Cohete de 180 (x4 contra vehículos).
- Hecho de arena: Ignora a los blandos cercanos, le saca 150+ al blindado y se corre 4 m después del tiro.
- Contra: Rodearlo con infanteria suelta: recarga muy lento.

### SOL-04 REPIQUE — Granadero rotativo
- Firma: `lanzagranadas_rotativo+corta_media+limpia_coberturas+rafaga_de_tres+impreciso_lejos`. Proporciones: `1.0,0.85,1.15,1.3,1.1,1.15,0.85,1.0`.
- Equipo (silueta): Tambor grande delante, bandolera de granadas cruzada y hombreras.
- Porte: Arma a la cadera, torso girado.
- Clip `girar_tambor`: 1,8 s: abre el arma, gira el tambor a manotazos y cierra.
- Decisión: Tira sin necesidad de ver: cierra distancia, se despega a <5 m y descarga.
- Habilidad: Tres granadas en arco por ráfaga.
- Hecho de arena: Le pega a dos enemigos tapados por un muro descargando de a tres.
- Contra: Mantenerse a mas de 22 m.

### SOL-05 CENIT — Antiaereo de hombro
- Firma: `misil_antiaereo+muy_larga+vigila_el_cielo+misil_guiado+indefenso_en_tierra`. Proporciones: `1.15,0.9,1.0,1.4,1.0,0.85,0.85,0.3`.
- Equipo (silueta): Tubo largo apuntando al cielo, caja de mira y antena-radar en la espalda.
- Porte: Tubo inclinado hacia arriba, cabeza alzada.
- Clip `barrer_cielo`: 3,0 s: barre el cielo con el tubo arriba de un lado a otro, pies firmes.
- Decisión: Solo mira lo que vuela (>3 m de altura); sin blanco aéreo barre el cielo.
- Habilidad: Misil guiado que corrige rumbo en vuelo.
- Hecho de arena: Con un peatón a 10 m y un aparato a 9 m de altura, derriba lo que vuela y no toca al peatón.
- Contra: Atacarlo por tierra, casi no se defiende.

### SOL-06 TRUENO — Observador de artilleria
- Firma: `prismaticos_y_radio+extrema+observa_de_lejos+artilleria_diferida+sin_fuego_propio`. Proporciones: `1.0,1.0,0.85,1.2,1.15,0.85,1.0,1.6`.
- Equipo (silueta): Radio alta con antena de látigo, prismáticos, portaplanos y gorra con visera.
- Porte: Mano derecha al pecho con prismáticos, izquierda en la cadera.
- Clip `pedir_fuego`: 2,8 s: mira por los prismáticos, barre, toma el microteléfono y da la orden bajando el brazo.
- Decisión: Guarda 20 m, observa y pide fuego cada 9 s sin disparar.
- Habilidad: Salva de tres obuses diferida 3 s.
- Hecho de arena: Sin disparar ni acercarse a menos de 20 m, le saca 60+ a un grupo tapado a 36 m.
- Contra: Moverse cuando suena el silbido.

## Asalto

```
# id|codigo|nombre|indicativo|semilla|arma+distancia+tactica+habilidad+debilidad|pierna,torso,brazo,cuello,cabeza,hombros,cadera,encorvado (x base)|clip|vida|alcance|aviso|color|malla|rasgo|contra|etiquetas
asalto-01|SOL-07|Fusilero|BAYONETA|107|fusil_con_bayoneta+media+avance_por_saltos+cubre_al_companero+sin_area|1.0,1.0,1.0,1.0,1.0,1.0,1.0,1.0|saltos_alternados|110|24|0.5|6b7a3a|Fusilero|Avanza por saltos con un companero: uno corre mientras el otro tira|Separarlo de su pareja: sin nadie que turne pierde la cobertura|asalto,linea
asalto-02|SOL-08|Granadero|CASCOTE|108|granadas_de_mano+corta+desaloja_parapetos+granada_cocinada+pocas_granadas|0.9,1.2,1.15,0.9,0.95,1.2,1.1,1.0|cocinar_granada|120|18|0.9|8a5a30|Asalto|Cocina la granada en la mano para que explote apenas cae detras del parapeto|Hacerle gastar las cuatro contra blancos sueltos|asalto,area
asalto-03|SOL-09|Brechero con escopeta|ARIETE|109|escopeta_y_ariete+muy_corta+derriba_la_puerta+rompe_coberturas+inutil_a_distancia|0.85,1.25,0.95,0.75,0.95,1.35,1.2,0.8|embestida_de_ariete|170|8|0.7|555560|Pesado|Rompe la barricada con el ariete y entra disparando|Tirarle desde lejos en campo abierto|asalto,demolicion
asalto-04|SOL-10|Tirador designado|HORQUILLA|110|fusil_semiautomatico_con_mira+media_larga+apoyo_de_escuadra+remata_heridos+lento_de_cerca|1.18,0.9,1.05,1.2,0.9,0.9,0.9,0.6|clavar_horquilla|100|40|0.7|2f5d50|Francotirador|Remata a los heridos que la escuadra deja a medias|Atacarlo sano y de cerca|asalto,precision
asalto-05|SOL-11|Ametrallador ligero|CADENA|111|ametralladora_ligera+corta_media+dispara_caminando+fuego_en_marcha+recarga_larga|0.8,1.15,1.25,0.85,1.0,1.25,1.3,1.3|marcha_de_fuego|160|22|0.6|7a6a20|Pesado|No se detiene nunca: avanza barriendo en abanico|Esperar la recarga de 7 s|asalto,supresion
asalto-06|SOL-12|Lanzacohetes|GRANIZO|112|lanzacohetes_multiple+media_larga+andanada_y_recarga+salva_en_area+retroceso_peligroso|1.1,1.1,0.8,0.8,1.15,1.15,0.9,0.5|cargar_cajon|130|35|1.3|b03020|Asalto|Suelta cuatro cohetes seguidos en linea sobre una zona|Cargarle encima durante la recarga de 9 s|asalto,area
```

### SOL-07 BAYONETA — Fusilero
- Firma: `fusil_con_bayoneta+media+avance_por_saltos+cubre_al_companero+sin_area`. Proporciones: `1.0,1.0,1.0,1.0,1.0,1.0,1.0,1.0`.
- Equipo (silueta): Rollo de manta horizontal encima de los hombros, el doble de ancho que ellos; bayoneta de 50 cm que alarga el fusil; pala de zapa colgada al muslo izquierdo.
- Porte: Fusil cruzado en diagonal sobre el pecho, bayoneta asomando por encima del hombro izquierdo.
- Clip `saltos_alternados`: 3,0 s asimétrico, plano sagital: pica rodilla a tierra y apunta (0-1,0 s), brazo izquierdo señala adelante a la altura de la cabeza, se impulsa apoyando la mano izquierda en el piso y da dos zancadas largas agachado; la cabeza baja, sube y vuelve a bajar.
- Decisión: Máquina de turnos: si el aliado más cercano está disparando, corre 5 m hacia el enemigo; si el aliado está corriendo, se arrodilla y tira; nunca se mueven los dos a la vez. Solo, avanza de muro en muro.
- Habilidad: Fuego de cobertura: mientras su pareja avanza, multiplica x1,8 la dispersión del enemigo al que apunta.
- Hecho de arena: Con un aliado caminando 20 m hacia un tirador enemigo, el enemigo queda con factor de dispersión >1,5 mientras el aliado avanza, y el sujeto gana 10 m solo en los intervalos en que el aliado está quieto.
- Contra: Separarlo de su pareja: sin nadie que turne pierde la cobertura.

### SOL-08 CASCOTE — Granadero
- Firma: `granadas_de_mano+corta+desaloja_parapetos+granada_cocinada+pocas_granadas`. Proporciones: `0.9,1.2,1.15,0.9,0.95,1.2,1.1,1.0`.
- Equipo (silueta): Dos morrales esféricos enormes a los lados de la cadera (silueta de pera) y un abanico de cinco granadas de palo que sobresale detrás de la cabeza como crestas.
- Porte: Granada en la mano derecha junto a la oreja, izquierda extendida al frente marcando la distancia.
- Clip `cocinar_granada`: 2,6 s, gran arco vertical de un solo brazo: tira del seguro a la altura del ombligo, se queda inmóvil contando con tres cabeceos, lleva la derecha muy atrás hasta la rodilla, lanza por encima de la cabeza con paso largo y se tira de bruces cubriéndose la nuca.
- Decisión: Elige como blanco el enemigo que no ve (tapado por un muro), calcula el tiempo de cocinado = 3,5 s menos el vuelo; sin blanco tapado retiene las granadas y usa pistola.
- Habilidad: Granada de explosión inmediata al tocar el piso (radio 3 m, 70 de daño), 4 por vida.
- Hecho de arena: Desde 16 m o menos, una sola granada de mano (un solo lanzamiento) hace 60+ a dos enemigos tras un muro, detona <0,3 s después de tocar el suelo y el muro queda en pie.
- Montaje: la conducta registra la `Obra` "granada_mano" al soltarla; el hecho sigue ese proyectil en `Paso` para medir contacto y detonación.
- Contra: Hacerle gastar las cuatro contra blancos sueltos.

### SOL-09 ARIETE — Brechero con escopeta
- Firma: `escopeta_y_ariete+muy_corta+derriba_la_puerta+rompe_coberturas+inutil_a_distancia`. Proporciones: `0.85,1.25,0.95,0.75,0.95,1.35,1.2,0.8`.
- Equipo (silueta): Ariete cilíndrico grueso de 1,3 m atravesado detrás de la cintura, asomando por ambos lados; palanca de uña vertical en la espalda; visera cuadrada.
- Porte: Escopeta corta a la altura de la cadera en la mano derecha, izquierda atrás sujetando el ariete.
- Clip `embestida_de_ariete`: 2,2 s, simétrico y horizontal: toma el ariete con las dos manos al costado derecho, lo balancea atrás y adelante dos veces cada vez más amplio, pies clavados en guardia abierta, tercer golpe con todo el torso y rebote; cabeza agachada entre los brazos.
- Decisión: Traza la línea al enemigo; si la corta una cobertura va a esa cobertura (no la rodea), la derriba y entra; dentro de 6 m usa la escopeta.
- Habilidad: Destruye un obstáculo sólido (muro bajo, barricada) en 3 golpes; deja escombros.
- Hecho de arena: Enemigo encerrado en un cubículo de muros: abre un hueco en el muro frontal, entra y queda a menos de 3 m de él, dañándolo, en <10 s.
- Montaje: el muro frontal es una `Obra` "muro_rompible" con `Objeto = a.Muro(...)`; `Retirar` lo destruye.
- Contra: Tirarle desde lejos en campo abierto.

### SOL-10 HORQUILLA — Tirador designado
- Firma: `fusil_semiautomatico_con_mira+media_larga+apoyo_de_escuadra+remata_heridos+lento_de_cerca`. Proporciones: `1.18,0.9,1.05,1.2,0.9,0.9,0.9,0.6`.
- Equipo (silueta): Horquilla de tiro en V, un bastón desde el piso hasta el pecho por delante del cuerpo; fusil largo con mira gruesa; capucha puntiaguda.
- Porte: Horquilla clavada en la izquierda, fusil apoyado encima con la derecha.
- Clip `clavar_horquilla`: 3,2 s casi inmóvil con gestos verticales: levanta la horquilla en alto y la clava de golpe, desliza el fusil encima, gira la perilla de la mira con dos dedos (muñeca), pierna derecha cruzada detrás en semiarrodillado; la cabeza se inclina de lado hasta la culata y se queda.
- Decisión: Ordena blancos por vida restante ascendente entre los visibles a 15-45 m; solo dispara al que puede matar de un tiro; si ninguno, espera sin gastar.
- Habilidad: Tiro de remate: daño x2 contra enemigos por debajo del 40 % de vida.
- Hecho de arena: Con dos enemigos sanos (900) y dos heridos (60 sobre 200) a 30 m, derriba a los dos heridos, un disparo cada uno, y a los sanos no les hace daño.
- Contra: Atacarlo sano y de cerca.

### SOL-11 CADENA — Ametrallador ligero
- Firma: `ametralladora_ligera+corta_media+dispara_caminando+fuego_en_marcha+recarga_larga`. Proporciones: `0.8,1.15,1.25,0.85,1.0,1.25,1.3,1.3`.
- Equipo (silueta): Cintas de munición en grandes lazos que cuelgan de los hombros hasta las rodillas formando una falda abierta; cajón de cinta cuadrado a un lado; caño con manija.
- Porte: Ametralladora baja a la cadera con las dos manos, correa al hombro.
- Clip `marcha_de_fuego`: 1,6 s, ritmo rápido en plano horizontal: barre de izquierda a derecha y vuelta con todo el torso mientras da pasos cortos arrastrados de pies anchos; rebote de hombros a 8 Hz; la cabeza queda fija mirando al frente.
- Decisión: Siempre camina hacia el centro del grupo enemigo a 1 m/s disparando; si la cinta baja de 20 % retrocede hasta un muro para cambiarla.
- Habilidad: Dispara en abanico mientras camina, sin penalidad por moverse.
- Hecho de arena: Avanza 8 m a no más de 1,5 m/s hacia tres enemigos separados en abanico y pega a los tres sin haber estado quieto más de 0,5 s.
- Contra: Esperar la recarga de 7 s.

### SOL-12 GRANIZO — Lanzacohetes
- Firma: `lanzacohetes_multiple+media_larga+andanada_y_recarga+salva_en_area+retroceso_peligroso`. Proporciones: `1.1,1.1,0.8,0.8,1.15,1.15,0.9,0.5`.
- Equipo (silueta): Cajón cuadrado de cuatro bocas sobre el hombro derecho, tan grande como el torso; dos placas deflectoras en la espalda; orejeras grandes.
- Porte: Cajón al hombro, derecha en el gatillo, izquierda arriba sujetando la tapa.
- Clip `cargar_cajon`: 2,8 s: mira por encima del hombro comprobando atrás, planta los pies uno detrás de otro, cuatro sacudidas escalonadas en que el torso se va hacia atrás cada vez más, da un paso de recuperación hacia atrás y baja el cajón hasta el piso para cargarlo con ambas manos de a un tubo.
- Decisión: No tira si hay un aliado o un muro a menos de 4 m detrás; busca la fila de enemigos más larga, se alinea con ella y vacía los cuatro tubos.
- Habilidad: Andanada de cuatro cohetes escalonados a 2 m entre sí (línea de 8 m).
- Hecho de arena: Cuatro enemigos en fila separados 2 m: da un paso para no tener el muro a la espalda y una sola andanada de 4 proyectiles propios daña a los cuatro.
- Contra: Cargarle encima durante la recarga de 9 s.

## Reconocimiento

```
# id|codigo|nombre|indicativo|semilla|arma+distancia+tactica+habilidad+debilidad|pierna,torso,brazo,cuello,cabeza,hombros,cadera,encorvado (x base)|clip|vida|alcance|aviso|color|malla|rasgo|contra|etiquetas
recon-01|SOL-13|Explorador|RASTRO|113|carabina_y_baston+media+adelantarse_y_avisar+revela_posiciones+fragil|1.2,0.85,1.0,1.0,1.0,0.9,0.85,0.9|leer_huellas|90|30|0.5|9a8a50|Francotirador|Va por delante, lee el suelo y senala a los que la escuadra no ve|Emboscarlo en su recorrido|recon,marca
recon-02|SOL-14|Francotirador|SIGILO|114|fusil_de_cerrojo_antimaterial+extrema+camuflaje_y_cambio_de_nido+un_tiro_letal+cerrojo_lento|0.9,1.0,1.2,0.8,0.8,1.2,1.1,2.2|cuerpo_a_tierra|80|65|1.5|405030|Francotirador|Invisible mientras no se mueve; tras cada tiro cambia de nido|Acercarse a menos de 12 m|recon,precision
recon-03|SOL-15|Observador con telemetro|PARALAJE|115|telemetro_y_subfusil+larga+puesto_de_observacion+corrige_punteria_aliada+indefenso_observando|1.0,1.15,0.85,1.3,1.25,0.85,1.0,0.2|medir_distancia|100|50|0.8|3090a0|Fusilero|Canta las distancias y los aliados corrigen el tiro|Obligarlo a moverse: pierde la medición|recon,apoyo
recon-04|SOL-16|Comando nocturno|LECHUZA|116|ballesta+corta+acercarse_por_la_espalda+baja_silenciosa+fragil_de_frente|1.15,0.9,1.15,0.9,0.9,1.15,0.8,1.6|tensar_ballesta|90|14|0.4|202840|Flanqueador|Entra por detras y mata sin que nadie se entere|Ponerse espalda contra espalda|recon,sigilo
recon-05|SOL-17|Paracaidista|CAIDA|117|subfusil_plegable+corta_media+asalto_por_sorpresa+salto_vertical+municion_limitada|0.8,1.0,1.0,1.0,1.1,1.1,1.25,1.0|aterrizaje_y_rodada|120|20|0.8|a04050|Asalto|Cae desde arriba detras de la linea y rueda al aterrizar|Tirarle mientras baja|recon,movilidad
recon-06|SOL-18|Buzo tactico|MEDUSA|118|arpon+muy_corta+emboscada_desde_el_agua+invisible_en_agua+torpe_en_tierra|0.85,1.2,1.1,1.25,1.0,1.15,0.9,0.5|salir_del_agua|130|12|0.9|106070|Flanqueador|Espera sumergido y arponea de abajo|No pasar junto al agua|recon,agua
```

### SOL-13 RASTRO — Explorador
- Firma: `carabina_y_baston+media+adelantarse_y_avisar+revela_posiciones+fragil`. Proporciones: `1.2,0.85,1.0,1.0,1.0,0.9,0.85,0.9`.
- Equipo (silueta): Sombrero de ala redonda muy ancha (el doble de los hombros) y bastón largo más alto que la cabeza con cintas.
- Porte: Bastón en la izquierda como cayado, carabina colgada a la espalda.
- Clip `leer_huellas`: 3,4 s a ras del piso: se pone en cuclillas profunda, barre el suelo con la palma en un semicírculo, se lleva los dedos a la cara, gira la cabeza en la dirección hallada y se levanta señalando con el bastón horizontal.
- Decisión: Recorre puntos de búsqueda alrededor de los muros sin disparar; al ver un enemigo nuevo lo marca y se repliega 8 m hacia los aliados.
- Habilidad: Marcar: el enemigo recibe daño x1,3 y queda visible para los aliados 15 s.
- Hecho de arena: Con dos enemigos tras muros distintos y a 30 m entre sí, llega a ver a cada uno con línea propia, lo marca y vuelve a menos de 5 m del aliado de retaguardia, sin disparar.
- Contra: Emboscarlo en su recorrido.

### SOL-14 SIGILO — Francotirador
- Firma: `fusil_de_cerrojo_antimaterial+extrema+camuflaje_y_cambio_de_nido+un_tiro_letal+cerrojo_lento`. Proporciones: `0.9,1.0,1.2,0.8,0.8,1.2,1.1,2.2`.
- Equipo (silueta): Capa de tiras colgantes (ghillie) con una joroba de ramas de 50 cm detrás de la cabeza y los hombros (montículo asimétrico de perfil, hasta las pantorrillas); fusil de 1,6 m con freno de boca grande.
- Porte: Fusil a lo largo del cuerpo, casi arrastrando la punta.
- Clip `cuerpo_a_tierra`: 4,0 s: se deja caer a cuerpo a tierra (cuerpo entero horizontal), codos apoyados, piernas abiertas en V, acciona el cerrojo con la derecha en un pequeño círculo, respira (torso sube y baja una vez) y repta de lado medio metro.
- Decisión: Quieto y sin disparar hasta tener blanco >30 m; prioriza al que esté apuntando a un aliado; después de un tiro repta a otro nido a 6 m.
- Habilidad: Camuflaje: inmóvil 2 s, los enemigos no lo eligen como blanco a más de 12 m; tiro de 220.
- Hecho de arena: Elimina de un tiro a un tirador a 55 m que hostiga a un aliado y termina a 5 m o más del nido desde el que tiró.
- Montaje: tirador real; pasa a tirarle al sujeto si lo ve después del disparo.
- Contra: Acercarse a menos de 12 m.

### SOL-15 PARALAJE — Observador con telemetro
- Firma: `telemetro_y_subfusil+larga+puesto_de_observacion+corrige_punteria_aliada+indefenso_observando`. Proporciones: `1.0,1.15,0.85,1.3,1.25,0.85,1.0,0.2`.
- Equipo (silueta): Telémetro de coincidencia: barra horizontal de 1 m a la altura de los ojos con un objetivo grueso en cada punta, sobre arnés; trípode corto colgado atrás.
- Porte: Las dos manos en los extremos de la barra, codos abiertos como alas.
- Clip `medir_distancia`: 3,0 s vertical y sagital: toma tres medidas a tres alturas (de pie, media sentadilla, cuclillas) sin girar el torso, sube y baja la barra, gira las dos perillas en sentido opuesto y al final levanta una mano contando con los dedos; pies juntos.
- Decisión: Se ubica detrás de la línea aliada (nunca por delante del aliado más retrasado) y elige el blanco al que apuntan más aliados.
- Habilidad: Corrección: solo los aliados a 15 m que tiran al blanco medido pasan a dispersión x0,6.
- Hecho de arena: Con tres aliados a 14 m, dos pegando a un enemigo y uno a otro, sin disparar deja a los dos primeros en dispersión <=0,65 y al tercero en 1,0.
- Montaje: el fuego aliado es `Disparale`; la conducta lee quién pega a quién suscribiéndose a `DamageTakenEvent` (y se desuscribe).
- Contra: Obligarlo a moverse: pierde la medición.

### SOL-16 LECHUZA — Comando nocturno
- Firma: `ballesta+corta+acercarse_por_la_espalda+baja_silenciosa+fragil_de_frente`. Proporciones: `1.15,0.9,1.15,0.9,0.9,1.15,0.8,1.6`.
- Equipo (silueta): Visor nocturno de cuatro tubos que sobresale de la cara; ballesta de brazos anchos (forma de T) y carcaj cuadrado en la cadera.
- Porte: Ballesta baja con los brazos del arco perpendiculares, en cuclillas.
- Clip `tensar_ballesta`: 2,4 s: pisa la estribera (una pierna sube hasta la cintura y baja), tira de la cuerda con las dos manos de piso a pecho, coloca el virote, se desliza en tres pasos cruzados muy bajos; la cabeza gira a sacudidas como un ave.
- Decisión: Calcula el punto 3 m detrás del enemigo según su orientación y va por el arco más largo evitando su cono de visión de 120 grados; solo tira desde atrás.
- Habilidad: Baja silenciosa: desde la espalda mata a enemigos de hasta 200 y no alerta a los demás.
- Hecho de arena: Parte a 20 m, rodea y elimina de un virote por la espalda, desde 14 m o menos, al centinela trasero de dos que miran adelante; el otro sigue vivo y sin verlo.
- Montaje: cada centinela tira en `Paso` con `Disparale` si el sujeto entra en su cono de 120 grados.
- Contra: Ponerse espalda contra espalda.

### SOL-17 CAIDA — Paracaidista
- Firma: `subfusil_plegable+corta_media+asalto_por_sorpresa+salto_vertical+municion_limitada`. Proporciones: `0.8,1.0,1.0,1.0,1.1,1.1,1.25,1.0`.
- Equipo (silueta): Paracaídas en mochila alta, reserva abultada en la barriga y bolsa de pierna colgando entre las rodillas (perfil con tres bultos).
- Porte: Manos arriba en las bandas del arnés cuando no tira, subfusil cruzado sobre la reserva.
- Clip `aterrizaje_y_rodada`: 2,0 s: brazos estirados sobre la cabeza tirando de las bandas, piernas juntas, golpe en cuclillas, rodada completa por el costado (cuerpo gira 360 grados) y sale de pie con una rodilla arriba.
- Decisión: Espera fuera de combate hasta que haya un grupo enemigo fijado; salta al punto despejado 4 m detrás y vacía el cargador; sin munición se repliega.
- Habilidad: Salto: aparece desde 12 m de altura sobre un punto a elección, sin daño de caída, una vez.
- Hecho de arena: Sube a más de 6 m, cae al otro lado de un muro largo sin abertura y le pega por la espalda a un enemigo antes de 8 s.
- Montaje: la conducta interpola la caída sobre `transform.position`; el hecho registra la altura máxima.
- Contra: Tirarle mientras baja.

### SOL-18 MEDUSA — Buzo tactico
- Firma: `arpon+muy_corta+emboscada_desde_el_agua+invisible_en_agua+torpe_en_tierra`. Proporciones: `0.85,1.2,1.1,1.25,1.0,1.15,0.9,0.5`.
- Equipo (silueta): Dos botellas en la espalda, aletas largas de 60 cm en los pies, máscara y tubo que sobresale sobre la cabeza.
- Porte: Arpón largo en horizontal a la altura del pecho, paso de pato levantando las rodillas.
- Clip `salir_del_agua`: 3,6 s ondulante: brazada amplia simétrica de atrás adelante, patada alternada con las rodillas muy altas, emerge arqueando el torso y la cabeza de abajo hacia arriba, se levanta la máscara y extiende el arpón.
- Decisión: Va al charco más cercano al paso enemigo, se agacha dentro y no tira hasta que un enemigo esté a <8 m; luego vuelve al agua.
- Habilidad: Sumergido en zona de agua no es blanco de nadie; arpón de 130 que arrastra al herido 3 m hacia el agua.
- Hecho de arena: Desde un charco, arponea a un enemigo que pasa a 7 m y lo deja 2,5 m o más cerca del agua.
- Montaje: charco = `Obra` "agua"; el enemigo tiene tirador real que solo dispara al sujeto si está fuera del charco.
- Contra: No pasar junto al agua.

## Ingenieros

```
# id|codigo|nombre|indicativo|semilla|arma+distancia+tactica+habilidad+debilidad|pierna,torso,brazo,cuello,cabeza,hombros,cadera,encorvado (x base)|clip|vida|alcance|aviso|color|malla|rasgo|contra|etiquetas
ingenieros-01|SOL-19|Minador|SIEMBRA|119|minas_antipersona+corta+minar_el_paso+campo_minado+lento_para_sembrar|0.85,1.15,1.0,0.85,1.0,1.15,1.15,1.8|sembrar_mina|130|16|1.0|806030|Fusilero|Siembra minas en la ruta que el enemigo va a usar|Cambiar de ruta|ingeniero,trampa
ingenieros-02|SOL-20|Desminador|ESCOBA|120|detector_de_metales+corta+barrer_la_zona+desactiva_minas+casi_desarmado|0.8,1.0,1.3,0.85,1.3,1.0,1.0,1.4|barrer_con_detector|150|6|0.7|d0b020|Medico|Limpia el terreno para que la escuadra pase|Dispararle mientras barre|ingeniero,defensa
ingenieros-03|SOL-21|Demoliciones|MECHA|121|cargas_y_detonador+media+colocar_y_detonar+explosion_a_distancia+vulnerable_al_colocar|1.1,0.85,0.9,1.15,1.1,0.85,0.95,0.9|girar_carrete_y_detonar|110|25|1.2|e06010|Fusilero|Adhiere la carga, tiende cable y detona cuando conviene|Matarlo antes de que llegue al émbolo|ingeniero,area
ingenieros-04|SOL-22|Constructor de coberturas|MURALLA|122|pala_y_sacos+corta+fortificar_aliados+levanta_parapetos+lento_cargado|0.8,1.3,1.1,0.75,0.95,1.35,1.3,1.1|apilar_sacos|180|10|0.8|b09060|Pesado|Pone un parapeto entre el fuego y el companero|Flanquear el parapeto|ingeniero,defensa
ingenieros-05|SOL-23|Mecanico|TUERCA|123|pistola_y_llave+corta+seguir_al_aparato+repara_equipo+flojo_en_combate|1.0,1.1,1.25,1.0,1.0,1.1,0.85,1.2|ajustar_tuercas|120|8|0.6|4060a0|Civil|Devuelve a la vida torretas, parapetos y armas trabadas|Destruir lo que repara desde lejos|ingeniero,apoyo
ingenieros-06|SOL-24|Lanzallamas|BRASA|124|lanzallamas+muy_corta+limpiar_pasillos+prende_fuego+tanque_explosivo|0.95,1.25,0.95,0.75,0.8,1.0,1.1,1.0|rociar_en_abanico|160|9|0.9|ff5010|Pesado|Deja el suelo ardiendo y nadie cruza|Pegarle al tanque desde más de 9 m|ingeniero,area
```

### SOL-19 SIEMBRA — Minador
- Firma: `minas_antipersona+corta+minar_el_paso+campo_minado+lento_para_sembrar`. Proporciones: `0.85,1.15,1.0,0.85,1.0,1.15,1.15,1.8`.
- Equipo (silueta): Columna angosta de seis discos de mina de canto, uno sobre otro, en un bastidor a la espalda que supera la cabeza en 40 cm (no más ancha que el torso).
- Porte: Una mina plana contra la cadera derecha, palita en la izquierda.
- Clip `sembrar_mina`: 2,8 s: paso atrás en cuclillas, cava con la izquierda tres golpes cortos en el piso, saca un disco por encima del hombro, lo apoya con las dos manos, lo cubre barriendo y retrocede dos pasos de espaldas; la cabeza mira siempre hacia el enemigo.
- Decisión: Predice la recta entre enemigos y aliados, coloca minas a 3 m una de otra en ese paso mientras el enemigo esté a >10 m; si se acerca se pone detrás del campo.
- Habilidad: Minas (hasta 6) que estallan a 1,5 m de un enemigo, 90 de daño.
- Hecho de arena: Enemigos caminando hacia él: al menos dos pisan minas propias y pierden 80+ sin que el sujeto dispare.
- Contra: Cambiar de ruta.

### SOL-20 ESCOBA — Desminador
- Firma: `detector_de_metales+corta+barrer_la_zona+desactiva_minas+casi_desarmado`. Proporciones: `0.8,1.0,1.3,0.85,1.3,1.0,1.0,1.4`.
- Equipo (silueta): Pértiga con plato anular de 40 cm a ras del piso delante; delantal blindado hasta los tobillos y visor curvo ancho.
- Porte: Detector en diagonal al frente con las dos manos.
- Clip `barrer_con_detector`: 2,0 s: el plato describe arcos planos de 120 grados a 2 cm del suelo mientras los pies avanzan talón con punta en una sola línea; se detiene, se arrodilla, pincha con una varilla en 30 grados, levanta la mano abierta.
- Decisión: Ordena las trampas conocidas por cercanía a la ruta del aliado más próximo y las desactiva una por una; ignora enemigos a >8 m.
- Habilidad: Desactiva minas y cargas enemigas en 1,5 s; delantal reduce 60 % el daño de explosión.
- Hecho de arena: Aliado caminando por un pasillo con tres minas enemigas: el sujeto retira las tres sin que estallen y el aliado llega al final con la vida intacta.
- Montaje: cada mina es una `Obra` "mina_enemiga" cuyo `AlAvanzar` hace 80 a quien pise a 1,5 m.
- Contra: Dispararle mientras barre.

### SOL-21 MECHA — Demoliciones
- Firma: `cargas_y_detonador+media+colocar_y_detonar+explosion_a_distancia+vulnerable_al_colocar`. Proporciones: `1.1,0.85,0.9,1.15,1.1,0.85,0.95,0.9`.
- Equipo (silueta): Carrete de cable como rueda de 80 cm plana contra la espalda, de frente (asoma a ambos lados del torso, de canto en el perfil); caja detonadora con émbolo en T delante del pecho.
- Porte: Caja contra el vientre con la izquierda, derecha sobre el émbolo.
- Clip `girar_carrete_y_detonar`: 3,2 s: camina de espaldas desenrollando (manivela circular con la mano a la espalda), apoya la caja en el piso, sube el émbolo tirando con las dos manos hasta la frente, lo hunde con todo el peso cayendo sobre las rodillas y se tapa la cabeza.
- Decisión: Elige una cobertura que use el enemigo, se acerca, pega la carga, retrocede 10 m y solo detona cuando hay al menos 2 enemigos en el radio.
- Habilidad: Carga remota de 4 m de radio y 100 de daño que además destruye el muro.
- Hecho de arena: Detona una sola vez y con esa explosión daña a dos enemigos tras un muro y rompe el muro, con el sujeto a >=8 m.
- Montaje: muro = `Obra` "muro_rompible" con `Objeto = a.Muro(...)`.
- Contra: Matarlo antes de que llegue al émbolo.

### SOL-22 MURALLA — Constructor de coberturas
- Firma: `pala_y_sacos+corta+fortificar_aliados+levanta_parapetos+lento_cargado`. Proporciones: `0.8,1.3,1.1,0.75,0.95,1.35,1.3,1.1`.
- Equipo (silueta): Yugo de sacos de arena: dos pilas de tres sacos sobre los hombros que triplican el ancho; pala ancha cuadrada.
- Porte: Brazos arriba sujetando las pilas.
- Clip `apilar_sacos`: 2,4 s: flexiona y deja caer un saco desde el hombro a la izquierda, otro desde la derecha, los aplasta con la suela pisando alternado y alisa con el dorso de la pala en horizontal; torso baja y sube como una prensa.
- Decisión: Busca al aliado bajo fuego sin cobertura, se interpone en la línea del tirador y levanta el parapeto a 1 m del aliado; luego va por el siguiente.
- Habilidad: Crea parapeto sólido de 1,1 m en 3 s (hasta 3).
- Hecho de arena: Un tirador a 25 m sobre un aliado expuesto que no se mueve: el sujeto levanta el parapeto, se va a más de 8 m y el aliado sigue sin perder vida.
- Montaje: tirador real; el parapeto es un `ObrasDeTropa.Bloque` sólido.
- Contra: Flanquear el parapeto.

### SOL-23 TUERCA — Mecanico
- Firma: `pistola_y_llave+corta+seguir_al_aparato+repara_equipo+flojo_en_combate`. Proporciones: `1.0,1.1,1.25,1.0,1.0,1.1,0.85,1.2`.
- Equipo (silueta): Llave inglesa de 1,2 m apoyada al hombro con mordaza enorme; caja de herramientas colgando de la mano; careta de soldar levantada como visera alta.
- Porte: Llave sobre el hombro derecho, caja en la izquierda.
- Clip `ajustar_tuercas`: 2,2 s en plano frontal frente a sí: se arrodilla con una rodilla, gira la llave en un círculo vertical completo a dos manos, tres vueltas, golpea dos veces corto con el puño, baja la careta con un cabezazo y la sube.
- Decisión: Lista obras aliadas dañadas o con poca vida restante y aliados con el arma trabada; va a la de mayor valor por metro.
- Habilidad: Reparar: restaura la duración de obras aliadas y destraba el arma de un aliado (no repone munición).
- Hecho de arena: Un trípode aliado a punto de expirar gana 30 s y a un aliado con el arma trabada se le quita la traba.
- Montaje: `Obra` "tripode" sin dueño con poco `Restante` y `Obra` "traba" sobre el aliado.
- Contra: Destruir lo que repara desde lejos.

### SOL-24 BRASA — Lanzallamas
- Firma: `lanzallamas+muy_corta+limpiar_pasillos+prende_fuego+tanque_explosivo`. Proporciones: `0.95,1.25,0.95,0.75,0.8,1.0,1.1,1.0`.
- Equipo (silueta): Tres tanques esféricos en triángulo mucho más anchos que la espalda, manguera gruesa en lazo y lanza larga con llama piloto; capucha ignífuga cilíndrica.
- Porte: Lanza baja con dos manos separadas, hombro adelantado.
- Clip `rociar_en_abanico`: 2,6 s: pie adelantado, tres latigazos de la lanza de arriba de la cabeza hacia el piso (plano sagital, sin barrido lateral), el torso cae con cada uno y se echa atrás contra el empuje; termina golpeando la válvula a la espalda con la izquierda.
- Decisión: Busca el estrechamiento entre muros más cercano al enemigo y lo incendia; si hay aliados dentro del cono no dispara; con vida <30 % suelta los tanques y huye.
- Habilidad: Fuego persistente en el suelo 6 s (10 de daño por segundo).
- Hecho de arena: Tres enemigos obligados a pasar por un hueco de 3 m: los tres reciben daño continuo del suelo aun después de que dejó de rociar.
- Contra: Pegarle al tanque desde más de 9 m.

## Sanidad y logística

```
# id|codigo|nombre|indicativo|semilla|arma+distancia+tactica+habilidad+debilidad|pierna,torso,brazo,cuello,cabeza,hombros,cadera,encorvado (x base)|clip|vida|alcance|aviso|color|malla|rasgo|contra|etiquetas
sanidad-01|SOL-25|Medico|PLASMA|125|maletin_de_trauma+contacto+acude_al_mas_grave+reanima_y_transfunde+desarmado|1.05,0.95,1.0,1.1,1.0,0.9,0.9,0.8|transfusion|110|2|0.6|e04040|Medico|Triage: atiende primero al que mas cerca esta de morir, no al mas proximo|Tirarle mientras está arrodillado|sanidad,cura
sanidad-02|SOL-26|Camillero|TRINEO|126|camilla_de_arrastre+contacto+sacar_del_fuego+arrastra_caidos+no_cura|1.1,1.2,1.2,0.9,1.0,1.1,0.9,2.0|armar_camilla|160|2|0.5|c0c0c0|Medico|Saca al herido de la linea de tiro antes que nada|Matarlo en el trayecto: va lento|sanidad,rescate
sanidad-03|SOL-27|Municionero|CARTUCHO|127|balancin_de_cajas+contacto+reponer_la_linea+recarga_aliados+se_mueve_lento|0.8,1.25,1.35,0.8,1.0,1.3,1.25,1.0|repartir_cargadores|150|2|0.4|a0802a|Pesado|Nadie se queda sin balas mientras el viva|Cortar su circuito|sanidad,municion
sanidad-04|SOL-28|Radiooperador|ESTATICA|128|radio_de_cuadro+larga+enlazar_la_escuadra+comparte_blancos+antena_delatora|1.2,0.85,0.9,1.3,1.15,0.8,0.85,1.3|sintonizar_cuadro|90|40|0.8|7040c0|Francotirador|Lo que ve uno lo saben todos|Matarlo corta el enlace|sanidad,enlace
sanidad-05|SOL-29|Abastecedor|CANTIMPLORA|129|torre_de_provisiones+corta+puesto_de_reparto+deja_cajas+tarda_en_descargar|0.85,1.1,1.0,1.0,1.2,1.15,1.35,2.2|descargar_fardo|180|10|0.5|908050|Civil|Arma un punto de abasto que sigue sirviendo cuando el se va|Destruir la caja|sanidad,logistica
sanidad-06|SOL-30|Conductor|VOLANTE|130|carretilla_motorizada+media+transportar_heridos+evacua_montado+no_gira_rapido|1.1,0.95,0.8,0.85,1.0,1.0,1.1,0.4|arrancar_carretilla|130|20|0.7|2060d0|Civil|Carga al herido y lo saca a toda velocidad|Obstáculos sólidos en su ruta|sanidad,transporte
```

### SOL-25 PLASMA — Medico
- Firma: `maletin_de_trauma+contacto+acude_al_mas_grave+reanima_y_transfunde+desarmado`. Proporciones: `1.05,0.95,1.0,1.1,1.0,0.9,0.9,0.8`.
- Equipo (silueta): Mochila sanitaria cúbica con dos alas laterales abiertas y una percha de suero que sube 70 cm sobre la cabeza con dos bolsas colgando.
- Porte: Maletín delante con las dos manos.
- Clip `transfusion`: 3,8 s: rodilla en tierra, compresiones de pecho simétricas verticales (6 golpes a 2 Hz), luego la izquierda sube una bolsa de suero por encima de la cabeza y la mantiene mientras la derecha toma el pulso; mira el reloj bajando la cabeza.
- Decisión: Puntúa a cada herido por vida faltante dividida por distancia más 5; transfunde sin moverse al elegido y lo deja al 60 % antes de pasar al siguiente.
- Habilidad: Curar 25 por segundo en contacto; puede estabilizar al que tiene menos del 10 %.
- Hecho de arena: Un aliado cercano al 80 % y otro lejano al 10 %: llega primero al lejano y lo sube a 60+.
- Contra: Tirarle mientras está arrodillado.

### SOL-26 TRINEO — Camillero
- Firma: `camilla_de_arrastre+contacto+sacar_del_fuego+arrastra_caidos+no_cura`. Proporciones: `1.1,1.2,1.2,0.9,1.0,1.1,0.9,2.0`.
- Equipo (silueta): Camilla de varas: dos pértigas de 2 m desde los hombros hasta el suelo por detrás, con lona en triángulo (perfil en diagonal larga).
- Porte: Puños a la altura de las axilas sujetando las varas, inclinado hacia delante.
- Clip `armar_camilla`: 2,6 s: se agacha, desliza las manos por el piso hacia atrás tendiendo la lona, tira con las dos manos juntas hacia sí, se endereza y avanza con pasos pesados muy largos con el cuerpo a 40 grados; mira por encima del hombro dos veces.
- Decisión: Solo atiende aliados heridos que estén en la línea de visión de un enemigo; los lleva al otro lado del muro más cercano; no los deja hasta que el tirador no los vea.
- Habilidad: Arrastrar un caído a 2 m/s.
- Hecho de arena: Aliado al 20 % expuesto a un tirador: en menos de 15 s lo arrastra 6 m o más hasta dejarlo a 2 m o menos detrás del muro más cercano, sin línea de visión.
- Contra: Matarlo en el trayecto: va lento.

### SOL-27 CARTUCHO — Municionero
- Firma: `balancin_de_cajas+contacto+reponer_la_linea+recarga_aliados+se_mueve_lento`. Proporciones: `0.8,1.25,1.35,0.8,1.0,1.3,1.25,1.0`.
- Equipo (silueta): Balancín: pértiga de 1,8 m sobre los hombros con dos cajones colgando de cadenas a la altura de las rodillas.
- Porte: Antebrazos encima de la pértiga, como yugo.
- Clip `repartir_cargadores`: 2,4 s erguido: da media vuelta sobre sí mismo para presentar un cajón y después el otro (pértiga girando en planta), lanza cargadores hacia atrás por encima del hombro alternando manos y acomoda la pértiga con un salto corto de hombros; no se agacha.
- Decisión: Ronda de reparto: visita a los aliados en orden de circuito, adelantando al que esté recargando.
- Habilidad: Reponer munición completa y quitar la recarga de aliados a 2 m.
- Hecho de arena: Tres aliados con el arma vacía en posiciones separadas: los tres quedan con cargador lleno en <14 s.
- Montaje: `aliado.Weapon.RestaurarMunicion(0)`; se comprueba `CurrentAmmo == MagazineSize`.
- Contra: Cortar su circuito.

### SOL-28 ESTATICA — Radiooperador
- Firma: `radio_de_cuadro+larga+enlazar_la_escuadra+comparte_blancos+antena_delatora`. Proporciones: `1.2,0.85,0.9,1.3,1.15,0.8,0.85,1.3`.
- Equipo (silueta): Antena de cuadro en rombo de 80 cm de lado sobre la cabeza, caja de radio y bobina en la cintura; auriculares gruesos.
- Porte: Una mano sobre el auricular, la otra en la antena inclinándola.
- Clip `sintonizar_cuadro`: 3,0 s: orienta el rombo girando sobre sus talones en 360 grados por cuartos, lo ladea como volante con las dos manos arriba, baja la derecha al dial en giros pequeños y habla asintiendo rápido.
- Decisión: Se ubica en el centroide de sus aliados; cada 4 s transmite a los aliados sin vista la posición del enemigo que alguno ve.
- Habilidad: Compartir blanco: aliados a 40 m giran y apuntan a un enemigo que no habían visto.
- Hecho de arena: Un enemigo que el sujeto no ve y solo ve un aliado observador: otro aliado a 35 m, de espaldas, queda mirándolo en <3 s.
- Montaje: la conducta gira al aliado con `Motor.LookTowards`.
- Contra: Matarlo corta el enlace.

### SOL-29 CANTIMPLORA — Abastecedor
- Firma: `torre_de_provisiones+corta+puesto_de_reparto+deja_cajas+tarda_en_descargar`. Proporciones: `0.85,1.1,1.0,1.0,1.2,1.15,1.35,2.2`.
- Equipo (silueta): Portacargas en T: torre de bultos más alta que la cabeza rematada por una tabla de 1,2 m de ancho con ollas colgando de las puntas y manta enrollada encima.
- Porte: Pulgares en las correas, doblado bajo el peso.
- Clip `descargar_fardo`: 3,6 s: se sienta hacia atrás de golpe, suelta correas, gira el tronco a la derecha y baja tres bultos en semicírculo horizontal hasta la izquierda, se seca la frente y se incorpora en dos tiempos con las manos en las rodillas.
- Decisión: Elige el punto tapado equidistante de los aliados, planta la caja allí y vuelve a la retaguardia; repone cuando la caja se agota.
- Habilidad: Caja de víveres: aliados que la tocan recuperan 30 de vida y munición (4 usos).
- Hecho de arena: Planta una sola caja y se va a 10 m; dos aliados heridos caminan hasta ella uno tras otro, cada uno gana 30 de vida y a la caja le quedan 2 usos.
- Contra: Destruir la caja.

### SOL-30 VOLANTE — Conductor
- Firma: `carretilla_motorizada+media+transportar_heridos+evacua_montado+no_gira_rapido`. Proporciones: `1.1,0.95,0.8,0.85,1.0,1.0,1.1,0.4`.
- Equipo (silueta): Carretilla motorizada delante: plataforma con dos ruedas grandes, manubrio ancho y banderín trasero bajo; antiparras.
- Porte: Las dos manos en el manubrio, a la altura de la cintura, codos flexionados.
- Clip `arrancar_carretilla`: 1,8 s: tira de la cuerda de arranque en un golpe diagonal ascendente, vibra, pone las manos en el manubrio y da pisotones de arranque con una pierna como patinando, inclinándose al virar; cabeza baja.
- Decisión: Calcula viaje ida y vuelta: carga al aliado más herido y lo lleva al punto seguro fijo (retaguardia) a 5 m/s sin detenerse a combatir; atropella empujando a quien bloquee.
- Habilidad: Transportar a un aliado sobre la carretilla y empujar 2 m a enemigos en la ruta.
- Hecho de arena: Lleva a un herido a 20 m hasta la retaguardia en <8 s, apartando a un enemigo que estaba en el camino.
- Contra: Obstáculos sólidos en su ruta.

## Mando

```
# id|codigo|nombre|indicativo|semilla|arma+distancia+tactica+habilidad+debilidad|pierna,torso,brazo,cuello,cabeza,hombros,cadera,encorvado (x base)|clip|vida|alcance|aviso|color|malla|rasgo|contra|etiquetas
mando-01|SOL-31|Oficial|SABLE|131|pistola_y_sable+corta+ordenar_foco+concentra_el_fuego+blanco_prioritario|1.2,1.0,0.95,1.2,1.0,1.15,0.8,0.0|senalar_con_sable|120|25|1.0|d0a020|Fusilero|Senala uno y todos le tiran a ese|Matarlo anula la orden|mando,foco
mando-02|SOL-32|Sargento|MEGAFONO|132|megafono_y_fusil+corta+mantener_la_formacion+reagrupa_bajo_fuego+no_se_cubre|0.85,1.25,1.0,0.8,1.15,1.3,1.1,0.3|arengar|160|20|0.6|708020|Asalto|A gritos pone a cada uno en su lugar|Es el único descubierto|mando,moral
mando-03|SOL-33|Abanderado|ESTANDARTE|133|bandera_y_pistola+corta_media+avanzar_al_frente+aura_de_precision+muy_visible|1.3,0.95,1.1,1.0,0.9,0.95,0.9,0.0|ondear_bandera|140|15|0.5|c02060|Fusilero|Donde esta la bandera se tira mejor|Tirarle a él|mando,aura
mando-04|SOL-34|Policia militar|SILBATO|134|paleta_de_alto_y_porra+corta+control_de_paso+detiene_al_que_corre+poco_alcance|1.0,1.15,1.15,0.9,0.9,1.3,1.2,0.6|dirigir_transito|150|8|0.8|2040ff|Asalto|Planta la paleta y nadie pasa|Mantenerse quieto y disparar de lejos|mando,control
mando-05|SOL-35|Mensajero|PALOMA|135|bicicleta_plegable_y_pistola+media+llevar_partes+velocidad_y_relevo+casi_sin_blindaje|1.25,0.8,0.85,1.0,1.0,0.85,0.85,1.5|entregar_parte|80|12|0.3|30c0c0|Flanqueador|Lleva la orden corriendo a quien no la escucho|Emboscada en el recorrido|mando,movil
mando-06|SOL-36|Operador de dron|ZANGANO|136|dron_cuadricoptero+muy_larga+pilota_oculto+vista_aerea_y_picada+ciego_de_cerca|0.95,0.85,0.8,1.35,1.2,0.8,1.0,1.7|pilotar_dron|80|45|1.4|50d060|Fusilero|Mira desde arriba lo que nadie ve y deja caer una carga|Acercarse al operador|mando,dron
```

### SOL-31 SABLE — Oficial
- Firma: `pistola_y_sable+corta+ordenar_foco+concentra_el_fuego+blanco_prioritario`. Proporciones: `1.2,1.0,0.95,1.2,1.0,1.15,0.8,0.0`.
- Equipo (silueta): Hemicapa rígida solo desde el hombro izquierdo, volada 1 m hacia atrás hasta las pantorrillas (lado derecho descubierto), gorra de plato muy ancha y sable desenvainado.
- Porte: Sable apoyado en el hombro derecho, pistola en la izquierda, erguido.
- Clip `senalar_con_sable`: 2,8 s: alza el sable vertical sobre la cabeza, lo baja en corte amplio hasta extenderlo horizontal al frente, mantiene, sacude la capa con la izquierda hacia atrás; un pie adelantado, mentón arriba.
- Decisión: Elige el enemigo que más daño hizo en los últimos segundos y ordena foco; no cambia la orden hasta que caiga.
- Habilidad: Orden de foco: los aliados a 20 m cambian su blanco por el señalado.
- Hecho de arena: Tres aliados repartidos entre tres enemigos pasan los tres a disparar al que más daño hacía, y cae primero.
- Montaje: el hecho cambia el `blanco` de los `Disparale` aliados (propios, en `Paso`) al que señala la `Obra` "orden_foco".
- Contra: Matarlo anula la orden.

### SOL-32 MEGAFONO — Sargento
- Firma: `megafono_y_fusil+corta+mantener_la_formacion+reagrupa_bajo_fuego+no_se_cubre`. Proporciones: `0.85,1.25,1.0,0.8,1.15,1.3,1.1,0.3`.
- Equipo (silueta): Sombrero de campaña de ala plana rígida, megáfono cónico de 60 cm y bastón de mando atravesado bajo el brazo.
- Porte: Megáfono a la boca con la derecha, bastón bajo la axila izquierda.
- Clip `arengar`: 2,0 s rítmico: cuatro flexiones de cintura gritando adelante, el brazo izquierdo marca compás como pistón vertical, pisa fuerte alternando en el lugar; la cabeza sacude a los lados.
- Decisión: Calcula la formación en línea detrás del muro más próximo y ordena a cada aliado disperso un puesto; él queda delante.
- Habilidad: Reagrupar: aliados a 20 m corren a sus puestos en línea.
- Hecho de arena: Cuatro aliados desperdigados terminan en línea separados 2 m tras el muro en <12 s.
- Montaje: la conducta deja una `Obra` "puesto" por aliado y el hecho camina cada maniquí a la suya.
- Contra: Es el único descubierto.

### SOL-33 ESTANDARTE — Abanderado
- Firma: `bandera_y_pistola+corta_media+avanzar_al_frente+aura_de_precision+muy_visible`. Proporciones: `1.3,0.95,1.1,1.0,0.9,0.95,0.9,0.0`.
- Equipo (silueta): Asta de 3 m con paño de 1,4 por 1 m sobre la cabeza.
- Porte: Asta apoyada en el cinturón, dos manos una sobre otra.
- Clip `ondear_bandera`: 2,4 s: la bandera describe un gran ocho en el plano frontal por encima de la cabeza, manos en oposición, peso de pierna a pierna con pies muy abiertos; la cabeza sigue el paño.
- Decisión: Camina hacia el punto que maximiza el número de aliados a <10 m, sesgado hacia el enemigo; si un aliado cae se queda junto a él.
- Habilidad: Aura: aliados a 10 m con dispersión x0,7.
- Hecho de arena: Con tres aliados desperdigados y un cuarto aislado, camina hasta tener a los tres a menos de 10 m: esos quedan en dispersión <=0,7 y el cuarto en 1,0.
- Contra: Tirarle a él.

### SOL-34 SILBATO — Policia militar
- Firma: `paleta_de_alto_y_porra+corta+control_de_paso+detiene_al_que_corre+poco_alcance`. Proporciones: `1.0,1.15,1.15,0.9,0.9,1.3,1.2,0.6`.
- Equipo (silueta): Paleta circular de 50 cm en un mango, casco blanco con banda ancha, correajes blancos y porra larga a la cadera.
- Porte: Paleta en alto en la derecha, izquierda en la porra.
- Clip `dirigir_transito`: 2,2 s, ángulos rectos: brazo izquierdo en cruz, derecho con la paleta arriba, gira el torso 90 grados de un golpe, baja e indica con el brazo horizontal el paso, golpe de tacón; cabeza gira antes que el cuerpo.
- Decisión: Se pone en el paso entre enemigos y aliados; detiene al enemigo que se mueve más rápido hacia los suyos; usa porra solo a <2 m.
- Habilidad: Alto: el enemigo que está corriendo a <8 m queda frenado 3 s.
- Hecho de arena: Un enemigo que corre hacia un aliado queda quieto 3 s a menos de 8 m del sujeto, sin recibir daño, y no llega.
- Montaje: la conducta pone `Motor.Atado`; el hecho lo mueve a mano y respeta el atado.
- Contra: Mantenerse quieto y disparar de lejos.

### SOL-35 PALOMA — Mensajero
- Firma: `bicicleta_plegable_y_pistola+media+llevar_partes+velocidad_y_relevo+casi_sin_blindaje`. Proporciones: `1.25,0.8,0.85,1.0,1.0,0.85,0.85,1.5`.
- Equipo (silueta): Bicicleta plegada vertical en la espalda, una rueda sobre la otra (la de arriba supera la cabeza, la de abajo a la altura de la cadera), y bolsa de correo cruzada.
- Porte: Manos en la correa de la bolsa, trote.
- Clip `entregar_parte`: 1,4 s muy rápido: sprint en el lugar con rodillas altas, frena en zancada, mete la derecha en la bolsa, extiende el sobre con reverencia corta, saluda con la mano a la sien y gira sobre un pie para salir.
- Decisión: Corre entre el emisor y el aliado aislado más lejano, siempre por el lado de los muros opuesto al enemigo; nunca para a tirar.
- Habilidad: Relevo: entrega a un aliado aislado el blanco y el bonus activo (daño x1,2 por 15 s).
- Hecho de arena: Toca a un aliado aislado a 30 m, le deja el parte y vuelve junto al emisor en menos de 12 s, bajo fuego.
- Montaje: tirador real en el trayecto; el parte es la `Obra` "parte" sobre el aislado.
- Contra: Emboscada en el recorrido.

### SOL-36 ZANGANO — Operador de dron
- Firma: `dron_cuadricoptero+muy_larga+pilota_oculto+vista_aerea_y_picada+ciego_de_cerca`. Proporciones: `0.95,0.85,0.8,1.35,1.2,0.8,1.0,1.7`.
- Equipo (silueta): Dron de cuatro aspas de 80 cm suspendido 60 cm sobre la cabeza, gafas cerradas y mando con dos antenas en V.
- Porte: Mando con las dos manos delante del vientre.
- Clip `pilotar_dron`: 3,4 s: sentado sobre los talones, pulgares en círculos pequeños, el torso se inclina acompañando el vuelo a izquierda y derecha y atrás, la cabeza sigue un punto aéreo sin mirar al frente.
- Decisión: Se esconde tras el muro más lejano; el dron orbita buscando enemigos tapados, marca y suelta una carga sobre el que esté más quieto.
- Habilidad: Marca desde el aire y una carga de 60 en picada (cada 12 s).
- Hecho de arena: Sin moverse, a 30 m y sin línea de visión, lleva el dron sobre un enemigo encerrado entre tres muros, lo marca y recién después lo daña.
- Montaje: el dron es una `Obra` "dron" cuya posición avanza la conducta por encima de los muros.
- Contra: Acercarse al operador.

## Especiales

```
# id|codigo|nombre|indicativo|semilla|arma+distancia+tactica+habilidad+debilidad|pierna,torso,brazo,cuello,cabeza,hombros,cadera,encorvado (x base)|clip|vida|alcance|aviso|color|malla|rasgo|contra|etiquetas
especiales-01|SOL-37|Escudero|PAVES|137|escudo_torre_y_maza+contacto+muro_andante+bloquea_balas_para_otros+lento_y_ciego_a_los_lados|0.85,1.2,1.0,0.75,0.9,1.35,1.25,0.7|plantar_paves|260|3|0.8|808890|Pesado|Clava el paves curvo con su puntal y la escuadra avanza detras|Flanco o explosivo por detrás|especial,defensa
especiales-02|SOL-38|Guia de perro|SABUESO|138|perro_y_pistola+corta+soltar_el_perro+el_perro_inmoviliza+depende_del_perro|1.15,0.95,1.2,1.0,1.0,0.95,0.9,1.2|soltar_correa|110|18|0.6|a06a30|Flanqueador|El perro va a morder y sujeta al enemigo|Abatir al perro|especial,animal
especiales-03|SOL-39|NBQ con mascara|FILTRO|139|rociador_descontaminante+corta+limpia_nubes+descontamina+traje_torpe|0.85,1.35,0.95,0.8,1.3,1.1,1.35,0.6|rociar_barra|170|10|0.9|d8e020|Pesado|Entra en la nube, la disipa y lava a los afectados|Balas: no tiene arma real|especial,quimico
especiales-04|SOL-40|Cazador de tanques|GARROCHA|140|pertiga_con_carga_hueca+contacto+emboscada_y_estocada+revienta_al_pesado+suicida_si_falla|1.25,1.0,1.25,0.95,0.9,1.2,1.0,1.5|estocada_de_pertiga|100|3|0.8|607020|Flanqueador|Espera escondido y clava la carga con una pertiga|Infantería ligera dispersa|especial,antipesado
especiales-05|SOL-41|Guardia de elite|GRANADERA|141|fusil_de_gala_con_bayoneta+corta_media+no_abandona_el_puesto+inmune_a_supresion+no_retrocede|1.3,1.05,1.05,1.15,1.35,1.0,0.8,0.8|presentar_armas|200|28|0.7|900020|Fusilero|No se mueve de su protegido ni le tiembla el pulso|Alejarlo del protegido atacando a otros|especial,guardia
especiales-06|SOL-42|Interrogador|FAROL|142|porra_y_foco+corta+aislar_y_capturar+ciega_y_hace_confesar+no_mata|0.95,1.1,0.85,1.2,1.1,1.0,1.1,1.7|encender_foco|120|10|1.0|f0e080|Civil|Deslumbra, captura y sonsaca donde estan los demas|No dejar a nadie solo|especial,informacion
```

### SOL-37 PAVES — Escudero
- Firma: `escudo_torre_y_maza+contacto+muro_andante+bloquea_balas_para_otros+lento_y_ciego_a_los_lados`. Proporciones: `0.85,1.2,1.0,0.75,0.9,1.35,1.25,0.7`.
- Equipo (silueta): Pavés ancho y curvo de una sola pieza, de cabeza a tobillos (en planta, una media luna), con puntal trasero para clavarlo, y maza corta. Sin alas ni hojas desplegables.
- Porte: Pavés delante con el antebrazo izquierdo, maza atrás.
- Clip `plantar_paves`: 2,4 s: levanta el escudo con los dos brazos, lo clava en el piso flexionando, lo sostiene por arriba y baja el puntal de un pisotón, asoma la cabeza por encima y golpea dos veces el borde con la maza.
- Decisión: Mantiene el escudo en la línea entre el tirador y el aliado más expuesto y avanza al ritmo del aliado que lo sigue.
- Habilidad: Detiene proyectiles en un arco frontal de 140 grados, para sí y para quien esté detrás.
- Hecho de arena: Un aliado detrás camina 10 m hacia un tirador sin perder vida.
- Montaje: tirador real; el pavés es un bloque sólido que la conducta mueve delante del aliado.
- Contra: Flanco o explosivo por detrás.

### SOL-38 SABUESO — Guia de perro
- Firma: `perro_y_pistola+corta+soltar_el_perro+el_perro_inmoviliza+depende_del_perro`. Proporciones: `1.15,0.95,1.2,1.0,1.0,0.95,0.9,1.2`.
- Equipo (silueta): Perro pastor de 60 cm de alzada adelantado al costado con correa tensa; manga de mordida cilíndrica muy gruesa en el brazo izquierdo.
- Porte: Correa en la derecha, manga levantada delante.
- Clip `soltar_correa`: 2,6 s asimétrico: el perro tira y lo arrastra en tres zancadas bruscas con el torso echado atrás, clava los talones, suelta el mosquetón, silba con dos dedos y revolea la correa sobre la cabeza.
- Decisión: Suelta el perro al enemigo más aislado y él dispara a otro distinto; si el perro recibe daño lo llama.
- Habilidad: Perro: corre 8 m/s, muerde 15 y deja al blanco sin moverse ni disparar mientras lo sujeta.
- Hecho de arena: Un tirador a 18 m que hostiga a un aliado queda quieto y sin hacer daño 4 s mientras el perro lo sujeta, sin que el sujeto se le acerque a menos de 12 m.
- Montaje: el perro es una `Obra` que la conducta avanza; al morder pone `Motor.Atado` y el `Paso` del hecho no dispara ni mueve a un atado.
- Contra: Abatir al perro.

### SOL-39 FILTRO — NBQ con mascara
- Firma: `rociador_descontaminante+corta+limpia_nubes+descontamina+traje_torpe`. Proporciones: `0.85,1.35,0.95,0.8,1.3,1.1,1.35,0.6`.
- Equipo (silueta): Traje inflado abombado (torso y piernas globo), máscara con trompa y filtro, barra rociadora horizontal de 1,5 m con picos.
- Porte: Barra horizontal delante a dos manos.
- Clip `rociar_barra`: 3,0 s: camina como astronauta con pies separados y balanceo lateral lento; sube la barra desde las rodillas hasta sobre la cabeza y la baja en cortina, golpea el filtro con la palma y respira hinchando el torso.
- Decisión: Prioriza zonas de gas o humo sobre aliados; si no hay, sigue al aliado adelantado; no dispara nunca: al enemigo a <5 m lo rocía para cegarlo.
- Habilidad: Neutraliza nubes en 4 m de radio e inmunidad propia a gas.
- Hecho de arena: Dos aliados dentro de una nube de gas que les quita vida: la nube desaparece en <8 s y dejan de perder.
- Montaje: nube = `Obra` "gas" con daño en `AlAvanzar`; la conducta la `Retira`.
- Contra: Balas: no tiene arma real.

### SOL-40 GARROCHA — Cazador de tanques
- Firma: `pertiga_con_carga_hueca+contacto+emboscada_y_estocada+revienta_al_pesado+suicida_si_falla`. Proporciones: `1.25,1.0,1.25,0.95,0.9,1.2,1.0,1.5`.
- Equipo (silueta): Pértiga de 2,4 m con cono de carga hueca de 40 cm en la punta, contrapeso en disco en la cola y rodilleras gruesas.
- Porte: Pértiga bajo la axila como lanza.
- Clip `estocada_de_pertiga`: 2,0 s: agazapado, retrasa la lanza lentamente con las dos manos hasta atrás, explota en tres pasos largos lineales y estocada con el brazo delantero extendido, rueda hacia atrás; cabeza pegada al asta.
- Decisión: Ignora a los que tengan menos de 300 de vida máxima; se oculta tras el muro que el pesado vaya a pasar y ataca cuando está a <4 m.
- Habilidad: Estocada de 500 contra un solo blanco, una cada 20 s.
- Hecho de arena: Elimina a un pesado de 500 que camina junto a su escondite con un único golpe, dejando en pie a dos ligeros.
- Contra: Infantería ligera dispersa.

### SOL-41 GRANADERA — Guardia de elite
- Firma: `fusil_de_gala_con_bayoneta+corta_media+no_abandona_el_puesto+inmune_a_supresion+no_retrocede`. Proporciones: `1.3,1.05,1.05,1.15,1.35,1.0,0.8,0.8`.
- Equipo (silueta): Gorro de piel cilíndrico de 50 cm, fusil con bayoneta vertical al costado y charreteras salientes.
- Porte: Arma al hombro vertical, brazo rígido.
- Clip `presentar_armas`: 3,2 s ceremonial, todo vertical y seco: sube el fusil del costado al centro del pecho, golpe de tacón levantando la rodilla a la altura de la cadera, lo lleva al otro hombro, media vuelta; cabeza inmóvil.
- Decisión: Elige un protegido (el aliado de más vida máxima) y orbita a 2 m por el lado del enemigo; tira a lo que se acerque a él.
- Habilidad: Ignora toda dispersión impuesta y absorbe el 50 % del daño dirigido a su protegido a <2 m.
- Hecho de arena: Con dispersión x2,2 aplicada sigue en 1,0; junto a su protegido, este pierde la mitad y el sujeto pierde la otra mitad, mientras daña al enemigo que se acerca.
- Contra: Alejarlo del protegido atacando a otros.

### SOL-42 FAROL — Interrogador
- Firma: `porra_y_foco+corta+aislar_y_capturar+ciega_y_hace_confesar+no_mata`. Proporciones: `0.95,1.1,0.85,1.2,1.1,1.0,1.1,1.7`.
- Equipo (silueta): Lámpara de pantalla cónica de 50 cm en un brazo sobre el hombro, silla plegable atada a la espalda y chaleco ceñido (sin abrigo largo).
- Porte: Manos a la espalda, encorvado, la porra colgando.
- Clip `encender_foco`: 4,0 s lento: baja el brazo de la lámpara hasta la altura de la cara, camina en semicírculo alrededor de un punto con las manos atrás, se inclina bruscamente, golpea la palma con la porra y se endereza frotándose el mentón.
- Decisión: Busca al enemigo más separado de sus compañeros, se acerca por la sombra, lo deslumbra y lo retiene sin matarlo; con la confesión marca al resto.
- Habilidad: Deslumbrar 4 s (dispersión x3); tras 3 s junto al deslumbrado marca a todos los enemigos a 30 m.
- Hecho de arena: Deja a un enemigo aislado vivo, con dispersión >=3 y el sujeto a su lado, y quedan marcados dos ocultos que él no veía.
- Contra: No dejar a nadie solo.

## Terreno

```
# id|codigo|nombre|indicativo|semilla|arma+distancia+tactica+habilidad+debilidad|pierna,torso,brazo,cuello,cabeza,hombros,cadera,encorvado (x base)|clip|vida|alcance|aviso|color|malla|rasgo|contra|etiquetas
terreno-01|SOL-43|Esquiador|VENTISCA|143|subfusil_y_bastones+media+pasadas_rapidas+desliza_sin_frenar+no_puede_detenerse|1.15,0.95,1.1,1.0,1.0,1.0,0.85,1.4|remar_bastones|100|22|0.5|e8f4ff|Flanqueador|Pasa disparando y nunca esta donde le apuntan|Muros que corten la elipse|terreno,movil
terreno-02|SOL-44|Escalador|CORNISA|144|pistola_ametralladora_y_cuerda+media+ganar_la_altura+trepa_muros+expuesto_al_trepar|1.1,0.85,1.35,1.0,0.9,1.15,0.8,0.7|lanzar_gancho|100|25|0.9|c06030|Flanqueador|Sube donde nadie sube y tira desde arriba|Tirarle mientras sube|terreno,vertical
terreno-03|SOL-45|Machetero de selva|LIANA|145|machete+contacto+abre_senda+corta_obstaculos+sin_tiro|0.9,1.15,1.25,0.9,1.0,1.2,0.9,1.9|machetear_en_cruz|140|2|0.4|2a8030|Flanqueador|Abre camino a machetazos y cae encima desde la maleza|Mantener distancia en terreno limpio|terreno,cuerpo
terreno-04|SOL-46|Desierto con camello|DUNA|146|fusil_largo_y_camello+larga+parapeto_viviente+agua_y_cobertura_movil+camello_lento|1.3,0.8,0.95,1.3,1.0,0.85,0.85,0.0|arrodillar_camello|130|45|1.0|d8b060|Francotirador|Echa el camello y tira desde detras de su lomo|Flanquear al animal|terreno,animal
terreno-05|SOL-47|Anfibio|NUTRIA|147|carabina_sellada+corta_media+cruzar_el_agua+flota_y_remolca+lento_en_seco|0.8,1.3,0.85,1.1,1.2,1.25,1.3,0.5|nadar_estilo_rana|130|18|0.6|20a090|Asalto|Cruza el foso con un aliado agarrado al flotador|Pegarle en el agua|terreno,agua
terreno-06|SOL-48|Jinete|HERRADURA|148|sable_y_caballo+variable+carga_a_caballo+embiste_en_linea+blanco_grande|0.75,1.0,1.2,0.8,1.0,1.2,1.15,0.3|sablazo_al_galope|180|3|1.2|8a4020|Asalto|Toma carrera, atraviesa la linea y vuelve|Obstáculo sólido en la carrera|terreno,animal
```

### SOL-43 VENTISCA — Esquiador
- Firma: `subfusil_y_bastones+media+pasadas_rapidas+desliza_sin_frenar+no_puede_detenerse`. Proporciones: `1.15,0.95,1.1,1.0,1.0,1.0,0.85,1.4`.
- Equipo (silueta): Esquíes de 1,8 m en los pies y dos bastones con aros; gorro con pompón y antiparras.
- Porte: Bastones colgando de las muñecas hacia atrás.
- Clip `remar_bastones`: 1,8 s: empuje doble simétrico con ambos brazos desde delante de la cara hasta detrás de la cadera, rodillas flexionan juntas, desliza en posición de huevo con la cabeza baja; los pies nunca se levantan.
- Decisión: Recorre una elipse alrededor del grupo enemigo a velocidad constante y dispara solo en los tramos tangentes.
- Habilidad: Desliza a 6 m/s y dispara en movimiento; los enemigos tienen dispersión x1,6 contra él.
- Hecho de arena: Completa una vuelta entera alrededor de dos enemigos entre 6 y 14 m, sin detenerse, y los daña desde al menos tres cuadrantes.
- Contra: Muros que corten la elipse.

### SOL-44 CORNISA — Escalador
- Firma: `pistola_ametralladora_y_cuerda+media+ganar_la_altura+trepa_muros+expuesto_al_trepar`. Proporciones: `1.1,0.85,1.35,1.0,0.9,1.15,0.8,0.7`.
- Equipo (silueta): Escalera de mano de 2 m vertical a la espalda con peldaños, dos rollos de cuerda como aros en la cadera y gancho de tres puntas en la mano.
- Porte: Gancho balanceándose en la derecha, izquierda en la cuerda.
- Clip `lanzar_gancho`: 2,6 s: revolea el gancho en círculo vertical lateral tres veces, lo lanza hacia arriba, tira de la cuerda mano sobre mano alternando muy arriba, piernas empujando como contra pared y cabeza mirando hacia arriba.
- Decisión: Busca el punto alto con más enemigos visibles, trepa y no baja mientras tenga blancos.
- Habilidad: Trepar muros de hasta 4 m (interpolando la posición) y colgar una cuerda que sube un aliado.
- Hecho de arena: Sube pegado a un muro de 4 m, queda arriba (más de 3 m) y desde ahí daña a un enemigo que desde el suelo no se veía.
- Montaje: la conducta interpola la subida; el hecho comprueba que no pasó más de 0,5 m sobre el borde.
- Contra: Tirarle mientras sube.

### SOL-45 LIANA — Machetero de selva
- Firma: `machete+contacto+abre_senda+corta_obstaculos+sin_tiro`. Proporciones: `0.9,1.15,1.25,0.9,1.0,1.2,0.9,1.9`.
- Equipo (silueta): Cabeza descubierta con vincha, fardo de hojas de palma en abanico de 1,4 m de ancho a la espalda (a la altura de los hombros) y machete de 70 cm.
- Porte: Machete bajo en la derecha, izquierda apartando.
- Clip `machetear_en_cruz`: 1,6 s: tajos cruzados en X (arriba derecha a abajo izquierda y al revés), cada uno con un paso corto de ese lado, la izquierda aparta a la altura de la cara; torso gira 40 grados por tajo.
- Decisión: Va en línea recta al enemigo cortando lo que estorbe; se agacha y espera en la maleza si el enemigo mira hacia él.
- Habilidad: Corta obstáculos blandos (maleza, alambre) en 1 golpe y dejan paso a los aliados; tajo de 70.
- Hecho de arena: Corta una cortina de maleza, un aliado pasa por el hueco y derriba de cerca al enemigo del otro lado.
- Montaje: cada mata es una `Obra` "maleza" con bloque sólido en `Objeto`; `Retirar` la corta.
- Contra: Mantener distancia en terreno limpio.

### SOL-46 DUNA — Desierto con camello
- Firma: `fusil_largo_y_camello+larga+parapeto_viviente+agua_y_cobertura_movil+camello_lento`. Proporciones: `1.3,0.8,0.95,1.3,1.0,0.85,0.85,0.0`.
- Equipo (silueta): Camello dromedario de 2,2 m al lado, con joroba, cuello largo y alforjas; turbante con velo colgante.
- Porte: Riendas en la izquierda, fusil largo en la derecha apuntando al suelo.
- Clip `arrodillar_camello`: 3,8 s: tira de las riendas hacia abajo dos veces, da palmadas, se tumba detrás con el fusil apoyado a la altura del lomo, bebe de la cantimplora echando la cabeza atrás.
- Decisión: En campo sin muros echa el camello y lo usa de cobertura; si hay muro a <10 m lo resguarda allí; nunca se aleja más de 3 m del animal.
- Habilidad: Camello echado: cobertura móvil que detiene balas; bota de agua cura 15 a aliados juntos.
- Hecho de arena: En campo sin muros, un tirador le tira: el camello le para al menos 3 balas, el sujeto pierde <20 y lo daña desde detrás.
- Montaje: tirador real; el camello es un bloque sólido dentro de la `Obra` "camello"; contar sus disparos con el camello en la línea.
- Contra: Flanquear al animal.

### SOL-47 NUTRIA — Anfibio
- Firma: `carabina_sellada+corta_media+cruzar_el_agua+flota_y_remolca+lento_en_seco`. Proporciones: `0.8,1.3,0.85,1.1,1.2,1.25,1.3,0.5`.
- Equipo (silueta): Cámara de neumático inflada de 1 m de diámetro alrededor de la cintura, tubo respirador y carabina en bolsa.
- Porte: Carabina sostenida sobre la cabeza con las dos manos.
- Clip `nadar_estilo_rana`: 3,0 s simétrico: brazada de rana con las manos saliendo del pecho y abriéndose en círculo horizontal, rodillas se recogen y patean abriéndose, el torso sube y baja como flotando; cabeza erguida.
- Decisión: Busca el cruce por agua que el enemigo no vigile, pasa y vuelve por el aliado que falta.
- Habilidad: Cruzar zonas de agua a velocidad normal y remolcar a un aliado.
- Hecho de arena: Cruza un foso de agua de 8 m llevando a un aliado, y ambos quedan al otro lado.
- Montaje: foso = `Obra` "agua" que devuelve a la orilla a quien entra sin la `Obra` "flotador".
- Contra: Pegarle en el agua.

### SOL-48 HERRADURA — Jinete
- Firma: `sable_y_caballo+variable+carga_a_caballo+embiste_en_linea+blanco_grande`. Proporciones: `0.75,1.0,1.2,0.8,1.0,1.2,1.15,0.3`.
- Equipo (silueta): Caballo de 1,6 m a la cruz montado; el jinete sube 1 m sobre el resto; sable curvo y banderola en la lanza de la silla.
- Porte: Riendas en la izquierda, sable apoyado al hombro.
- Clip `sablazo_al_galope`: 1,2 s galope: asiento sube y baja 2,5 Hz, torso inclinado sobre el cuello, sablazo circular completo por el costado derecho de arriba abajo, piernas fijas abrazando.
- Decisión: Toma 15 m de carrera, carga en línea recta atravesando el mayor número de enemigos, sigue 8 m y gira; no frena a pelear.
- Habilidad: Embestida: empuja 3 m y daña 50 a todo en su línea.
- Hecho de arena: En una sola carga atraviesa tres enemigos en fila, hace 50 a cada uno, los desplaza 2 m o más y termina al otro lado.
- Contra: Obstáculo sólido en la carrera.

## Tripulaciones

```
# id|codigo|nombre|indicativo|semilla|arma+distancia+tactica+habilidad+debilidad|pierna,torso,brazo,cuello,cabeza,hombros,cadera,encorvado (x base)|clip|vida|alcance|aviso|color|malla|rasgo|contra|etiquetas
tripulaciones-01|SOL-49|Tanquista|ORUGA|149|subfusil_y_eslabones+corta+blindaje_improvisado+coloca_blindaje_a_aliado+lento_y_encerrado|0.8,1.2,1.0,0.8,1.25,1.2,1.2,1.0|colgar_eslabones|200|14|0.8|506040|Pesado|Tripulante sin tanque: cuelga sus repuestos de blindaje al que mas los necesita|Explosivos|tripulacion,blindaje
tripulaciones-02|SOL-50|Piloto|BENGALA|150|pistola_de_bengalas+media+sobrevivir_derribado+pide_socorro+solo_y_fragil|1.15,0.9,0.9,1.25,1.3,0.9,0.8,0.8|disparar_bengala|80|20|1.3|ff8020|Francotirador|Derribado: evade, se esconde y llama a los suyos|Alcanzarlo antes de que dispare la bengala|tripulacion,senal
tripulaciones-03|SOL-51|Artillero de puerta|AFUSTE|151|ametralladora_en_pivote+media+anclado_al_afuste+barre_un_sector+angulo_fijo|0.95,1.0,1.3,0.9,0.85,1.3,0.9,0.2|girar_en_pivote|180|32|0.9|405868|Pesado|Clava su afuste y nadie cruza su sector|Venir por fuera del sector|tripulacion,sector
tripulaciones-04|SOL-52|Motociclista|ESCAPE|152|moto_y_subfusil+corta_media+golpea_y_huye+maniobra_veloz+no_se_cubre_montado|1.1,1.0,1.25,0.8,1.0,1.0,0.75,2.4|derrapar_en_moto|140|15|0.7|101010|Flanqueador|Entra, dispara y sale antes de que se den vuelta|Alambres y muros|tripulacion,movil
tripulaciones-05|SOL-53|Botero|REMO|153|remo_y_bote+corta+transporta_cobertura+bote_como_techo+ciego_bajo_el_bote|0.85,1.15,1.2,1.0,0.9,1.35,1.1,1.5|volcar_bote|160|4|0.5|306080|Civil|Vuelca el bote y es un techo contra lo que cae|Fuego tenso de costado|tripulacion,defensa
tripulaciones-06|SOL-54|Paracaidista de carga|BULTO|154|contenedor_lanzable+larga+abastece_desde_fuera+lanza_equipo_pesado+desarmado_cargando|0.95,1.25,0.95,0.75,1.0,1.25,1.0,0.0|lanzar_contenedor|170|40|1.5|b0b060|Asalto|Despacha la carga a donde no puede ir nadie|Derribar el contenedor en el aire|tripulacion,suministro
```

### SOL-49 ORUGA — Tanquista
- Firma: `subfusil_y_eslabones+corta+blindaje_improvisado+coloca_blindaje_a_aliado+lento_y_encerrado`. Proporciones: `0.8,1.2,1.0,0.8,1.25,1.2,1.2,1.0`.
- Equipo (silueta): Lazo de eslabones de oruga cruzado al torso como anillo ancho, periscopio en L que sube 50 cm sobre la cabeza y casco acolchado de orejas grandes.
- Porte: Subfusil corto a un costado, izquierda en el periscopio.
- Clip `colgar_eslabones`: 3,4 s: descuelga un tramo pesado y lo alza con las dos manos desde las rodillas, lo arrastra en péndulo lateral, lo engancha a la altura del pecho ajeno con dos golpes y mira por el periscopio bajando la frente y girando.
- Decisión: Cuenta fuego recibido por aliado y blinda al más castigado; con sus tres tramos gastados espía con el periscopio desde detrás de un muro.
- Habilidad: Blindaje: el aliado recibe 40 % menos daño de bala (3 tramos).
- Hecho de arena: Con fuego igual sobre dos aliados y el sujeto ya a más de 5 m, el blindado pierde entre 40 % y 65 % de lo que pierde el otro.
- Contra: Explosivos.

### SOL-50 BENGALA — Piloto
- Firma: `pistola_de_bengalas+media+sobrevivir_derribado+pide_socorro+solo_y_fragil`. Proporciones: `1.15,0.9,0.9,1.25,1.3,0.9,0.8,0.8`.
- Equipo (silueta): Balsa inflable redonda de 1,1 m colgando detrás desde la cadera al piso, casco esférico con visera y mascarilla con tubo.
- Porte: Bengala en la derecha, izquierda sujetando la correa de la balsa.
- Clip `disparar_bengala`: 2,6 s: brazo derecho recto al cenit, dispara y el retroceso lo dobla, mira arriba siguiendo la luz, agita ambos brazos en tijera por encima de la cabeza saltando dos veces.
- Decisión: Si hay enemigos a <15 m huye al escondite más lejano; en lugar seguro lanza bengala y se queda; los aliados acuden.
- Habilidad: Bengala: atrae a los aliados al punto y marca a enemigos a 15 m de ella.
- Hecho de arena: Dos aliados a 30 m llegan a menos de 5 m del piloto herido y el enemigo que lo perseguía queda marcado.
- Montaje: el hecho camina a los aliados hacia la `Obra` "bengala".
- Contra: Alcanzarlo antes de que dispare la bengala.

### SOL-51 AFUSTE — Artillero de puerta
- Firma: `ametralladora_en_pivote+media+anclado_al_afuste+barre_un_sector+angulo_fijo`. Proporciones: `0.95,1.0,1.3,0.9,0.85,1.3,0.9,0.2`.
- Equipo (silueta): Poste de pivote al piso delante con la ametralladora, canaleta de cinta curva, cabo de amarre del arnés al poste y casco con micrófono.
- Porte: Dos manos en las empuñaduras traseras tipo mariposa.
- Clip `girar_en_pivote`: 2,0 s: cuerpo colgado hacia atrás del arnés, gira en arco caminando de lado alrededor del poste con pasos cruzados, tira de la palanca de carga hacia la cadera con un tirón y vuelve; cabeza asomada fuera del arma.
- Decisión: Elige el sector de 90 grados con más rutas enemigas, lo fija y solo dispara a lo que entra; no persigue.
- Habilidad: Sector prohibido: quien entra recibe fuego y se le corta la marcha (velocidad x0,5).
- Hecho de arena: Tres enemigos que cruzan el sector avanzan la mitad que fuera de él y reciben daño.
- Montaje: el hecho los mueve a mano, a media velocidad dentro de la `Obra` "sector".
- Contra: Venir por fuera del sector.

### SOL-52 ESCAPE — Motociclista
- Firma: `moto_y_subfusil+corta_media+golpea_y_huye+maniobra_veloz+no_se_cubre_montado`. Proporciones: `1.1,1.0,1.25,0.8,1.0,1.0,0.75,2.4`.
- Equipo (silueta): Motocicleta de 1,8 m montada, con faro y manubrio; casco integral y bufanda al viento.
- Porte: Una mano en el manubrio, la otra con el subfusil.
- Clip `derrapar_en_moto`: 2,2 s: acelera girando la muñeca, el torso se tumba 40 grados a un lado derrapando con la pierna interior extendida al suelo, levanta la rueda delantera inclinándose atrás y cae.
- Decisión: Ciclo golpe y fuga: entra hasta 8 m, ráfaga de 1 s y sale a 30 m por una dirección distinta de la de entrada.
- Habilidad: Moto a 9 m/s con ráfaga al pasar.
- Hecho de arena: Daña tres veces al mismo enemigo desde rumbos separados más de 60 grados en 14 s, alejándose a 25 m o más entre pasadas.
- Contra: Alambres y muros.

### SOL-53 REMO — Botero
- Firma: `remo_y_bote+corta+transporta_cobertura+bote_como_techo+ciego_bajo_el_bote`. Proporciones: `0.85,1.15,1.2,1.0,0.9,1.35,1.1,1.5`.
- Equipo (silueta): Bote invertido de 2,5 m sobre la cabeza y hombros, remo atravesado.
- Porte: Manos en las bordas, por encima de los hombros.
- Clip `volcar_bote`: 3,2 s: hace rodar el bote de encima de la cabeza hacia un lado hasta apoyarlo volcado (rotación lateral grande de brazos), se mete debajo en cuclillas, levanta la borda con el remo como puntal y asoma.
- Decisión: Vigila proyectiles en arco y corre a tapar al grupo aliado; si el fuego es tenso deja el bote de parapeto.
- Habilidad: Techo: anula daño de explosiones por arriba en 2 m de radio.
- Hecho de arena: Tres obuses caen sobre dos aliados juntos que no se mueven y ninguno pierde vida.
- Montaje: cada obús es una `Obra` del hecho; su `AlTerminar` daña salvo a quien esté a 2 m de una `Obra` "bote".
- Contra: Fuego tenso de costado.

### SOL-54 BULTO — Paracaidista de carga
- Firma: `contenedor_lanzable+larga+abastece_desde_fuera+lanza_equipo_pesado+desarmado_cargando`. Proporciones: `0.95,1.25,0.95,0.75,1.0,1.25,1.0,0.0`.
- Equipo (silueta): Contenedor cúbico de 80 cm en la espalda sobre dos patines largos que bajan hasta las pantorrillas, paracaídas enrollado encima y cintas colgando.
- Porte: Manos en las cinchas sobre el pecho.
- Clip `lanzar_contenedor`: 2,8 s: gira de espaldas al destino, flexiona, empuja con las dos manos sobre la cabeza hacia atrás como catapulta con salto de ambos pies, hace seña de pulgar en alto con el brazo girando en molinete.
- Decisión: Localiza al aliado cercado sin ruta, lanza por encima del muro y vuelve a cargar; no entra al combate.
- Habilidad: Lanzar un contenedor con paracaídas a 30 m que entrega arma cargada, 50 de vida y un parapeto.
- Hecho de arena: Sin acercarse a menos de 15 m, manda un contenedor por el aire a un aliado encerrado, vacío y herido, que queda con munición y 50 más de vida.
- Contra: Derribar el contenedor en el aire.

## Irregulares

```
# id|codigo|nombre|indicativo|semilla|arma+distancia+tactica+habilidad+debilidad|pierna,torso,brazo,cuello,cabeza,hombros,cadera,encorvado (x base)|clip|vida|alcance|aviso|color|malla|rasgo|contra|etiquetas
irregulares-01|SOL-55|Miliciano|HORCA|155|escopeta_de_caza_y_horca+corta+en_turba+valor_en_grupo+huye_si_queda_solo|0.9,1.1,1.0,0.8,1.15,1.1,1.25,1.2|blandir_horca|100|12|0.4|a07040|Civil|Entre vecinos es feroz; solo, corre|Separar a la turba|irregular,grupo
irregulares-02|SOL-56|Guerrillero|PONCHO|156|fusil_viejo_y_trampas+media+golpe_y_dispersion+trampa_de_cable+poco_aguante|1.1,0.9,1.1,1.0,0.85,1.25,1.0,1.8|tender_cable|90|24|0.6|704020|Flanqueador|Tiende el cable, dispara, desaparece|No perseguirlo|irregular,emboscada
irregulares-03|SOL-57|Mercenario|BOTIN|157|dos_fusiles+media+cobra_por_baja+doble_arma+solo_trabaja_por_premio|1.2,1.1,1.05,0.9,0.9,1.15,0.85,0.5|cargar_dos_armas|150|26|0.6|c0a000|Asalto|Elige la baja facil y cobra|Herirlo pronto: se va|irregular,oportunista
irregulares-04|SOL-58|Saboteador|TONEL|158|cargas_ocultas+contacto+disfraz_e_infiltracion+inutiliza_armas+nulo_de_frente|0.75,0.85,0.9,0.75,1.2,0.85,1.15,1.3|asomar_del_tonel|90|2|0.7|604830|Civil|Parece un barril hasta que ya paso por las armas|Disparar a cualquier barril|irregular,sabotaje
irregulares-05|SOL-59|Centinela|VIGIA|159|fusil_y_campana+media_larga+guardia_fija+alarma_temprana+no_persigue|1.25,1.2,0.9,1.2,0.9,0.95,1.3,0.1|ronda_con_farol|130|32|0.8|f0c040|Fusilero|Toca la campana antes de que el intruso llegue|Eliminarlo en silencio|irregular,alarma
irregulares-06|SOL-60|Recluta|NOVATO|160|fusil_prestado+corta+pega_al_veterano+aprende_imitando+se_paraliza|1.0,0.8,0.8,1.3,1.35,0.8,0.9,0.8|tropezar_y_recargar|80|16|0.4|90a060|Fusilero|Sigue a otro y copia lo que ve|Eliminar primero al mentor antes de los 5 s|irregular,aprendiz
```

### SOL-55 HORCA — Miliciano
- Firma: `escopeta_de_caza_y_horca+corta+en_turba+valor_en_grupo+huye_si_queda_solo`. Proporciones: `0.9,1.1,1.0,0.8,1.15,1.1,1.25,1.2`.
- Equipo (silueta): Placa de cartel vial octogonal como peto, pañuelo anudado plano en la cabeza y horca de tres dientes de 50 cm de ancho que pasa la cabeza.
- Porte: Horca en la izquierda, escopeta quebrada en la derecha.
- Clip `blandir_horca`: 2,0 s: golpea dos veces el piso con el mango de la horca, gira la cabeza a izquierda y derecha buscando vecinos, hace seña de "vengan" con el brazo derecho por detrás y adelanta un paso encorvado.
- Decisión: Cuenta aliados a 8 m: con 2 o más carga en grupo; con menos, corre al compañero más cercano sin disparar.
- Habilidad: Turba: daño x1,5 con dos o más aliados cerca.
- Hecho de arena: Sin hacer daño mientras está solo, corre a juntarse con dos aliados lejanos y en menos de 4 s derriba a un enemigo de 200.
- Contra: Separar a la turba.

### SOL-56 PONCHO — Guerrillero
- Firma: `fusil_viejo_y_trampas+media+golpe_y_dispersion+trampa_de_cable+poco_aguante`. Proporciones: `1.1,0.9,1.1,1.0,0.85,1.25,1.0,1.8`.
- Equipo (silueta): Poncho corto en rombo horizontal de 1,4 m de punta a punta a la altura de los codos, que termina en la cadera (piernas descubiertas, casi plano de perfil), pañuelo con colas largas a la nuca.
- Porte: Fusil oculto bajo el poncho, asomando la boca.
- Clip `tender_cable`: 2,8 s: en cuclillas estira el cable lateralmente abriendo los brazos de par en par, ata a la izquierda, rueda hacia la derecha, se echa el poncho sobre la cabeza y queda bulto.
- Decisión: Pone el cable entre él y el enemigo, dispara una vez para provocar y huye de modo que el perseguidor cruce el cable.
- Habilidad: Cable trampa: tumba 3 s y hace 40 al primero que lo cruza.
- Hecho de arena: Un perseguidor cruza el cable, pierde 40 y queda inmóvil 3 s, mientras el sujeto ya está a 10 m.
- Montaje: el hecho mueve al perseguidor a mano y respeta `Motor.Atado`.
- Contra: No perseguirlo.

### SOL-57 BOTIN — Mercenario
- Firma: `dos_fusiles+media+cobra_por_baja+doble_arma+solo_trabaja_por_premio`. Proporciones: `1.2,1.1,1.05,0.9,0.9,1.15,0.85,0.5`.
- Equipo (silueta): Dos fusiles largos cruzados en X en la espalda que sobresalen por encima y a los lados, maletín metálico y bandoleras.
- Porte: Maletín en la izquierda, pistola en la derecha.
- Clip `cargar_dos_armas`: 2,4 s: deja el maletín, saca ambos fusiles cruzando los brazos sobre los hombros y los baja hasta apuntar uno a cada lado (simetría en cruz), cuenta billetes con el pulgar mirando abajo.
- Decisión: Puntúa enemigos por valor (vida máxima) dividido tiempo estimado de baja; ignora órdenes; bajo 40 % de vida rompe contacto; tras cada baja aumenta su ritmo.
- Habilidad: Dos blancos a la vez; cada baja le repone cargador y sube cadencia x1,3.
- Hecho de arena: Con dos enemigos en lados opuestos daña a ambos dentro de los mismos 0,5 s y tras la primera baja recarga sin pausa.
- Contra: Herirlo pronto: se va.

### SOL-58 TONEL — Saboteador
- Firma: `cargas_ocultas+contacto+disfraz_e_infiltracion+inutiliza_armas+nulo_de_frente`. Proporciones: `0.75,0.85,0.9,0.75,1.2,0.85,1.15,1.3`.
- Equipo (silueta): Tonel de 70 cm de diámetro que lo envuelve de muslos a hombros, tapa como sombrero.
- Porte: Manos dentro, solo asoman pies y ojos.
- Clip `asomar_del_tonel`: 3,6 s: se hunde en el tonel (cabeza y cuerpo bajan juntos), quieto, asoma despacio los ojos, camina con pasitos cortos de rodillas, saca un brazo lateral con tenaza y corta, vuelve adentro.
- Decisión: Avanza solo cuando ningún enemigo lo mira; va por las armas de apoyo y obras enemigas, nunca por las personas.
- Habilidad: Sabotaje: traba el arma de un enemigo 10 s o destruye una obra.
- Hecho de arena: Cruza frente a dos enemigos, llega a menos de 2 m del que hostiga y le traba el arma: deja de disparar sin recibir daño ni quedar atado, y el sujeto sigue intacto.
- Montaje: tirador real que no dispara con la `Obra` "traba"; cada enemigo tira al sujeto solo si se mueve dentro de su cono.
- Contra: Disparar a cualquier barril.

### SOL-59 VIGIA — Centinela
- Firma: `fusil_y_campana+media_larga+guardia_fija+alarma_temprana+no_persigue`. Proporciones: `1.25,1.2,0.9,1.2,0.9,0.95,1.3,0.1`.
- Equipo (silueta): Capote acampanado hasta los tobillos con capucha alta, farol al extremo de un palo en alto y campana colgando.
- Porte: Palo del farol en la izquierda, fusil al hombro.
- Clip `ronda_con_farol`: 4,0 s: camina cuatro pasos en cuadrado girando en cada esquina, farol quieto en alto, hace visera con la mano y tira tres veces hacia abajo de la cuerda de la campana con todo el brazo derecho.
- Decisión: Vigila en 360 grados desde su puesto; ante el primer intruso toca alarma y solo después dispara; vuelve al puesto si se aleja >3 m.
- Habilidad: Alarma: aliados dormidos o de espaldas a 30 m se activan y miran al intruso.
- Hecho de arena: Intruso detrás de dos aliados que no lo ven: el sujeto toca la campana antes de su primer disparo, sin alejarse 3 m del puesto, y ambos se dan vuelta antes de que el intruso llegue a 15 m.
- Montaje: el hecho gira a los aliados al aparecer la `Obra` "alarma".
- Contra: Eliminarlo en silencio.

### SOL-60 NOVATO — Recluta
- Firma: `fusil_prestado+corta+pega_al_veterano+aprende_imitando+se_paraliza`. Proporciones: `1.0,0.8,0.8,1.3,1.35,0.8,0.9,0.8`.
- Equipo (silueta): Casco enorme tipo olla que tapa los ojos y petate cilíndrico de 1,4 m vertical en un hombro que lo desequilibra, jarro colgando.
- Porte: Fusil abrazado contra el pecho.
- Clip `tropezar_y_recargar`: 3,0 s torpe y desacompasado: se le cae el cargador, se agacha, pierde el casco y lo atrapa con las dos manos, trastabilla de lado y queda en posición de firmes temblando.
- Decisión: Elige un mentor (aliado más cercano) y repite su blanco y postura con 1 s de retraso; bajo fuego sin mentor se congela.
- Habilidad: Aprendizaje: pegado 5 s al mentor hereda su daño y dispersión; si el mentor cae, los conserva.
- Hecho de arena: Junto a un aliado que dispara, su dispersión baja a la mitad tras 5 s y pega al mismo blanco, aun después de caer el mentor.
- Montaje: el mentor es `Disparale`; la conducta lee su blanco en `DamageTakenEvent`.
- Contra: Eliminar primero al mentor antes de los 5 s.

## Tabla resumen

| Código | Indicativo | Tipo | Arma | Conducta | Hecho de arena |
|---|---|---|---|---|---|
| SOL-01 | YUNQUE | Ametrallador pesado con tripode | ametralladora pesada | monta el tripode y suprime | suprime a 2+ sin moverse |
| SOL-02 | PARABOLA | Morterista | mortero ligero | tiro indirecto, se aparta | arco sobre muro a 26 m |
| SOL-03 | PUAS | Antitanque | cohete pesado | caza al blindado y se reubica | 150+ al blindado y corre 4 m |
| SOL-04 | REPIQUE | Granadero rotativo | lanzagranadas rotativo | descarga en arco | pega a dos tras muro |
| SOL-05 | CENIT | Antiaereo de hombro | misil antiaereo | vigila el cielo | derriba lo que vuela |
| SOL-06 | TRUENO | Observador de artilleria | prismaticos y radio | pide salva diferida | 60+ sin disparar |
| SOL-07 | BAYONETA | Fusilero | fusil con bayoneta | avance por saltos | Con un aliado caminando 20 m hacia un tirador enemigo, el enemigo queda con factor de dispersión >1,5 mientras el aliado avanza, y el sujeto gana 10 m solo en los intervalos en que el aliado está quieto |
| SOL-08 | CASCOTE | Granadero | granadas de mano | desaloja parapetos | Desde 16 m o menos, una sola granada de mano (un solo lanzamiento) hace 60+ a dos enemigos tras un muro, detona <0,3 s después de tocar el suelo y el muro queda en pie |
| SOL-09 | ARIETE | Brechero con escopeta | escopeta y ariete | derriba la puerta | Enemigo encerrado en un cubículo de muros: abre un hueco en el muro frontal, entra y queda a menos de 3 m de él, dañándolo, en <10 s |
| SOL-10 | HORQUILLA | Tirador designado | fusil semiautomatico con mira | apoyo de escuadra | Con dos enemigos sanos (900) y dos heridos (60 sobre 200) a 30 m, derriba a los dos heridos, un disparo cada uno, y a los sanos no les hace daño |
| SOL-11 | CADENA | Ametrallador ligero | ametralladora ligera | dispara caminando | Avanza 8 m a no más de 1,5 m/s hacia tres enemigos separados en abanico y pega a los tres sin haber estado quieto más de 0,5 s |
| SOL-12 | GRANIZO | Lanzacohetes | lanzacohetes multiple | andanada y recarga | Cuatro enemigos en fila separados 2 m: da un paso para no tener el muro a la espalda y una sola andanada de 4 proyectiles propios daña a los cuatro |
| SOL-13 | RASTRO | Explorador | carabina y baston | adelantarse y avisar | Con dos enemigos tras muros distintos y a 30 m entre sí, llega a ver a cada uno con línea propia, lo marca y vuelve a menos de 5 m del aliado de retaguardia, sin disparar |
| SOL-14 | SIGILO | Francotirador | fusil de cerrojo antimaterial | camuflaje y cambio de nido | Elimina de un tiro a un tirador a 55 m que hostiga a un aliado y termina a 5 m o más del nido desde el que tiró |
| SOL-15 | PARALAJE | Observador con telemetro | telemetro y subfusil | puesto de observacion | Con tres aliados a 14 m, dos pegando a un enemigo y uno a otro, sin disparar deja a los dos primeros en dispersión <=0,65 y al tercero en 1,0 |
| SOL-16 | LECHUZA | Comando nocturno | ballesta | acercarse por la espalda | Parte a 20 m, rodea y elimina de un virote por la espalda, desde 14 m o menos, al centinela trasero de dos que miran adelante; el otro sigue vivo y sin verlo |
| SOL-17 | CAIDA | Paracaidista | subfusil plegable | asalto por sorpresa | Sube a más de 6 m, cae al otro lado de un muro largo sin abertura y le pega por la espalda a un enemigo antes de 8 s |
| SOL-18 | MEDUSA | Buzo tactico | arpon | emboscada desde el agua | Desde un charco, arponea a un enemigo que pasa a 7 m y lo deja 2,5 m o más cerca del agua |
| SOL-19 | SIEMBRA | Minador | minas antipersona | minar el paso | Enemigos caminando hacia él: al menos dos pisan minas propias y pierden 80+ sin que el sujeto dispare |
| SOL-20 | ESCOBA | Desminador | detector de metales | barrer la zona | Aliado caminando por un pasillo con tres minas enemigas: el sujeto retira las tres sin que estallen y el aliado llega al final con la vida intacta |
| SOL-21 | MECHA | Demoliciones | cargas y detonador | colocar y detonar | Detona una sola vez y con esa explosión daña a dos enemigos tras un muro y rompe el muro, con el sujeto a >=8 m |
| SOL-22 | MURALLA | Constructor de coberturas | pala y sacos | fortificar aliados | Un tirador a 25 m sobre un aliado expuesto que no se mueve: el sujeto levanta el parapeto, se va a más de 8 m y el aliado sigue sin perder vida |
| SOL-23 | TUERCA | Mecanico | pistola y llave | seguir al aparato | Un trípode aliado a punto de expirar gana 30 s y a un aliado con el arma trabada se le quita la traba |
| SOL-24 | BRASA | Lanzallamas | lanzallamas | limpiar pasillos | Tres enemigos obligados a pasar por un hueco de 3 m: los tres reciben daño continuo del suelo aun después de que dejó de rociar |
| SOL-25 | PLASMA | Medico | maletin de trauma | acude al mas grave | Un aliado cercano al 80 % y otro lejano al 10 %: llega primero al lejano y lo sube a 60+ |
| SOL-26 | TRINEO | Camillero | camilla de arrastre | sacar del fuego | Aliado al 20 % expuesto a un tirador: en menos de 15 s lo arrastra 6 m o más hasta dejarlo a 2 m o menos detrás del muro más cercano, sin línea de visión |
| SOL-27 | CARTUCHO | Municionero | balancin de cajas | reponer la linea | Tres aliados con el arma vacía en posiciones separadas: los tres quedan con cargador lleno en <14 s |
| SOL-28 | ESTATICA | Radiooperador | radio de cuadro | enlazar la escuadra | Un enemigo que el sujeto no ve y solo ve un aliado observador: otro aliado a 35 m, de espaldas, queda mirándolo en <3 s |
| SOL-29 | CANTIMPLORA | Abastecedor | torre de provisiones | puesto de reparto | Planta una sola caja y se va a 10 m; dos aliados heridos caminan hasta ella uno tras otro, cada uno gana 30 de vida y a la caja le quedan 2 usos |
| SOL-30 | VOLANTE | Conductor | carretilla motorizada | transportar heridos | Lleva a un herido a 20 m hasta la retaguardia en <8 s, apartando a un enemigo que estaba en el camino |
| SOL-31 | SABLE | Oficial | pistola y sable | ordenar foco | Tres aliados repartidos entre tres enemigos pasan los tres a disparar al que más daño hacía, y cae primero |
| SOL-32 | MEGAFONO | Sargento | megafono y fusil | mantener la formacion | Cuatro aliados desperdigados terminan en línea separados 2 m tras el muro en <12 s |
| SOL-33 | ESTANDARTE | Abanderado | bandera y pistola | avanzar al frente | Con tres aliados desperdigados y un cuarto aislado, camina hasta tener a los tres a menos de 10 m: esos quedan en dispersión <=0,7 y el cuarto en 1,0 |
| SOL-34 | SILBATO | Policia militar | paleta de alto y porra | control de paso | Un enemigo que corre hacia un aliado queda quieto 3 s a menos de 8 m del sujeto, sin recibir daño, y no llega |
| SOL-35 | PALOMA | Mensajero | bicicleta plegable y pistola | llevar partes | Toca a un aliado aislado a 30 m, le deja el parte y vuelve junto al emisor en menos de 12 s, bajo fuego |
| SOL-36 | ZANGANO | Operador de dron | dron cuadricoptero | pilota oculto | Sin moverse, a 30 m y sin línea de visión, lleva el dron sobre un enemigo encerrado entre tres muros, lo marca y recién después lo daña |
| SOL-37 | PAVES | Escudero | escudo torre y maza | muro andante | Un aliado detrás camina 10 m hacia un tirador sin perder vida |
| SOL-38 | SABUESO | Guia de perro | perro y pistola | soltar el perro | Un tirador a 18 m que hostiga a un aliado queda quieto y sin hacer daño 4 s mientras el perro lo sujeta, sin que el sujeto se le acerque a menos de 12 m |
| SOL-39 | FILTRO | NBQ con mascara | rociador descontaminante | limpia nubes | Dos aliados dentro de una nube de gas que les quita vida: la nube desaparece en <8 s y dejan de perder |
| SOL-40 | GARROCHA | Cazador de tanques | pertiga con carga hueca | emboscada y estocada | Elimina a un pesado de 500 que camina junto a su escondite con un único golpe, dejando en pie a dos ligeros |
| SOL-41 | GRANADERA | Guardia de elite | fusil de gala con bayoneta | no abandona el puesto | Con dispersión x2,2 aplicada sigue en 1,0; junto a su protegido, este pierde la mitad y el sujeto pierde la otra mitad, mientras daña al enemigo que se acerca |
| SOL-42 | FAROL | Interrogador | porra y foco | aislar y capturar | Deja a un enemigo aislado vivo, con dispersión >=3 y el sujeto a su lado, y quedan marcados dos ocultos que él no veía |
| SOL-43 | VENTISCA | Esquiador | subfusil y bastones | pasadas rapidas | Completa una vuelta entera alrededor de dos enemigos entre 6 y 14 m, sin detenerse, y los daña desde al menos tres cuadrantes |
| SOL-44 | CORNISA | Escalador | pistola ametralladora y cuerda | ganar la altura | Sube pegado a un muro de 4 m, queda arriba (más de 3 m) y desde ahí daña a un enemigo que desde el suelo no se veía |
| SOL-45 | LIANA | Machetero de selva | machete | abre senda | Corta una cortina de maleza, un aliado pasa por el hueco y derriba de cerca al enemigo del otro lado |
| SOL-46 | DUNA | Desierto con camello | fusil largo y camello | parapeto viviente | En campo sin muros, un tirador le tira: el camello le para al menos 3 balas, el sujeto pierde <20 y lo daña desde detrás |
| SOL-47 | NUTRIA | Anfibio | carabina sellada | cruzar el agua | Cruza un foso de agua de 8 m llevando a un aliado, y ambos quedan al otro lado |
| SOL-48 | HERRADURA | Jinete | sable y caballo | carga a caballo | En una sola carga atraviesa tres enemigos en fila, hace 50 a cada uno, los desplaza 2 m o más y termina al otro lado |
| SOL-49 | ORUGA | Tanquista | subfusil y eslabones | blindaje improvisado | Con fuego igual sobre dos aliados y el sujeto ya a más de 5 m, el blindado pierde entre 40 % y 65 % de lo que pierde el otro |
| SOL-50 | BENGALA | Piloto | pistola de bengalas | sobrevivir derribado | Dos aliados a 30 m llegan a menos de 5 m del piloto herido y el enemigo que lo perseguía queda marcado |
| SOL-51 | AFUSTE | Artillero de puerta | ametralladora en pivote | anclado al afuste | Tres enemigos que cruzan el sector avanzan la mitad que fuera de él y reciben daño |
| SOL-52 | ESCAPE | Motociclista | moto y subfusil | golpea y huye | Daña tres veces al mismo enemigo desde rumbos separados más de 60 grados en 14 s, alejándose a 25 m o más entre pasadas |
| SOL-53 | REMO | Botero | remo y bote | transporta cobertura | Tres obuses caen sobre dos aliados juntos que no se mueven y ninguno pierde vida |
| SOL-54 | BULTO | Paracaidista de carga | contenedor lanzable | abastece desde fuera | Sin acercarse a menos de 15 m, manda un contenedor por el aire a un aliado encerrado, vacío y herido, que queda con munición y 50 más de vida |
| SOL-55 | HORCA | Miliciano | escopeta de caza y horca | en turba | Sin hacer daño mientras está solo, corre a juntarse con dos aliados lejanos y en menos de 4 s derriba a un enemigo de 200 |
| SOL-56 | PONCHO | Guerrillero | fusil viejo y trampas | golpe y dispersion | Un perseguidor cruza el cable, pierde 40 y queda inmóvil 3 s, mientras el sujeto ya está a 10 m |
| SOL-57 | BOTIN | Mercenario | dos fusiles | cobra por baja | Con dos enemigos en lados opuestos daña a ambos dentro de los mismos 0,5 s y tras la primera baja recarga sin pausa |
| SOL-58 | TONEL | Saboteador | cargas ocultas | disfraz e infiltracion | Cruza frente a dos enemigos, llega a menos de 2 m del que hostiga y le traba el arma: deja de disparar sin recibir daño ni quedar atado, y el sujeto sigue intacto |
| SOL-59 | VIGIA | Centinela | fusil y campana | guardia fija | Intruso detrás de dos aliados que no lo ven: el sujeto toca la campana antes de su primer disparo, sin alejarse 3 m del puesto, y ambos se dan vuelta antes de que el intruso llegue a 15 m |
| SOL-60 | NOVATO | Recluta | fusil prestado | pega al veterano | Junto a un aliado que dispara, su dispersión baja a la mitad tras 5 s y pega al mismo blanco, aun después de caer el mentor |
