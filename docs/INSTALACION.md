# Manual de instalación

Este manual describe cómo descargar, abrir, configurar y compilar **TFG-Videogame-SmartContracts-Training**. Se ha elaborado mediante revisión estática de los archivos del proyecto y de los archivos versionados con Git, contrastando las referencias de recursos con los `.meta` locales y los paquetes disponibles en la caché. No certifica una importación limpia, una ejecución ni una compilación en todas las plataformas.

La configuración de referencia es **Unity 2022.3.62f3**, revisión `96770f904ca7`, según [`ProjectVersion.txt`](../ProjectSettings/ProjectVersion.txt). Mantén esa versión para reproducir el entorno; una migración de editor debe probarse por separado.

## Índice

1. [Requisitos](#1-requisitos)
2. [Descarga desde GitHub](#2-descarga-desde-github)
3. [Primera apertura e importación](#3-primera-apertura-e-importación)
4. [Primera partida como invitado](#4-primera-partida-como-invitado)
5. [Configuración de wallet](#5-configuración-de-wallet)
6. [Configuración del guardado remoto](#6-configuración-del-guardado-remoto)
7. [Compilación](#7-compilación)
8. [Comprobaciones y pruebas](#8-comprobaciones-y-pruebas)
9. [Resolución de problemas](#9-resolución-de-problemas)
10. [Incidencias detectadas en el repositorio](#10-incidencias-detectadas-en-el-repositorio)
11. [Mapa del proyecto y mantenimiento](#11-mapa-del-proyecto-y-mantenimiento)

## 1. Requisitos

| Requisito | Cuándo se necesita |
| --- | --- |
| Unity Hub y una licencia de Unity válida para tu uso | Para instalar y utilizar el editor. |
| Unity Editor **2022.3.62f3** | Para abrir, ejecutar y compilar el proyecto. |
| Conexión a Internet | Para instalar el editor, resolver paquetes y utilizar los servicios de wallet y persistencia. |
| Git | Si descargas mediante `git clone`; con Download ZIP no es necesario. |
| Módulo de compilación de la plataforma elegida | Para generar un ejecutable para esa plataforma. |
| IDE con soporte C# y Unity | Opcional, para editar código. Hay integraciones de Visual Studio y Rider en el manifiesto. |
| Wallet compatible con Reown, por ejemplo MetaMask | Opcional, para probar la conexión y el acceso con guardado remoto. |
| Client ID de thirdweb y Project ID de Reown | Para configurar una integración de wallet propia. |
| Backend compatible con la API de persistencia | Para guardar y recuperar partidas con wallet. |

Descarga la versión exacta desde la [página oficial de Unity 2022.3.62f3](https://unity.com/releases/editor/whats-new/2022.3.62f3), que ofrece la instalación mediante Hub. Instala únicamente los módulos de las plataformas que vayas a utilizar.

El repositorio no define unos mínimos de RAM, GPU o espacio total de importación medidos. Reserva espacio para el editor, su caché y `Library`, además de los archivos descargados. El tamaño de Git por sí solo no representa el espacio final.

No hay un paso de `npm install`, `pip install`, NuGet o instalación de Solidity para abrir este cliente. Unity descarga los paquetes UPM y el repositorio incluye los complementos importados. La CLI de OpenUPM y Node.js tampoco son necesarios: el registro ya está configurado en el manifiesto.

## 2. Descarga desde GitHub

### Opción A: Git

Ejecuta en una terminal:

```bash
git clone https://github.com/mariolopp/TFG-Videogame-SmartContracts-Training.git
cd TFG-Videogame-SmartContracts-Training
```

### Opción B: archivo ZIP

En [el repositorio de GitHub](https://github.com/mariolopp/TFG-Videogame-SmartContracts-Training), utiliza **Code > Download ZIP** y extrae todo su contenido antes de abrirlo en Unity.

La carpeta que debes seleccionar en Hub contiene:

```text
TFG-Videogame-SmartContracts-Training/
├── Assets/
├── Packages/
│   ├── manifest.json
│   └── packages-lock.json
└── ProjectSettings/
    └── ProjectVersion.txt
```

Conserva todos los archivos `.meta`: contienen los identificadores con los que Unity relaciona escenas, scripts, imágenes y prefabs. No hace falta descargar `Library`, `Temp`, `Logs`, `UserSettings`, `.sln` ni `.csproj`; Unity los genera. No se han encontrado submódulos ni reglas de Git LFS en la configuración versionada revisada.

## 3. Primera apertura e importación

1. Abre **Unity Hub** y comprueba que **2022.3.62f3** aparece entre los editores instalados.
2. En **Projects**, utiliza la opción de añadir un proyecto desde disco y selecciona su carpeta raíz.
3. Ábrelo con esa versión. Espera a que termine la importación y la compilación de scripts.
4. En **Window > Package Manager**, selecciona **In Project** y revisa que no haya paquetes con error. No actualices todos los paquetes durante esta primera apertura.
5. Abre **Window > General > Console** y resuelve los errores rojos antes de ejecutar el juego.
6. Revisa las incidencias de recursos y escenas de la [sección 10](#10-incidencias-detectadas-en-el-repositorio).

Unity restaura las dependencias a partir de [`manifest.json`](../Packages/manifest.json) y [`packages-lock.json`](../Packages/packages-lock.json). El [inventario completo](DEPENDENCIAS.md) distingue los paquetes directos, transitivos y los complementos incluidos en `Assets`.

El registro adicional esperado en **Edit > Project Settings > Package Manager > Scoped Registries** es:

| Campo | Valor |
| --- | --- |
| Name | `OpenUPM` |
| URL | `https://package.openupm.com` |
| Scope | `com.reown` |
| Scope | `com.nethereum` |

Estos valores ya están guardados en el proyecto. Reown AppKit está fijado a **1.5.1**. No es necesario volver a importar thirdweb: su SDK **6.1.2** está incluido en `Assets/Thirdweb`. La [documentación oficial de Reown](https://docs.reown.com/appkit/unity/core/installation) explica el registro de OpenUPM; para reproducir este repositorio, conserva sus versiones fijadas.

Comprueba también estos ajustes existentes:

| Ajuste | Configuración encontrada |
| --- | --- |
| Player > Other Settings > Active Input Handling | **Both** (`activeInputHandler: 2`). Se utiliza `UnityEngine.Input` y también el nuevo Input System en la UI. |
| Player > Other Settings > Scripting Define Symbols, Standalone | `THIRDWEB_REOWN`. |
| Graphics > Scriptable Render Pipeline Settings | `Assets/Settings/UniversalRP.asset`. |
| Renderizado | URP **14.0.12**, con renderizadores 2D en `Assets/Settings`. |
| Color Space | **Linear** en la configuración revisada; consulta la observación de compatibilidad de Reown en la sección 10. |

Los recursos de TextMesh Pro, incluidas las fuentes y los ajustes, ya están incluidos. Importa **TMP Essential Resources** solo si Unity indica que realmente faltan y revisa los cambios resultantes en las fuentes personalizadas.

## 4. Primera partida como invitado

1. Abre **`Assets/Scenes/MainMenu.unity`** desde la ventana Project.
2. Pulsa **Play** y enfoca la ventana **Game**.
3. Selecciona **Jugar sin wallet**. Esta opción inicia una partida sin leer ni escribir datos del backend.
4. Una partida nueva entra directamente en **BlockMiner**. Al terminar, continúa en el mapa **MainScene**; los minijuegos se desbloquean en orden: BlockMiner, PoolTrader y ContractApprover.
5. Comprueba los botones, el audio y el cambio de idioma desde el menú.

En el mapa, el movimiento usa los ejes `Horizontal` y `Vertical` del Input Manager. La interacción con los puestos admite **Espacio** o **Enter**. ContractApprover utiliza **Espacio** para revelar, **flecha derecha** para aprobar y **flecha izquierda** para rechazar.

Empieza por MainMenu: crea gestores persistentes como `AssetsManager`, necesarios para el flujo normal. Abrir directamente otro minijuego puede dejar sin inicializar parte de la interfaz o de la progresión.

El modo invitado mantiene la partida en memoria y no la recupera en una nueva sesión. La preferencia de idioma se almacena localmente con `PlayerPrefs`. Las bibliotecas de thirdweb y Reown siguen formando parte de la compilación y pueden inicializarse desde el menú; no se eliminan por seleccionar invitado.

## 5. Configuración de wallet

Esta parte es opcional para probar el juego como invitado. El menú ya contiene instancias de **ThirdwebManager** y **Reown AppKit**, además del componente **WalletConnector**, en el objeto **ConnectManager**.

### thirdweb

1. Crea un proyecto/API key en el panel de thirdweb mediante el enlace **Create API Key** de ThirdwebManager.
2. En MainMenu, selecciona **ThirdwebManager** y asigna tu **Client ID** en el Inspector.
3. Comprueba el **Bundle ID** para las compilaciones nativas y autoriza los identificadores o dominios correspondientes en tu configuración de thirdweb. El componente obtiene `Application.identifier` cuando su Bundle ID está vacío.
4. Mantén **Initialize On Awake** habilitado para el flujo actual.
5. Guarda la escena fuera del modo Play.

Utiliza el identificador destinado al cliente. No introduzcas una Secret Key de servidor en la escena. Los campos del componente están descritos en la [documentación de ThirdwebManager v6](https://portal.thirdweb.com/unity/v6/thirdwebmanager).

### Reown / WalletConnect

1. Crea tu proyecto en el panel de Reown, enlazado desde su [documentación de configuración](https://docs.reown.com/appkit/unity/core/installation).
2. Abre [`WalletConnector.cs`](../Assets/Scripts/Wallet/WalletConnector.cs), método `ConnectExternalWallet()`.
3. Sustituye el valor del argumento `projectId` de `new ReownOptions(...)` por tu **Project ID**. Actualmente está escrito directamente en código; no hay un archivo `.env` que lo sustituya.
4. En MainMenu > **ConnectManager > WalletConnector**, conserva **External Wallet Provider = ReownWallet** y revisa **Chain Id**.
5. Comprueba que **Reown AppKit** siga presente en la escena y que `THIRDWEB_REOWN` esté definido para la plataforma activa.
6. Ejecuta desde MainMenu, pulsa conectar y sigue el diálogo o QR en una wallet compatible.

La escena y el script contienen identificadores de los servicios utilizados por el proyecto original. Su disponibilidad, permisos y cuotas dependen de sus propietarios; configura los tuyos para una instalación independiente.

Hay dos redes distintas en el código actual:

| Operación | Chain ID encontrado |
| --- | --- |
| Conexión de `WalletConnector` en MainMenu | `1`, Ethereum Mainnet. |
| Consulta del saldo en `ShowWalletInfo()` | `421614`, Arbitrum Sepolia. |

Si quieres usar la misma red en ambos pasos, ajusta **Chain Id** y el argumento de `wallet.GetBalance(421614)` de forma coherente. Esta diferencia puede mostrar un saldo distinto del esperado; no es un error de instalación de Unity.

El acceso persistente utiliza una firma de mensaje con `PersonalSign`. Los scripts del juego revisados no requieren desplegar contratos ni enviar transacciones para jugar o guardar. No hace falta financiar una wallet para ese flujo de firma y consulta.

El botón asociado a `WalletConnector.Authenticate()` ejecuta una demostración de firma y comprobación local. La sesión que permite guardar se establece desde **Jugar**, mediante `PersistenceLogin.LoginWithActiveWalletAsync()`. El mensaje de éxito de la demostración local no confirma que el backend haya cargado la partida.

## 6. Configuración del guardado remoto

El cliente utiliza un servicio HTTP externo con esta URL en [`PlayerDataService.cs`](../Assets/Scripts/Persistence/PlayerDataService.cs):

```text
https://game-persistence.tutorialblockchain.workers.dev
```

`PlayerDataService` se crea automáticamente antes de cargar la primera escena. No hace falta añadirlo a mano. Para usar un servicio propio, modifica la constante `BackendUrl`.

**El backend no está incluido en este repositorio.** No se han encontrado su código, `package.json`, configuración de Wrangler, esquema de base de datos ni instrucciones de despliegue. La mención a `backend/src/message.js` en un comentario describe una dependencia externa, no un archivo disponible aquí. Instalar Node.js o ejecutar `wrangler dev` por sí solo no crea este servicio.

La disponibilidad del Worker existente no se ha probado. Para independizar el guardado, consigue el proyecto del servidor o implementa un servicio con el contrato que utiliza [`PlayerDataApi.cs`](../Assets/Scripts/Persistence/Core/PlayerDataApi.cs):

| Método y ruta | Petición | Respuesta esperada por el cliente |
| --- | --- | --- |
| `POST /auth` | JSON con `address`, `issuedAt` y `signature`. | JSON `{"token":"..."}` y estado HTTP 2xx. |
| `GET /state` | Cabecera `Authorization: Bearer <token>`. | JSON con `bags` y `buildingProgress`, estado 2xx. |
| `PUT /state` | Misma autorización y JSON con el estado completo. | JSON con `bags` y `buildingProgress`, estado 2xx. |

Ejemplo del estado:

```json
{
  "bags": 10,
  "buildingProgress": 0.2
}
```

`bags` es un entero no negativo y `buildingProgress` está entre 0 y 1. Para un jugador nuevo, el servidor debe devolver un estado inicial válido: el cliente trata un 404 como rechazo, no como una partida nueva.

El mensaje de acceso se construye en [`PersistenceModel.cs`](../Assets/Scripts/Persistence/Core/PersistenceModel.cs) y debe coincidir exactamente en el servidor, incluidos saltos de línea, dirección normalizada en minúsculas y marca temporal Unix en segundos:

```text
Sign in to MyGame
Address: <dirección normalizada>
Issued at: <segundos Unix>
This signature does not send a transaction or cost gas.
```

El servidor debe verificar la firma EIP-191 y asociar el token a la dirección del jugador. El contrato del cliente no permite deducir qué almacenamiento utiliza el servidor, ni su caducidad de tokens o su política de validez temporal de firmas.

Para WebGL, el servidor debe permitir el origen de la web mediante CORS, responder a las preflight `OPTIONS` y admitir `GET`, `POST`, `PUT`, `Content-Type` y `Authorization`. Para pruebas con un servidor local ya disponible, puede usarse `http://127.0.0.1:8787` en el editor y habilitar temporalmente las descargas HTTP en Player Settings. En un móvil, `127.0.0.1` identifica al propio móvil; utiliza una dirección accesible desde el dispositivo. Una web servida por HTTPS necesita un backend HTTPS para evitar contenido mixto.

Si se cancela la firma o falla la autenticación/carga, el menú permite continuar sin guardar. Las solicitudes tienen un timeout de 8 segundos y el núcleo reintenta errores temporales hasta cuatro intentos, con esperas de 1, 2 y 4 segundos. El guardado al cerrar es de cortesía y puede no completarse: comprueba el progreso mediante los puntos de guardado del juego y una nueva sesión.

## 7. Compilación

### Escenas y ajustes comunes

Antes de compilar, abre **File > Build Settings** y comprueba estas escenas habilitadas y en este orden:

| Índice | Escena |
| --- | --- |
| 0 | `Assets/Scenes/MainMenu.unity` |
| 1 | `Assets/Scenes/MainScene.unity` |
| 2 | `Assets/Scenes/BlockMiner.unity` |
| 3 | `Assets/Scenes/PoolTrader.unity` |
| 4 | `Assets/Scenes/ContractApprover.unity` |

Corrige la entrada de BlockMiner como se explica en la sección 10. Si falta alguna escena, arrástrala desde Project o ábrela y pulsa **Add Open Scenes**. Los nombres deben coincidir con los utilizados por `SceneManager.LoadScene()`.

Selecciona la plataforma, instala su módulo desde Hub si hace falta y pulsa **Switch Platform**. Para utilizar la wallet, comprueba `THIRDWEB_REOWN` en **Player > Other Settings > Scripting Define Symbols** de esa plataforma: en los archivos revisados solo está definido para **Standalone**.

### Escritorio

Selecciona **PC, Mac & Linux Standalone**, el sistema de destino y la arquitectura. Usa **Build** o **Build And Run** y guarda la salida en `Builds/<plataforma>`, una carpeta ignorada por Git. Distribuye toda la salida generada por Unity, incluidos los directorios de datos.

No se ha validado aquí una matriz de compilaciones para Windows, macOS y Linux. La lista de plataformas de la documentación de Reown consultada no incluye Linux: comprueba por separado el flujo con wallet en ese sistema. El modo invitado no necesita conectar con Reown.

### WebGL

1. Instala **WebGL Build Support** para el editor exacto.
2. Cambia a **WebGL**, revisa el define de Reown y compila en `Builds/WebGL`.
3. Utiliza **Build And Run** o sirve la salida con un servidor HTTP/HTTPS. No abras `index.html` mediante `file://`.
4. Configura el dominio permitido en los servicios externos y CORS en el backend si vas a usar wallet y guardado.
5. Revisa la compresión y las cabeceras de tu hosting. El proyecto tiene desactivado **Decompression Fallback**; el servidor debe enviar las cabeceras adecuadas a los archivos comprimidos generados.

Consulta las [instrucciones de despliegue WebGL de Unity 2022.3](https://docs.unity3d.com/2022.3/Documentation/Manual/webgl-deploying.html). Los complementos WebGL de entrada, copia al portapapeles y parcheo de hilos ya están incluidos; su presencia no sustituye la prueba de una compilación real.

### Android

Instala **Android Build Support**, **Android SDK & NDK Tools** y **OpenJDK** desde Hub para esta versión. El proyecto ya incluye External Dependency Manager **1.2.183**, `androidx.browser:browser:1.4.0` y sus archivos Android resueltos. Si faltan dependencias, revisa **Assets > External Dependency Manager > Android Resolver** antes de añadir otras copias manualmente.

Revisa el identificador de aplicación y los redirects para el flujo de wallet que vayas a probar. [`AndroidManifest.xml`](../Assets/Plugins/Android/AndroidManifest.xml) conserva el esquema de ejemplo `com.thirdweb.unitysdk`; debe concordar con la configuración de redirect del flujo utilizado. La configuración versionada indica un mínimo Android API 22 y arquitectura ARMv7; estos valores no certifican compatibilidad con todos los SDK ni con los requisitos de distribución de una tienda.

### iOS y complementos de macOS

Para iOS necesitas el módulo de Unity correspondiente y macOS con Xcode para compilar el proyecto exportado. Los puentes nativos están en `Assets/Thirdweb/Plugins/iOS`. En macOS se incluye `libMacBrowser.dylib`; si necesitas reconstruirlo, consulta el [README del complemento](../Assets/Thirdweb/Plugins/macOS/README.md).

Android, iOS y WebGL requieren pruebas específicas de entrada, interfaz, wallet y red. La presencia de sus complementos en el repositorio no garantiza que una compilación esté lista para distribución.

## 8. Comprobaciones y pruebas

### Prueba funcional después de instalar

- [ ] Unity abre el proyecto con 2022.3.62f3 y Package Manager termina sin errores.
- [ ] Console no contiene errores de compilación ni excepciones al iniciar MainMenu.
- [ ] Jugar sin wallet abre BlockMiner, permite terminarlo y volver al mapa.
- [ ] Se desbloquean PoolTrader y después ContractApprover al avanzar.
- [ ] Se muestran los diálogos, fuentes, imágenes, audio y textos en español e inglés.
- [ ] La compilación elegida comienza en MainMenu y puede cargar las cinco escenas.
- [ ] Si se configura wallet: conecta, firma desde Jugar y carga una sesión persistente.
- [ ] Con una sesión persistente: completa un punto de guardado, vuelve a entrar con la misma wallet y comprueba bolsas y progreso de la estatua.
- [ ] Prueba otra wallet y comprueba que carga su propia partida.

### Pruebas automatizadas incluidas

Abre **Window > General > Test Runner**, elige **EditMode** y ejecuta las pruebas de **Game.Persistence.Tests**.

[`PlayerPersistenceTests.cs`](../Assets/Tests/EditMode/PlayerPersistenceTests.cs) contiene ocho pruebas sobre separación de jugadores, cambio de wallet durante un guardado, normalización de direcciones, invitado, servidor caído, firma rechazada, idempotencia y reintentos. Utilizan dobles de API y wallet; no necesitan fondos ni acceso al Worker y no verifican la conexión real de Reown.

Para automatizarlas, con el editor del proyecto cerrado, adapta la ruta del ejecutable y ejecuta desde la raíz. Ejemplo para una instalación habitual de Unity en Linux:

```bash
mkdir -p Logs
"$HOME/Unity/Hub/Editor/2022.3.62f3/Editor/Unity" \
  -batchmode -nographics \
  -projectPath "$PWD" \
  -runTests -testPlatform EditMode \
  -testResults "$PWD/Logs/editmode-results.xml" \
  -logFile "$PWD/Logs/editmode.log"
```

Comprueba tanto el XML como el log. En esta revisión documental no se han ejecutado esas pruebas, una importación limpia ni una compilación.

## 9. Resolución de problemas

| Síntoma | Comprobación y acción |
| --- | --- |
| Hub propone una versión distinta | Selecciona 2022.3.62f3 según `ProjectVersion.txt`. |
| No se resuelven Reown o Nethereum | Revisa Internet, acceso a `package.openupm.com`, los dos scopes y los archivos de `Packages`. |
| Errores de Vector Graphics | El lock fija `com.unity.vectorgraphics` a `2.0.0-preview.24`; comprueba que se haya restaurado. |
| `Reown wallet support is not enabled` | Añade `THIRDWEB_REOWN` a los defines de la plataforma activa. |
| `Reown AppKit not found in scene` | Abre MainMenu y comprueba su instancia del prefab de AppKit; no añadas duplicados si ya existe. |
| `ClientId must be set` o servicios de thirdweb rechazados | Asigna tu Client ID y revisa las restricciones de dominio o identificador. |
| Hay tipos o assemblies duplicados de Newtonsoft/Nethereum | Conserva inicialmente los archivos y `.meta` originales; comprueba si se importó otro SDK o DLL manualmente. Las versiones UPM y las bibliotecas incluidas deben revisarse juntas. |
| No funciona teclado, ratón o UI | Enfoca Game, comprueba EventSystem y mantén Active Input Handling en Both. |
| `AssetsUI: no hay AssetsManager en escena` | Detén Play y empieza desde MainMenu. |
| `NullReferenceException` en los diálogos | Revisa `overlayBackground` en DialogManager y las referencias ausentes de la sección 10. |
| Materiales rosas o iluminación incorrecta | Comprueba URP 14.0.12 y la asignación de UniversalRP en Graphics. |
| Falta un sprite o una fuente | Revisa sus `.meta`, las incidencias de recursos y la importación de TextMesh Pro. |
| BlockMiner no carga o Build Settings muestra una escena inválida | Elimina su entrada de Build Settings y vuelve a añadir la escena actual. |
| La wallet conecta pero no se guarda | Entra con Jugar y completa la firma de persistencia; revisa `/auth`, `/state` y los mensajes de `[Persistencia]`. |
| El saldo no coincide con la red de conexión | Revisa la diferencia entre chain IDs 1 y 421614. |
| Fallos HTTP solo en el navegador | Revisa CORS, HTTPS, contenido mixto y la consola de desarrollo del navegador. |
| WebGL no abre o falla al descomprimir | Utiliza un servidor web y ajusta sus cabeceras de compresión; prueba Build And Run. |

Si sospechas una caché de importación dañada, cierra Unity y mueve `Library` fuera de la carpeta del proyecto como copia temporal; al reabrir, Unity la regenerará. Esto fuerza una importación completa y puede tardar. Conserva `Assets`, sus `.meta`, `Packages` y `ProjectSettings`.

## 10. Incidencias detectadas en el repositorio

Estos hallazgos proceden de los archivos revisados. Se documentan para que una persona que descargue el proyecto pueda reconocerlos y para que el mantenedor pueda corregirlos; esta revisión no modifica escenas, prefabs ni código del juego.

| Hallazgo | Evidencia e impacto | Acción recomendada |
| --- | --- | --- |
| GUID antiguo de BlockMiner en Build Settings | `EditorBuildSettings.asset` usa `39d071d1501b7508583fd34cde6678f9`, mientras que el `.meta` actual tiene `d56dc6e03f6df8a4ca0e583282eb92ca`. La ruta sí coincide. | Quita y vuelve a añadir BlockMiner en Build Settings, conserva su posición y guarda la configuración. |
| Dependencia de un recurso ignorado por Git | El GUID `794f0e9f14d08e0429b8fcc936e4e6b9` aparece en `overlayBackground` de DialogueOverlay y de PoolTrader. En la copia local corresponde a `Assets/Cartoon_Texture_Pack/_MaterialLibrary/Presentation_Sphere.FBX`, dentro de una carpeta excluida por `.gitignore`. | Reasigna el campo a un GameObject de fondo adecuado e incluido en el proyecto. DialogManager accede a él sin comprobar null en varios puntos, por lo que puede provocar excepciones. Si se decide distribuir el recurso original, revisa primero sus condiciones y conserva sus `.meta`. |
| Sprite no localizado | GUID `2228e8ce650f975fc8cd997133d7a90f` en el campo `m_Sprite` de DialogueOverlay y endScreen. No se ha encontrado un `.meta` correspondiente en Assets ni en los paquetes de la caché revisada. | Recupera el sprite con su `.meta` original o asigna otro sprite incluido desde el Inspector. |
| Otro sprite no localizado | GUID `293ea99364d49ac99a6817f4118dfb77` en `Stand.prefab`, campo `m_Sprite`. | Recupera o reasigna el sprite y comprueba las instancias del puesto en el mapa. |
| Servicios configurados con IDs del proyecto original | Client ID serializado en MainMenu y Project ID de Reown dentro de WalletConnector. | Usa identificadores propios para una instalación independiente. |
| Backend externo sin código de servidor | Solo se incluye el cliente de `game-persistence.tutorialblockchain.workers.dev`. | Facilita el repositorio del backend o implementa el contrato descrito en la sección 6; mientras tanto, utiliza invitado. |
| Define de wallet limitado a Standalone | `scriptingDefineSymbols` solo declara `THIRDWEB_REOWN` para Standalone. | Añádelo en las otras plataformas donde se vaya a probar la wallet. |
| Redes diferentes para conectar y consultar saldo | Chain Id 1 en la escena; `GetBalance(421614)` en código. | Decide la red de prueba y alinea ambos valores si corresponde. |
| Color Space Linear y requisito documentado de Reown | El proyecto guarda Linear; la documentación de instalación de Reown consultada pide Gamma. | Si hay problemas visuales en AppKit, contrasta la compatibilidad de 1.5.1 y prueba Gamma en una copia, revisando también el aspecto del juego. No se ha comprobado un fallo visual en ejecución. |
| Restos locales que no representan dependencias publicadas | Hay proyectos de solución generados para Fungus, pero no una carpeta Fungus ni referencias `using Fungus` en los scripts del juego revisados. | No instales Fungus solo por esos `.csproj`; regenera la solución desde Unity si el IDE conserva referencias antiguas. |

La comparación con la caché permitió resolver referencias a scripts y shaders de Unity que no están en `Assets`. Los GUID anteriores son los que permanecen sin resolver en el contenido versionado revisado; una comprobación estática no detecta todos los posibles campos sin asignar ni sustituye la inspección visual en Unity.

## 11. Mapa del proyecto y mantenimiento

| Ruta | Responsabilidad |
| --- | --- |
| `Assets/Scripts/Menu Inicio` | Menú, acceso como invitado, acceso persistente y ayuda. |
| `Assets/Scripts/MainSceneScripts` | Movimiento, cámara, puestos y estatua en el mapa. |
| `Assets/Scripts/Minijuego 1 - BlockMiner` | Lógica e interfaz del primer minijuego. |
| `Assets/Scripts/Minijuego 2 - PoolTrader` | Simulación y configuración del segundo minijuego. |
| `Assets/Scripts/Minijuego 3 - ContractAprover` | Contratos, transacciones de ejemplo y tercer minijuego. El nombre de la carpeta conserva esa grafía. |
| `Assets/Scripts/Localization` | Selección de idioma y traducciones de la interfaz. |
| `Assets/Scripts/Wallet` | Conexión externa y demostración de firma. |
| `Assets/Scripts/Persistence` | Integración con thirdweb y servicio de persistencia del juego. |
| `Assets/Scripts/Persistence/Core` | API HTTP y núcleo de persistencia, assembly `Game.Persistence`. |
| `Assets/Scripts/Managers` | Audio, activos, transiciones y progresión. |
| `Assets/Scripts/UI` | Diálogos, tutoriales y textos JSON. |
| `Assets/Resources/Help` | Contenido de ayuda cargado mediante `Resources.Load`. |
| `Assets/Thirdweb` y `Assets/Plugins/Android` | SDK, bibliotecas administradas y complementos nativos incluidos. |
| `Assets/TextMesh Pro` | Fuentes, materiales y recursos de texto. |
| `Assets/Audio`, `Assets/Sprites`, `Assets/Videos`, `Assets/LPC Terrains`, `Assets/tiles` | Recursos del juego y vídeo de título. |
| `Assets/Settings` | Pipeline URP y renderizadores. |
| `Assets/Tests/EditMode` | Pruebas de persistencia con NUnit. |

Para publicar una revisión reproducible en GitHub, conserva `Assets` con sus `.meta`, `Packages/manifest.json`, `Packages/packages-lock.json`, `ProjectSettings` y esta documentación. Revisa los cambios del lock cuando actualices un paquete y valida la instalación desde una copia limpia, sin aprovechar el `Library` del equipo de desarrollo.

El inventario de [DEPENDENCIAS.md](DEPENDENCIAS.md) registra las versiones revisadas. Si cambian el editor, los paquetes, los servicios o las plataformas, actualiza también este manual. Consulta [`LICENSE`](../LICENSE) y las condiciones de los terceros antes de redistribuir sus recursos.
