# Guía del autor de una familia (6 tipos)

## Antes de escribir
Leé en `Assets/_Project/Scripts/Vida/Soldados/`: `Vista/FamiliaDeVista.cs`, `Vista/Equipo.cs`, `Vista/Esqueletos/PoseSoldado.cs`,
`Vista/Familias/Familia_Apoyo.cs`, `Controlador/SoldadoVida.cs`, `Controlador/Arena.cs`, `Controlador/ObrasDeTropa.cs`,
`Controlador/ArmaDeTropa.cs`, `Controlador/Familias/Conducta_Apoyo.cs`. Tu diseño está en `familias.md`.

## Tus archivos (y ninguno más)
- `Assets/_Project/Resources/Vida/Soldados/fichas/<familia>.txt`
- `Vista/Familias/Familia_<X>.cs` con `[FamiliaVida("<familia>", "soldados")]`
- `Controlador/Familias/Conducta_<X>.cs`: 6 clases `Soldado_<X>NN` con `[TipoDeTropa("<familia>-NN")]` y sus 6 `Hecho<INDICATIVO>`

No edites archivos comunes ni de otra familia. Si te falta algo común, resolvelo dentro de tus archivos (el `HechoDeArena`
puede crear objetos, usar un `ArmaDeTropa` sobre un maniquí, etc.) o pedilo en tu informe.

## Reglas
- Cada clase tiene su `Decidir` propio (la prueba compara los cuerpos sin nombres ni números) con su dominio GOAP.
- El hecho es positivo, medible, y falla si otro tipo ocupa el lugar. Nada que se cumpla por no hacer nada.
- Equipo grande y distinto: la silueta se compara en frente, perfil y planta contra TODOS los tipos.
- Clip propio con movimiento distinto (pies, cabeza, manos): correlación < 0,85 contra todos. No copies gestos de Apoyo.
- La vista no usa física, `SP.Combat`, `SP.Ai` ni nombra clases del controlador (cuidado: `Arena`, `Obra`).
- Proporciones: multiplicadores; contra cada tipo de tu familia difieren ≥15 % en al menos dos.
- Sin asignar memoria por cuadro en `Decidir` (nada de LINQ ni `new` de listas).
- En la arena de edición el NavMeshAgent no simula ni corre `Motor.Update`; `Ir()` camina derecho.

## Validar (en este orden)
1. `Tools/Linux/compilar_sombra.sh` (no compiles dejando el árbol roto: otros autores trabajan a la vez).
2. `Tools/Linux/unity_cola.sh sol-<familia>-1 -nographics -executeMethod SP.EditorTools.ChecksCoherencia.CorrerTodos -coh VIDA-SOL -tipo <familia>`
   y mirá `Logs/cola/sol-<familia>-1.log` (`grep "\[VidaSol\]\|^\[Coherencia\]"`). Para ver qué pasa: `-coh "VIDA-SOL-ARENA " -traza`.
3. Iterá hasta: ARENA 6/6, ARENA-CRUZ sin cumplidos ajenos, CATALOGO, MVC, CLASES, DISTINTOS, ANIM, COSTO en OK.
   (`VIDA-SOL-CONTEO` la corre el integrador.)

No hagas commit ni push ni corras la prueba en Play: eso lo hace el integrador. Informe final: qué pasa, qué no, y lo flojo.
