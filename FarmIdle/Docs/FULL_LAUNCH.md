# Camino al Full Launch de CrazyGames

Armado el 2026-11-30 con la doc oficial leída ese día (<https://docs.crazygames.com/>). Todo dato de mercado queda **a verificar** contra la página vigente antes de decidir. Detalle de cada requisito y su estado: `CRAZYGAMES_REQUISITOS.md` §11. Envío del Basic: `FICHA_CRAZYGAMES.md`.

## Qué build es cada cosa

| Carpeta (`FarmIdle/Builds/Release/`) | Para qué | Videos |
|---|---|---|
| `Web-CrazyGames` | **Basic Launch** (lo que se envía ahora) | Apagados: los pads de video no existen |
| `Web-CrazyGames-FullLaunch` | **Full Launch**, solo después de la invitación (y para probar en el preview) | Prendidos (`FARMIDLE_WEB_ADS=on`): pads con panel, video, compra con monedas |

**No subas la de Full Launch al Basic.** En el Basic los anuncios están apagados y la revisión rechaza botones de video que no hacen nada.

## Paso a paso

### 1. Enviar el Basic Launch (vos)
Seguí `FICHA_CRAZYGAMES.md` §3. Antes de apretar "enviar":
- Revisá las 3 portadas (`FarmIdle/Marketing/covers/`): solo el título como texto, sin bordes ni logos.
- Que alguien que no seas vos juegue los primeros minutos y que alguien revise el inglés. Un juego rechazado solo se puede reenviar con mejoras claras: conviene mandarlo una sola vez y bien.
- Completá Billing (Tipalti) si falta. Leé los **Términos para desarrolladores** que aparecen ahí: el reparto de ingresos y la exclusividad no están en la doc pública.

### 2. Durante el Basic Launch (vos mirás, yo arreglo)
- Dura **mínimo 7 días y 500 jugadas**; si no llega a 500, termina solo a los **21 días**.
- Se mide contra el promedio de la plataforma: **tiempo de juego, retención (D1), conversión a juego y CTR** (el CTR cuenta para los que empiezan desde el 23-11-2026). Referencias que da la doc: sesión de 10+ min, D1 de 10 a 15 %, conversión de 80 %+, carga de menos de 10 s.
- Las actualizaciones salen al instante. Mirá el panel cada día; si algo viene mal, pasame los números y lo mejoramos (primeros minutos para conversión y retención, portadas para el CTR).

### 3. El resultado
- Todas las métricas en o sobre el promedio: **te invitan** a integrar lo del Full y enviarlo.
- Algunas: te pueden ofrecer otro Basic tras mejorar.
- Casi ninguna: solo se puede reenviar como juego nuevo.

### 4. Preparar el Full (yo, salvo lo marcado)
Ya está hecho en `Web-CrazyGames-FullLaunch`:
- SDK con `gameplayStart/Stop`, guardado en el módulo Data, idioma por defecto inglés.
- Videos con recompensa solo pedidos por el SDK; juego en pausa y pantalla bloqueada durante el anuncio; sin premio si falla.
- Audio: se calla cuando el video empieza y respeta el silencio del portal (`muteAudio`).
- Bloqueador de anuncios: no se ofrece el video y se avisa; no se castiga a nadie.
- Pads de video que abren un panel en pausa con "Ver video", "Comprar con monedas" y "No, gracias" (iguales).

Falta:
- **(Vos)** Preguntar al soporte de CrazyGames si el panel de los pads cumple "the request button should not appear on an active gameplay screen" (texto sugerido en `CRAZYGAMES_REQUISITOS.md` §11).
- **(Vos)** El video de portada (K-02): 15 a 20 s, hasta 50 MB, 1080p en **16:9 y 2:3**, sin sonido, primer cuadro = portada, sin barras ni cursor ni texto promocional.
- **(Vos)** Probar el build Full en el preview del portal (lista abajo).
- **(Yo)** Rehacer el build Full con lo último antes de enviarlo, y ajustar lo que salga del preview o del soporte.
- **(Ambos)** Revisar el precio del Turbo en monedas con datos reales.

### 5. Probar el build Full en el preview (vos)
Subí `Web-CrazyGames-FullLaunch` en el preview del Developer Portal (no lo envíes a revisión) y fijate:
1. "Detected SDK functionalities": aparece `gameplayStart` después de tocar "Tap to Play", y el pedido de video cuando mirás uno.
2. Pararte en el pad de Turbo o de fertilizante: abre el panel y el juego se pausa.
3. "Ver video": se ve el anuncio de prueba, el juego queda en pausa y callado, y al terminar te da la recompensa.
4. "Comprar": cobra y da la recompensa sin anuncio. "No, gracias": vuelve sin nada.
5. Con un bloqueador de anuncios prendido: el pad dice "Ad blocker on" y no hay botón de video que no haga nada.
6. Silenciar desde el portal (si el preview lo ofrece): el juego se calla.
7. Consola (F12): sin errores en rojo.
Pasame lo que veas raro (captura y qué hiciste).

### 6. Enviar el Full y después (vos)
- Subir el build Full cuando te inviten; pasa una segunda revisión de QA. Mientras tanto la versión Basic sigue disponible para su público.
- Con el Full: anuncios activos y reparto de ingresos. Cobro mensual por Tipalti, mínimo €100, NET 60 (doc de Payouts; a verificar).
- Recién con el Full se pueden hacer pruebas A/B de portadas y videos.
- Con 50 000 jugadas combinadas CrazyGames ofrece soporte técnico del SDK.

## Qué leer vos (en este orden)

| Página | Por qué |
|---|---|
| Términos para desarrolladores (en el Developer Portal, al completar Billing) | Reparto de ingresos, exclusividad, condiciones de pago: **no están en la doc pública** |
| <https://docs.crazygames.com/resources/basic-launch-metrics/> | Cómo te miden en el Basic y qué números apuntar |
| <https://docs.crazygames.com/requirements/intro/> | Diferencia Basic / Full en una tabla |
| <https://docs.crazygames.com/requirements/ads/> | Reglas de anuncios (las que más rechazos generan) |
| <https://docs.crazygames.com/requirements/game-covers/> | Portadas y video |
| <https://docs.crazygames.com/payouts/> y <https://docs.crazygames.com/faq/> | Cobros y preguntas frecuentes |
| <https://docs.crazygames.com/requirements/quality/> | Guías (no obligatorias) de lo que hace bueno a un juego allá |

## Quién hace qué

| Vos (no lo puedo hacer yo) | Yo |
|---|---|
| Enviar formularios, aceptar términos, Billing/Tipalti | Código, builds, pruebas |
| Preguntar al soporte de CrazyGames | Releer la doc y comparar con el juego |
| Grabar el video de portada y aprobar las portadas | Borradores de portadas (`Tools/make_covers.py`) |
| Probar en el preview del portal y en celulares reales | Arreglar lo que encuentres |
| Playtest con otras personas; revisión del inglés | Leer los números del Basic que me pases y proponer cambios |
| Mirar las métricas cada día | Mantener `ROADMAP.md` y los docs al día |
| Decisiones de negocio (precios, cuándo enviar) | |
