# sub36 · Agarre zombi: forcejeo con [F] repetida

Rama `claude/sub36-agarre`. Todo medido en un contenedor Linux sin GPU, Unity 6000.6.2f1, con pruebas del Editor y el piloto automático: **nadie apretó la tecla con la mano**; los tiempos "de persona" salen de la regla corrida a un ritmo parejo.

## Qué había

| Modo | Quién agarra | Cómo se salía antes |
|---|---|---|
| Sal Negra y arenas de olas con la escuadra (`SupervivienteZombi` sobre un `Soldier`) | Anzuelo (cable, arrastra, 7 de daño por segundo), Zancudo (salta y clava, 5 cada 0,8 s) | Solo si un compañero le sacaba 30 / 40 de vida al que agarra, o lo empujaba o acuchillaba. El agarrado no camina ni tira (`Motor.Atado`, `Weapon.Trabada`) |
| Motor viejo, el de la red (`JuegoZombi`, `JuegoDeOlas`) | los mismos | Igual |
| Bestiario | las bestias de ataque `Cable` | Igual (30 de daño al que agarra) |
| La Plaga (zombis de Vida) | el que abraza (ataque 32) | 60 de daño, apartarlo, o solo a los 9 s |
| Horda (soldados de la campaña, `EnemigoInfectado`) | Anzuelo y Zancudo | 30 de daño, o solo a los 5 s |

En pantalla decía «¡Te agarró! Aguantá: tu gente tiene que pegarle» y no se podía hacer nada.

## Qué cambié

- **Una regla** (`Zombis/Forcejeo/ForcejeoDeAgarre.cs`, sin nada de Unity): cada pulsación suma 0,125 a una barra de 0 a 1; la barra baja 0,4 por segundo; llena, se suelta y queda 1,5 s sin que nadie lo pueda agarrar. Sin pulsar no pasa nada nuevo: sigue lo de siempre (el que agarra lastima hasta que un compañero le pega o el agarrado cae).
- **Un mando** (`MandoDeForcejeo.cs`): contador de pulsaciones. Lo sube la tecla del cuchillo de `KeyBindings` ([F] si no se reasignó), el gatillo izquierdo del mando (el que empuja en el motor viejo) y `MandoDeForcejeo.Pulso()`, que es la API pública para el mando táctil de la otra tanda. El contador viaja en `ComandoDeJugador.Pulsos` y por la red en dos bits que estaban libres (sin agrandar el paquete); en la red de Sal Negra, en dos bits del byte de «manos».
- **Una vista** (`VistaDeForcejeo.cs`): caja oscura con borde claro, cartel «¡TE AGARRÓ! APRETÁ [F] RÁPIDO PARA SOLTARTE», la tecla parpadeando 9 veces por segundo (y salta con cada pulsación) y la barra que pasa de rojo a verde. En pantallas táctiles suma un botón de 220 px abajo a la derecha («¡TOCÁ RÁPIDO!») que aparece solo si hay pantalla táctil. La llaman los cuatro HUD de zombis con la misma línea (`VistaDeForcejeo.Seguir(yo, dt)`) y Horda con `Mostrar(barra)`.
- **Choque de [F]**: con la escuadra [F] es el cuchillo; agarrado el arma está trabada y el cuchillo ya no salía, así que la tecla quedaba libre: mientras dura el agarre es el forcejeo. En el motor viejo [F] es la linterna: agarrado no la prende ni la apaga.
- **Los que no maneja una persona** (compañeros, piloto automático, bots del motor viejo): mandan el contador «de bot», que reacciona a los 0,4 s y pulsa 5 veces por segundo. Solos se sueltan en 4,6 s; si un compañero le pega antes al que agarra, los libera como siempre.
- **El rescate sigue igual**: no toqué el daño para soltar, el empujón ni el cuchillazo del compañero.
- Los que agarran sueltan cuando la presa se zafó (miran su cuenta de `Zafadas`). `Infectado.Soldado.cs` (`Anclar`) y `HordaZombi.Paso` no se tocaron.

## Qué medí

| Ritmo | Tiempo hasta soltarse |
|---|---|
| 0 a 3 pulsaciones por segundo | nunca (probado 60 s) |
| 4 por segundo | 9,0 s |
| 6 por segundo | 2,67 s |
| 7 por segundo | 2,00 s |
| 8 por segundo | 1,63 s |
| bot (5 por segundo tras 0,4 s) | 4,60 s |

La regla es exacta (no hay azar): estos números los vuelve a calcular `FORCEJEO-REGLA` cada vez y los deja en el registro. El pedido era 1,5 a 3 s para 6 a 8 pulsaciones por segundo: 1,63 a 2,67 s.

**Pruebas de coherencia nuevas (8, todas pasan):** `FORCEJEO-REGLA`, `FORCEJEO-VISTA`, `FORCEJEO-MOTOR-VIEJO`, `FORCEJEO-SALNEGRA` (Anzuelo y Zancudo), `FORCEJEO-OLAS`, `FORCEJEO-BESTIARIO`, `FORCEJEO-PLAGA`, `FORCEJEO-HORDA`. En cada modo: sin pulsar sigue agarrado y con la vista en pantalla; a 7 por segundo se suelta entre 1,5 y 3 s y la vista sigue la barra y se va; el que agarra queda sin presa; hay gracia y termina; el que no maneja una persona se suelta solo entre 3 y 6 s; agarrado y caído queda libre (nunca colgado).

**Pruebas que ya existían, corridas con el cambio:** suite `HeadlessTestRunner.RunAll` exit 0 («TODAS LAS FASES COMPLETADAS CON EXITO»); coherencia por prefijo `COH-ZOM` 36, `SAL-` 11, `OLA-` 8, `HOR-` 7, `COH-BES` 21, `TOT-BES` 10, `VIDA-ZOM` 13, `COH-RED` 9, `TOT-RED` 26, `ZOM-` 2: 151 con las 8 nuevas, 0 fallas. La coherencia entera no la corrí (80 min, la corre la sesión principal).

**Jugado con el piloto** (ejecutable del grabador, misma máquina, antes = base `6bc7b794`):

| Partida | Antes | Después |
|---|---|---|
| `z1` Sal Negra 1 | victoria, 140 s, 183 bajas, 0 caídas. Inés agarrada **14,3 s** (del 24,3 al 38,6) hasta que le pegaron tres compañeros | victoria, 132 s y 135 s (dos partidas), 211 bajas, 0 caídas. Inés agarrada **4,5 s** y **2,9 s** |
| `z5` Sal Negra 5 | victoria, 67 s, 74 bajas, 0 caídas | victoria, 86 s, 97 bajas, 0 caídas (sin agarres en ninguna de las dos) |
| `zolas` arena Estación, 170 s | a los 149 s: ola 4, 92 bajas; al cierre (179 s): ola 5, 100 bajas | a los 149 s: ola 4, 92 bajas; al cierre (179 s): ola 4 terminada, 102 bajas (sin agarres en ninguna de las dos) |

Capturas en `sub36_capturas/`: `antes_agarrado_sin_nada_que_hacer.jpg`, `despues_barra_empezando.jpg`, `despues_barra_a_medias.jpg`, `despues_barra_sobre_fondo_rojo.jpg` (con el destello de daño encima se sigue leyendo).

## Archivos de otros que toqué

| Archivo | Cambio |
|---|---|
| `Red/ComandoDeJugador.cs`, `Red/SesionEnRed.cs` | campo `Pulsos` y sus dos bits en el byte de botones (bits 6 y 7, antes en cero) |
| `Zombis/SupervivienteZombi.cs`, `Escuadra/SupervivienteZombi.Soldado.cs` | la regla, la gracia, `Agarrable`, `PulsosDeBot`, `Zafadas` |
| `Zombis/Especiales.cs`, `Campana/EspecialesDeCampana.cs`, `Bestiario/InfectadoDeBestiario.cs`, `Vida/Zombis/Controlador/Ataques_Agarre.cs` | respetan la gracia y sueltan si la presa se zafó |
| `Horda/EnemigoInfectado.Agarre.cs` (+1 línea en `EnemigoInfectado.cs`) | la misma regla y vista sobre el `Soldier` de Horda |
| `Zombis/BotZombi.cs`, `Olas/BotDeOlas.cs`, `Escuadra/MandoDeCompaneros.cs`, `Olas/Escuadra/MandoDeOlas.cs` | una línea: el contador de bot |
| `Zombis/JuegoZombi.cs`, `Olas/JuegoDeOlas.cs`, `Escuadra/SalNegraDirector.cs` y `.Red.cs`, `Olas/Escuadra/OlasDirector.cs` | el contador de la persona en su comando; la linterna no cambia con [F] mientras está agarrado |
| `Zombis/HudZombi.cs`, `Escuadra/HudZombi.Historia.cs`, `Olas/HudDeOlas.cs` | llaman a la vista; se fue el texto «Aguantá: tu gente tiene que pegarle» |
| `UI/AimUI.cs` | con el arma trabada no ofrece «[F] CUCHILLO» (antes lo ofrecía aunque no salía) |

No relajé ni toqué ninguna prueba existente.

## Lo que no está bien o no se sabe

- **Nadie lo probó con la mano.** No sé si 6 a 8 pulsaciones por segundo se sienten bien ni si el parpadeo molesta: los tiempos son de la regla a ritmo parejo. Una persona pulsa desparejo.
- **El botón táctil no se probó con dedos** ni en un navegador de teléfono: la prueba comprueba que aparece solo con pantalla táctil (o forzado), su tamaño, y que `Pulso()` suma. La lectura de toques reales (`Touchscreen`) no tiene prueba. Su lugar (abajo a la derecha) puede chocar con el mando táctil de la otra tanda: se mueve en `VistaDeForcejeo.Armar`.
- **Red sin probar en dos máquinas.** Probé que el contador viaja en el comando (ida y vuelta); va en el mismo byte de botones, así que el paquete no crece. No corrí una partida en red con un invitado agarrado: su barra en pantalla es una predicción local (decide el anfitrión) y puede no coincidir justo al final. En la red de Sal Negra con la escuadra, el invitado manda un mensaje por pulsación mientras está agarrado.
- **Con mando:** el gatillo izquierdo cuenta, pero no lo probé con un mando real; en los modos con la escuadra ese gatillo puede tener otro uso (apuntar) que no revisé.
- **WebGL sin probar** (no hice ese build). No usa hilos ni `Parallel.For`.
- **Cambio de equilibrio:** los compañeros y los bots ahora se sueltan solos a los 4,6 s. Antes dependían de que alguien le pegara al que agarra; solos, un agarre era caída segura. Los pilotos ganan igual, pero no medí si las arenas largas (olas altas, bestiario) quedaron más fáciles.
- **Horda:** el límite de 5 s de antes sigue; como el bot se suelta a los 4,6 s, en la práctica ese límite ya casi no actúa.
- **Fuera de alcance, no tocado:** las tropas de la campaña que inmovilizan soldados (`Tropa/Tipos/Conductas`: redes, detenidos) no son agarres de zombi y siguen como estaban.
- En las capturas `despues_barra_empezando.jpg` es de la partida anterior al último commit; las otras dos, del commit final.
- El piloto corrió sin sonido (el contenedor no tiene `pulseaudio`): no agregué ningún sonido: ni al forcejear ni al soltarse suena nada nuevo (queda `SupervivienteZombi.AlZafar` para colgarlo).
