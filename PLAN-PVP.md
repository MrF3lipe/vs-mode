# Plan de PvP local para VS Mode

Parto de VS Mode 0.27.0 de Amin912. El objetivo es añadir un Jugador 2 local en la misma arena, manejado con un mando o con un segundo teclado, para pelear contra el Jugador 1.

## 1. De dónde sale el código

- El repositorio de GitHub enlazado desde Thunderstore, https://github.com/Amin912/vs-mode, solo contiene `README.md`, imágenes y una plantilla de issues. No trae código fuente, proyecto ni archivo de licencia.
- El paquete de Thunderstore `Amin912/VS_Mode` 0.27.0 trae `VSMode.dll`, `manifest.json`, `README.md`, `CHANGELOG.md`, `icon.png` y un archivo `LICENSE` con la licencia MIT, «Copyright (c) 2026 the author of VS Mode». La MIT permite usar, copiar, modificar y distribuir el software mientras se conserve el aviso de copyright y la licencia. Por eso guardo `LICENSE` junto a cualquier copia del código.
- Para estudiar el mod descompilé `VSMode.dll` con ILSpy. El resultado es código C# legible, con los nombres internos originales (`CrossBosses`), de unos 56 000 líneas en 206 archivos. Ese código descompilado es la base para trabajar, y antes de subirlo al fork hay que incluir el `LICENSE` MIT del paquete.

## 2. Cómo funciona VS Mode hoy

### Arranque y dependencias

- `Loader` es el plugin de BepInEx (`[BepInPlugin("vsmode", "VS Mode", "0.27.0")]`, procesos `Hollow Knight Silksong.exe` y `Hollow Knight Silksong`). Redirige scripts de Hollow Knight mediante UnitySceneRepacker y añade el componente `Game`.
- `Game.Setup()` crea la pantalla de selección, el escenario, el perfil propio del mod y aplica todos los parches Harmony del ensamblado (`harmony.PatchAll`).
- Referencias del DLL: BepInEx 5.4.23.5, 0Harmony 2.9.0, UnitySceneRepacker.Plugin 0.3.1, UnitySceneRepacker.Addressables 5.4.2, PlayMaker 1.6, Assembly-CSharp, Assembly-CSharp-firstpass, TeamCherry.TK2D, TeamCherry.Localization, TeamCherry.SharedUtils, Newtonsoft.Json 13 y módulos de UnityEngine. Destino netstandard2.1.
- Dependencias de Thunderstore: `silksong_modding-BepInExPack_Silksong-1.0.3` (BepInEx 5.4.23.4) y `jakobhellermann-UnitySceneRepacker-0.3.1`.

### El luchador del jugador

- El Jugador 1 siempre es la Hornet real del juego (`HeroController.instance`). Cuando elige otro luchador, `Fighters.Become` llama a `Costume.Wear`, que instancia una copia del cuerpo del jefe como hija de Hornet y le pone un componente `Shell`. `Shell.PutOn` registra ese `Shell` en `Shell.Worn`, que es único.
- El `Shell` puesto encima de Hornet usa el cuerpo, el `Rigidbody2D`, los estados (`Hero.cState`) y la vida de Hornet. Hornet sigue caminando, saltando y haciendo dash con su propio control. El `Shell` oculta el dibujo de Hornet y dibuja el del jefe.
- `Shell.Update` lee los botones desde `Shell.Keys`, que es `GameManager.instance.inputHandler.inputActions`, el conjunto único de acciones de InControl del juego. `Skills()` de cada luchador decide qué ataque sale según esos botones. `Shell.Strike` llama a `Attack(dirección)` para el golpe normal.
- La seda y la vida salen de `PlayerData.instance`, que es global.

### Cuerpos independientes: los aliados

- `Costume.Stand(who, floor, right)` crea el mismo cuerpo de luchador suelto en la arena y marca `Shell.Alone = true`. Así se crean los aliados (`Friend.Spawn`).
- Un `Shell` con `Alone` tiene su propio `Rigidbody2D`, su propio `BoxCollider2D`, su propio `HeroControllerStates` y queda en la capa 14. Se mueve con sus propias rutinas (`Close`, `Arc`, `Level`, `Rush`, `Charge`) lanzadas con `Do(IEnumerator)`.
- En modo `Alone`, `Shell.Update` llama a `Think()`, la IA del aliado.
- Los aliados de Hornet, como `YoungHornet`, se preparan quitándoles `HealthManager` y `DamageHero`, así que hoy no reciben daño.
- `AllyGuide` dirige a cada aliado hacia los jefes de la lista `Bosses`.

### Jefes, arena y final de la pelea

- `Game.Begin()` carga al luchador, los aliados y la sala de la arena (escenas reempaquetadas con UnitySceneRepacker, incluidas las de Hollow Knight), y viaja a ella.
- `Game.PrepareArena` coloca a Hornet en la puerta de entrada y limpia la sala. `Game.Ready` prepara el `HealthManager` de cada jefe y pone su variable PlayMaker «Hero Object» en la Hornet del jugador, así que los jefes siempre persiguen al Jugador 1.
- `Game.Watch` vigila la vida de los jefes y termina con `ReturnHome(..., Stage.Verdict.Won)` cuando caen todos. Si muere Hornet, `Defeat.Fall` termina con `Stage.Verdict.Lost`.
- La pantalla de selección (`SelectScreen`) pasa por los pasos Fighter, Support, Opponent, Second, Arena y Ready. `Pad` lee la navegación del menú desde las acciones del juego y las flechas.

### Daño

- Los golpes de los luchadores llevan `HeroHit`, en la capa 17 y con la etiqueta «Nail Attack». `HeroHit` reacciona a lo que toca en la capa 11 (enemigos) o a las placas de armadura, y aplica `HitTaker.Hit` sobre el `HealthManager` del objetivo.
- Los ataques de Hornet como tal usan su aguja normal, que también daña `HealthManager` de enemigos.
- Los golpes de los jefes dañan a Hornet con `DamageHero` y `HeroController.TakeDamage`. VS Mode ajusta ese daño en `HitsOnHornet` y `ShellHits` según la dificultad.

### Cámara

- El mod apenas toca la cámara: usa `GameCameras` para sacudidas y para el HUD. La cámara sigue a Hornet como en el juego base.

## 3. Diseño del PvP local

### 3.1 Quién es el Jugador 2

Elijo como Jugador 2 un cuerpo independiente creado con `Costume.Stand`, el mismo que usan los aliados. Así el Jugador 2 puede ser cualquiera de los 25 luchadores, Hornet incluida (con `HornetCostume` en su versión de aliada, `HornetAlly`).

Descarto clonar la Hornet real: `HeroController` es un singleton, depende de `PlayerData`, del HUD, de la cámara y de los estados de escena, y duplicarlo rompe todo eso.

Para el Jugador 1 mantengo el funcionamiento actual: la Hornet real con el disfraz del luchador elegido.

Cambios necesarios en el cuerpo del Jugador 2:

1. Un modo nuevo, por ejemplo `Shell.Human`, que en `Update` lea los mandos del Jugador 2.
2. Un lector de entrada propio para el Jugador 2, descrito en 3.2, que sustituya las lecturas de `Shell.Keys` cuando el `Shell` es del Jugador 2. Hoy `Shell.Keys` es estático y global, así que hay que pasar las lecturas por una interfaz de entrada que cada `Shell` tenga asignada.
3. Movimiento básico propio: caminar a izquierda y derecha, saltar, caer y dash, aplicados sobre su `Rigidbody2D` y su `HeroControllerStates`. Los aliados ya caminan y saltan con `Close`, `Arc` y `Level`, y esas rutinas sirven de base.
4. Ataques: reutilizar `Skills()`, `Attack(dirección)` y los ataques cargados de cada luchador. Varios luchadores consultan `Hero.` o `Keys.` dentro de sus ataques (Lace, Grimm, Seth, Phantom, Karmelita, Vessel, Master, Dung y otros), así que hay que revisar cada uno y cambiar esas consultas por el cuerpo y la entrada del propio `Shell`.
5. Seda o alma propia: `Pay` y la curación usan `PlayerData.instance.silk`. El Jugador 2 necesita su propio contador.

### 3.2 Separación de entrada

- **Jugador 2 con mando.** Leo el mando directamente desde `InControl.InputManager.Devices`, el dispositivo elegido para el Jugador 2. Para que ese mando no mueva también al Jugador 1, desconecto ese dispositivo de las acciones del Jugador 1 (quitarlo de los dispositivos que escuchan `inputActions`) mientras dura el PvP, y lo devuelvo al salir.
- **Jugador 2 con segundo teclado.** Windows junta todos los teclados en uno, así que dos teclados normales mandan las mismas teclas. Con Keyboard Splitter (`D:\Utilidades\KeyboardSplitter.exe` en Hestia) el segundo teclado se presenta como un mando virtual, y entonces se trata igual que el caso del mando. Esta forma de funcionar de Keyboard Splitter queda pendiente de confirmar en Hestia.
- **Jugador 1** sigue con el teclado y los controles configurados en el juego.
- En los menús, `Pad` hoy acepta cualquier dispositivo. En la selección del PvP cada jugador elige su luchador con su propio dispositivo.

### 3.3 Daño entre jugadores

- **Jugador 2 golpea al Jugador 1.** Los golpes del Jugador 2 llevan `HeroHit`, que solo mira la capa 11. Añado al Jugador 2 una marca para que sus `HeroHit` también detecten a la Hornet (capa del jugador) y le apliquen `HeroController.TakeDamage`, con el ajuste de daño de VS Mode.
- **Jugador 1 golpea al Jugador 2.** El cuerpo del Jugador 2 está en la capa 14 y no tiene `HealthManager`. Le añado un `HealthManager` propio con la vida elegida y lo pongo en una capa que los golpes del Jugador 1 detecten, o amplío la detección de `HeroHit` y de la aguja de Hornet para reconocer al Jugador 2.
- **Vida.** Cada jugador tiene su vida, configurable, con el mismo criterio de máscaras de VS Mode. El HUD muestra la vida del Jugador 1 a la izquierda y la del Jugador 2 a la derecha, con el estilo del juego.
- Evito el daño propio: cada golpe ignora a su dueño.

### 3.4 Arena

- Añado en la selección una opción «PvP local». En ese modo la arena se carga sin jefes: se omite la aparición de oponentes en `Game.Begin` y `PrepareArena`, y se desactivan los aliados.
- El Jugador 1 aparece en un lado de la arena y el Jugador 2 en el otro, usando las medidas de `Game.Measure` y `ArenaSpace`.

### 3.5 Cámara

- La cámara sigue a Hornet. En PvP añado un punto de seguimiento invisible colocado en el punto medio entre los dos jugadores, y hago que la cámara lo siga.
- Si los jugadores se alejan, alejo la cámara hasta un límite para que ambos queden en pantalla, siempre dentro de los bordes de la arena.

### 3.6 Condición de victoria

- Gana quien deja al otro sin vida. Cuando cae el Jugador 1 se usa el flujo de `Defeat`; cuando cae el Jugador 2 se reproduce su caída y se cierra la ronda.
- Al terminar, la pausa ofrece revancha, cambiar luchadores o salir, igual que hoy.

## 4. Fases

1. Preparar el proyecto: crear `VSMode.csproj` desde el código descompilado, con referencias a las DLL del juego y de BepInEx, y comprobar que compila y que el DLL resultante se comporta igual que el 0.27.0 original.
2. Entrada del Jugador 2: lector de mando, separación del mando del Jugador 1 y prueba con Keyboard Splitter.
3. Cuerpo del Jugador 2: `Costume.Stand` con modo humano, movimiento básico y entrada propia.
4. Ataques del Jugador 2: golpes normales, cargados y habilidades de cada luchador, empezando por Hornet y Lace.
5. Daño cruzado y vida propia del Jugador 2.
6. Modo «PvP local» en la selección, arena sin jefes y posiciones iniciales.
7. Cámara compartida, HUD de dos vidas y condición de victoria.
8. Pruebas con mando y con segundo teclado, y ajuste de equilibrio.

## 5. Riesgos principales

- **Código descompilado.** Falta el proyecto original. El código descompilado puede tener detalles que impidan compilar tal cual (nombres generados, expresiones reconstruidas), y habrá que corregirlos hasta que compile.
- **Acoplamiento con Hornet.** `Shell` usa `HeroController.instance`, `PlayerData` y `Shell.Keys` de forma global en muchos puntos. Separar al Jugador 2 de esos globales es la parte más delicada.
- **Diferencias por luchador.** Cada luchador tiene su propia clase de ataques, y algunos llaman a métodos de Hornet. Cada uno necesita revisión.
- **Entrada compartida.** Si el mando del Jugador 2 sigue conectado a las acciones del juego, moverá también al Jugador 1. La separación depende de InControl y hay que probarla con el mando real.
- **Colisiones y capas.** Cambiar la capa del Jugador 2 puede afectar al choque con el suelo o con otros golpes. Hay que probarlo en cada arena.
- **Cámara.** Alejar la cámara en arenas pequeñas o con límites de cámara propios puede mostrar zonas vacías.
- **Versión del juego.** Ver el punto 6.

## 6. Versión del juego

VS Mode 0.27.0 indica en Thunderstore que está hecho para Silksong 1.1.33502. Hestia tiene la 1.1.33404.

- El DLL no comprueba la versión de Silksong. Solo avisa cuando la versión de Hollow Knight instalada queda fuera de las conocidas.
- La 1.1.33502 salió el 22 de diciembre de 2026 como parche pequeño de correcciones (escalado de vida de Dreadclaw, Karmelita, Deep Pearl, Crestas y otros arreglos menores).
- Para compilar solo hacen falta las DLL de la instalación local, así que la compilación en Hestia usa las de la 1.1.33404.
- Para ejecutar, lo esperable es que funcione en la 1.1.33404 porque el parche es menor y el mod usa miembros estables del juego. Queda pendiente de confirmar probando el mod original 0.27.0 en Hestia antes de empezar los cambios.

## 7. Qué hace falta en Hestia

1. Silksong en `D:\Juegos\Hollow Knight Silksong`, con BepInExPack Silksong 1.0.3 y UnitySceneRepacker 0.3.1 instalados, y VS Mode 0.27.0 para comparar.
2. SDK de .NET 8 o superior (el código usa C# 14, que pide el SDK de .NET 10).
3. Referencias para compilar, tomadas de la instalación:
   - `D:\Juegos\Hollow Knight Silksong\Hollow Knight Silksong_Data\Managed\`: `Assembly-CSharp.dll`, `Assembly-CSharp-firstpass.dll`, `PlayMaker.dll`, `TeamCherry.TK2D.dll`, `TeamCherry.Localization.dll`, `TeamCherry.SharedUtils.dll`, `Newtonsoft.Json.dll`, `Unity.Addressables.dll`, `Unity.ResourceManager.dll`, `UnityEngine.dll`, `UnityEngine.CoreModule.dll`, `UnityEngine.Physics2DModule.dll`, `UnityEngine.InputLegacyModule.dll`, `UnityEngine.IMGUIModule.dll`, `UnityEngine.UI.dll`, `UnityEngine.UIModule.dll`, `UnityEngine.TextRenderingModule.dll`, `UnityEngine.AudioModule.dll`, `UnityEngine.AnimationModule.dll`, `UnityEngine.ParticleSystemModule.dll`, `UnityEngine.AssetBundleModule.dll`, `UnityEngine.ImageConversionModule.dll`, `UnityEngine.JSONSerializeModule.dll`.
   - `D:\Juegos\Hollow Knight Silksong\BepInEx\core\`: `BepInEx.dll`, `0Harmony.dll`.
   - `D:\Juegos\Hollow Knight Silksong\BepInEx\plugins\`: `UnitySceneRepacker.Plugin.dll`, `UnitySceneRepacker.Addressables.dll`.
4. Compilar con `dotnet build VSMode.csproj -c Release -p:GameDir="D:\Juegos\Hollow Knight Silksong"`, con las rutas de referencia apuntando a esas carpetas.
5. Copiar `VSMode.dll` a `D:\Juegos\Hollow Knight Silksong\BepInEx\plugins\VSMode\` y lanzar el juego con mods.
6. Para probar: el mando del amigo, o un segundo teclado con Keyboard Splitter. Revisar `BepInEx\LogOutput.log` si algo falla.
