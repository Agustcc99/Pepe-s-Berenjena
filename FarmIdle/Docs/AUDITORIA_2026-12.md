# Auditoría de economía, ritmo y rendimiento (2026-12-02)

Herramienta: `Assets/_Tests/EditMode/GameAudit.cs` (prueba explícita, no corre con la suite; filtro `FarmIdle.Tests.GameAudit`, ~20 s con Unity en batch). Juega la temporada 0 con el `BalanceBot`, 10 temporadas con el `PrestigeBot` (las dos políticas de tienda) y una tabla de sensibilidad, todo sobre los datos reales. Minutos = jugador real (bot × 2,5, factor **a verificar** con Q-01/Q-03/N-04).

## Lo que mide hoy

| Métrica | Valor |
|---|---|
| Compras de la temporada 0 | 25, todo comprado en el min **252** (ECONOMIA_V1 dice ~305: el doc quedó viejo) |
| Primera compra | min 1,8 |
| Compras en la primera hora | 13 (hueco 2 a 9 min) |
| Compras entre el min 64 y el 252 | 12 (hueco **13 a 20 min**) |
| Tiempo del bot | 79 % caminando, 3 % esperando plantas |
| Ingreso con todo comprado | **491.000 por hora** (8.200/min; el doc decía 6,5 a 7 k) |
| Nivel 20 (tope) | min **166** |
| Sumideros (deco + ayudantes + skins) | 2,05 M = 4,1 h de ingreso final |
| Tope offline | 15.000/h = **3 %** del ingreso activo final |
| Temporada 2 | 186 min (−26 %) voraz / 196 min (−22 %) casual · **con las granjas de temporada en el bot (hallazgo 6): 200 (−20 %) / 216 (−14 %)** · **con los hallazgos 3 y 4: 158 (−37 %) / 171 (−32 %)** |
| Temporada 10 | 55 min; tienda de prestigio completa al cerrar la 8.ª (~17 h) · **con granjas: 72 min; tienda completa igual en la 8.ª (~19,6 h voraz / 21,7 h casual)** · **con los hallazgos 3 y 4: 45 / 48 min; tienda completa en la 11.ª (18,3 / 19,8 h); T12 39 min** |

Sensibilidad (temporada 0): crecimiento ×1,5 → todo en 200 min e ingreso +26 %; ×2 → 169 min, +50 %; precio ×1,5 → 174 min, +45 %. Aunque el bot camina el 80 % del tiempo, crecer más rápido sí rinde (va a buscar las parcelas que más pagan, que están lejos), así que la mejora de Crecimiento no es una compra muerta.

## Hallazgos y propuestas (por impacto)

1. **El medio del juego es chato (min 64 a 180).** Tras la primera hora, una compra cada 13 a 20 min durante 2 h, y las decoraciones recién se abren con todas las zonas (min ~179). En un hipercasual es la zona de abandono más probable. Propuestas: (a) abrir el pad de decoraciones con 3 zonas y sumar 2 o 3 decoraciones baratas (5k a 15k); (b) partir las mejoras caras en medios niveles; (c) más pedidos del pueblo en ese tramo (hoy se abren con 2 zonas). Cualquiera se verifica re-corriendo `GameAudit`.
   **Hecho (2026-12-02), variante (b):** Crecimiento y Precio pasaron de 6 a 9 niveles (×2,17 a ×3 en sextos) y se recalibraron los costos de las compras 15 a 31 (zonas y Almacén bajaron). Re-corrida de `GameAudit`: 31 compras, entre el min 64 y el 250 una cada **9,7 a 12,3 min**, todo comprado en el min 249,7, ingreso final 492.000/h, nivel 20 en el min 169; temporada 2: 187 min voraz / 203 min casual. Las decoraciones siguen abriéndose con la 5.ª zona (min ~182): la variante (a) queda pendiente si hace falta. Detalle en `ECONOMIA_V1.md` y `DECISIONES.md`.
   **Hecho (2026-12-02), variante (a):** campo nuevo `GameConfig.decorationsMinZones` = **3** (como `ordersMinZones`; lo aplica `ProgressionData.ApplyBalance`), que reemplaza "todas las zonas disponibles" en `DecorationManager.IsUnlocked`. Con el `GameAudit` la 3.ª zona (Huerta del Norte) cae en el **min 83,9**: el pad se abre ~100 min antes (antes, min ~182). El cartel cerrado dice "Abrí 3 granjas" (`pad.deco_locked` con `{0}`, igual que el de pedidos). Sin decoraciones baratas nuevas: la más barata cuesta 25.000, que en ese tramo (1,2 a 2,3k/min) son 11 a 20 min y compite con la 4.ª zona (25k); el bot no compra decoraciones, así que el ritmo medido de las 31 compras no cambia.
2. **El nivel se termina en el min 166 de ~19 h de contenido.** Con `maxLevel` 20 los perks y la barra de XP quedan quietos en todas las temporadas siguientes. Propuesta: subir el tope (30 a 50) con una curva más lenta pasado el 20, o que cada nivel pasado el 20 dé algo chico (semilla, fertilizante).
   **Medido (2026-12-02):** el nivel 20 no era el final: pasado el tope, cada 12.025 de XP (lo que cuesta el último nivel) da un punto extra hasta llenar los 50 casilleros de perks (19 por niveles + 31 extra = **490.100 de XP**). `GameAudit` ahora lo mide con el `PrestigeBot` (la XP no se reinicia): perks llenos en la **temporada 3 a los 462 min (7,7 h)** con la tienda voraz y en la **temporada 2 a los 443 min (7,4 h)** con la casual. Quedaban ~11 a 13 h de las ~19 h de contenido sin que la XP diera nada.
   **Hecho (2026-12-02):** con los perks llenos, cada nuevo paso de 12.025 de XP da **1 fertilizante** (respeta el tope de stock); con el stock lleno, las monedas que vale (`FertilizerManager.Price`, sube con las zonas). Cartel "¡+1 fertilizante!" / "¡+N monedas!" en el lugar del de "¡Punto extra!" y la barra de XP sigue mostrando el avance a la próxima recompensa. Sin tocar `maxLevel`, la curva ni los 19 puntos por nivel. El `BalanceBot` no simula esta recompensa (una cada ~12k de XP, frente al fertilizante del video cada 150 s es poco). Detalle en `DECISIONES.md`.
3. **El primer prestigio rinde poco.** La temporada 2 dura 3 h (solo −22/26 %) y la 1.ª cierra con 2 semillas (una compra). Lo usual en idle es que la 2.ª vuelta sea claramente más corta. Propuesta: `prestigeStep` 0,25 → 0,4, o 3 semillas por la primera temporada, apuntando a ~2 h la segunda.
   **Re-medido con las granjas (2026-12-02):** es peor de lo que parecía: la T2 dura **200 min (−20 %) voraz / 216 min (−14 %) casual**, porque además hay que pagar el Alba (150k, la compra más cara de la temporada, cae al final y casi no llega a cosecharse). Sonda sobre una copia en memoria del `GameConfig` (10 temporadas, 1 semilla de pedidos), T2 voraz/casual · T10 · horas hasta cerrar la 10.ª voraz:
   | Variante | T2 | T10 | 10 temporadas |
   |---|---|---|---|
   | hoy (paso 0,25, Alba 150k) | 200 / 216 | 72 | 22,1 h |
   | paso 0,40 | 174 / 188 | 56 | 18,8 h |
   | paso 0,50 | 168 / 180 | 45 | 17,0 h |
   | Alba 75k | 181 / 193 | 63 | 20,6 h |
   | **paso 0,40 + Alba 75k** | **158 / 171 (−37 / −32 %)** | **53** | **17,7 h** |
   | paso 0,50 + Alba 75k | 155 / 168 | 45 | 16,4 h |
   | 2 semillas base (en vez de 1) | 200 / 197 | 72 | 21,5 h (tienda en la T7) |
   **Recomendación (sin aplicar):** `prestigeStep` 0,25 → **0,40** y `zone_dawn` 150k → **75k**. La T2 baja un tercio y la T10 vuelve a ~53 min (lo que se medía antes sin granjas), sin alargar el total. Las semillas no mueven la T2 (la 1.ª compra de tienda es chica). Llegar a ~2 h con estas perillas no se puede (el piso es ~155 min aun con paso 0,5): haría falta además más monedas de arranque o abaratar la temporada, y conviene decidirlo con Q-01/Q-03 (el factor ×2,5 está a verificar).
   **Hecho (2026-12-02), junto con el hallazgo 4:** `prestigeStep` 0,40 (constante `ProgressionData.PrestigeStep`, la aplica `ApplyBalance`; el valor por defecto del código sigue en 0,25 para los bancos de prueba) y `zone_dawn` 75.000. `GameAudit` (ahora 12 temporadas), min de jugador real:
   | T | voraz (dura / acum) | casual (dura / acum) |
   |---|---|---|
   | 1 | 250 / 4,2 h | 250 / 4,2 h |
   | 2 | **158 (−37 %)** / 6,8 h | **171 (−32 %)** / 7,0 h |
   | 3 | 130 / 9,0 h | 140 / 9,3 h |
   | 5 | 94 / 12,6 h | 108 / 13,4 h |
   | 8 | 56 / 16,0 h | 67 / 17,3 h |
   | 10 | 45 / 17,6 h | 48 / 19,0 h |
   | 11 | 41 / 18,3 h (tienda completa) | 46 / 19,8 h (tienda completa) |
   | 12 | **39** / 19,0 h | **39** / 20,5 h |
   La T2 coincide con la sonda (158 / 171). La T10 da 45 y no 53 porque ya incluye la tienda nueva del hallazgo 4 (Crecimiento 4 y 5 se compran en las T8-T9). Perks llenos en la T3 a las 7,5 h (voraz) / T2 a las 7,0 h (casual).
4. **Sin sumidero de semillas después de la temporada 8.** Sobran 13 semillas a la 10.ª. Propuesta: un 4.º nivel en algunas mejoras o cosméticos pagados con semillas.
   **Re-medido con las granjas (2026-12-02):** no cambia: tienda completa al cerrar la 8.ª (32 semillas en total, se ganan justo en 8 temporadas) y 13 sin uso a la 10.ª, con las dos políticas. **Recomendación (sin aplicar):** Precio y Crecimiento de la tienda con **5 niveles**: Precio 4 y 5 por **5 y 6 semillas** (×1,4 / ×1,5) y Crecimiento 4 y 5 por **4 y 5** (×1,5 / ×1,65), +20 semillas. Sonda (junto con lo del hallazgo 3): tienda completa en la **11.ª**, sobran 8 a la 12.ª. Ojo: acorta las temporadas tardías (T12 a 39 min); si se prefiere no acortarlas, el mismo sumidero con cosméticos pagados con semillas (skins/decoraciones doradas) no toca el ritmo.
   **Hecho (2026-12-02):** Buen precio 2/3/4/**5/6** (×1,1 a **×1,5**) y Cultivos veloces 1/2/3/**4/5** (×1,1 a **×1,65**) en `PrestigeShopItem.Defaults()`, copiados al asset por `ProgressionData.ApplyBalance`. 52 semillas en total; `GameAudit`: tienda completa al cerrar la **11.ª** con las dos políticas y 8 semillas sin uso a la 12.ª; T12 **39 min** (tabla en el hallazgo 3). `PrestigeShopTests`: techo de venta × crecimiento ×2 → ×2,5 (da 2,475) y temporadas para comprar todo 4-12 → 4-14 (13 sin contar pedidos). La UI de la tienda y el guardado ya trabajaban con `MaxLevel` genérico (fila "nivel/máx", `Clamp` al cargar): sin cambios.
5. **Volver al juego casi no paga al final.** El tope offline (15k/h, decisión B-11) es el 3 % del ingreso activo final; al principio es mucho más. Propuesta: escalar el tope con las zonas abiertas, como el fertilizante (B-08). Es un gancho de retención; decide el usuario.
   **Hecho (2026-12-02):** `GameConfig.offlineCapStepPerZone` = **1,32** y `OfflineMaxCoinsPerHourFor(zonas)` = 15.000 × 1,32^zonas, redondeado a 500 (como `FertilizerPriceFor`); lo usa `OfflineManager.MaxCoinsPerHour`. Solo cuentan las 5 zonas de la temporada 0: las granjas de temporada no lo suben (si no, en la T3 con 8 zonas serían 158k/h, el 32 % del activo). Eficiencia (15 %) y horas (2 h / 4 h con Almacén) sin tocar. `GameAudit`, tope por hora y % del ingreso activo final (492.000/h): 0 zonas **15.000 (3 %)**, 1 → 20.000 (4 %), 2 → 26.000 (5 %), 3 → 34.500 (7 %), 4 → 45.500 (9 %), 5 → **60.000 (12 %)**. Al final limita el **tope**: sin él, la eficiencia daría 181.600/h (37 % del activo, producción ideal sin encanto ni perks). Volver tras 2 h paga 120.000 (4 h con Almacén: 240.000), antes 30.000 / 60.000.
6. **Las granjas de temporada no están en los bots.** `zone_dawn` 150k, `zone_oak` 260k y `zone_estate` 400k equivalen a 18, 32 y 49 min del ingreso final de la temporada 0 (menos con el multiplicador) y el `BalanceBot` no tiene sus campos: la tabla de prestigio no las cobra ni las cosecha. Antes de tocar números de prestigio, sumar sus `FieldSpec` al bot.
   **Hecho (2026-12-02):** el `BalanceBot` tiene los campos de Alba, Roble y Estancia (girasol, portón del Alba en la Huerta del Norte y los otros dos en el Alba) y `SeasonStart.Season` (= `PrestigeManager.Seasons`, 0 en la partida nueva): juega las granjas con `RequiredSeason <= Season`, como `ProgressionManager.IsZoneAvailable`, y las cuenta para cerrar la temporada. El `PrestigeBot` le pasa las temporadas cerradas. Tabla nueva (min de jugador real, antes → ahora), voraz: T2 183 → **200**, T3 146 → 172, T4 123 → 158, T5 94 → 120, T8 64 → 85, T10 56 → **72**, 10 temporadas en 18,7 → **22,1 h**; casual: T2 201 → **216**, T10 56 → 72, 20,4 → 24,2 h. Compras por temporada 31 → 32/33/34. Tienda completa igual en la 8.ª; perks llenos en la T2 con las dos políticas (7,3 h voraz). El hueco más largo pasa de ~11 a 15-17 min en las T2-T5: la granja de temporada es la compra más cara y queda sola al final. Ninguna prueba no explícita usa el `PrestigeBot`, así que no hubo límites que ajustar. Implicancias en los hallazgos 3 y 4.
7. **Doc desactualizado.** `ECONOMIA_V1.md` habla de 4 h 20 / 5 h 05 y 6,5 a 7 k/min; hoy son 4 h 12 y 8,2 k/min (plaza por sectores, pedidos y cosecha rara). No es un error del juego. **Hecho (2026-12-02):** la tabla y los totales se actualizaron con el hallazgo 1.

## Rendimiento

Revisión por búsqueda en el código de juego: sin LINQ, sin `Find`/`GetComponent` por cuadro (solo `Camera.main` en caché), un único `Instantiate` (el del pool), Updates que salen enseguida en reposo, y las pruebas ya vigilan memoria por cuadro, objetos creados y material único (`PerformanceBudgetTests`). Mejora menor posible: `InteractionTrigger` corre un `Update` vacío en cada parcela y pad aunque nadie esté encima (podría apagarse sin ocupantes); ganancia de décimas de ms, solo vale la pena si el celular (Q-01) muestra CPU justa. Lo que falta es medir en el A70 real; desde el editor no hay más para sacar.
