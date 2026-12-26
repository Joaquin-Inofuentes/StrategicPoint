# Umbrales cambiados en el porte a Unity 6 (Fase 2 SP)

Cada umbral de prueba que cambió al pasar Fase 1 (Unity 2022.3, URP 14) a Unity 6000.6.2f1 (URP 17.6), con el valor
viejo, el nuevo y el motivo (anexo C, riesgos; anexo F). Tope: 25. Más que eso se revisa con el coordinador.

| # | Dónde | Antes | Ahora | Medido en Fase 1 | Medido en Unity 6 | Motivo | Estado |
|---|---|---|---|---|---|---|---|
| U-01 | `Seeds/EC-04_Ec04_MuerteSoldado.effect.json`, `capture.minChangedOverTime` (lo usa `ShowcaseCaptureTests`: cambio entre la foto héroe y la final) | 0,01 | 0,008 | 1,03 % | 0,93 % (igual en tres corridas) | La secuencia se ve igual (caída, charco, disolución, mancha en la pared). Lo que cambia entre versiones es el render del charco y de la disolución. Queda con 16 % de margen, como las demás estaciones | aprobado por el coordinador (G1, 24/12/2026) |

Total: 1 de 25.

Evidencia: `D:\Temp\vfx\evidencia\F2SP\G1\p6_ec04_f1_arriba_g1_abajo.png` (arriba Fase 1, abajo Unity 6) y
`p6_capturas_f1_vs_g1.json`. Detalle en `D:\Temp\vfx\staging\F2SP\P1\CAMBIOS.md` §7 e `INFORME.md` §3.
