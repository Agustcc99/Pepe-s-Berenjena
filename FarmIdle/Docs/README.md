# Documentos de FarmIdle (índice)

Roadmap AR-07. Punto de entrada: leé primero `../../CLAUDE.md` (reglas del proyecto) y el último traspaso de abajo. El plan de trabajo es `../../ROADMAP.md` (`/roadmap-status` y `/roadmap-next`).

## Para retomar el trabajo
| Documento | Para qué |
|---|---|
| `HANDOFF_HITO_2.md` | **Último traspaso**: estado al 2026-10-29, qué falta y las trampas nuevas. |
| `ARQUITECTURA.md` | Mapa: capas, arranque, guardado, builders y dónde va un cambio (AR-01). |
| `RECETAS.md` | Pasos para los cambios repetidos: texto, logro, misión, cultivo, zona, mejora, pad de video, guardado, servicio (AR-02). |
| `CONVENCIONES.md` | Estilo de código, textos, rendimiento y pruebas (AR-06). |
| `DECISIONES.md` | Decisiones tomadas y su porqué, lo más nuevo arriba (AR-06). |
| `PROMPT_CAMBIO_SDK_UNITY.md` | Prompt listo para una sesión nueva: backup, prueba en una copia e integración del paquete oficial de CrazyGames (motor Unity 6). |
| `HANDOFF_FASE_9.md` | Traspaso viejo de la Fase 9 (histórico; mucho sigue valiendo, ver sus "Trampas"). |

## Referencia por tema
| Documento | Para qué |
|---|---|
| `ECONOMIA_V1.md` | Cómo se calibró la economía con el bot de balance (B-02, F-04). |
| `AUDITORIA_2026-12.md` | Auditoría de economía, ritmo, prestigio y rendimiento con `GameAudit` (hallazgos y propuestas). |
| `REWARDED_REGLAS.md` | Dónde se ofrece cada video, enfriamientos y reglas de anuncios (B-03). |
| `CRAZYGAMES_REQUISITOS.md` | Requisitos vigentes de CrazyGames con fuente y fecha de lectura (D-01). |
| `FICHA_CRAZYGAMES.md` | Textos de la ficha, qué subir, paso a paso del envío y qué se comprobó en el build (D-05). |
| `FULL_LAUNCH.md` | Camino del Basic al Full Launch: qué build es cada uno, pasos, qué leer y quién hace qué (D-15, D-16). |
| `RELEASE.md` | Cómo sacar un release (Android y Web), firma por variables de entorno y hosting. |
| `MARKETING.md` | Portadas del portal y cómo regenerarlas (K-01). |
| `ART_PACK_CHECKLIST.md` | Checklist para elegir el pack de arte (A-01). |
| `../WebPortals/README.md` | Adaptadores JS de los portales web (CrazyGames, Poki) y cómo se prueban con `node`. |
| `../THIRD_PARTY.md` | Inventario de licencias de assets (L-01). |

## Guías para el usuario (las hacés vos)
| Documento | Para qué |
|---|---|
| `PRUEBA_CELULAR.md` | Lista corta para probar el APK en un celular real. |
| `GUIA_Q02_APK_A70.md` | Guía de Q-02: probar el APK en el Samsung A70. |

## Cómo se mantiene
- Al cerrar un hito se escribe un `HANDOFF_HITO_n.md` corto (estado, qué sigue, trampas) y se actualiza esta tabla.
- Una decisión nueva suma una entrada a `DECISIONES.md`; un cambio de estructura corrige `ARQUITECTURA.md` en la misma tarea.
