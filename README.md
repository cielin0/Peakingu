# Peakingu

Juego de plataformas 2D en pixel art desarrollado en **Unity 6 (`6000.6.4f1`)**. Controla a **Pingu** en su ascenso por una montaña helada para llegar a la cima antes de que se queme el pescado en el horno.

---

## Controles

| Acción | Teclado | Gamepad |
| :--- | :--- | :--- |
| **Moverse** | `A` / `D` o `←` / `→` | Stick izquierdo |
| **Saltar / Doble salto** | `Espacio` | Botón Sur (`A` / `✕`) |
| **Dash / Hidrodash** | `L` | Botón Oeste (`X` / `□`) o `RT` |
| **Gancho** (lanzar / soltar) | `K` (`Espacio` para soltar con impulso) | — |
| **Hablar con el mercader** | `E` | Botón Norte (`Y` / `△`) |
| **Cerrar tienda** | `Esc` o `E` | Botón Este (`B` / `○`) |

---

## Progresión y Niveles

El juego cuenta con 5 niveles de dificultad progresiva, además del menú principal y la escena final:

1. **Nivel 1 — Laderas Bajas** (`Assets/Scenes/Nivel1.unity`): introduce el **Dash** (`L`) con saltos y brechas horizontales progresivas.
2. **Nivel 2 — Ruta Helada** (`Assets/Scenes/Nivel2.unity`): desbloquea las **Jet-Boots** (doble salto) e introduce superficies de hielo resbaladizo.
3. **Nivel 3 — Cueva Glaciar** (`Assets/Scenes/Cueva.unity`): ambiente oscuro con iluminación 2D, estalactitas que caen y el **Gancho** (`K`).
4. **Nivel 4 — Pico Escarpado** (`Assets/Scenes/Nivel4.unity`): desbloquea el **Hidrodash** (doble dash aéreo) combinando todas las mecánicas previas.
5. **Nivel 5 — Cima Peakingu** (`Assets/Scenes/Nivel5.unity`): ascenso vertical de 84 unidades hasta la casa de la cima, donde el temporizador determina si el pescado se quema.
6. **Final** (`Assets/Scenes/Final.unity`): desenlace según el estado del pescado.

---

## Mejoras del Mercader (Tienda)

En cada nivel puedes recoger monedas normales y **monedas secretas** (valor 5) para comprar mejoras al mercader cyborg:

| Mejora | Precio | Efecto |
| :--- | :---: | :--- |
| **Jet-Boots** | 25 | Habilita el doble salto en el aire. |
| **Mano con Gancho Cyborg** | 45 | Permite anclarse a puntos de gancho (`K`) y balancearse. |
| **Hidrodash** | 45 | Reduce el cooldown del dash para encadenar dos dashes en un mismo salto. |
| **Guantes Antideslizantes** | 25 | Mejora el agarre y control sobre plataformas de hielo (compra opcional). |

---

## Estructura del Proyecto

- `Assets/Scenes/`: escenas del juego (`Menu`, `Nivel1`, `Nivel2`, `Cueva`, `Nivel4`, `Nivel5`, `Final`).
- `Assets/Prefabs/`: prefabs principales (`Pingu`, `Merchant`, `Coin`, `Coin_Secret`, `Checkpoint`, `GrapplePoint`, `Stalactite`, `LevelGoal`, `Cartel`).
- `Assets/Scripts/`: lógica de movimiento, gancho, tienda, guardado, audio y gestores de nivel.
- `Assets/Scripts/Editor/`: builders reproducibles de escenas (`Nivel1SceneBuilder`, `Nivel2SceneBuilder`, `CuevaSceneBuilder`, `Nivel4SceneBuilder`, `SummitSceneBuilder`), pulido (`LevelPolish`) y validador (`LevelValidator`).
- `Assets/Resources/Levels/`: assets `LevelData` (`Level_1` a `Level_5`) con límites de tiempo y configuración.

---

## Abrir y Compilar (Windows `.exe`)

1. Abre el proyecto en **Unity `6000.6.4f1`** (URP 2D).
2. Para validar todos los niveles desde el editor, usa el menú **`Peakingu > Validar niveles`**.
3. Para generar el ejecutable (`.exe`):
   - Ve a **`File > Build Profiles`** (o `Build Settings`), selecciona **Windows** y verifica que estén incluidas las escenas `Menu`, `Nivel1`, `Nivel2`, `Cueva`, `Nivel4`, `Nivel5` y `Final`.
   - Haz clic en **`Build`** y elige la carpeta de destino.
