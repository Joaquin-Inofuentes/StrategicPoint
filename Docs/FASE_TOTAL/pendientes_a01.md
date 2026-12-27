# Pendientes de A01

- **Alarma del Nivel 4 (es un fallo, sin corregir).** Sin tocar ningun control, a los 3,4 s de cargar: `N4: alarma (Enemigo_Centinela_1 detecto a Soldado_2_Kes a 28 m)`.
  La vista del centinela es de 16 m, asi que probablemente oyo un disparo de la escuadra (`OnShotFiredNearby`, 48 m): revisar que los aliados no abran fuego antes de la alarma.
  Se reproduce con `SP.EditorTools.SondaA01.Correr -escena SC_Nivel4`.
- **Sin correr:** la coherencia completa y la suite despues de estos cambios (solo COH-A01-01 a 05 en verde; COH-A01-06, faroles, compila pero no se ejecuto).
- **Luces:** en N4 quedan 30 encendidas con el tope de faroles (antes 58). No se verifico con graficos que desaparezca el aviso, ni en otros niveles.
- **"Destino bloqueado":** solo se dejo de repetir el aviso; la causa de que las unidades se traben en Dominio/Bruma no se investigo.
- **NavMesh:** la grilla ya no se rehace entera por derrumbe; la frecuencia de rehorneos del NavMesh solo baja para capsulas de arbol y triggers, sin medir.
- **Nivel 2, fase Resistir** (auditoria, punto 3): no entraba en esta tarea.
