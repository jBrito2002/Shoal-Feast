# Shoal Feast

Juego 2D hecho en Unity (C#) para la materia **Lenguajes de Programación** (UEES). Controlas un pez que debe comerse a especies de menor etapa para crecer, evolucionar y superar los niveles sin que se lo coman los depredadores.

## Capturas y Demo

![Pantalla principal de Shoal Feast](docs/screenshots/main.png)

| Demo 1 | Demo 2 |
| :---: | :---: |
| ![Demo de jugabilidad 1](docs/screenshots/Shoafeast1.gif) | ![Demo de jugabilidad 2](docs/screenshots/Shoalfeast2.gif) |

![Nivel 2 en aguas profundas](docs/screenshots/abismo.png)

## Integrantes y distribución de trabajo

| Integrante | GitHub | Escena a cargo | Trabajo realizado |
| :--- | :--- | :--- | :--- |
| José Rafael Brito | [@jBrito2002](https://github.com/jBrito2002) | `Nivel 2` (final) y arquitectura base | Estructura inicial del proyecto, scripts principales y mecánicas base (`LevelManager`, `PlayerController`, `FishSpawner`, `EdibleFish`), sistema de evolución y ajuste de *hitboxes*, diseño e iluminación 2D del `Nivel 2`, persistencia de estado global (`GameSessionState`), navegación de botones y panel de resumen final (`GameSummaryUI`). |
| José Troya | [@JoseTroya-coder](https://github.com/JoseTroya-coder) | `MainMenu` y `Nivel 1` | Creación de sprites, prefabs y controladores de animación (`Animator`), implementación de `AudioManager` con música de fondo y efectos, armado del `Nivel 1`, configuración de probabilidades de aparición por etapa, mejoras en el menú principal (controles y salida), tipografías y pulido general. |
| Ambos | Equipo | Integración | Conexión de escenas con `SceneManager`, pruebas de jugabilidad y documentación. |

### Cambios en la distribución
* **15/12/2026:** Se conectaron `Nivel 1` y `Nivel 2` mediante `GameSessionState` (`DontDestroyOnLoad`) para conservar el puntaje total, el tiempo y los peces comidos durante toda la partida y mostrarlos en la tabla de resumen al finalizar el último nivel.

## Bitácora de desarrollo

* **07/12/2026**
  * Creación del repositorio y estructura inicial de carpetas del proyecto (`@jBrito2002`).
* **13/12/2026**
  * Implementación de los scripts base, prefabs iniciales y configuración general de escenas (`@jBrito2002`).
  * Incorporación de sprites, prefabs de entidades, animaciones y controladores `Animator` (`@JoseTroya-coder`).
* **14/12/2026**
  * Ajustes en `LevelManager` y `PlayerController`, corrección de *hitboxes* al evolucionar, actualización de la lógica de generación y movimiento en `FishSpawner` y `EdibleFish`, e iluminación ambiental en el `Nivel 2` (`@jBrito2002`).
  * Creación de `AudioManager.cs` con música y efectos de sonido, configuración de probabilidades de aparición por etapa, creación del prefab y variante de animación para `Enemy4B`, mejoras en la pantalla de título (botones de *Controles* y *Salir*) y corrección de errores de animación (`@JoseTroya-coder`).
* **15/12/2026**
  * Conexión de botones de navegación entre escenas, persistencia del estado global (`GameSessionState`) e implementación de la pantalla final de resumen de puntuación (`@jBrito2002`).
  * Actualización de fuentes de texto en la interfaz y corrección de errores menores (`@JoseTroya-coder`).

## Escenas del proyecto

* **`MainMenu`:** Pantalla de inicio con botones para iniciar partida, ver los controles y salir del juego.
* **`Nivel 1`:** Primer nivel en aguas poco profundas donde el jugador aprende a comer peces de menor etapa y evolucionar hasta alcanzar el puntaje objetivo.
* **`Nivel 2`:** Nivel final en aguas profundas con iluminación 2D y mayor dificultad. Al completarlo se muestra el resumen de la partida (puntaje total, tiempo y peces comidos) con el botón para volver al menú principal.

## Conceptos de C# y Unity implementados

* **Encapsulamiento y propiedades:** Control del estado de partida (`IsGameEnded`), límites del escenario (`ClampToWorld`) y atributos configurables desde el Inspector.
* **Clases y modularidad:** Separación de responsabilidades entre el controlador del jugador (`PlayerController`), los peces (`EdibleFish`), el generador (`FishSpawner`), el audio (`AudioManager`) y el gestor de nivel (`LevelManager`).
* **Enumeraciones y control de etapas:** Manejo de las etapas de evolución del jugador (1 a 5) y cálculo dinámico de probabilidades de aparición según la etapa actual.
* **Programación dirigida por eventos:** Actualización del HUD (puntos, etapa y vidas) y activación de paneles de victoria, derrota y botones de interfaz.
* **Corrutinas (`IEnumerator`):** Tiempos de espera para reaparecer en una posición segura tras perder una vida (`RespawnRoutine`) y generación continua de peces (`InfiniteSpawnRoutine`).
* **Colecciones genéricas:** Lista estática de peces activos en escena (`EdibleFish.ActiveFish`) para calcular puntos seguros de reaparición y gestionar las especies disponibles.
* **Persistencia entre escenas:** Uso de `DontDestroyOnLoad` en `GameSessionState` para conservar el puntaje, tiempo y peces comidos entre `Nivel 1` y `Nivel 2`, con respaldo para restaurar valores si se reintenta el nivel.

## Cómo ejecutarlo

1. Descomprimir el archivo `.zip` de la entrega.
2. Abrir **`Shoal Feast.exe`** (manteniendo en la misma carpeta `Shoal Feast_Data`, `UnityPlayer.dll` y las subcarpetas del motor).
3. Moverse con las flechas del teclado o `W`, `A`, `S`, `D`.
