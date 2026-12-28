# Guia para autores de familias de zombis (VIDA-ZOM)

Leer primero: Docs/PLAN_FASE_VIDA.md §3, §4, §7, §8.4. Contenido original: nada copiado de personajes de otros juegos.

## Tus archivos (solo estos; no edites nada mas ni hagas commit)
- `Assets/_Project/Scripts/Vida/Zombis/Vista/Familias/Familia_<X>.cs` — `static class Vista<X> { static CuerpoPlaga Armar(FichaZombi f, Transform padre) }`, un `case <numeroDeAtaque>:` por tipo.
- `Assets/_Project/Scripts/Vida/Zombis/Controlador/Ataques_<X>.cs` — `[FamiliaVida("<x>", "zombis")] class Familia<X> : FamiliaZombi` y una clase `AtaqueZombi` por tipo.
- `Assets/_Project/Resources/Vida/Zombis/fichas/<x>.txt` — una fila por tipo (15 columnas, ver FichaZombi.cs).
Ejemplos que ya pasan en Play: Familia_Acido/Humo/Explosivo/Agarre/Sentidos. Base: CuerpoPlaga*.cs (bipedo, cuadrupedo, cadena), AtaqueZombi.cs, CampoDeEfectos.cs (Zona, Tiro), ObjetoPlaga.cs, EstadosDeVictima.cs, ZombiVida.cs. Si la base no alcanza, resolvelo dentro de tu ataque; si hace falta cambiar la base, decilo en tu respuesta.

Codigo = `ZOM-nn` con nn = numero de ataque de §7. Id = `<familia>-nn` correlativo (01..05).

## Reglas que miden las pruebas (Editor/ChecksCoherencia.VidaZombis*.cs; leelas)
- Silueta: distinta de TODOS los demas tipos (mascara 64x64 frente/perfil/planta, IoU <= 0,80 en 2 de 3). El color y la escala no cuentan: cada tipo lleva una pieza GRANDE y propia que delata su ataque, y/o otro esqueleto (usa Cuadrupedo o Cadena cuando el ataque lo pida) y/o proporciones muy distintas.
- Proporciones: dentro de la familia, al menos 2 numeros difieren >= 15 %. Firma (entrega+efecto+forma+disparador+contra) unica; en la familia difiere en >= 2 casillas. Par entrega+efecto unico en todo el catalogo.
- Clip propio (ClipPropioFn): cada uno con movimiento distinto de verdad (correlacion < 0,85 de las puntas: cabeza, pies, manos) con TODOS los del mismo esqueleto. No repitas "subir y bajar brazos" con otra amplitud: cambia que se mueve, en que eje y con que ritmo.
- Triangulos 500..8000. Sin colisiones en la vista. La vista no usa SP.Combat, SP.Zombis, fisica ni nada del controlador.
- Huella (arena de grilla): dos ataques con los mismos estados, area parecida (IoU > 0,6), mismo aviso, duracion y dano (+-25 %) se confunden. Aviso >= 0,8 s. Todo ataque debe hacer dano o poner un estado a un muneco quieto parado a `Distancia` metros al frente (hasta 16 s).
- Contra (VIDA-ZOM-CONTRA): el valor de la columna `contra` debe bajar >= 25 % lo recibido (dano + 4 x segundos con estado) frente a quedarse quieto mirando al zombi. Politicas disponibles (mira VzRecibido): Alejarse, Salir (sale de las Zonas), Flanquear, MatarLejos/MatarAntes (lo mata durante el aviso), Lateral, Quieto, DispararObjeto (rompe los ObjetoPlaga), Cubrirse (pared entre ambos), NoMirar, Sacudir, Acercarse, Espalda. El contra tiene que ser verdad por como funciona el ataque, no un truco.
- Play (`Assets/ZzGrabador/GrabadorVidaZombis.cs`): camina > 5 m, corre, ataca a un muneco (8 s para ejecutar, 3,5 s de efecto), recibe dano, muere. Sin errores de consola, pies en -3,5..+3,5 cm, pose <= 0,3 ms, sin asignar memoria por cuadro en lo posible.
- Disparador AlSerHerido: implementa AlHerido. AlMorir: implementa AlMorir (el efecto debe vivir en Zonas/Tiros/ObjetoPlaga, que siguen solos).
- En ediciones sin Play no llames Destroy directo (usa CampoDeEfectos.Destruir) ni AudioSource sin `Application.isPlaying`. Todo estado propio del ataque se limpia en Reiniciar(). Nada de Random global sin semilla (usa Ficha.Semilla).
- Archivos .cs sin .meta: los crea Unity, no los escribas.

## Validar
`Tools/Linux/compilar_sombra.sh` (compila todo el proyecto sin abrir Unity). Otros autores trabajan a la vez: errores en archivos ajenos no son tuyos. NO lances Unity: lo corre el integrador. Responde corto: tipos hechos, y que no estas seguro que pase.

## Catalogo (60): numero, nombre, esqueleto sugerido
acido: 1 Alambiquero (hecho) · 2 Vomitador (cono) · 3 Sangre Viva (salpica al ser herido) · 4 Mortero de Bilis (Cuadrupedo, arco 20 m con marca) · 5 Babosa (Cadena, rastro)
humo: 6 Fumigeno (hecho) · 7 Asfixiante · 8 Cenizo · 9 Oxidador · 10 Miasma
explosivo: 11 Kamikaze (hecho) · 12 Lanzabubones · 13 Minador (Cuadrupedo sugerido) · 14 Racimo · 15 Detonador (sin cadaveres cerca usa los suyos: clava estacas-carnada y las detona, o estalla los ObjetoPlaga)
fuego: 16 Lanzallamas · 17 Antorcha · 18 Brasero · 19 Zanjero (muro de fuego) · 20 Magmatico
hielo y electricidad: 21 Gelido · 22 Escarcha · 23 Voltaico · 24 Pulso · 25 Estatico
veneno: 26 Mordedor (Cuadrupedo sugerido) · 27 Esporas · 28 Dardero · 29 Parasitador · 30 Radiactivo
agarre: 31 Molinete (hecho) · 32 Constrictor (Cadena) · 33 Resinero · 34 Desmembrado (brazos reptantes) · 35 Hipnotico
sentidos: 36 Aullador · 37 Sonico · 38 Cegador (hecho) · 39 Calamar de tinta · 40 Bebedor de luz
invocacion: 41 Enjambre · 42 Ponedora · 43 Titiritero · 44 Lanzacadaveres · 45 Cercador
fisico: 46 Saltador · 47 Surcador (Cuadrupedo sugerido) · 48 Lanzaescombros · 49 Pisoton · 50 Latigo Oseo
emboscada: 51 Barrenero (Cuadrupedo) · 52 Geiser · 53 Trampero · 54 Espinero · 55 Acechador
sabotaje: 56 Ladron · 57 Desarmador · 58 Magnetico · 59 Pozo · 60 Cronofago
