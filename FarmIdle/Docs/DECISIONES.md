# Registro de decisiones

Roadmap AR-06. Una entrada corta por decisión que no se deduce leyendo el código: **qué**, **por qué** y **cuándo** (con el ID del roadmap). Lo más nuevo, arriba. Una decisión que se revierte no se borra: se agrega una entrada nueva que la reemplaza.

### Los pads de video abren un panel en pausa con alternativa en monedas (D-16) · 2026-11-30
- **Qué:** pararse en un pad de video (o en el símbolo de oferta) ya no pide el anuncio: abre un panel con el juego en `Paused` y tres botones iguales: "Ver video", "Comprar: N monedas" y "No, gracias". Precio: fertilizante, el de su compra (con su tope y enfriamiento); buffs, el precio actual del fertilizante x `RewardData.coinPriceFactor` (Turbo 1, sube con las zonas). El pad abre el panel si hay video **o** alcanza para comprar. Duplicar lo offline no cambia (su alternativa es cobrar lo normal).
- **Por qué:** CrazyGames (requirements/ads, Full Launch): "The request button should not appear on an active gameplay screen" y "Provide an alternative to watching an ad". Un pad que pide el video mientras caminás era la lectura más riesgosa; con el panel en pausa el botón queda en una pantalla de menú.
- **Costo:** un toque más para ver el video; con el panel abierto el juego está en pausa (se calla el audio y sale `gameplayStop`, lo correcto para un menú). El precio del Turbo es un primer valor: revisar con datos.
- **A verificar:** confirmar con el soporte de CrazyGames que este diseño cumple (texto en `CRAZYGAMES_REQUISITOS.md` §11).

### Reglas de Full Launch en la web: adblock, muteAudio y silencio al empezar el video (D-15) · 2026-11-30
- **Qué:** (1) con bloqueador (`ad.hasAdblock()` al iniciar o un error `adblock` al pedir) no se pide video: `AdRequestStatus.AdBlocked`, el pad dice "Bloqueador activo" y el "Duplicar" del regreso se oculta; (2) el `muteAudio` del portal calla el juego (lo lee `PortalManager` cada 0,5 s, sin memoria por cuadro, en vez de un `SendMessage` desde el listener); (3) en la web el audio se calla con el aviso `started` del video y no al pedirlo; el juego igual se pausa al pedir. Los servicios sin aviso de inicio (Mock, AdMob) siguen callando al pedir.
- **Por qué:** la doc de CrazyGames lo exige para el Full Launch (requirements/ads, sdk/game). Como el build se envía como HTML5, el portal no silencia solo (eso es solo para envíos "Unity").
- **Costo:** `PortalManager` ahora se crea antes del `AudioManager` (cambia el orden de servicios). Con los videos apagados (Basic Launch) nada de esto se ve.

### `GameConfig` partido en archivos por tema, sin separar el asset · 2026-11-26
- **Qué:** la clase pasa a `partial`: `GameConfig.cs` (mochila, guardado, audio, rendimiento) y `GameConfig.{Economy,Progression,Goals,Farm,Rewards}.cs`. Sigue habiendo un solo asset, con los mismos nombres de campos y propiedades. Un campo nuevo va en el archivo de su tema. No se reestructura más a fondo (ni inyección en vez de `.Instance`, ni una `.asmdef` por funcionalidad).
- **Por qué:** con 430 líneas estaba por chocar con el tope de 500. Partirlo en varios ScriptableObjects obligaba a migrar datos, builders y pruebas sin cambiar nada del juego.
- **Ojo:** el orden de los grupos en el Inspector puede cambiar, y el `.asset` puede reordenar líneas la próxima vez que se guarde (Unity lee por nombre).

### Calidad adaptativa: 60 FPS y bajar solo si hace falta · 2026-11-25
- **Qué:** la web arranca a 60 FPS en todo (30 solo en iPhone/iPad). `AdaptiveQuality` mide el tiempo de cuadro y, si el promedio de dos ventanas de 3 s seguidas supera 21 ms (~48 FPS), baja la escala de render del URP (x0,8, mínimo 0,6) y, si sigue lento, fija 30 FPS. Nunca sube. Se ignoran los primeros 4 s, los cuadros de más de 0,25 s (anuncio, pestaña oculta) y el Editor. La página avisa su tope por `window.fiFpsCap` (`FI_FpsCap`) para que un 30 a propósito no se tome por lentitud.
- **Por qué:** 30 FPS fijos en todo celular se veían menos fluidos y el calor se había medido solo en iPhone. Un Android que puede con 60 los usa; uno que no, baja solo y queda parejo en vez de ir a tirones. Subir y bajar según el momento produce tirones, por eso solo baja.
- **Ojo:** Managers pasa a referenciar `Unity.RenderPipelines.Universal.Runtime` (un paquete, no una capa del proyecto: `ArchitectureTests` lo permite). Los umbrales (21 ms, 3 s, 2 ventanas) son una primera estimación sin medir en un celular real: ajustarlos con datos del A70 y el Edge 70.

### Tope de FPS web sin colgar el arranque en celular · 2026-11-25
- **Qué:** el tope de FPS de `WebGLTemplates/FarmIdle/index.html` (30 en táctil, `?fps=` para probar) deja de usar un reloj global: cuando un cuadro se habilita corren todos los pedidos de `requestAnimationFrame` de ese cuadro, y `cancelAnimationFrame` cancela el pedido en espera. La plantilla muestra los errores de arranque en pantalla y, si Unity no arranca en 30 s, qué soporta el navegador.
- **Por qué:** con el reloj global el primer bucle registrado ganaba siempre y otro bucle de Unity no corría nunca: en celular el juego quedaba en verde oscuro tras la barra de carga (Chrome y app de CrazyGames). En PC no se notaba porque el tope solo se activa en táctil.
- **Ojo:** probarlo siempre con la emulación táctil (Chrome headless con UA de Android y `pointer: coarse`), no solo en escritorio. Sin confirmar en un celular real.

### Camión y carteles de la plaza (V-11) · 2026-11-25
- **Qué:** el camión (`MarketMeshes.BuildTruck`, movido desde `Phase5SceneBuilder`) ahora tiene el detalle del lado que ve la cámara (atrás y arriba): piso de tablones, estacas y barandas, luces traseras, patente, paragolpes a rayas, guardabarros, espejos y rejillas del capó. Los carteles de sector (`PlazaBuilder.AddSectorSign`) pasan a tablón con marco de madera, cartela del color del sector, tachuelas y tres banderines; la entrada suma remates dorados, tornapuntas, faroles y marco del cartel del cultivo del día.
- **Por qué:** quedaban como el último arte "de cajas" sin terminar al lado del mercado y los pads ya rediseñados (V-10).
- **Ojo:** los textos de los carteles de sector usan autoajuste (3,2 a 5,5): los largos se achican para caber. El camión conserva sus cuatro niveles y los slots de cajones (la caja interior no cambió de medida). Sin verlo en un dispositivo.

### Mercado y pads rediseñados (V-10) · 2026-11-25
- **Qué:** una sola base de pad (`PadBuilder.AddPadBase`) para todos: zócalo oscuro, marco de madera alto con tapa clara, postes de esquina con una tapita del color del pad, tablero crema hundido, rombos de color en las esquinas y aro central. El pad de venta usa la misma base con una moneda en relieve (borde, cara, sol de rayos y centro) y dos faroles al fondo; el puesto suma festón en el toldo, vivo dorado, guirnalda de banderines, barril de manzanas y maceta; la barra de pago es una bandeja de madera con el fondo hundido.
- **Por qué:** los pads eran un cuadrado crema con un marco finito y el mercado se veía pelado. Una sola función evita repetir la base en cinco builders (venta, mejoras, perks, premios/fertilizante/decoración y portón).
- **Ojo:** el tamaño exterior de cada pad no cambia (trigger y separación igual), pero el tablero crema es más chico por el marco más ancho (2,08 de 2,6; 2,48 de 3 en el pad de venta). No se agregaron colores a la paleta ni materiales. Las mallas del pad de venta y del puesto viven ahora en `MarketMeshes.cs`. Sin verlo en un dispositivo.

### Pantalla de inicio con borde y título dorado (V-09) · 2026-11-25
- **Qué:** el título «Pepe's Berenjena» pasa de blanco liso a dorado (`UiTheme.Gold`) con borde oscuro y sombra; «Tocá para jugar» y la ayuda de teclado usan el mismo borde. Interlineado -18 para que las dos líneas del título queden juntas.
- **Por qué:** sobre el pasto y los carteles se perdía y se veía sin terminar. Reusa el material compartido `LiberationSans SDF - Outline` (el de los carteles del mundo), así que no suma materiales ni draw calls.
- **Ojo:** `PadBuilder.ApplyUiOutlineStyle` no toca el material; el borde y la sombra salen de `ApplyWorldLabelStyle`. Sin verlo en un dispositivo.

### Carteles con más contraste y HUD izquierdo que se acomoda (V-03/U-12, pedido del usuario) · 2026-11-24
- **Qué:** (1) material compartido de los carteles del mundo: borde 0,32 → 0,45 y sombra oscura (`UNDERLAY_ON`, negro 0,9, desfase 0,6, dilatación 0,5; sigue siendo UN material, sin draw calls). (2) Las líneas chicas de los pads subieron de 50/60 % a 60/70 % del tamaño y el gris `#DCDCC8` pasó a `#F0F0E0`. (3) `LeftButtonColumn` (UI) apila Misiones, Nueva temporada y Semillas: el que está apagado no deja hueco (sin misiones, Semillas ocupa su lugar). Mira cada 0,2 s, sin asignaciones. (4) "Pedidos del pueblo" pasó abajo a la izquierda (ancla y pivote abajo: al desplegarse crece hacia arriba).
- **Por qué:** playtest en CrazyGames: los carteles de los pads se veían flacos y grises sobre los tableros claros, y cada tipo de pad mezclaba tamaños distintos. Probado con capturas del Editor antes/después (borde 0,45 + sombra se lee mejor que solo el borde); la captura no es el juego real: falta verlo en pantalla.
- **Ojo:** las posiciones y de los tres botones en sus builders (-250, -390, -515) son solo el punto de partida; la columna las pisa al arrancar (arriba 208, espacio 24). Con "Texto grande" las líneas chicas ocupan más ancho: si en algún pad se pisan con el vecino, bajar de nuevo a 60/50 en ese pad. El contador de debug de la esquina inferior izquierda comparte lugar con Pedidos, pero solo existe en desarrollo.

### Optimización sin medir en dispositivo: decoraciones, Canvas anidados y luces adicionales (Q-06) · 2026-11-24
- **Qué:** (1) `DecorationMotion` solo anima si algún renderer hijo está visible (se mira cada 0,25 s; sin renderers anima siempre). (2) Canvas anidados en la flecha/cartel de guía (`TutorialArrow`, `HudBuilder`) y en `RewardHud` (`Phase8SceneBuilder.BuildHud`): lo que cambia seguido ya no ensucia el Canvas principal. (3) `m_AdditionalLightsRenderingMode` en 0 (apagadas) en `Mobile_RPAsset` y `PC_RPAsset`: la escena tiene una sola luz, el sol.
- **Por qué:** el código por cuadro ya estaba limpio (sin asignaciones, cámara en caché, chequeos espaciados); lo que quedaba era trabajo invisible (animar lo que no se ve), un Canvas único que se rearma entero por una flecha que se mueve todos los cuadros, y variantes de shader de luces que no se usan.
- **Ojo:** son mejoras de diseño, no hay cifra de FPS antes/después; Q-06 sigue pendiente hasta medir en el A70. Si algún día se agrega una luz puntual o un foco, hay que volver a prender las luces adicionales. No se tocó: paso de física (solo `CharacterController` y triggers), distancia de sombras (50 en móvil; sin verla en pantalla no se puede juzgar) ni `il2cppCodeGeneration` (cambia peso y tiempo de build).

### Puntos de perk extra tras el nivel 20 · 2026-11-24
- **Qué:** pasado el nivel máximo, cada `LevelCurve.BonusPointXp` (lo que cuesta el último nivel, 4.625 con base 125) da un punto de perk más, hasta que los puntos ganados alcancen la suma de `MaxPicks` de los perks (50: 19 + 31 extra). El nivel no cambia. `ProgressionManager.BonusPointsEarned`/`GetBonusProgress`/`BonusPointEarned`; en el tope la barra de nivel muestra el avance al próximo punto y el cartel dice "¡Punto extra!".
- **Por qué:** playtest: en nivel 20 había 19 puntos para 50 casilleros y no se podía completar nada. Elegido por el usuario entre bajar el tope por perk, esto o dejarlo así.
- **Ojo:** `PerkPointsEarned` ya no es `Level - 1` en el tope; si un config tiene menos casilleros que 19, no suma extras.

### Estandarte, contraste del mercado, pasto orgánico y HUD izquierdo · 2026-11-24
- **Qué:** (1) la bandera de decoración pasó de roja/blanca (parecía de un país) a estandarte verde con borde oscuro y rombo dorado. (2) Carteles del mundo: blanco con borde marrón casi negro de 0,32 en el material compartido `LiberationSans SDF - Outline` (antes amarillo claro con borde 0,1, que se perdía sobre la arena). (3) Pasto: `T_GroundGrass.png` 128×128 con ruido de valor periódico y motitas, bilineal con mipmaps, repite cada 8 unidades; reemplaza el damero de V-06 (ya no alinea con la grilla de 2 unidades). (4) HUD izquierdo: Misiones y=-250, Nueva temporada y=-390, Semillas y=-515 (antes Misiones y Semillas se pisaban).

### Tema visual de la UI: `UiTheme` (V-03) · 2026-11-24
- **Qué:** los colores de paneles y botones salen de `Editor/UiTheme.cs` (tarjeta verde bosque con borde dorado, botones dorado/verde hoja/madera/gris verdoso/tomate, letra crema). El azul genérico de Unity (0,30/0,50/0,78) desapareció de `HudBuilder`. Botones con sombra inferior (relieve) y tarjetas con borde + sombra, todo con `Outline`/`Shadow` de uGUI (vértices, sin draw calls ni materiales nuevos).
- **Por qué:** el azul desentonaba con la paleta de granja y los colores estaban repetidos a mano en cada builder; con un tema único el estilo se cambia en un solo archivo.
- **Segunda tanda:** misiones, logros, premio diario, pedidos, nivel y contador de monedas también usan el tema (`Pill`, `Row`, `BarBack`, `BarFill`, `Gold`, `Reward`, `BodyText`). Quedan fuera a propósito: botones de debug, colores de buffs del HUD, el velo del anuncio y los colores de skins (`SkinLooks`), que son diseño de juego y no de UI.
- **Tercera tanda (2026-11-24):** esquinas redondeadas. `UiTheme.RoundedSprite()` genera `Assets/Sprites/UI/rounded.png` (96 px, radio 36, 9-slice de 40, blanco con alfa) y `EditorUi.CreatePanel` lo usa para todo menos los velos de pantalla completa (`*Backdrop`, `AdOverlay`, `Menu`), que siguen con el sprite recto de Unity porque con esquinas redondas dejarían huecos en los bordes. Perilla de los deslizadores dorada.
- **Herramienta:** `UiPreviewRenderer.Render` (batch, `FI_OUT`) pasa los Canvas a "Screen Space - Camera" en memoria y saca PNG del mundo, del HUD, de "Tocá para jugar" y de cada panel `*Backdrop`. Ojo: en edición los textos que se llenan en juego salen vacíos (misiones, tienda, premios).
- **Pendiente:** verlo en un dispositivo.

### Pasto con variación (V-06) · 2026-11-24
- **Qué:** `Phase1SceneBuilder.CreateCheckerTexture` genera `T_GroundChecker.png` de 32×32 (antes 2×2): cada texel sigue la paridad del damero pero 20 % sale más claro y 14 % más oscuro, con un generador congruencial de semilla fija (la textura es idéntica en cada `BuildAll`). El tiling del material pasa a `50 / 32` para conservar los cuadros de 2 unidades y su alineación con parcelas y pads.
- **Por qué:** el damero de dos tonos se leía como tablero; la variación da pasto sin sumar materiales, texturas extra ni draw calls. Se repite cada 64 unidades, tapado por la niebla.

### Camino de arena y plaza adoquinada (V-07) · 2026-11-24
- **Qué:** en `PlazaBuilder.BuildPlazaDecor` la avenida y las rutas de sector usan arena (`SceneryBuilder.RoadSand`) en vez de `SoilLight` (que con la luz se veía marrón oscuro y pesaba como una "T" gigante); la avenida suma un borde más oscuro y 46 piedritas con semilla fija. El piso de la plaza es una base clara (juntas) con baldosas de 2×2 más oscuras en damero, igual que el pasto.
- **Paleta:** 4 colores nuevos (`RoadSand`, `RoadEdge`, `PaverLight`, `PaverDark`) registrados al final de `SceneryBuilder.Prepare`, así los índices anteriores no se mueven. Sigue siendo una malla y un material (la plaza suma ~80 cajas, sin draw calls nuevos).

### Cultivo del día y camión mejorable (F-25 = IN-02, F-26) · 2026-11-24
- **Cuál sale:** `DailyCropRules.Pick` baraja TODOS los cultivos de `GameConfig.OrderCrops` con una semilla mezclada del `DayKey` y gana el primero cuya zona está abierta. Así cada cultivo abierto sale con la misma probabilidad (no sale siempre el más caro; el peso de `OrderCropRule` no se usa, porque crece con el precio) y no hace falta guardar nada. Abrir una zona durante el día solo lo cambia si el cultivo nuevo cae antes en el orden del día.
- **Cuánto:** +25 % (`DailyCropBonus`). Con +50 % el bot terminaba el juego ~20 % antes y rompía el plan de ritmo; el usuario eligió bajar a +25 % y correr los minutos del `EconomyPlan` desde la compra 18 (143→122, 166→140,5, 190→159, 214→179, 238→199, 262→219, 280→234,5, 303→252). Pendiente recalibrar costos con datos reales (B-05).
- **Dónde se cobra:** `PriceCalculator.FinalPrice(base, cropId)`; lo usan `EconomyManager` (venta y cosecha rara) y `OrdersManager.RewardCoins`. Las pruebas que cuentan monedas apagan el extra (`Pricing.SetDailyCrop("", 0)`), igual que `RareRoll`.
- **Bot de balance:** `BalanceBot.CreditDailyCrop` acredita el valor esperado (bonus / cultivos abiertos) sobre cada venta; sin fechas.
- **Camión:** `TruckManager` guarda cuántas mejoras tiene (`truck`), se compran en orden (`GameConfig.TruckSkins`: 4.000, 30.000, 120.000, PROVISORIOS) y no dan ventaja. `SellTruck` cambia la malla (`SM_SellTruck`, `_1`, `_2`, `_3`; mismo material de paleta). El pad va en la tercera columna de Atributos, fila 1 (libre), junto al de skins.

### Perk de Suerte y una granja nueva por temporada (F-24) · 2026-11-24
- **Cuándo aparece la temporada nueva:** nunca sola. El botón «Reiniciar con bonus» aparece en el HUD cuando está todo comprado (`ProgressionManager.IsEverythingBought`: todas las zonas abiertas y todas las mejoras al máximo; los perks no cuentan) y reiniciar pide dos toques. No hay fecha ni cuenta regresiva: depende solo de lo que compró el jugador.
- **Suerte (perk):** tercer perk, sube gastando los puntos de nivel como Fuerza y Velocidad. Cada elección suma 0,5 puntos a la probabilidad de cosecha dorada (J-04); con 10 elecciones pasa de 3 % a 8 % (la dorada paga 3 veces el precio). `PerkKind.RareChance` → `ProgressionModifiers.RareChanceBonus` → `EconomyManager.SetRareChanceBonus`. Si `RareHarvestChance` está en 0 en el `GameConfig`, la dorada sigue apagada. Pad en la tercera columna del sector Puntos (x 10,3). PROVISORIO (B-05): con el bot no se mide porque no elige perks.
- **Granja de temporada:** `ZoneData.RequiredSeason` (0 = desde el principio). Una granja con temporada mayor que la actual no se ve (ni terreno ni portón), no se puede pagar (`ProgressionManager.IsZoneAvailable`/`TryPay`) y no cuenta para `IsEverythingBought`. Al empezar la temporada N aparece la de N, que hay que comprar para poder cerrar esa temporada: así cada temporada tiene una meta más. Tres granjas: Campo del Alba (temporada 1, 150.000), Quinta del Roble (2, 260.000), Estancia Dorada (3, 400.000), de girasol; costos PROVISORIOS (B-05). Después de la temporada 3 no hay más granjas nuevas.
- **Mapa:** tercera fila en z 31 (x -11, 0, 11); el mundo crece 12 al norte (`SceneryBuilder.NorthZ` 26,5 → 38,5), el bosque del norte se corre. El portón del Campo del Alba queda en z 25, junto al campo del medio de la fila anterior (hay que abrirlo antes); los de los costados, en el Alba. La bandera pasa a (-11, 25), en el pasillo entre la segunda y la tercera fila. Antes de la temporada 1 esa zona del mapa está vacía.
- **Bot de balance:** ignora las granjas de temporada (`BalanceBot.IsPlayed`), así la calibración de la temporada 0 no cambia.

### Las decoraciones van alrededor de las granjas, no de la plaza (F-23) · 2026-11-24
- **Qué:** las 8 decoraciones estaban juntas en el césped a los lados de la plaza (z -12 a -23). Ahora se reparten por el mapa de las granjas, en el terreno que queda libre entre campos y valla: entrada de la granja inicial (farol y espantapájaros, z 1,5, a ±4,6), costado este (banco x 17,6 z 7; molino x 18,3 z 19,5), costado oeste (estanque x -18,4 z 7; fardo x -19,2 z 19,5), pasillo entre filas (flores x -11 z 13) y borde norte (bandera z 24,8).
- **Por qué:** el pedido del usuario fue que se vean por todo el mapa y con sentido. Las dos primeras (las más baratas, que se compran con una sola zona abierta) quedan donde el jugador pasa más; el resto da la vuelta por los costados y el fondo a medida que se abren zonas.
- **Cómo se verificó:** un script temporal de editor midió la huella de cada decoración (aspas incluidas) contra todas las mallas de la escena: la primera pasada mostró el molino rozando la losa bloqueada de la Quinta del Nordeste (aspas, a 3 m de altura) y se corrió 0,5 m. Sin choques en la segunda. Queda por ver en pantalla.
- **Sin cambios de lógica:** solo las posiciones del `DecorationBuilder` y la escena regenerada. La flecha de guía de F-20 ya apunta a la decoración nueva esté donde esté.

### El reinicio de temporada se explica mejor y la tienda de semillas ocupa menos (F-03/F-11) · 2026-11-23
- **Qué:** un tester volvió al juego, vio el botón «¡Nueva temporada!», lo tocó y se reiniciaron las granjas sin entender por qué. El botón pasa a «Reiniciar con bonus»; la tarjeta ahora tiene tres bloques (SE REINICIA / TE QUEDA / GANÁS), aclara que es opcional, y los botones dicen «¡Reiniciar!» y «Cancelar». «Perk» no se muestra más al jugador: la plaza los llama «atributos» (Fuerza y Velocidad), y el aviso del HUD dice «mejorá un atributo».
- **Tienda de semillas:** la tarjeta ocupaba ~1720 de 1920 px; ahora ~1165 (filas de 2 líneas, 6 filas de 120 px) y el fondo oscuro baja de 0,70 a 0,40 de opacidad.
- **Sin cambios de lógica:** el reinicio nunca es automático ni depende de los días sin abrir; sigue pidiendo dos toques (botón + «¡Reiniciar!»). Solo textos (`Localization.csv`) y `HudBuilder`.

### Festejo al comprar una decoración (F-22) · 2026-11-23
- **Qué:** al comprar una decoración: estallido dorado con el doble de trocitos (`BurstFeedback`), cartel dorado grande "+2 % ventas" sobre ella (`HarvestFeedback`), sonido de perk (`AudioManager`) y vibración de perk (`HapticsManager`). `DecorationSet.Placed(posición, encanto %)` es el aviso (estático, como `PurchasePad.PurchaseCompleted`); cargar una partida no lo dispara. Antes comprar una decoración era silencioso.
- **No se hizo "cosecha dorada":** ya existe como cosecha rara (J-04: `RareHarvestChance`, premio dorado con estallido doble). Si se quiere más, se ajusta ese número en `GameConfig` (toca balance: con el bot).
- **Pendiente a propósito:** nada de partículas ni luces nuevas (presupuesto de rendimiento); un destello de pantalla (`ScreenFlashView`) quedó afuera por ser más invasivo.

### Decoraciones con vida y con encanto (F-21) · 2026-11-21
- **Qué:** (1) cada decoración da **encanto** (`DecorationData.Charm`, +2 %): multiplicador permanente del precio de venta (`PriceCalculator.CharmMultiplier`, lo fija `DecorationManager` en cada compra o carga; también cuenta en las monedas offline). Las ocho: **+16 %**. Revierte lo de F-17 ("no da ninguna ventaja"). (2) Las decoraciones se mueven (`DecorationMotion`: gira, se mece, orbita, late, salta): aspas del molino, tela de la bandera, espantapájaros y flores al viento, luciérnagas en el farol, mariposas en las flores, patos en el estanque, pajarito en el banco, gallina en el fardo. (3) El pad muestra "+2 % ventas" junto al nombre.
- **Por qué:** el usuario dijo que las decoraciones eran poca cosa para lo que cuestan (pedido 2026-11-21). Un sumidero de 500.000 monedas que además hace producir más da una razón para seguir farmeando; ver una granja viva da otra.
- **Cómo se ajusta:** `Charm` está en cada asset (0 lo apaga). El +16 % es chico a propósito: no toca los muros de balance; subirlo es cambiar un número.
- **Rendimiento:** los bichos y piezas móviles son mallas sueltas con el MISMO material de paleta, hijas de la decoración (apagadas hasta comprarla); sin partículas, sin `Instantiate`, sin asignaciones por cuadro (solo `Vector3`/`Quaternion`). Con las ocho compradas suman unos 14 renderers más.

### Lo sembrado se guarda: crece al volver y se pudre a las 24 h (B-11) · 2026-11-16
- **Qué:** servicio nuevo `PlotStateManager` (sección de guardado `plots`, volátil). Cada `PlotField` es un `IPlotStateHolder` (Core) y pide su foto en `Start`. Al volver, lo sembrado crece el tiempo real que se estuvo fuera (por la velocidad de crecimiento de hoy); con 24 h o más (`GameConfig.OfflineRotSeconds`) las parcelas vuelven vacías. En el celular, al volver de segundo plano pasa lo mismo sin recargar.
- **Decidido por el usuario:** se pudre **solo lo sembrado**; las monedas del tiempo fuera se siguen cobrando (ya tienen tope de horas). Y las monedas al volver eran demasiadas: eficiencia **25 % → 15 %** y tope **25.000 → 15.000 por hora** (con 2 h: 30.000; con el Almacén al máximo, 60.000). Números provisorios.
- **Por qué así:** el estado de las parcelas vive en Environment (`PlotLogic`), no en un manager; en vez de moverlo se guarda una foto por campo, identificada por `padre/nombre` del objeto (único en el nivel: lo vigila una prueba). Reloj local: si la hora retrocede, lo sembrado vuelve tal cual.
- **Límites:** el aviso ("Lo que sembraste ya creció" / "se pudrió") sale en la tarjeta de bienvenida, que solo aparece si hay monedas para cobrar. Un campo de una zona que hoy no está abierta conserva su foto en la partida.
- **Para qué sirve el Almacén** (pregunta del usuario): sube el tope de horas que cuentan para las monedas al volver, de 2 h a 3 h y 4 h. No guarda cosecha ni tiene que ver con las 24 h.

### Decoración comprada que se nota (F-20) y contraste de carteles (U-12) · 2026-11-16
- **F-20:** `DecorationSet` es un `IGuidePoint` con prioridad nueva `GuidePoints.NewItemPriority` (3, gana a vender y comprar): 12 s después de comprar, la flecha del borde y su cartel señalan la decoración, que aparece con un salto. En la escena van a ×1,6. **No se cambiaron los modelos**: mejorarlos es trabajo del pack de arte (A-06); esto solo hace que se vean y se encuentren.
- **U-12:** todos los carteles del mundo usan el material con borde que trae TextMeshPro (`LiberationSans SDF - Outline`, un solo material compartido: no suma draw calls entre carteles) y un amarillo más claro; el gris `#9A9A82` de las líneas secundarias pasó a `#DCDCC8`.

### Tanda de pedidos del usuario: cartel de la guía, control fijo, espera del pad, premio de los pedidos · 2026-11-15
- **Cartel de la guía (U-10):** la flecha ahora dice qué hacer. Un solo cartel del HUD (`TutorialEdgeArrow`): junto a la flecha del borde o, con el lugar a la vista, encima de él (4,2 unidades de mundo arriba, por encima de la flecha que flota). Solo se ve jugando. El texto sale del paso de la guía o, después, de la prioridad del `IGuidePoint` (vender / comprar): no se agregó nada a la interfaz.
- **Control fijo (U-11):** ajuste nuevo `SettingsManager.FixedControls` (guardado `settings`, sin subir de versión: un guardado viejo queda en flotante). `FloatingJoystick` lo lee en cada cuadro; en fijo queda abajo al centro con cuatro flechas y la dirección se mide desde su centro, se toque donde se toque. Se eligió un joystick fijo y no cuatro botones sueltos: mantiene el movimiento en cualquier dirección.
- **Espera del pad (B-10):** `purchaseStartDelaySeconds` pasó de 0,7 a **1,0 s** (pedido: "pararse un poco más"). Con 1,2 s el `BalanceBot` compraba "Crecimiento 6" en el minuto 202,2 contra un límite de 202,3 (238 − 15 %) y la prueba de balance fallaba. **Dato a mirar:** el bot ya viene ~12 % adelantado respecto del `EconomyPlan` en las últimas compras (Crecimiento 6 en el minuto 210 contra 238 del plan); la tabla de `ECONOMIA_V1.md` quedó vieja y conviene recalibrar (B-05).
- **Pedidos (F-18):** el premio no cambió (venta +25 %, el grande +40 % y 1 semilla). El usuario eligió solo mostrarlo: la tarjeta del HUD lo pone en cada línea y al completar sale un aviso con lo ganado. El premio de la tarjeta se calcula al último cambio del cartel.
- **Skins con plata real:** el usuario las quiere para el lanzamiento, no ahora. Anotado en M-06; hace falta un SDK de pagos (OK previo) y en CrazyGames las compras son solo por invitación (a verificar).

### Los ayudantes pagan por tandas (F-19) · 2026-11-15
- **Qué:** `HelperManager` junta lo que rinden los ayudantes y lo entrega de una cada `GameConfig.HelperPayoutSeconds` (5 s; evento `Paid`). El ingreso total no cambia. Lo juntado y no entregado (hasta 5 s) se pierde al cerrar o al empezar una temporada.
- **Por qué:** pedido del usuario. Acreditar moneda a moneda cambiaba el saldo casi en cada cuadro, y `CoinCounterView` reinicia su conteo y su latido con cada cambio: el contador quedaba "tildado" (y arrancaba corrutinas en cada cuadro).
- **Pendiente:** la tanda no está sincronizada con el peón que descarga en el camión ni muestra un "+N" en el mundo; el aviso es el latido del contador.

### Correo de contacto público (M-04) · 2026-11-15
- **Qué:** el contacto de la política de privacidad (`Legal/index.html`) es `alternativaflay@gmail.com`, dado por el usuario para publicarse.

### Nombre del estudio: Pepe's Dev (DEC-2b) · 2026-11-04
- **Qué:** el estudio se llama "Pepe's Dev"; es el titular de la política de privacidad (M-04) y de las cuentas de Play (D-07/D-09).
- **Por qué:** lo eligió el usuario; va con el juego "Pepe's Berenjena". Chequeo de INPI y de homónimos: pendiente (no verificado por Claude).

### Tienda de prestigio: semillas doradas y 6 mejoras de 3 niveles (F-11) · 2026-11-04
- **Qué:** cada «Nueva temporada» da `GameConfig.SeedsForSeason(n)` = 1 + n/2 semillas (1, 2, 2, 3, 3...). Se gastan en 6 mejoras permanentes (`GameConfig.prestigeShop`): monedas iniciales (+300/+1.000/+3.000), crecimiento (×1,1/1,2/1,35), tope offline (+1/+2/+4 h), venta (×1,1/1,2/1,3, se multiplica con el prestigio), fertilizante de regalo (1/2/3) y XP (×1,15/1,3/1,5). Costo total 32 semillas ≈ 9 temporadas. Guardado `prestige` v2 (semillas + niveles por id; v1 migra a 0).
- **Por qué:** es el motivo para reiniciar y le da qué comprar al final. Los números son provisorios (sin datos reales): se ajustan en el asset, no en código. Un test limita venta × crecimiento al máximo a ×2 y exige que comprar todo tome de 4 a 12 temporadas.
- **Cómo:** los demás sistemas leen `PrestigeManager.GrowthFactor/XpFactor/OfflineCapBonus` (estáticos neutros sin manager); UI en `PrestigeShopView` (botón «Semillas» bajo «Nueva temporada»). No hay bot de prestigio en las pruebas de balance: la cuenta es analítica.

### Fertilizante: el precio sube ×1,8 por cada zona abierta (B-08) · 2026-11-03
- **Qué:** `FertilizerManager.Price` pasa de 1.500 fijos a `GameConfig.FertilizerPriceFor(zonas abiertas)`: 1.500 / 2.700 / 4.850 / 8.750 / 15.750 / 28.350 con 0 a 5 zonas (factor `fertilizerPriceStepPerZone` = 1,8, redondeo a 50). El cartel del pad se repinta al abrir una zona. Solo afecta la compra con monedas: el video sigue gratis. Una temporada nueva cierra las zonas y el precio vuelve a bajar.
- **Por qué:** pedido del usuario. El fertilizante termina de crecer todos los campos, así que con las 6 granjas rendía mucho más de lo que costaba. Se eligió ×1,8 entre ×1,5 (último precio ≈ 1,7 min de ingreso del final), ×1,8 (≈ 4,2 min) y ×2,2 (≈ 11,5 min).
- **Número provisorio:** el ingreso de ~6,75 mil por minuto sale de `ECONOMIA_V1.md`, y el bot de balance no modela la compra con monedas. Se ajusta con datos reales (B-05) cambiando solo el factor en `GameConfig`.

### Web como prueba ya; Android recién completo (DEC-1 y DEC-4) · 2026-11-03
- **Qué:** la web se envía a CrazyGames como Basic Launch (grupo chico, sin anuncios ni ingresos, actualizable al instante) en cuanto estén portadas, ficha y política. Android **no sale a producción** hasta tener las compras nuevas (F-11 y las que se aprueben) y el arte final (Hito 6). Lo previo a producción de Android (cuenta de Play, firma, AdMob de prueba, prueba cerrada con testers) puede avanzar antes.
- **Por qué:** el usuario temía publicar sin estar completo. En la web el Basic Launch es una prueba por diseño del portal (fuente: docs.crazygames.com, leída el 2026-10-28; el umbral para Full Launch no está publicado) y mide retención del día 1 y tiempo de sesión, que dependen de los primeros minutos, no del final. En las tiendas la primera impresión y las reseñas no se rehacen, así que ahí se espera. Reemplaza lo de DEC-4 ("Android después de 2 a 4 semanas de datos") y mantiene DEC-1 solo para la web.
- **Riesgo:** el plazo de revisión de la primera entrega en CrazyGames no está publicado; si el Basic Launch sale con mala retención, hay que revisar los primeros minutos antes de gastar tokens en contenido del final.

### Tope en monedas del progreso offline: 25.000 por hora fuera (B-07) · 2026-10-30
- **Qué:** lo que se acredita al volver (antes de Duplicar) no pasa de `GameConfig.offlineMaxCoinsPerHour` = **25.000 por cada hora acreditada**: con el tope de tiempo de 2 h son 50.000, y con el Almacén (3 h y 4 h) suben a 75.000 y 100.000. Duplicar multiplica lo ya limitado. 0 = sin límite.
- **Por qué:** el tope era solo de tiempo (2 h al 25 %) y las parcelas del final rinden mucho a "cosecha sin parar": el usuario volvió con ~150.000 monedas, casi lo que cuesta la compra más cara del juego (146.000). Un tope fijo en monedas (no por hora) habría dejado inútil al Almacén (140.000 y 146.000 monedas): por hora, el Almacén sigue sumando.
- **Número provisorio:** 25.000 sale de la cuenta (50.000 por 2 h ≈ 7 min del ingreso activo del final, ~7 mil por minuto según `ECONOMIA_V1.md`), no de una medición; se ajusta con juego real (B-05). El bot de balance no modela lo offline.

### AR-05 tanda 1: la Fase 6 se parte en cuatro piezas · 2026-10-30
- **Qué:** `Phase6SceneBuilder` (789 líneas) pasa a `ProgressionData`, `PlazaBuilder`, `ZoneBuilder` y `PadBuilder`. Los `.asset` salen byte a byte iguales (665 archivos, hash antes y después); las escenas se regeneran. Sin cambios de lógica ni de números.
- **Por qué:** el archivo mezclaba datos de balance, la plaza, las zonas y lo común de todos los pads; cada cambio de arte o de balance obligaba a leer los 789 renglones. Y pasaba el tope de 500 líneas de `ArchitectureTests`.
- **Cómo se verifica una tanda:** `BuildAll` antes y después, hash de todo lo de `Assets` menos escenas y scripts (con sus `.meta`), y las dos suites.

### Motor en el formulario de CrazyGames: HTML5, no Unity 6 (D-03) · 2026-10-29
- **Qué:** el build `Web-CrazyGames` se sube eligiendo **HTML5**. Con "Unity 6" el portal arma su propia página (`.../unity/unity2020/...`, con `Web.loader.js` y `Web.framework.js.br` por `<script>`) y **no carga nuestro `index.html` ni `crazygames-adapter.js`**: el QA no detectaba el SDK y el Log solo mostraba `gameLoaded` y `gameFinishedLoading`. Con HTML5 aparece la lista de funciones del SDK y el QA mide la carga (10 s, 8,4 MB).
- **Riesgo abierto:** para HTML5 el QA pide que el juego ande bien en **iOS y Android** (con Unity decía solo Android; la doc dice que Unity en iOS está apagado por defecto por fallas de memoria). No hay iPhone para probarlo. Si falla en iOS, opciones: marcar solo escritorio y Android, o pasar al motor Unity con el paquete oficial de CrazyGames (SDK nuevo: pide OK por el peso).
- **Sin verificar todavía:** que el QA marque como detectadas `Gameplay Start` y `Data` después de jugar.

### Plaza en cinco sectores con avenida, vallas con colisión y carteles · 2026-10-29
- **Qué:** la plaza (antes un cuadrado con filas) ahora tiene una avenida central de tierra desde la entrada y cinco sectores con valla, puerta y cartel: **Videos** (turbo y fertilizante por video) y **Atributos** (Crecimiento, Precio, Velocidad, Mochila) al oeste; **Fertilizante** (usar y comprar), **Puntos** (los dos perks) y **Almacén** al este. Cada sector deja un pasillo libre al norte y los pads al fondo, así entrar no obliga a pisar uno. Las vallas **tienen colisión** (`PlazaWalls`): solo se entra por las puertas. Todo sale de las constantes de `PlazaBuilder` (antes en `Phase6SceneBuilder`; `WestFarX`, `VideoRowZ`...); el cartel es `PlazaSignLabel` con claves `plaza.*`. El recinto se achicó de z -28,8 a -27.
- **Por qué:** pedido del usuario (secciones separadas con sus rutas, no un cuadrado con todo junto). Costo de balance: los caminos más largos subieron el hueco máximo del bot de 24,9 a 25,1 min (el tope es 25), así que la Quinta del Nordeste bajó de 85.000 a 83.000. `BalanceBot` camina en línea recta, sin pasar por puertas, así que el recorrido real es algo más largo que el simulado. Las posiciones están duplicadas en `BalanceBot` y en `OfflineIntegrationTests`.

### Web: inglés por defecto, sin anuncios en el Basic Launch y sin cubos de referencia (D-03, D-04) · 2026-10-29
- **Qué:** `Loc.AutoIsEnglishOnly` (lo activa el `Bootstrapper` en WebGL): "Automático" es inglés sin mirar el idioma del sistema ni el del portal; botón de idioma en el menú (`LanguageSwitchButton`, rótulo con el otro idioma) además del de Ajustes. `AdPolicy`: en la web los pads de video (`AdGatedObject`) y el "Duplicar" del regreso se apagan salvo build con `FARMIDLE_WEB_ADS=on` (Full Launch). Se sacaron los cubos rojos de referencia del mundo (`Phase1SceneBuilder`).
- **Por qué:** CrazyGames exige inglés por defecto (la doc además recomienda usar el `locale` del SDK: elegimos inglés siempre a pedido del usuario, costo: un jugador en español ve inglés hasta tocar el botón). En Basic Launch no hay anuncios y se rechazan los botones de video que no hacen nada. Los cubos eran ayudas de las primeras fases.

### Build web sin respaldo de descompresión (D-03) · 2026-10-29
- **Qué:** `ReleaseBuilder.ApplyWebSettings` deja `decompressionFallback` apagado por defecto (archivos `*.br`); `FARMIDLE_WEB_FALLBACK=on` lo reactiva.
- **Por qué:** el formulario de subida de CrazyGames rechazó el build con `*.unityweb` ("Found .unityweb files... Decompression fallback"). Costo: un servidor estático simple ya no sirve el build solo; para probar en local hay que mandar `Content-Encoding: br` o construir con la variable.

### Título visible: "Pepe's Berenjena" (singular) (DEC-2) · 2026-10-29
- **Qué:** `menu.title` y los créditos del CSV, y `PlayerSettings.productName` solo en el build web (`ReleaseBuilder.ApplyWebSettings`, da el `<title>` de la pestaña). Android conserva "FarmIdle" hasta probar que el apóstrofo no rompe la etiqueta de la app. El título del menú se parte en dos líneas con autoajuste (60 a 150) porque no entra en una.
- **Por qué:** el formulario de CrazyGames exige que el nombre sea igual al título dentro del juego. El usuario escribió el nombre en singular (antes "Berenjenas"); reemplaza a la entrada de abajo. Sin verificar a ojo cómo queda el título en el menú.
- **Cierre de DEC-2 (2026-11-03):** nombre final **"Pepe's Berenjena"** (singular, el que ya está en el juego). Según el usuario (Claude no lo verificó): no hay otro juego con ese título en Play ni en CrazyGames, no hay registro en el INPI y el dominio está libre pero no le interesa por ahora. **Nombre del estudio: pendiente** (el usuario dijo "después"); hace falta antes de M-04 (titular de la política) y de D-07/D-09 (cuenta y ficha de Play).

### Pad fijo de Turbo, en todas las plataformas (D-14) · 2026-10-29
- **Qué:** `TurboPad_Video` en la fila del fertilizante de la plaza, que pasó a 4 columnas (valla de 7,4 a 8,6). El símbolo flotante sigue en Android y comparte el enfriamiento de 90 s con el pad.
- **Por qué:** en la web el símbolo está apagado (entrada siguiente) y sin pad no había forma de pedir el Turbo por video. Una sola escena para todas las plataformas.

### Símbolo flotante de Turbo apagado en la web (D-04) · 2026-10-28
- **Qué:** `OfferManager.SymbolsAllowedOn` da `false` en WebGL.
- **Por qué:** la regla de rewarded de CrazyGames no admite el botón de pedir el video en una pantalla de juego activo. Qué cuenta como "juego activo" no está definido: se confirma con la revisión del portal.

### Tecla Esc deshabilitada (D-04) · 2026-10-28
- **Qué:** Esc ya no abre ni cierra Ajustes (se sacó el `Update` de `SettingsPanelView`).
- **Por qué:** la guía de CrazyGames recomienda no usar Esc. La pista del menú ahora dice solo "Mover: WASD o flechas / Empezar: Espacio".

### Guardado en la web: espejo en localStorage y en el módulo Data del SDK (D-03) · 2026-10-28
- **Qué:** las funciones `FI_Local*` de la jslib usan primero el módulo Data del SDK de CrazyGames y caen a `localStorage`. Sin cambios de C#.
- **Por qué:** el portal guarda la partida de un jugador logueado (la nube de un jugador real no se verificó todavía). El límite del módulo es 1 MB y la partida nueva pesa ~1,3 KB.

### SDK de CrazyGames por `<script>`, sin paquete de Unity (D-03) · 2026-10-28
- **Qué:** SDK JS v3 cargado en el `<head>` por el adaptador `crazygames-adapter.js`; la carpeta que se sube es `Builds/Release/Web-CrazyGames`.
- **Por qué:** no suma peso al build ni pide el OK de un plugin nuevo.

### Nombre del juego: "Pepe's Berenjenas" (DEC-2) · 2026-10-28
- **Qué:** elegido por el usuario; reemplazó a "Jhon Papa's" y "Juan Papa's".
- **Por qué:** esos se parecían a "Papa John's", una cadena conocida, y CrazyGames pide nombres originales. Faltan estudio, disponibilidad (CrazyGames, Play, dominio) y búsqueda en el INPI. Dentro del juego sigue "Farm Idle" hasta que sea definitivo.

### Playtest externo descartado (Q-03) · 2026-10-28
- **Qué:** no hubo prueba con 3 a 5 personas; los hallazgos futuros entran como filas nuevas.
- **Por qué:** pedido del usuario ("no importa, sigamos"); la prueba con gente puede hacerse ya en el portal.

### Fertilizante no farmeable (B-06) · 2026-10-21
- **Qué:** compra con monedas a 1500, tope de 1 en stock y enfriamiento de 180 s; el video llena hasta 3. Todo en `GameConfig`.
- **Por qué:** el playtest Q-02 mostró que comprar por 250 y cosechar 800 al instante en bucle rompía el juego.

### Rewarded siempre opcional, con piso de ~3 minutos entre anuncios (B-03) · 2026-10-26
- **Qué:** ningún anuncio se dispara sin acción del jugador; `adMinIntervalSeconds` = 180 s. Detalle en `REWARDED_REGLAS.md`.
- **Por qué:** es el mismo piso de ~3 min que usa el SDK de CrazyGames; evita sorprender al jugador y problemas con el portal.

### Localización con tabla propia (U-03) · 2026-10-19
- **Qué:** `Resources/Localization.csv` + `Loc`, no el paquete Unity Localization.
- **Por qué:** más liviano para el peso del build (web y APK).

### Escenas generadas por builders (desde la Fase 2)
- **Qué:** Bootstrap y MainLevel salen de `Phase2SceneBuilder.BuildAll`; no se editan a mano.
- **Por qué:** regla del proyecto (`CLAUDE.md`); el motivo de fondo no quedó anotado en su momento. AR-05 reordena los builders por responsabilidad.

### Decoraciones con UN pad en orden (F-17) · 2026-11-04
- **Qué:** un solo pad "Decorar la granja" vende siempre la siguiente de 8 decoraciones (se guarda solo cuántas hay). Va en el sector Almacén, que pasó a tener dos columnas (almacén en x 3,1 y decoraciones en 6,7). Se abre con todas las zonas compradas y sobrevive al prestigio.
- **Por qué:** 8 pads con forma propia (regla `PadShapeTests`) no entraban en la plaza y recargaban el arte; con uno solo el guardado es un entero y se suma una sola forma. El plan aprobado hablaba de pads nuevos: se simplificó.

### Ayudantes fuera del bot y plaza más ancha (F-17 tanda 2) · 2026-11-04
- **Qué:** los ayudantes son un sistema aparte (`HelperManager`), no una mejora de `ProgressionData`, y la plaza se ensanchó 3,3 a cada lado (`PlazaHalfWidth` 8,6 a 11,9) para una tercera columna en el sector Almacén (almacén x 3,1, decoración 6,7, ayudantes 10,3). El oeste queda con espacio libre.
- **Por qué:** como mejora entraría al plan de compras del bot y movería toda la curva de 4 h 20 min y sus pruebas; aparte es una compra de final de juego sin riesgo para el balance. No cabía otro pad en la plaza sin ensancharla.

### Skins con color por bloque de propiedades y un pad que compra o cambia (F-17 tanda 3) · 2026-11-04
- **Qué:** las skins pintan al jugador con un `MaterialPropertyBlock` (`PlayerSkinView`), sin materiales nuevos. Un solo pad en una tercera columna del sector Atributos (oeste, x -10,3) compra la siguiente skin si alcanzan las monedas o, si no, rota entre las que tiene.
- **Por qué:** seis materiales rompían la regla de pocos materiales (`PerformanceBudgetTests`, tope 6 en el mundo); el bloque de propiedades afecta a un solo renderer. Un pad que sirve para las dos cosas evita sumar otro a la plaza; el costo es que parado sin monedas cambia el color (inofensivo).

## J-04 · Cosecha rara sin planta dorada (2026-11-05)
**Que**: el aviso es un texto dorado y un estallido doble; la planta no cambia de color. **Por que**: un color por planta rompe el material unico de paleta (A-05). **Premio**: 3x (no 5x) para no subir tanto el ingreso.

## F-18 · Pedidos del pueblo: se entregan a mano, no con la venta (2026-11-05)
**Qué**: el jugador se para en el cartel y entrega los cultivos de la mochila. **Por qué**: así hay que elegir entre vender y entregar, y se diferencia de las misiones diarias (que cuentan lo que ya se hace). **Tope de semillas**: 2 por temporada desde pedidos grandes, para no duplicar la tienda de prestigio.

## V-02 · Entorno: bosque y prado generados, sin assets nuevos (2026-11-13)
**Qué**: `SceneryBuilder` arma con `PaletteMeshBuilder` un bosque alrededor del área jugable (4 mallas, una por lado), un prado de pasto, flores y piedritas (1 malla) y 4 paredes invisibles en x ±22,5 / z -30,5 a 26,5. **Por qué**: mejora visual sin pack nuevo ni licencia nueva, con el material de paleta único: 5 draw calls como máximo (más la sombra del bosque), sin scripts ni costo por cuadro. Suma 6 colores a la paleta. **Paredes**: antes el jugador podía caminar hasta el borde del suelo; ahora el bosque es el límite.

## F-18 · Tanda 2: tres pads de entrega en vez de un panel (2026-11-13)
**Qué**: el cartel de pedidos es un cartel de madera con tres pads (`OrderPad`, uno por lugar; el tercero es el pedido grande) al oeste de la avenida, entre el campo y la plaza (no adentro: la plaza está llena). El HUD muestra una tarjeta con los pedidos activos (`OrdersHudView`), sin botones. **Por qué**: mismo gesto que el resto del juego (pararse en un pad), sin pantalla nueva que tape el juego. La espera del lugar vacío se muestra de a 5 s para no reescribir el cartel cada segundo.

## J-05 a J-07 y U-09 · Jugador animado, cámara, rebote del HUD y flecha de "conviene ir" (2026-11-13)
**Qué**: (1) `PlayerAnimator` anima al granjero por matemática (rebote, inclinación, ladeo, pasos y manos; sin Animator) y el builder le suma sombrero de paja, manos y pies con primitivas (1 material nuevo, `M_PlayerHat`; manos y pies usan el de la nariz y siguen a la skin). (2) `CameraJuice` mueve la **distancia** del Position Composer (zona nueva: se aleja 1,4 s; nivel: golpecito; corriendo: +1,2), y el campo de visión queda solo para el Turbo, así no se pisan. (3) Todos los botones llevan `ButtonPressFeedback` y las tarjetas modales `PopInOnEnable` (`EditorUi.CreateButton` / `CreateCard`). (4) La flecha del borde (`TutorialEdgeArrow`) sigue apuntando, terminada la guía, al pad de venta con la mochila llena o al pad de compra que ya se puede pagar entero (`IGuidePoint` + `GuidePoints`, en Core), con 3 s de espera y solo si el lugar está fuera de pantalla. **Por qué**: pedido del usuario (más vida visual sin pack de arte ni romper el presupuesto) y que el jugador no quede perdido en el juego medio. `GuidePoints` es una lista estática y no un servicio porque no tiene estado que guardar ni orden de arranque; las decoraciones, skins y ayudantes no se anotan (son sumideros opcionales, la flecha sería ruido). Quedó afuera el polvo en los pies (necesita partículas en la capa Player).

## J-08 · Jugo del circuito cosechar-llenar-vender y sonidos de cosecha propios (2026-11-13)
**Qué**: (1) Combo de cosecha: `AudioManager` sube el tono por una escala pentatónica (`HarvestScale`, 8 notas, ventana de 0,9 s) y `HarvestFeedback` saca el `+1` grande desde la décima seguida. (2) Mochila llena: sonido propio (`SoundCue.BackpackFull`), rebote de la pila entera (`BackpackStackView`, escala del ancla) y el cartel dice "¡Llena!" 1,2 s antes de volver al MAX (`BackpackFullIndicator`). (3) Venta grande (≥ 20 unidades sin cortar, `JuiceRules`): el `+N` total remata en grande (`SellFeedback`) y suena la bocina (`SoundCue.TruckHorn`). (4) Los sonidos de cosecha pasan de los pluck/drop de Kenney a una marimba suave generada (`Tools/sfx_gen.py`), a pedido del usuario ("más agradables"). **Por qué**: cosechar es la mitad del tiempo de juego y sonaba siempre igual; llenar la mochila se comunicaba como error. **Decisiones**: la escala es pentatónica y las tres variantes tienen la misma nota porque subir de a pasos iguales de frecuencia (como la venta) con variantes de tono distinto desafina. La bocina suena cuando TERMINA la venta grande, no cuando el camión se va: el audio vive en Managers y no puede ver `SellTruck` (Environment); lo cuenta él mismo con `StreakTracker` sobre `ProductSold`. Los `SoundCue` nuevos van al final del enum (el banco guarda el índice) y el banco se rehace con `Phase9SceneBuilder.RebuildAudio` (`BuildAll` no pisa un banco existente). Sin premio, sin tocar balance ni guardado; quedó afuera el golpecito de cámara de IM-01.

## F-19 · Ayudantes visibles: un peón por nivel, adorno puro (2026-11-13)
**Qué**: `HelperCrew` (Environment) prende un peón por cada nivel de `HelperManager` escuchando `Changed` (compra, carga de partida y temporada nueva usan el mismo camino) y `HelperWalker` lo hace dar vueltas por un circuito fijo: carga una pila al borde del campo inicial y la deja a mitad de camino. Los arma `HelperCrewBuilder` (5 mallas de paleta: 3 cuerpos, pie y pila), apagados en la escena. **Por qué**: era la compra más cara y la única que no se veía (IDEAS D5). **Decisiones**: (1) No cosechan ni venden: el ingreso sigue saliendo de la fórmula, así el bot de balance y la economía no cambian. (2) Sin colliders y por el césped libre: no pisan parcelas ni pads ni frenan al jugador; una prueba recorre cada circuito con `Physics.OverlapSphere` y falla si algo nuevo del mapa queda en el camino. (3) El segundo peón descarga en el **puesto de verduras** y no en el camión (el roadmap decía "camión"): tres peones del lado este se cruzaban, y así hay movimiento a los dos lados del pad de venta. (4) El tercer nivel se llama "Cosechadora" pero se ve como otro peón (overol verde): una máquina era otra malla y otra animación. (5) Tiempo de juego (se frenan con la pausa), a diferencia del camión. Cuando el camión se va, los peones siguen descargando en su lugar: se aceptó por ser adorno. Costo: hasta 4 renderers por peón (12 con los tres), todos `M_Palette`; solo el cuerpo da sombra.

## Q-06 · Calor en iPhone (WebGL): resolución y FPS limitados (2026-11-21)
**Qué**: (1) `index.html` pasa `devicePixelRatio` a Unity con tope 2 (antes usaba el nativo: un iPhone con DPR 3 renderizaba ~1170x2532 px) y, en pantallas táctiles, limita el juego a 30 FPS salteando cuadros de `requestAnimationFrame`; en PC sigue a 60. Se prueba sin recompilar con `?dpr=1.5&fps=45` en la URL. (2) `Mobile_RPAsset`: HDR apagado (no hay postproceso en la cámara; el HDR obligaba a un buffer intermedio de 16 bits). **Por qué**: tres personas con iPhone jugaron mucho rato y el teléfono se calentó; la causa más probable es el relleno de píxeles (GPU) a 60 FPS, no el código (sin asignaciones por cuadro, un material). **Pendiente de medir**: no se midió en un iPhone; si sigue caliente, bajar `fps` o `dpr` por defecto, achicar sombras (`m_ShadowDistance` 50) o `m_RenderScale` 0,8 (compartido con Android, ojo).

## F-27 · Sombreros y diseños en las skins; perks Regateo y Mano verde en una segunda fila (2026-11-24)
**Qué**: (1) Una skin ya no es solo un color: `SkinData` suma sombrero (`SkinHat`), diseño (`SkinPattern`) y dos colores (sombrero y detalle). Las piezas son grupos apagados bajo el cuerpo del jugador (`Hat_*`, `Pat_*`) que `PlayerSkinView` prende y pinta con `MaterialPropertyBlock` al cambiar de skin: sin `Instantiate`, sin materiales nuevos, nada por cuadro. (2) Los perks nuevos NO usan un panel de elección: se eligió una segunda fila de pads en el sector Puntos (el sector crece 3,8 al sur; `PlazaSouthZ` -27 a -30,8, `EastDividerZ` -22 a -25,8, `StoreRowZ` -25 a -28,8; el mundo (`SceneryBuilder.SouthZ`) pasa de -30,5 a -34,5). **Por qué**: mantiene la regla "las compras viven en los pads" y no agrega UI; cuesta un poco de bosque al sur. Regateo y Mano verde son un multiplicador APARTE (+1 % por elección, 10 elecciones, +10 % al máximo): no entra en los topes de la tienda de prestigio (`PrestigeShopTests`) ni en el de las mejoras. Suerte ya existía (F-24, +0,5 puntos): no se tocó. **Pendiente**: valores PROVISORIOS (B-05); no se verificó a ojo el aspecto de los sombreros en pantalla.

## F-27b · Espera de 1,6 s en los pads de perk y pedidos plegables (2026-11-24)
**Qué**: `PerkPad.startDelaySeconds` 0,35 a 1,6 s con el pad creciendo mientras carga (`chargeScale`); la segunda fila de perks queda a 1,2 de la primera y para llegar hay que cruzar los pads de adelante, así que la espera evita gastar puntos de casualidad (no se agregó un pasillo ni otra puerta). `OrdersHudView` plegable por defecto. **Por qué**: pedido del usuario tras probar el preview de CrazyGames. **Pendiente**: si 1,6 s se siente largo o corto en el celular, es un solo valor.

## V-05 · La web arranca sola, sin "Tap to Play" (2026-11-24)
**Qué**: `TapToPlayOverlay.AutoStart` (true en WebGL, false en editor y Android): al llegar a `Ready` el juego pasa solo a `Playing` un cuadro después, el overlay no se muestra en `Ready` y no pide el toque. Como el navegador no deja sonar audio sin un gesto, al primer toque o tecla `AudioManager.RestartMusicAfterGesture()` reinicia la música.
**Por qué**: el portal mide la carga hasta el primer `gameplayStart`, y el toque lo atrasaba lo que tardara el jugador (el usuario midió hasta 40 s sin tocar).
**Riesgo / a verificar en el build web**: si la música entra callada hasta el primer gesto (esperado) o a tiempo; si el portal acepta empezar sin clic. Para volver al toque, `AutoStart` en false.

## V-08 · Onda dorada y chispas de venta (2026-11-24)
**Qué**: `RingFeedback` (nuevo) abre un anillo dorado en el suelo que crece y se aplana en 0,55 s: compra de pad (radio 2,2), decoración nueva (3,4) y cosecha rara (1,4). `SellFeedback.ProductArrived` (evento estático) hace que `BurstFeedback` suelte 3 trocitos dorados por cada producto que llega al pad. El anillo es un prefab de cajitas con el material de paleta (`RingBuilder`), sacado del pool.
**Por qué**: pedido de mejoras visuales/VFX; el proyecto ya tenía trocitos al cosechar/comprar (J-02) pero la venta y las compras no tenían un remate visible en el suelo.
**Descartado**: `ParticleSystem` real (material y draw calls extra, se discute antes por A-05); anillo con fundido de alfa (el material de paleta es opaco: se aplana en su lugar). Subida de nivel quedó afuera: `LevelChanged` no trae posición.
**A verificar en un dispositivo**: que los 3 trocitos por producto no saturen al vender la mochila entera (comparten los 32 lugares de `BurstFeedback.prewarm`).

## V-09 · Ambiente vivo: nubes que solo dan sombra, pasto que se mece, bichos (2026-11-24)
Pedido del usuario. La cámara (55°, a ~13 de altura) nunca ve el cielo, así que las nubes **no se dibujan**: son 7 mallas a 18 de altura con `ShadowCastingMode.ShadowsOnly` que `CloudDrift` pasea hacia +X (pose por `Time.time`, sin estado); la sombra cae desplazada según la dirección del sol y cruza el césped. Cuestan solo en la pasada de sombras, con el material de paleta único. Se descartó una sombra falsa con material transparente (un material más) y mecer los chunks del prado/bosque (están fundidos en una malla: se inclinaría todo el chunk). En su lugar, 22 piezas sueltas (8 arbustos y 14 matas altas, `AmbientLifeBuilder`) en el césped libre (`SceneryBuilder.IsBusy`) con `DecorationMotion` `Sway`, 4 mariposas y 2 pájaros (`Orbit`; el pájaro aletea achicando el alto). `DecorationMotion` ya no anima lo que no se ve. **A verificar en un dispositivo**: que la sombra de las nubes no distraiga (es la sombra del sol, con su fuerza global 0,7) y el costo en el A70; si molesta, bajar `CloudCount` o sacar las nubes del builder.

## F-28 · La bandera pasa a ser un pozo y retoque de decoraciones (2026-11-30)
**Qué**: `deco_flag` se reemplaza por `deco_well` (pozo con techito y balde que se hamaca), en el mismo lugar de la lista, con el mismo precio y encanto. Se rehicieron las mallas del farol (brazo y farol colgante), espantapájaros (cara, sombrero, paja y cuervo), banco (listones, apoyabrazos y maceta; yaw 90 → 20), parterre (cantero de madera; las flores son una pieza aparte que se mece), estanque (contorno irregular, piedras, juncos) y fardo (rollo con espiral y fardos atados). El molino no cambia.
**Por qué**: pedido del usuario; la bandera verde con rombo dorado se leía como una bandera de país.
**Guardado**: se guarda cuántas decoraciones hay, no cuáles, así que quien tenía la bandera tiene el pozo. El asset se renombró conservando el GUID. El evento `decoracion_comprada` ahora manda `deco_well`.
**Pájaros**: volaban para atrás porque `part_bird` mira a -z (para posar en el banco) y `Orbiter` avanza hacia +z; ahora la malla se gira 180° solo al orbitar.
**Sin cambios**: el dibujo del pad de decoraciones sigue siendo un mástil con banderola roja.
**A verificar**: verlo en el juego y en un dispositivo.

## V-12 · Fuente Fredoka, cartel de la entrada y barras (2026-11-30)

**Qué**: Fredoka SemiBold (Google Fonts, OFL 1.1) es la fuente por defecto de TextMeshPro; Liberation Sans queda como respaldo. El cartel del cultivo del día se inclina 35° y los faroles de la entrada pasan a las puntas del travesaño (se sacaron las tornapuntas). Las piezas redondeadas de menos de 80 de alto achican las dos esquinas parejas.
**Por qué**: pedido del usuario tras ver los renders: la fuente por defecto daba aire de prototipo, los faroles tapaban el texto y las barras terminaban en punta.
**Fuente**: atlas SDF estático generado una sola vez por `FontBuilder`. Si se suman caracteres nuevos a `Localization.csv`, borrar `Fredoka SDF.asset` y su material con borde y correr `BuildAll` (`FontTests` avisa). Negrita simulada suavizada (0,4) porque la fuente ya es gruesa.
**A verificar**: verlo en el juego y en un dispositivo; peso real en un build (estimado: ~0,35 MB comprimidos).

## V-13 · Campos cerrados, candado y fin de las sombras de nubes (2026-11-30)

**Qué**: el terreno cerrado pasa de losa gris con tierra lisa a un baldío (manchones de tierra, yuyos, matas, piedras, tocones y troncos) en 3 variantes con semilla fija; candado nuevo (arco redondo, ojo de cerradura, inclinado a la cámara) en el terreno y en el pad. Se eliminaron las 7 nubes que solo proyectaban sombra y `CloudDrift`.
**Por qué**: pedido del usuario. El candado se leía como un maletín. Las sombras de nubes parecían manchas: en celular las sombras suaves están apagadas por rendimiento. Elegido por el usuario entre sacarlas, hacerlas difusas con una textura proyectada (una lectura más por píxel) o dejarlas.
**Rendimiento**: mismo material y un renderer por terreno cerrado; la malla de cada uno tiene más triángulos (no medido en dispositivo) y la pasada de sombras ya no dibuja las nubes.
**A verificar**: verlo en el juego y en un dispositivo.

## V-14 · Casa, galpón y silo (2026-11-30)

**Qué**: primeras construcciones del juego, armadas por código con la paleta única (sin assets nuevos): casa en (-13,6; -1,2) y galpón en (13,6; -2) con silo y fardos. Nuevo `PaletteMeshBuilder.AddPrism` para techos y frentes.
**Por qué**: pedido del usuario; no había ningún edificio. Van en el terreno libre entre los costados y la plaza, sin mover nada de lo existente.
**Colisión**: la caja de cada edificio se estira 1,3 hacia el norte, la franja donde la cámara no vería al jugador.
**Rendimiento**: 2 mallas más (y sus 2 en la pasada de sombras). El prado y las matas que se mecen cambian de lugar porque su terreno libre cambió. No medido en dispositivo.
**A verificar**: verlo en el juego en vertical y en pantalla ancha, y en un dispositivo. Si llega el pack de arte (A-06) se podrían reemplazar.

## V-15 · Carteles, botones, guía y matas (2026-11-30)

**Qué**: las frases largas de los pads van en dos líneas con `<br>` en `Localization.csv`; los botones oscuros del HUD tienen margen interno; el cartel de la guía no sube de 400 unidades bajo el borde superior; las matas que se mecen no se ponen a menos de ~7,5 del centro entre el puesto y el campo inicial.
**Por qué**: con Fredoka (más ancha) y el cambio de terreno libre de V-14 se veían carteles encimados, texto pegado al borde, la guía sobre la barra de nivel y una mata sobre el campo.
**Prueba**: `WorldLabelTests` falla si dos carteles de pads de una misma fila se pisan en ES o EN, en una partida nueva. No cubre estados avanzados (montos más largos, niveles altos).
**A verificar**: en un dispositivo.

## V-16 · Cultivos y skins pulidos (2026-12-01)
**Qué**: los cultivos sin arte de Kenney y el atado de trigo se arman con `CropShapes` (misma forma en la planta y en el producto); el jugador tiene cara de paleta y los sombreros son mallas de paleta blancas/grises que la skin tiñe con el `MaterialPropertyBlock` de siempre.
**Por qué**: las formas provisorias (esferas de 20 caras y cajas) no se reconocían de cerca y el muñeco sin cara se veía como una cápsula. Pintar los gajos del elipsoide da rayas, granos y surcos sin sumar piezas ni materiales.
**Prueba**: las pruebas de material único (`GameDataTests`, `PerformanceBudgetTests`) y de grupos de sombreros (`SkinTests`) siguen valiendo. No hay prueba de forma: se revisó a ojo con renders desde Unity.
**A verificar**: cómo se lee la cara desde la cámara del juego en un celular chico.

## V-17 · Pads, camión e íconos del HUD (2026-12-01)
**Qué**: base de pads con postes redondos y aro liso, camión redondeado con vidrios, íconos de pads con las formas nuevas; en el HUD, íconos dibujados por código en los botones y un globito con la cantidad para reclamar.
**Por qué**: el usuario pidió pulir esa zona y la UI; para la UI eligió "íconos y jerarquía" (mantener el estilo oscuro redondeado) en vez de un restyle completo o solo flujos. El globito separa el aviso del texto y se lee de un vistazo.
**Prueba**: suites existentes (material único, textos localizados, guía que evita los botones). No hay prueba de forma ni del globito prendido: la vista previa se renderiza sin estado de juego.
**A verificar**: el globito con misiones/logros reales y los íconos en un celular chico.

## V-18 · Parcelas, flecha de la guía y techo del camión (2026-12-01)
**Qué**: la tierra de las parcelas con surcos y marco con postes, la flecha de la guía redonda y el techo del camión del color de la cabina.
**Por qué**: en la cámara de juego las parcelas eran cajas lisas (lo más visto de la pantalla), la flecha se veía hexagonal y el techo crema del camión parecía un plato blanco desde arriba.
**Prueba**: suites existentes (material único, presupuesto de la escena). Sin prueba de forma; revisado con renders.

## Medio del juego: Crecimiento y Precio con 9 niveles (2026-12-02, auditoría hallazgo 1)
**Qué**: Crecimiento y Precio pasan de 6 a 9 niveles; los niveles 1 a 3 no cambian y del 4 al 9 suben de a un sexto (×2,17 / 2,33 / 2,5 / 2,67 / 2,83 / 3, mismo tope ×3). El plan (`EconomyPlan`) pasa a 31 compras y los costos de las compras 15 a 31 se recalibraron con `EconomyCalibration` (suavizados a mano para que sean estrictamente crecientes y bajados al final hasta dejar los huecos en ≤ 12,3 min). Las zonas del norte y el Almacén bajaron (13k / 25k / 53k y 93k / 95k) porque ahora se compran antes, con menos ingreso.
**Por qué**: la auditoría mostró 12 compras entre el min 64 y el 252 con huecos de 13 a 20 min, la zona de abandono más probable en un hipercasual. De las tres propuestas, el usuario eligió los niveles intermedios porque solo cambian datos (sin arte ni UI nueva: el pad ya muestra "nivel/máx") y mantienen el tope ×3 que exige la prueba de datos. El total del juego queda igual (~250 min) y el hueco más largo después de la hora 1 pasa de 20 a 12,3 min.
**Partidas guardadas**: conservan el número de nivel (un jugador con Precio 4 queda en ×2,17 en vez de ×2,33). No se migra: el juego no está publicado.
**Prueba**: `BalanceSimulationTests` (plan con tolerancia de 15 % o 1,5 min, sin muros de más de 25 min) y re-corrida de `GameAudit`.
**A verificar**: el factor ×2,5 del jugador real (Q-01/Q-03/N-04); si cambia, recalibrar.

## XP después de llenar los perks: un fertilizante por paso (2026-12-02, auditoría hallazgo 2)
**Qué**: pasado el nivel 20, cada `LevelCurve.BonusPointXp` (12.025 de XP, lo que cuesta el último nivel) daba un punto de perk extra hasta llenar los 50 casilleros (19 + 31). Desde ahí la XP no daba nada. Ahora cada paso más da **1 fertilizante** (`FertilizerManager.Grant`, respeta `FertilizerMaxStock`); si el stock está lleno, las monedas que vale (`FertilizerManager.Price` = `GameConfig.FertilizerPriceFor(zonas abiertas)`). `ProgressionManager.XpRewardsEarned` se deduce de la XP (`LevelCurve.RewardsPast`), no se guarda, y restaurar una partida no entrega nada (igual que los puntos extra). Evento `XpRewardEarned(fertilizantes, monedas)`; `LevelBarView` muestra el cartel en el lugar del de "¡Punto extra!" y la barra sigue mostrando el avance a la próxima recompensa (`GetBonusProgress` ya no vuelve 0 con los perks llenos).
**Por qué**: `GameAudit` midió perks llenos a las 7,4 h (tienda casual, temporada 2) y 7,7 h (voraz, temporada 3) de ~19 h de contenido con prestigio. Se eligió una recompensa chica en lugar de subir `maxLevel` para no tocar la curva calibrada ni los 19 puntos por nivel (`TheMaxLevel_IsACap_AndGivesNineteenPointsInTotal`). Fertilizante porque ya existe, tiene tope y precio que escala, y no necesita arte ni UI nueva.
**Prueba**: `LevelAndPerkTests.LevelCurve_RewardsPast_*` y `RealData_TheFirstRewardComesRightAfterTheExtraPointsThatFillThePerks` (EditMode); `LevelProgressionTests.WithThePerksFull_EveryStepOfXp_GivesAFertilizer_OrItsPriceInCoinsWhenTheStockIsFull` (PlayMode).
**Fuera**: el `BalanceBot` no simula la recompensa (una cada ~12k de XP es poco frente al fertilizante del video cada 150 s).

## Prestigio más rendidor y tienda de semillas con 5 niveles (2026-12-02, auditoría hallazgos 3 y 4)
**Qué**: `prestigeStep` 0,25 → **0,40** (×1,4 / 1,8 / 2,2… por temporada) y Campo del Alba 150.000 → **75.000**. En la tienda de semillas, Buen precio y Cultivos veloces pasan de 3 a 5 niveles: Precio 4 y 5 por 5 y 6 semillas (×1,4 / ×1,5), Crecimiento 4 y 5 por 4 y 5 (×1,5 / ×1,65); el resto igual (52 semillas en total, antes 32).
**Dónde**: el paso es `ProgressionData.PrestigeStep` y la tienda `PrestigeShopItem.Defaults()`; `ProgressionData.ApplyBalance` (Fase 7 > Aplicar balance) los copia al asset `GameConfig`, igual que `levelBaseXp`. El valor por defecto del campo `prestigeStep` en el código queda en 0,25 porque los bancos de prueba con un `GameConfig` armado a mano dependen de él.
**Por qué**: con las granjas en el bot, la T2 duraba 200 / 216 min (−20 / −14 %) y la tienda se completaba en la 8.ª con 13 semillas sin uso a la 10.ª. Ahora (`GameAudit`, voraz / casual): T2 158 / 171 (−37 / −32 %), tienda completa en la 11.ª, T12 39 min. Llegar a ~2 h en la T2 no se puede con estas perillas (piso ~155 min con paso 0,5); queda para cuando Q-01/Q-03 verifiquen el factor ×2,5.
**Techo de potencia ×2 → ×2,5**: `PrestigeShopTests` vigilaba que venta × crecimiento de la tienda al máximo no pasara de ×2; con 5 niveles da 1,5 × 1,65 = 2,475. Se subió el techo a ×2,5 porque ese máximo llega recién en la T10-T11 (~18 h de juego) y su efecto es acortar las temporadas finales (T12 39 min), que es lo buscado para un sumidero tardío; el test sigue impidiendo que la tienda crezca sin techo. El mismo test acepta 4 a 14 temporadas para comprarlo todo (13 solo con las semillas de cerrar temporadas).
**Partidas guardadas**: los niveles de tienda guardados siguen valiendo (la tabla solo agrega niveles al final). El multiplicador de prestigio se recalcula con el paso nuevo al cargar.
**Alternativa descartada por ahora**: el mismo sumidero con cosméticos pagados con semillas (no acorta las temporadas tardías).
**A verificar**: el factor ×2,5 del jugador real (Q-01/Q-03/N-04).

## Offline que crece con las zonas y decoraciones con 3 zonas (2026-12-02, auditoría hallazgos 5 y 1a)
**Qué**: el tope de monedas por hora fuera pasa de fijo (15.000) a 15.000 × 1,32 por zona de la temporada 0 comprada, redondeado a 500 (`offlineCapStepPerZone`, `GameConfig.OfflineMaxCoinsPerHourFor`, como el fertilizante de B-08): 60.000 con las 5. Las decoraciones se desbloquean con `decorationsMinZones` = 3 zonas compradas en vez de todas.
**Por qué**: con el tope fijo, volver al final pagaba el 3 % del ingreso activo (492.000/h); ahora el 12 %, un gancho de retención. En B-11 el usuario había bajado el offline (eficiencia 25 → 15 %, tope 25k → 15k); ahora aceptó que vuelva a subir **solo en el final del juego**: el principio no cambia (sin zonas sigue en 15.000, eficiencia y horas iguales). Las decoraciones con 3 zonas cortan el medio del juego chato (se abren ~100 min antes).
**Granjas de temporada**: no suben el tope (contarlas daría 158k/h con 8 zonas, el 32 % del activo); el offline sí suma lo que producen, pero dentro del tope.
**Dónde**: las constantes `ProgressionData.OfflineCapStepPerZone` y `DecorationsMinZones`, copiadas al asset por `ProgressionData.ApplyBalance`.
**Al final limita el tope**: con 15 % de eficiencia la producción ideal daría ~182.000/h.
**Prueba**: `OfflineTests.TheCapPerHour_GrowsWithTheZones_AndIsRounded`, `TheManager_UsesTheCapOfTheBaseZonesBought_AndSeasonFarmsDoNotRaiseIt`, `DecorationTests.TheDecorations_UnlockWithThreeZonesBought_NotWithAllOfThem` y `ThePad_SaysHowManyFarmsAreMissing_WhenLocked`; `GameAudit` imprime el tope por zonas.
**A verificar**: el factor ×2,5 del jugador real (Q-01/Q-03/N-04).
