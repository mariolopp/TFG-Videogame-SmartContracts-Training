# Inventario de dependencias

Inventario de la configuración revisada del repositorio. Las versiones UPM proceden de [`manifest.json`](../Packages/manifest.json) y [`packages-lock.json`](../Packages/packages-lock.json). Las bibliotecas de `Assets` se han contrastado con `git ls-files`; las carpetas locales ignoradas no se consideran contenido que vaya a recibir quien descargue GitHub.

Este documento enumera dependencias declaradas y distribuidas. Que un paquete figure en el manifiesto no demuestra que todas sus funciones se utilicen durante una partida. Para instalar el proyecto, sigue el [manual](INSTALACION.md).

## Entorno y restauración

- **Unity Editor:** 2022.3.62f3, revisión `96770f904ca7`.
- **UPM:** gestor de paquetes integrado en Unity; restaura los registros de Unity y OpenUPM.
- **Registro de Unity:** `https://packages.unity.com`.
- **Registro OpenUPM:** `https://package.openupm.com`, scopes `com.reown` y `com.nethereum`.
- **Git:** herramienta de descarga opcional; no se han encontrado paquetes UPM de origen Git, dependencias de rutas locales, submódulos ni filtros LFS declarados en los archivos de configuración revisados.

El manifiesto declara **44 dependencias directas**. El lock contiene **75 entradas**: las directas y **31 transitivas**. Las entradas `builtin` se suministran con el editor; no se instalan mediante un gestor del sistema.

## Paquetes directos de herramientas y bibliotecas

| Paquete | Versión fijada | Función |
| --- | --- | --- |
| `com.reown.appkit.unity` | `1.5.1` | Interfaz y conexión de wallets externas con Reown. |
| `com.unity.cinemachine` | `2.10.5` | Cámara del mapa y enfoque de puestos y estatua. |
| `com.unity.collab-proxy` | `2.7.1` | Integración de Unity Version Control; no exige utilizar ese servicio para clonar con Git. |
| `com.unity.feature.2d` | `2.0.1` | Conjunto de herramientas 2D: sprites, animación y tilemaps. |
| `com.unity.ide.rider` | `3.0.36` | Integración opcional del editor con Rider. |
| `com.unity.ide.visualstudio` | `2.0.22` | Integración opcional del editor con Visual Studio. |
| `com.unity.inputsystem` | `1.14.2` | Entrada y módulo de eventos de la interfaz. |
| `com.unity.render-pipelines.universal` | `14.0.12` | Renderizado URP y componentes de cámara y efectos. |
| `com.unity.test-framework` | `1.1.33` | Test Runner y ejecución de las pruebas EditMode. |
| `com.unity.textmeshpro` | `3.0.7` | Textos, fuentes SDF e interfaz de los minijuegos. |
| `com.unity.timeline` | `1.7.7` | Herramientas de secuencias temporales incluidas en el proyecto. |
| `com.unity.ugui` | `1.0.0` | Canvas, botones, imágenes y sistema de eventos de UI. |
| `com.unity.visualscripting` | `1.9.4` | Biblioteca declarada y namespace importado por WalletConnector. |

Las integraciones de IDE y Version Control se restauran como paquetes, pero utilizar Rider, Visual Studio o Unity Version Control no es obligatorio para ejecutar el juego desde Unity.

## Módulos directos del motor

Todos los módulos siguientes están declarados directamente con versión `1.0.0` y origen `builtin`. La lista describe la configuración del proyecto, no una obligación de utilizar cada módulo en los minijuegos.

| Módulo | Versión |
| --- | --- |
| `com.unity.modules.ai` | `1.0.0` |
| `com.unity.modules.androidjni` | `1.0.0` |
| `com.unity.modules.animation` | `1.0.0` |
| `com.unity.modules.assetbundle` | `1.0.0` |
| `com.unity.modules.audio` | `1.0.0` |
| `com.unity.modules.cloth` | `1.0.0` |
| `com.unity.modules.director` | `1.0.0` |
| `com.unity.modules.imageconversion` | `1.0.0` |
| `com.unity.modules.imgui` | `1.0.0` |
| `com.unity.modules.jsonserialize` | `1.0.0` |
| `com.unity.modules.particlesystem` | `1.0.0` |
| `com.unity.modules.physics` | `1.0.0` |
| `com.unity.modules.physics2d` | `1.0.0` |
| `com.unity.modules.screencapture` | `1.0.0` |
| `com.unity.modules.terrain` | `1.0.0` |
| `com.unity.modules.terrainphysics` | `1.0.0` |
| `com.unity.modules.tilemap` | `1.0.0` |
| `com.unity.modules.ui` | `1.0.0` |
| `com.unity.modules.uielements` | `1.0.0` |
| `com.unity.modules.umbra` | `1.0.0` |
| `com.unity.modules.unityanalytics` | `1.0.0` |
| `com.unity.modules.unitywebrequest` | `1.0.0` |
| `com.unity.modules.unitywebrequestassetbundle` | `1.0.0` |
| `com.unity.modules.unitywebrequestaudio` | `1.0.0` |
| `com.unity.modules.unitywebrequesttexture` | `1.0.0` |
| `com.unity.modules.unitywebrequestwww` | `1.0.0` |
| `com.unity.modules.vehicles` | `1.0.0` |
| `com.unity.modules.video` | `1.0.0` |
| `com.unity.modules.vr` | `1.0.0` |
| `com.unity.modules.wind` | `1.0.0` |
| `com.unity.modules.xr` | `1.0.0` |

## Paquetes transitivos resueltos

Unity los obtiene a través de las dependencias directas. La columna «Requerido por» muestra los padres inmediatos que aparecen en el lock; conserva ese archivo para mantener las versiones resueltas.

| Paquete | Versión resuelta | Origen | Requerido por |
| --- | --- | --- | --- |
| `com.nethereum.unity` | `5.0.0` | OpenUPM | `com.reown.sign.nethereum` |
| `com.reown.core` | `1.5.1` | OpenUPM | `com.reown.appkit.unity`, `com.reown.sign` |
| `com.reown.core.common` | `1.5.1` | OpenUPM | `com.reown.core`, `com.reown.core.crypto`, `com.reown.core.network`, `com.reown.core.storage` |
| `com.reown.core.crypto` | `1.5.1` | OpenUPM | `com.reown.core` |
| `com.reown.core.network` | `1.5.1` | OpenUPM | `com.reown.core`, `com.reown.core.crypto` |
| `com.reown.core.storage` | `1.5.1` | OpenUPM | `com.reown.core`, `com.reown.core.crypto` |
| `com.reown.sign` | `1.5.1` | OpenUPM | `com.reown.sign.nethereum`, `com.reown.sign.unity` |
| `com.reown.sign.nethereum` | `1.5.1` | OpenUPM | `com.reown.sign.nethereum.unity` |
| `com.reown.sign.nethereum.unity` | `1.5.1` | OpenUPM | `com.reown.appkit.unity` |
| `com.reown.sign.unity` | `1.5.1` | OpenUPM | `com.reown.appkit.unity`, `com.reown.sign.nethereum.unity` |
| `com.reown.unity.dependencies` | `1.5.1` | OpenUPM | `com.reown.appkit.unity`, `com.reown.core`, `com.reown.core.crypto` |
| `com.unity.2d.animation` | `9.2.0` | Unity Registry | `com.unity.2d.psdimporter`, `com.unity.feature.2d` |
| `com.unity.2d.aseprite` | `1.1.9` | Unity Registry | `com.unity.feature.2d` |
| `com.unity.2d.common` | `8.1.0` | Unity Registry | `com.unity.2d.animation`, `com.unity.2d.aseprite`, `com.unity.2d.psdimporter`, `com.unity.2d.spriteshape` |
| `com.unity.2d.pixel-perfect` | `5.1.0` | Unity Registry | `com.unity.feature.2d` |
| `com.unity.2d.psdimporter` | `8.1.0` | Unity Registry | `com.unity.feature.2d` |
| `com.unity.2d.sprite` | `1.0.0` | Editor (`builtin`) | `com.unity.2d.animation`, `com.unity.2d.aseprite`, `com.unity.2d.common`, `com.unity.2d.psdimporter`, `com.unity.feature.2d`, `com.unity.vectorgraphics` |
| `com.unity.2d.spriteshape` | `9.1.0` | Unity Registry | `com.unity.feature.2d` |
| `com.unity.2d.tilemap` | `1.0.0` | Editor (`builtin`) | `com.unity.2d.tilemap.extras`, `com.unity.feature.2d` |
| `com.unity.2d.tilemap.extras` | `3.1.3` | Unity Registry | `com.unity.feature.2d` |
| `com.unity.burst` | `1.8.21` | Unity Registry | `com.unity.2d.common`, `com.unity.collections`, `com.unity.render-pipelines.universal` |
| `com.unity.collections` | `1.2.4` | Unity Registry | `com.unity.2d.animation` |
| `com.unity.ext.nunit` | `1.0.6` | Unity Registry | `com.unity.ide.rider`, `com.unity.test-framework` |
| `com.unity.mathematics` | `1.2.6` | Unity Registry | `com.unity.2d.aseprite`, `com.unity.2d.common`, `com.unity.2d.spriteshape`, `com.unity.burst`, `com.unity.render-pipelines.universal` |
| `com.unity.modules.subsystems` | `1.0.0` | Editor (`builtin`) | `com.unity.modules.xr` |
| `com.unity.nuget.newtonsoft-json` | `3.2.1` | Unity Registry | `com.reown.core.common`, `com.reown.unity.dependencies` |
| `com.unity.render-pipelines.core` | `14.0.12` | Editor (`builtin`) | `com.unity.render-pipelines.universal`, `com.unity.render-pipelines.universal-config`, `com.unity.shadergraph` |
| `com.unity.render-pipelines.universal-config` | `14.0.10` | Editor (`builtin`) | `com.unity.render-pipelines.universal` |
| `com.unity.searcher` | `4.9.2` | Unity Registry | `com.unity.shadergraph` |
| `com.unity.shadergraph` | `14.0.12` | Editor (`builtin`) | `com.unity.render-pipelines.universal` |
| `com.unity.vectorgraphics` | `2.0.0-preview.24` | Unity Registry | `com.reown.appkit.unity` |

El subárbol de Reown incluye AppKit, Sign, los módulos de Core, `com.reown.unity.dependencies` y `com.nethereum.unity` **5.0.0**. También resuelve Newtonsoft JSON **3.2.1** y Vector Graphics **2.0.0-preview.24**. Las versiones exigidas por un padre pueden ser anteriores a la versión finalmente seleccionada en el lock.

## Complementos incluidos en Assets

Estos archivos ya se descargan con el repositorio. No se restauran desde `manifest.json` y no debes importar otro SDK encima para completar la instalación inicial.

| Componente | Versión o identificación disponible | Ubicación y función |
| --- | --- | --- |
| thirdweb Unity SDK | **6.1.2**, constante `THIRDWEB_UNITY_SDK_VERSION` en ThirdwebManagerBase | `Assets/Thirdweb`: gestores, adaptadores de wallet, HTTP, prefabs y ejemplos. |
| thirdweb .NET SDK | DLL incluida; sin versión propia fijada en el manifiesto UPM del proyecto | `Assets/Thirdweb/Runtime/NET/Thirdweb.dll`. La versión del wrapper Unity no identifica por sí sola la versión de esta DLL. |
| External Dependency Manager for Unity | **1.2.183**, según su manifiesto incluido | `Assets/Thirdweb/Plugins/ExternalDependencyManager`: resolución de dependencias Android. |
| ZXing | Versión no declarada en el manifiesto del proyecto | `Assets/Thirdweb/Plugins/zxing/zxing.unity.dll`, biblioteca de códigos QR. |
| Mono.Cecil / ThreadingPatcher | Versión de DLL no fijada en UPM | `Assets/Thirdweb/Plugins/ThreadingPatcher`: inspección y parcheo de assemblies para WebGL. |
| WebGLInputCopy | Versión no declarada en el manifiesto del proyecto | `Assets/Thirdweb/Plugins/WebGLInputCopy`: entrada de texto y soporte de ventana en WebGL. |
| Puentes nativos de navegador | Fuentes y binario incluidos, sin versión independiente declarada | Complementos Android, iOS y macOS de thirdweb. |

### Bibliotecas administradas distribuidas

Listado completo de las DLL versionadas. Sus versiones individuales no están fijadas en `Packages/manifest.json`: no se les atribuye automáticamente la versión del paquete Nethereum o Newtonsoft que también se resuelve por UPM.

| Ruta de la DLL |
| --- |
| `Assets/Thirdweb/Plugins/ExternalDependencyManager/Editor/1.2.183/Google.JarResolver.dll` |
| `Assets/Thirdweb/Plugins/ExternalDependencyManager/Editor/1.2.183/Google.PackageManagerResolver.dll` |
| `Assets/Thirdweb/Plugins/ExternalDependencyManager/Editor/1.2.183/Google.VersionHandlerImpl.dll` |
| `Assets/Thirdweb/Plugins/ExternalDependencyManager/Editor/Google.VersionHandler.dll` |
| `Assets/Thirdweb/Plugins/ThreadingPatcher/Plugins/Mono.Cecil.dll` |
| `Assets/Thirdweb/Plugins/zxing/zxing.unity.dll` |
| `Assets/Thirdweb/Runtime/NET/ADRaffy.ENSNormalize.dll` |
| `Assets/Thirdweb/Runtime/NET/BouncyCastle.Crypto.dll` |
| `Assets/Thirdweb/Runtime/NET/Microsoft.Extensions.Logging.Abstractions.dll` |
| `Assets/Thirdweb/Runtime/NET/Nethereum.ABI.dll` |
| `Assets/Thirdweb/Runtime/NET/Nethereum.Contracts.dll` |
| `Assets/Thirdweb/Runtime/NET/Nethereum.Hex.dll` |
| `Assets/Thirdweb/Runtime/NET/Nethereum.JsonRpc.Client.dll` |
| `Assets/Thirdweb/Runtime/NET/Nethereum.Merkle.Patricia.dll` |
| `Assets/Thirdweb/Runtime/NET/Nethereum.Model.dll` |
| `Assets/Thirdweb/Runtime/NET/Nethereum.RLP.dll` |
| `Assets/Thirdweb/Runtime/NET/Nethereum.RPC.dll` |
| `Assets/Thirdweb/Runtime/NET/Nethereum.Signer.dll` |
| `Assets/Thirdweb/Runtime/NET/Nethereum.Util.Rest.dll` |
| `Assets/Thirdweb/Runtime/NET/Nethereum.Util.dll` |
| `Assets/Thirdweb/Runtime/NET/Newtonsoft.Json.dll` |
| `Assets/Thirdweb/Runtime/NET/System.Buffers.dll` |
| `Assets/Thirdweb/Runtime/NET/System.ComponentModel.Annotations.dll` |
| `Assets/Thirdweb/Runtime/NET/System.Memory.dll` |
| `Assets/Thirdweb/Runtime/NET/System.Numerics.Vectors.dll` |
| `Assets/Thirdweb/Runtime/NET/System.Runtime.CompilerServices.Unsafe.dll` |
| `Assets/Thirdweb/Runtime/NET/Thirdweb.dll` |

Hay familias Nethereum, Newtonsoft y bibliotecas de soporte tanto en el SDK importado como en paquetes UPM. Conserva los `.meta` y la configuración original de importación. Si aparece un conflicto de assemblies, revisa las copias habilitadas y los indicadores de sustitución de los paquetes antes de instalar o eliminar DLL.

### Dependencias Android incluidas

[`ThirdwebDependencies.xml`](../Assets/Thirdweb/Editor/ThirdwebDependencies.xml) solicita `androidx.browser:browser:1.4.0`. Además, están versionados estos once artefactos Android resueltos:

| Archivo en `Assets/Plugins/Android` | Versión indicada por el nombre |
| --- | --- |
| `androidx.annotation.annotation-1.1.0.jar` | `1.1.0` |
| `androidx.arch.core.core-common-2.0.0.jar` | `2.0.0` |
| `androidx.browser.browser-1.4.0.aar` | `1.4.0` |
| `androidx.collection.collection-1.1.0.jar` | `1.1.0` |
| `androidx.concurrent.concurrent-futures-1.0.0.jar` | `1.0.0` |
| `androidx.core.core-1.1.0.aar` | `1.1.0` |
| `androidx.interpolator.interpolator-1.0.0.aar` | `1.0.0` |
| `androidx.lifecycle.lifecycle-common-2.0.0.jar` | `2.0.0` |
| `androidx.lifecycle.lifecycle-runtime-2.0.0.aar` | `2.0.0` |
| `androidx.versionedparcelable.versionedparcelable-1.1.0.aar` | `1.1.0` |
| `com.google.guava.listenablefuture-1.0.jar` | `1.0` |

Android también incluye `Assets/Plugins/Android/AndroidManifest.xml` y `Assets/Thirdweb/Plugins/Android/ThirdwebAndroidPlugin.java`. El manifest contiene un esquema de redirect de ejemplo. El SDK/NDK y OpenJDK son herramientas de compilación de Unity Hub; no son dependencias que se obtengan de esta carpeta.

### Complementos de navegador y WebGL

| Archivo |
| --- |
| `Assets/Thirdweb/Plugins/ThreadingPatcher/Plugins/SystemThreadingTimer.jslib` |
| `Assets/Thirdweb/Plugins/WebGLInputCopy/WebGLInput/Mobile/WebGLInputMobile.jslib` |
| `Assets/Thirdweb/Plugins/WebGLInputCopy/WebGLInput/WebGLInput.jslib` |
| `Assets/Thirdweb/Plugins/WebGLInputCopy/WebGLWindow/WebGLWindow.jslib` |
| `Assets/Thirdweb/Plugins/iOS/Common.h` |
| `Assets/Thirdweb/Plugins/iOS/iOSBrowser.mm` |
| `Assets/Thirdweb/Plugins/macOS/MacBrowser.mm` |
| `Assets/Thirdweb/Plugins/macOS/libMacBrowser.dylib` |
| `Assets/Thirdweb/Runtime/Unity/WebGL/WebGLCopyBuffer.jslib` |
| `Assets/Thirdweb/Runtime/Unity/WebGL/WebGLInAppWalletBrowser.jslib` |

`libMacBrowser.dylib` se distribuye como binario universal arm64/x86_64 según su [README de reconstrucción](../Assets/Thirdweb/Plugins/macOS/README.md). Para compilar iOS se necesita Xcode en macOS; para generar WebGL se necesita el módulo de Unity correspondiente.

## Recursos, datos y assemblies del proyecto

| Dependencia interna | Ubicación / uso |
| --- | --- |
| Fuentes y recursos de TextMesh Pro | `Assets/TextMesh Pro`: LiberationSans, PasseroOne-Regular, materiales SDF, shaders, ajustes y sprites de texto. |
| Diálogos ES/EN | JSON en `Assets/Scripts/UI` y `Assets/Scripts/Minijuego 2 - PoolTrader`, enlazados desde escenas y componentes. |
| Datos de ContractApprover | `Assets/Scripts/Minijuego 3 - ContractAprover/json`: tutoriales, referencias y transacciones por dificultad en ambos idiomas. |
| Ayuda | `Assets/Resources/Help`, incluidos `help_slots.json` e imágenes cargadas mediante `Resources.Load`. |
| Audio e imágenes | Carpetas de audio, sprites, terrenos, tiles, prefabs y recursos asociados con sus `.meta`. |
| Vídeo de título | `Assets/Videos/PantallaTitulo.webm`; el funcionamiento del vídeo debe comprobarse en la plataforma elegida. |
| Configuración de renderizado | `Assets/Settings` y ajustes de Graphics/Quality de `ProjectSettings`. |
| Persistencia | Assembly propio `Game.Persistence`; no requiere una biblioteca de almacenamiento local adicional. |
| Pruebas | Assembly propio `Game.Persistence.Tests`, restringido al Editor, con Test Runner y `nunit.framework.dll`. |

Los cuatro archivos `.asmdef` versionados son:

- `Assets/Scripts/Persistence/Core/Game.Persistence.asmdef`.
- `Assets/Tests/EditMode/Game.Persistence.Tests.asmdef`.
- `Assets/Thirdweb/Plugins/ThreadingPatcher/Editor/WebGLThreadingPatcher.asmdef`.
- `Assets/Thirdweb/Plugins/ThreadingPatcher/Runtime/WebGLThreadingPatcher.Runtime.asmdef`.

Conserva los JSON y recursos enlazados por Inspector aunque no estén en `Resources`: Unity puede incluirlos mediante las referencias serializadas de escenas y prefabs.

## Servicios externos y configuración propia

| Servicio | Finalidad | Configuración encontrada | Necesario para |
| --- | --- | --- | --- |
| Unity Registry y OpenUPM | Restauración de paquetes. | URLs y scopes en `Packages/manifest.json`; versiones en el lock. | Primera importación y restauraciones sin caché. |
| thirdweb | Cliente de wallet y acceso a infraestructura RPC utilizada por el SDK. | Client ID en la instancia de ThirdwebManager de MainMenu. | Flujo de wallet del proyecto. |
| Reown / WalletConnect | Modal, conexión y comunicación con wallets externas. | Project ID en `WalletConnector.ConnectExternalWallet()`, proveedor ReownWallet y prefab AppKit en MainMenu. | Conexión externa de wallet. |
| RPC EVM | Lectura de saldo de la wallet. | `GetBalance(421614)` consulta Arbitrum Sepolia; la conexión utiliza chain ID 1 en MainMenu. | Mostrar saldo real de esa red. |
| Worker de persistencia | Autenticación por firma y lectura/escritura del estado del jugador. | `https://game-persistence.tutorialblockchain.workers.dev`, constante `BackendUrl`. | Guardar entre sesiones con wallet. |

El juego como invitado no lee ni escribe en el Worker. Los minijuegos revisados no requieren un despliegue de Solidity, un nodo local ni enviar transacciones para funcionar. El cliente de persistencia utiliza HTTP y firmas; el servidor no está incluido.

Las cuentas, permisos y límites de terceros se configuran fuera del repositorio. Consulta el [manual](INSTALACION.md) para los campos concretos, la API de persistencia y las incidencias de referencias ausentes. No se ha verificado la disponibilidad de los servicios originales.

## Elementos locales que no son requisitos de instalación

- `Library`, `Temp`, `Logs`, `UserSettings`, `.sln` y `.csproj` son archivos generados o locales.
- Los `.csproj` locales con nombre Fungus no corresponden a una dependencia declarada ni a una carpeta de scripts Fungus versionada en la revisión analizada.
- `Tools/` y el script de depuración local detectado no estaban versionados durante esta revisión; no se consideran un paso de instalación de GitHub. No se necesita Python para abrir el proyecto publicado.
- Las carpetas `Assets/Cartoon_Texture_Pack` y `Assets/ChainPack` están excluidas por `.gitignore`. Se ha encontrado una referencia al primer paquete: consulta las incidencias del manual. No se ha encontrado una referencia GUID resoluble a ChainPack en la copia revisada.

## Fuentes y actualización

Las fuentes principales de este inventario son los archivos del propio repositorio: `ProjectVersion.txt`, el manifiesto y lock de UPM, `.asmdef`, scripts, escenas, prefabs, `.meta`, el manifiesto de External Dependency Manager y `.gitignore`. La caché local se utilizó para identificar referencias de paquetes, no como contenido que deba copiarse a GitHub.

Para contrastar la configuración externa: [Unity 2022.3.62f3](https://unity.com/releases/editor/whats-new/2022.3.62f3), [instalación de Reown para Unity](https://docs.reown.com/appkit/unity/core/installation) y [ThirdwebManager v6](https://portal.thirdweb.com/unity/v6/thirdwebmanager). La documentación externa puede evolucionar; las versiones fijadas por este repositorio son las indicadas arriba.

Cuando cambie una dependencia, actualiza su versión y cualquier cambio de configuración en este documento y vuelve a comprobar una importación limpia. Las licencias de bibliotecas y recursos de terceros deben revisarse junto con la licencia del repositorio.
