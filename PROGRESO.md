# PROGRESO - Peakingu

## 1. Ya implementado
- Inicialización y verificación del proyecto base en Unity 6 (6000.5.10f1 / 6000.6) con plantilla Universal 2D (URP).
- Estructura de carpetas completa en `Assets/`.
- **Escenas en Build Settings (`Menu` > `Nivel1` > `Nivel2` > `Cueva` > `Nivel4` > `Nivel5` > `Final`)**:
  - `Menu.unity`: Menú principal completo.
  - `Nivel1.unity`: Laderas Bajas (escena base jugada y decorada).
  - `Nivel2.unity`: Ruta Helada *(aún es copia estructural de `Nivel1`, con plataformas de hielo resbaladizo `Tilemap_Ice`)*.
  - `Cueva.unity`: Cueva Glaciar (oscuridad URP 2D, hielo, estalactitas que caen y se rompen, puntos de gancho).
  - `Nivel4.unity`: Pico Escarpado *(aún es copia estructural de `Nivel1`)*.
  - `Nivel5.unity`: Cima Peakingu (ascenso vertical de 70 unidades con nieve, hielo, 3 checkpoints, 25 monedas, 6 `GrapplePoint` opcionales, `ParallaxBackground`, casa en la cima y meta hacia `Final`).
  - `Final.unity`: Interior de la casa en la cima (`EndingController` + `FrameAnimator`, muestra pescado bueno con vapor o quemado con humo según `FishBurnt` y abre el panel de victoria).
- **Regla del Pescado Quemado (`FishBurnt` / `burnFishInsteadOfGameOver`)**:
  - `LevelData.burnFishInsteadOfGameOver`: en niveles 1 a 4 es `false` (llegar a `00:00` dispara Game Over). En `Level_5.asset` es `true` (`isFinalLevel = false`, `nextSceneName = "Final"`).
  - `GameManager.FishBurnt`: en el Nivel 5, agotar el tiempo pone `FishBurnt = true`, deja el reloj en `00:00` y permite seguir jugando hasta llegar a la casa; `HUDManager` muestra un aviso de 3 segundos y `PauseManager.ShowVictory()` / `EndingController` adaptan título, estadísticas (`AGOTADO`) y cinemática final.
- Tags, Layers y Sorting Layers configurados con matriz de física 2D.
- **Iluminación URP 2D (Corrección de pantalla oscura / siluetas negras)**:
  - `Global Light 2D` actualizada en todas las escenas para iluminar todas las Sorting Layers del proyecto (`Default`, `Background`, `Environment`, `Collectibles`, `Characters`, `Foreground`).
  - Colores y tonalidades de sprites y tilemaps 100% visibles (Pingu en celeste cyborg, suelo y plataformas en verde, checkpoint en dorado/verde y pinchos en rojo).
- **PlayerController (`Assets/Scripts/PlayerController.cs`)**:
  - Movimiento horizontal responsivo en Unity 6 (`linearVelocity`).
  - Salto variable con Espacio, Ground Check rectangular (`Physics2D.OverlapBox`), Coyote Time, Jump Buffer, Fall Multiplier y Sprite Flip.
  - Dash horizontal con tecla F (gravedad desactivada durante el dash, duración y cooldown configurables, variables públicas para mejora Hidrodash).
  - Método `Respawn(Vector3)` que resetea velocidades, estado de dash y recoloca a Pingu.
- **GameManager (`Assets/Scripts/GameManager.cs`)**:
  - Singleton persistente entre escenas (`DontDestroyOnLoad`).
  - Contador de 5 vidas configurables (`maxLives = 5`, `currentLives = 5`).
  - Método público `TakeDamage(int damage = 1)` que descuenta vidas, dispara `OnLivesChanged`, genera respawn o dispara el evento `OnGameOver` al llegar a 0.
  - Gestión y almacenamiento de la posición del último Checkpoint activo.
  - **Sistema de Monedas**: saldo actual (`currentCoins`), métodos `AddCoins(int amount)`, `SpendCoins(int amount)`, `ResetCoins()` y evento `OnCoinsChanged`.
  - **Temporizador Regresivo (Pescado en el horno)**: `initialTimeInSeconds = 1200f` (20:00 configurable), cuenta regresiva frame a frame, evento `OnTimerTick`, evento `OnTimerExpired` y disparo automático de `OnGameOver` si el tiempo llega a 0.
- **Coleccionable Coin (`Assets/Scripts/Coin.cs`)**:
  - Componente con detección de contacto por Trigger con Pingu (`Player`).
  - Suma automáticamente al `GameManager.Instance.AddCoins(value)`.
  - Animación suave de oscilación vertical (bobbing) opcional en el mundo.
  - Reproducción opcional de SFX / VFX y destrucción inmediata tras recolección (`Destroy(gameObject)`).
- **HUD con Canvas y TextMeshPro (`Assets/Scripts/HUDManager.cs`)**:
  - Canvas en modo `ScreenSpaceOverlay` con `CanvasScaler` en `ScaleWithScreenSize` (resolución base 1920x1080, match 0.5).
  - **Corazones de Vida**: visualización dinámica de 5 corazones (llenos y vacíos) sincronizados con `OnLivesChanged`.
  - **Temporizador Regresivo**: visualización con `TextMeshProUGUI` formateado en `TIME: MM:SS` (inicia en 20:00). Alerta en color rojo cuando resta menos de 1 minuto. Dispara `OnGameOver` al llegar a 0.
  - **Contador de Monedas**: icono de moneda y texto `TextMeshProUGUI` sincronizado con `OnCoinsChanged`.
  - **Medidor de Altura**: medidor en tiempo real `HEIGHT: {Y}m` según la posición vertical Y de Pingu respecto al nivel base.
  - **Panel de Game Over**: overlay emergente activado al dispararse `OnGameOver` con mensaje adaptativo si la derrota fue por vidas o por tiempo agotado (pescado quemado).
- **Escena Menú Principal Fiel al Mockup (`Assets/Scenes/Menu.unity`) y `MenuManager.cs`**:
  - Canvas adaptable con `CanvasScaler` en modo `ScaleWithScreenSize` (1920x1080).
  - **Fondo Panorámico Oficial (`Assets/Sprites/Menu_Background.png`)**: Imagen original completa a máxima resolución (1024x572 nativa) asignada como fondo del Canvas (`Background_Image`), renderizada en el primer índice de la jerarquía (detrás de todo el resto de entidades, logo y paneles) y con el sprite importado en su totalidad (1024x572) para evitar cualquier tipo de recorte o zoom accidental.
  - **Modal de Controles Mejorado**:
    - Tipografía de alto contraste (blanco puro `#ffffff` con teclas destacadas en cian `#5ce1e6`) para máxima legibilidad sobre el fondo azul marino del panel.
    - Contenido alineado al centro (`TextAlignmentOptions.Center`) y centrado simétricamente en el cuadrado modal.
  - **Título Oficial "Peakingu" (`Assets/Sprites/Peakingu_Logo.png`)**: Logotipo en estilo píxel art celeste con borde azul marino y nieve en la parte superior de las letras, ubicado centrado sobre la cima de la montaña y arriba de Pingu.
  - **Botonera pegada a la pared derecha (`Assets/Sprites/Button_Menu.png`)**: Botones con marco pixel-art 9-sliced, fondo blanco/hielo y texto azul marino en mayúsculas:
    - **INICIAR**: Inicia el juego disparando corrutina de transición con fundido a negro (`CanvasGroup.alpha`) y carga directa de la escena `Nivel1`.
    - **CARGAR**: Botón debajo de Iniciar conectado a `OnLoadGameClicked()` (reservado para futuras versiones, sin función bloqueante).
    - **CONTROLES**: Abre ventana modal emergente con el detalle completo de comandos (WASD/Flechas movimiento, Espacio salto/doble salto, F Dash, R Gancho, E Mercader, ESC Configuración) y botón Volver.
    - **CONFIGURACIÓN**: Abre ventana modal con slider interactivo de volumen maestro (`AudioListener.volume`), lectura dinámica de porcentaje y persistencia en `PlayerPrefs`.
  - Transición de fundido a negro en pantalla completa (`Fade_Overlay` con `CanvasGroup` e `Image` negra).
  - Escena inicial configurada en el índice 0 de los Build Settings.
- **Sprites Pixel Art Creados**:
  - `Assets/Sprites/Heart_Full.png`
  - `Assets/Sprites/Heart_Empty.png`
  - `Assets/Sprites/Coin.png`
  - `Assets/Sprites/Height_Icon.png`
  - `Assets/Sprites/Button_Bg.png` (9-sliced)
  - `Assets/Sprites/Panel_Bg.png` (9-sliced)
  - `Assets/Sprites/Slider_Track.png` y `Slider_Fill.png`
  - `Assets/Sprites/Menu_Background.png`
- **Conexión PlayerStats con PlayerController (`PlayerStats.cs` y `PlayerController.cs`)**:
  - Sistema de suscripción reactiva bidireccional (`OnUpgradeUnlocked` y `OnStatsChanged`) con sincronización en `Start()`.
  - **Jet-Boots**:
    - Salto más alto: Incrementa la fuerza base de salto (`jumpForce` de 13f a 16.25f, +25%).
    - Doble salto: Permite un segundo salto en el aire (`canDoubleJump`) con impulso reactivo vertical que se recarga al tocar el suelo (`isGrounded`).
  - **Guantes Antideslizantes**:
    - Menos inercia en hielo: Aumenta la desaceleración de 70f a 180f para frenado instantáneo sin deslizamiento ni derrape, y optimiza la aceleración a 95f.
  - **Hidrodash**:
    - Menos cooldown: Reduce el tiempo de enfriamiento del dash de 1.0s a 0.4s (más del doble de frecuencia).
    - Más distancia: Incrementa la velocidad de avance (`dashSpeed` de 18f a 24.3f) y extiende la duración del dash (`dashDuration` de 0.2s a 0.26s), alcanzando más de un 70% de distancia extra por impulso.
- **NPC Mercader (`Assets/Scripts/MerchantNPC.cs`)**:
  - Detección de proximidad con Pingu (`Collider2D` en modo Trigger, capa `Merchant`).
  - Cartel flotante animado `"Presiona [E]"` que aparece automáticamente al acercarse y se oculta al alejarse.
  - Al pulsar `E` (o botón de mando), invoca la apertura del panel de la tienda y congela el movimiento del jugador.
  - Cierre automático de seguridad si el jugador se aleja del rango.
- **ShopManager (`Assets/Scripts/ShopManager.cs`)**:
  - Panel modal de tienda en Canvas con diseño temático de madera y nieve.
  - Orden obligatorio de compra y precios oficiales validados contra `GameManager`:
    1. Jet-Boots: 25
    2. Mano con Gancho: 45
    3. Hidrodash: 45
    4. Guantes Antideslizantes: 25
  - Los ítems bloqueados se muestran atenuados con `"Requiere: <ítem anterior>"` y el siguiente disponible se resalta.
  - Prefab reutilizable `Assets/Prefabs/Merchant.prefab` (con `Canvas_Shop` integrado) listo para arrastrar a cualquier escena.
  - Validación de saldo: descuenta monedas a través de `GameManager.Instance.SpendCoins()`.
  - Desbloqueo inmediato en `PlayerStats`, desactivación permanente del botón de compra y cambio de etiqueta a `"COMPRADO"`.
  - Bloqueo total del movimiento del jugador (`player.SetMovementLocked(true)`) mientras la tienda permanece abierta y desbloqueo al cerrarla (`CloseShop()`).
  - Sin inventario: el efecto es inmediato y permanente en las estadísticas del personaje.
- **Menú de Pausa, Game Over y Pantalla de Victoria (`PauseManager` & `VictoryTrigger`)**:
  - **Menú de Pausa (tecla ESC / Start)**:
    - Alternancia inteligente con tecla ESC: si la tienda del mercader está abierta, ESC la cierra sin activar la pausa accidentalmente.
    - Pausa total de la simulación (`Time.timeScale = 0f`) y bloqueo del movimiento del jugador.
    - Botón **Reanudar**: devuelve `Time.timeScale = 1f`, oculta la pausa y desbloquea el movimiento de Pingu.
    - Botón **Configuración**: abre subpanel con slider de volumen maestro (guardado sincronizado con `PlayerPrefs` y `AudioListener.volume`), porcentaje dinámico y botón Volver.
    - Botón **Volver al Menú**: restaura `Time.timeScale = 1f`, reinicia el estado y carga la escena `"Menu"`.
  - **Pantalla de Game Over (escuchando `GameManager.OnGameOver`)**:
    - Se activa automáticamente al agotarse las vidas o expirar el temporizador del horno.
    - Pausa la física (`Time.timeScale = 0f`) y muestra la razón de derrota de forma dinámica.
    - Botón **Reiniciar**: restaura `Time.timeScale = 1f`, ejecuta `GameManager.Instance.ResetGame()` y recarga la escena activa sin romper el temporizador.
    - Botón **Volver al Menú**: restaura `Time.timeScale = 1f` y regresa al menú principal.
  - **Pantalla de Victoria (escuchando `GameManager.OnVictory` y `VictoryTrigger`)**:
    - Disparada al alcanzar la cumbre de la montaña (Plataforma E) o la meta del nivel (Plataforma H) mediante componentes `VictoryTrigger`.
    - Muestra mensaje de éxito ("¡CUMBRE ALCANZADA! El pescado en el horno está a salvo") junto con las estadísticas de la partida (tiempo restante y monedas recolectadas).
    - Botones **Jugar de Nuevo** (Reiniciar) y **Volver al Menú**.
  - **Protección de `Time.timeScale` frente al temporizador**:
    - El temporizador regresivo descuenta mediante `currentTimeRemaining -= Time.deltaTime`. Durante la pausa (`timeScale = 0f`), `Time.deltaTime` es `0`, por lo que el tiempo no corre en pausa.
    - Al reanudar, reiniciar o salir al menú, `Time.timeScale` se garantiza en `1f` en múltiples capas de seguridad (`PauseManager.ResumeGame()`, `RestartGame()`, `QuitToMainMenu()`, `OnDisable()`, `OnDestroy()` y `GameManager.OnSceneLoaded()`), previniendo el bug clásico de Unity donde recargar escenas con `timeScale = 0` congela el temporizador para siempre.
- **Sistema de Guardado y Carga JSON (`SaveSystem`)**:
  - **Estructura Serializada (`SaveData`)**:
    - Monedas acumuladas (`currentCoins`).
    - Vidas restantes (`currentLives`).
    - Nivel actual (`currentLevel`).
    - Tiempo restante en el horno (`timeRemaining`).
    - Mejoras desbloqueadas de Pingu: `hasGrapplingHook`, `hasJetBoots`, `hasAntiSlipGloves`, `hasHydrodash`.
    - Marca de tiempo UTC (`saveTimestamp`).
  - **Compatibilidad Híbrida Windows y WebGL**:
    - En WebGL: Almacenamiento directo e instantáneo a través de `PlayerPrefs` en formato JSON (`JsonUtility.ToJson`), garantizando persistencia en el almacenamiento local del navegador (IndexedDB).
    - En Windows / Standalone / Editor: Guarda en archivo físico (`Application.persistentDataPath/peakingu_save.json`) y mantiene sincronizado `PlayerPrefs` como respaldo redundante.
  - **Autoguardado al Terminar Nivel**:
    - Disparado automáticamente por `VictoryTrigger` y `GameManager.TriggerVictory()` al alcanzar la cumbre o meta de nivel.
  - **Conexión del Botón "Cargar Partida" en el Menú Principal**:
    - Vinculado en `MenuManager.OnLoadGameClicked()`.
    - Detecta la disponibilidad de partidas guardadas (`SaveSystem.HasSaveData()`) y desactiva el botón si no existen datos.
    - Carga la partida, almacena el estado pendiente (`SaveSystem.SetPendingLoad`) y transiciona suavemente hacia el nivel guardado.
    - Al cargar la escena, `GameManager` y `PlayerStats` restauran de inmediato las monedas, vidas, temporizador y aplican las mejoras al jugador (`ApplyLoadedSaveData` / `ApplyLoadedUpgrades`).
- **Prefabs generados**:
  - `Assets/Prefabs/Pingu.prefab`
  - `Assets/Prefabs/GameManager.prefab` (con `PlayerStats` integrado)
  - `Assets/Prefabs/Checkpoint.prefab`
  - `Assets/Prefabs/Coin.prefab`
  - `Assets/Prefabs/HUD.prefab`
  - `Assets/Prefabs/MerchantNPC.prefab`
  - `Assets/Prefabs/Canvas_Shop.prefab`
  - `Assets/Prefabs/Stalactite.prefab` (Peligro ambiental reactivo)
- **Escena Cueva (`Assets/Scenes/Cueva.unity`)**:
  - **Physics Material 2D de Hielo (`Assets/Physics/Ice_Material2D.physicsMaterial2D`)**:
    * Fricción ultra baja (friction = 0.02f, bounciness = 0.0f) asignada al TilemapCollider2D y CompositeCollider2D del suelo y plataformas de la cueva.
    * Genera deslizamiento e inercia natural, potenciando la utilidad de los Guantes Antideslizantes comprados en la tienda.
  - **Estalactitas que Caen al Pasar el Jugador (`FallingStalactite.cs`)**:
    * Suspendidas en el techo mediante Rigidbody2D.Kinematic.
    * Detección de proximidad vertical cuando Pingu pasa por debajo.
    * **Fase de Temblor:** Vibración horizontal durante 0.55s alertando al jugador antes de soltarse.
    * **Fase de Caída:** Se desprende en caída libre dinámica con gravityScale = 4.0f.
    * **Fase de Impacto y Daño:** Aplica daño directamente al jugador con GameManager.Instance.TakeDamage(1) si lo golpea y se autodestruye de inmediato (tanto contra el jugador como contra el suelo).
  - **Indicadores Visuales de Peligro**:
    * Marcador parpadeante de advertencia (Danger_Indicator.png) sobre la estalactita activa.
    * Marcador de zona de impacto proyectado en el suelo (DropZone_Warning.png).
    * Luz 2D de la estalactita que vira a tono ámbar/rojo de alerta durante la fase de temblor.
  - **Iluminación URP 2D Dinámica y Focalizada**:
    * Luz Global 2D oscura y tenue (azul medianoche profundo 0.06, 0.09, 0.18, intensidad 0.22f) para una atmósfera cavernosa y misteriosa.
    * Luz puntual 2D propia en Pingu (Pingu_Cave_Light2D, Point Light 2D, radio de 5.5m e intensidad 1.35f) que ilumina su entorno inmediato, monedas y peligros conforme avanza.
- **Tilemap y Plataformas de Prueba en Nivel 1**:
  - Suelo continuo ampliado de x = -15 a 50 (y = -3, -4) con CompositeCollider2D.
  - 8 plataformas a diferentes alturas y distancias para testeo exhaustivo de mecánicas:
    * Plataforma A (x = -5 a -2, y = -1): plataforma baja inicial.
    * Plataforma B (x = 2 a 7, y = 0): plataforma intermedia de hielo.
    * Plataforma C (x = 9 a 14, y = 3): zona del NPC Mercader (x = 12, y = 3.8).
    * Plataforma D (x = 16 a 20, y = 6): prueba de salto alto y doble salto.
    * Plataforma E (x = 22 a 26, y = 9): pico más elevado para probar medidor de altura y Jet-Boots.
    * Plataforma F (x = 29 a 34, y = 6): gap horizontal de 3 unidades para probar Hidrodash de largo alcance.
    * Plataforma G (x = 37 a 42, y = 3): descenso escalonado para frenado en hielo con Guantes.
    * Plataforma H (x = 45 a 49, y = 0): extremo derecho antes del límite del nivel.
  - Total de 48 monedas flotantes interactivas distribuidas estratégicamente (suelo inicial, plataformas A-H, arcos aéreos de salto y dash, y ruta baja).
  - Cámara CameraConfiner_Level1 ampliada a x: -20 a 55, y: -6 a 16.
  - KillZone ampliada con ancho de 160 unidades centrada en x = 15, y = -7.
- **Tilemap y Cinemachine 2D en Nivel 1**:
  - Suelo continuo con `CompositeCollider2D`.
  - Cámara de seguimiento con Dead Zone, Look-ahead vertical y Confiner 2D.
  - Monedas flotantes interactivas colocadas sobre las plataformas de hielo de Nivel 1.
  - HUD completamente integrado y operativo en la escena.
  - NPC Mercader situado sobre la plataforma de hielo y Canvas de Tienda en la jerarquía.

## 2. Decisiones tomadas
- **Iluminación 2D en URP:** En el renderizador 2D de URP, los materiales de sprite por defecto (`Sprite-Lit-Default`) requieren explícitamente que la luz 2D tenga marcadas las Sorting Layers donde se ubican los objetos. Se incluyeron todas las capas del proyecto (`Default`, `Background`, `Environment`, `Collectibles`, `Characters`, `Foreground`) en el campo `targetSortingLayers` de la `Global Light 2D`.
- **Canvas Scaler:** Se utiliza `ScaleWithScreenSize` con resolución de referencia 1920x1080 y `Match = 0.5` para garantizar una escala adecuada tanto en pantallas 16:9 como en variaciones ultra-wide o ventana de navegador WebGL.
- **Manejo Centralizado del Tiempo:** La cuenta regresiva del temporizador se gestiona en `GameManager` para permitir persistencia entre niveles/escenas, disparar la derrota global (`OnGameOver`) y alimentar reactivamente al `HUDManager`.
- **Transición de Menú:** El efecto de fundido a negro utiliza `CanvasGroup.alpha` con `Time.unscaledDeltaTime` asegurando transiciones suaves incluso si el tiempo del juego se pausa o cambia de escala.
- **Tienda Sin Inventario:** Siguiendo las directrices del diseño, no existe una cuadrícula ni gestión de inventario. Comprar un objeto activa directamente el flag correspondiente en `PlayerStats` e impacta de inmediato en `PlayerController` o la mecánica de juego asociada.
- **Aislamiento Seguro de Singletons (`PlayerStats` / `ShopManager`):** En componentes adicionales adjuntos a objetos principales como `GameManager`, la eliminación de duplicados en `Awake()` utiliza `Destroy(this)` en vez de `Destroy(gameObject)`. Esto evita que un componente secundario duplicado destruya por error el GameObject del `GameManager`, preservando intacto el contador de vidas, el temporizador del horno y la recolección de monedas.

## 3. Plan de Progresión y Balance de Niveles
- **Tabla de Progresión y Monedas (`NIVELES_ALCANCES.md`):**
  | Nivel | Escena | Compra obligatoria | Monedas principales (valor) | Monedas secretas (valor) | Notas |
  | --- | --- | --- | --- | --- | --- |
  | 1 | `Nivel1` | Ninguna (salto y dash base) | 40 | 10 | Laderas bajas |
  | 2 | `Nivel2` | Jet-Boots (25) | 45 | 15 | Ruta helada (escalones altos) |
  | 3 | `Cueva` | Mano con Gancho (45) | 45 | 20 | Cueva glaciar |
  | 4 | `Nivel4` | Hidrodash (45) | 50 | 20 | Pico escarpado (sin viento; abismos amplios) |
  | 5 | `Nivel5` | Todas (incl. Guantes 25) | 50 | 25 | Cima Peakingu |
- **Nuevos Prefabs y Herramientas:**
  - `Assets/Prefabs/Coin_Secret.prefab`: moneda secreta (`value = 5`, escala `0.9`, tinte dorado/violeta y destello `Light2D`).
  - `Assets/Prefabs/Cartel.prefab` + `Assets/Scripts/SignPost.cs`: cartel informativo (`cartel.png`) con `TextMeshPro` pixel art editable en el Inspector.
  - `Assets/Prefabs/Merchant.prefab`: mercader autocontenido con `Canvas_Shop` listo para arrastrar a cualquier escena.
  - `Assets/Scripts/Editor/LevelValidator.cs`: menú `Peakingu > Validar niveles`.

## 4. Pendiente
- Diseño propio y diferenciación de plataformas/recorrido para Nivel1, Nivel2 y Nivel4 según `NIVELES_ALCANCES.md`.
- Ajuste fino y pruebas de playtest completas de principio a fin (Menu -> Nivel1..Nivel5 -> Final).
