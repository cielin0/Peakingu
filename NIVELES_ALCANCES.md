# Alcances de Movimiento y Reglas de Diseño - Peakingu

Valores medidos mediante simulación discreta (`FixedUpdate`, `dt = 0.02 s`) usando los parámetros reales de `Assets/Scripts/PlayerController.cs`:
- `moveSpeed = 8 u/s`, `jumpForce = 13`, `gravityScale = 3` (`g = -29.43 u/s²`), `fallMultiplier = 2.5`
- **Dash normal:** `dashSpeed = 18 u/s`, `dashDuration = 0.2 s`, `dashCooldown = 1.0 s`, velocidad residual al terminar = `8 u/s`
- **Jet-Boots:** `jumpForce × 1.25 = 16.25` + doble salto en el aire (`jumpForce × 1.05 = 17.0625`)
- **Hidrodash:** `dashSpeed × 1.35 = 24.3 u/s`, `dashDuration × 1.3 = 0.26 s`, `dashCooldown = 0.4 s`
- **Gancho (`GrappleController.cs`):** `grappleRange = 10 u`, impulso al soltar con Espacio (`jumpReleaseBoost = 8`)

## 1. Tabla de Alcances Máximos

| Configuración de movimiento | Hueco horizontal máx. teórico | Altura máx. de escalón teórica | Notas de simulación |
| --- | --- | --- | --- |
| **Solo salto** | **6.27 u** | **2.74 u** | Sin dash |
| **Salto + Dash normal (1 dash)** | **10.02 u** | **2.74 u** | Cooldown `1.0 s` impide 2º dash en 1 salto |
| **Salto + Hidrodash (1 dash)** | **12.74 u** | **2.74 u** | 1 solo Hidrodash en el aire |
| **Salto + 2× Hidrodash (1 salto)** | **15.52 u** | **2.74 u** | Cooldown `0.4 s` permite 2º Hidrodash en el mismo salto (imposible con dash normal) |
| **Jet-Boots (1 salto)** | **7.86 u** | **4.35 u** | Sin doble salto |
| **Jet-Boots (doble salto)** | **14.22 u** | **9.44 u** | `4.35 + 5.09 u` |
| **Jet-Boots + Dash normal (1 dash)** | **18.03 u** | **9.44 u** | Referencia estándar para Jet-Boots + 1 dash |
| **Jet-Boots + Hidrodash (1 dash)** | **20.75 u** | **9.44 u** | Con 2º Hidrodash en doble salto supera `24 u` |

### Simulación específica de Hidrodash obligatorio
- En **un único salto** (`13.0` o `16.25`, tiempo de vuelo `< 1.0 s`), el **dash normal (`cooldown = 1.0 s`) solo puede activarse 1 vez**, mientras que **Hidrodash (`cooldown = 0.4 s`) se recarga en el aire y puede activarse 2 veces** (`15.52–15.68 u` en 1 salto).
- Cuando el jugador ya tiene **Jet-Boots**, un hueco horizontal solo es imposible sin Hidrodash si:
  1. Supera el alcance de **Jet-Boots + 1 dash normal (`> 18.03 u`)** (p. ej. `19–20 u` sin doble dash), **o**
  2. Hay techo bajo que impide doble salto (`hueco > 11.5 u` en 1 salto), **o**
  3. Exige **dos dashes seguidos separados por plataforma corta (`< 8 u`)** (a `8 u/s`, recorrer `3–4 u` toma `0.38–0.50 s`: el dash normal `1.0 s` sigue en cooldown y el Hidrodash `0.4 s` ya está listo).

## 2. Reglas de Diseño por Mecánica y Nivel

- **Gancho:** alcance `10 u`. Un hueco obligatorio de gancho mide **20–24 u** (mayor que `18.03 u` de Jet-Boots + dash normal). Los `GrapplePoint` se colocan a **≤ 8 u** entre sí. Una subida obligatoria de gancho mide **≥ 11 u** de alto (mayor que el doble salto `9.44 u`).
- **Dash normal:** `cooldown = 1.0 s`. Entre dos despegues de dash consecutivo dejar **≥ 8 u** de plataforma firme.
- **Hielo (`Tilemap_Ice`):** las plataformas donde se aterriza tras un salto largo deben medir **≥ 3 u** de ancho. Los Guantes son siempre una ayuda opcional, nunca obligatoria.
- **Márgenes progresivos según nivel:**
  - **Niveles 1–2:** desafíos obligatorios usan **~70–80%** del alcance máximo.
  - **Niveles 3–4 (Cueva y Nivel 4):** **~85–90%** del alcance máximo.
  - **Nivel 5:** **~95%** del alcance máximo.
- **Sin trampas (anti-cheese):** ningún desafío obligatorio puede evitarse mediante una ruta más alta o más baja que no sea la alternativa marcada.
- **Estructura en 3 actos por nivel:**
  1. **Enseñar:** cartel (`Cartel.prefab`, fuente pixel) + primer desafío seguro.
  2. **Practicar:** variaciones con más riesgo.
  3. **Examen:** combinación final antes de la meta.

## 3. Objetivos de Checkpoints y Monedas

| Nivel | Escena | Margen desafíos | Checkpoints (≤ 20 u entre sí, nunca dentro de desafíos) | Monedas normales (valor) | Monedas secretas (valor) |
| --- | --- | --- | --- | --- | --- |
| 1 | `Nivel1` | ~70–80% | **3** | 40 | 10 |
| 2 | `Nivel2` | ~70–80% | **4** | 45 | 15 |
| 3 | `Cueva` | ~85–90% | **4** | 45 | 20 |
| 4 | `Nivel4` | ~85–90% | **5** | 50 | 20 |
| 5 | `Nivel5` | ~95% | **6** | 50 | 25 |

## 4. Flujo de Trabajo Reproducible
1. Reescribir el builder correspondiente (`Nivel1SceneBuilder`, `Nivel2SceneBuilder`, `CuevaSceneBuilder`, `Nivel4SceneBuilder`, `SummitSceneBuilder`) — nunca editar escenas manualmente.
2. Ejecutar el builder → `Tools > Peakingu > Pulir escena abierta` (`LevelPolish`) → `Peakingu > Validar niveles` (`LevelValidator`).
