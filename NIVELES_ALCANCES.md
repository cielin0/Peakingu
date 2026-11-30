# Alcances de Movimiento y Reglas de Diseño - Peakingu

Valores medidos mediante simulación discreta (`FixedUpdate`, `dt = 0.02 s`) usando los parámetros reales de `Assets/Scripts/PlayerController.cs`:
- `moveSpeed = 8 u/s`, `jumpForce = 13`, `gravityScale = 3` (`g = -29.43 u/s²`), `fallMultiplier = 2.5`
- **Dash normal:** `dashSpeed = 18 u/s`, `dashDuration = 0.2 s`, `dashCooldown = 1.0 s`, velocidad residual al terminar = `8 u/s`
- **Jet-Boots:** `jumpForce × 1.25 = 16.25` + doble salto en el aire (`jumpForce × 1.05 = 17.0625`)
- **Hidrodash:** `dashSpeed × 1.35 = 24.3 u/s`, `dashDuration × 1.3 = 0.26 s`, `dashCooldown = 0.4 s`

## 1. Tabla de Alcances Máximos

| Configuración de movimiento | Hueco horizontal máx. teórico | Hueco recomendado en nivel (con margen justo) | Altura máx. de escalón teórica | Altura recomendada de escalón |
| --- | --- | --- | --- | --- |
| **Solo salto** | **6.27 u** | **≤ 5.3 u** | **2.74 u** | **≤ 2.2 u** |
| **Salto + Dash normal** | **10.02 u** | **≤ 8.8 u** | **2.74 u** | **≤ 2.2 u** |
| **Salto + Hidrodash** | **12.74 u** | **≤ 11.4 u** | **2.74 u** | **≤ 2.2 u** |
| **Jet-Boots (1 salto)** | **7.86 u** | **≤ 6.8 u** | **4.35 u** | **≤ 3.8 u** |
| **Jet-Boots (doble salto)** | **14.22 u** | **≤ 12.5 u** | **9.44 u** *(4.35 + 5.09)* | **≤ 8.0 u** |
| **Jet-Boots + Dash normal** | **18.03 u** | **≤ 16.0 u** | **9.44 u** | **≤ 8.0 u** |
| **Jet-Boots + Hidrodash** | **20.75 u** | **≤ 18.5 u** | **9.44 u** | **≤ 8.0 u** |

> *Nota:* El ancho del `BoxCollider2D` de Pingu y el *coyote time* (`0.15 s`) añaden un pequeño margen adicional al borde de las plataformas, pero los valores recomendados ya reservan ~10–15% de margen para que los saltos sean desafiantes pero justos.

## 2. Regla de Diseño para Huecos Obligatorios

- **Hueco obligatorio con Dash normal:** `alcance de salto solo (6.27 u) + ~1.3 u` → **7.5–8.5 u** (imposible solo saltando, justo y superable con salto + dash normal).
- **Hueco obligatorio con Hidrodash:** `alcance de salto + dash normal (10.02 u) + ~1.3 u` → **11.3–11.8 u** (imposible con dash normal sin Jet-Boots, justo con Hidrodash).
- **Escalón obligatorio con Jet-Boots:** **3.0–3.8 u** (1 salto) o **5.0–7.5 u** (doble salto), imposible sin Jet-Boots (`2.74 u`).

## 3. Reglas de Checkpoints y Carteles

- **Checkpoints:** colocar un checkpoint **antes** y otro **después** de cada desafío obligatorio, nunca dentro del desafío, separados **15–20 unidades como máximo**.
- **Carteles (`Assets/Prefabs/Cartel.prefab`):** colocar antes del primer uso de cada mecánica en el nivel correspondiente (por ejemplo `"F = Dash"`, `"Espacio x2 = Doble Salto"`, `"R = Gancho"`).
