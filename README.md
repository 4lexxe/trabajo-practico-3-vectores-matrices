![Banner](image.jpg)

Trabajo Práctico 3 — Vectores y Matrices (Unity)

Descripción
---
Proyecto de Unity con ejercicios prácticos sobre vectores y matrices:
- `Ejercicio2_ProductoVectorial.cs` — determina sentido de giro usando producto vectorial (Z).
- `Ejercicio3_EscalaMatriz.cs` — aplica escala con `Matrix4x4` y muestra transformación.
- `VisionCono.cs` (`Ejercicio4_ProductoEscalar`) — detecta jugador mediante producto escalar y muestra visualización.

Estructura relevante
---
- `Assets/Scripts/` — contiene los scripts (los puntos de práctica).
- `Assets/Scenes/` — contiene las escenas; abrir la escena de trabajo (p. ej. `PUINTO 2.unity`).

Uso
---
1. Abrir el proyecto en Unity (version compatible con los paquetes del proyecto).
2. Abrir la escena de práctica en `Assets/Scenes/` (por ejemplo `PUINTO 2.unity`).
3. En el `Hierarchy`, seleccionar los GameObjects que contienen los scripts:
   - `Ejercicio2_ProductoVectorial` — en el Inspector puede activar `Use Line Renderer` y ajustar `lineWidth` para ver las flechas en Game View.
   - `Ejercicio3_EscalaMatriz` — activar `Use Line Renderer` para ver polígonos en Game View.
   - `Ejercicio4_ProductoEscalar` (`VisionCono`) — asignar `jugador` o usar `jugadorTag` (por defecto `Player`), activar `Use Line Renderer` para ver líneas en Game View.
4. Asegúrate de que la `Game View` tenga activado el botón `Gizmos` (esquina superior derecha) si quieres ver Gizmos en Scene/Game view.
5. Ejecutar la escena (Play). Los overlays en pantalla muestran datos numéricos, y las líneas runtime aparecen si `Use Line Renderer` está activado.

Consejos de resolución si no ves las líneas
---
- Verifica que el GameObject con el script esté `active` en el `Hierarchy`.
- Busca hijos llamados `LR_Target`, `LR_Forward`, `LR_v`, `LR_A`, `LR_B`, `LR_Original`, `LR_Transformada`.
- Aumenta `lineWidth` (p. ej. 0.1) si son muy finas.
- Revisa la `Culling Mask` de la cámara para que incluya la capa del objeto.
- Asegúrate de estar en Play Mode para que los LineRenderers se creen (también hay opción para crear en edición si se solicita).

Repositorio remoto
---
Se empuja al repositorio remoto: https://github.com/4lexxe/trabajo-practico-3-vectores-matrices.git

Licencia
---
Incluye código de prácticas; añade una licencia si deseas compartir públicamente.
