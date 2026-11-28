# TFG · Videogame Smart Contracts Training

Proyecto educativo en Unity sobre blockchain y contratos inteligentes, con tres minijuegos: **BlockMiner**, **PoolTrader** y **ContractApprover**. Incluye interfaz en español e inglés, un mapa central y progresión de una estatua.

## Instalación

Utiliza **Unity 2022.3.62f3**. La versión exacta está en [`ProjectSettings/ProjectVersion.txt`](ProjectSettings/ProjectVersion.txt).

```bash
git clone https://github.com/mariolopp/TFG-Videogame-SmartContracts-Training.git
cd TFG-Videogame-SmartContracts-Training
```

1. Instala esa versión del editor desde Unity Hub.
2. Añade a Hub la carpeta que contiene `Assets`, `Packages` y `ProjectSettings`.
3. Abre el proyecto y espera a que Unity descargue los paquetes e importe los recursos.
4. Consulta las [incidencias detectadas](docs/INSTALACION.md#10-incidencias-detectadas-en-el-repositorio) antes de la primera ejecución o compilación.
5. Abre `Assets/Scenes/MainMenu.unity`, pulsa **Play** y elige **Jugar sin wallet**. Las partidas nuevas empiezan en BlockMiner.

El modo invitado permite probar el juego sin configurar una wallet ni un servidor de guardado. Las bibliotecas de wallet forman parte del proyecto y se importan igualmente. Para conservar el progreso entre sesiones, hace falta configurar los servicios descritos en el manual.

- [Manual completo de instalación, configuración, pruebas y compilación](docs/INSTALACION.md).
- [Inventario completo de paquetes, bibliotecas y dependencias externas](docs/DEPENDENCIAS.md).

## Estructura principal

| Carpeta | Contenido |
| --- | --- |
| `Assets/Scenes` | Menú, mapa y tres minijuegos. |
| `Assets/Scripts` | Lógica del juego, interfaz, localización, wallet y persistencia. |
| `Assets/Thirdweb` | SDK de thirdweb y complementos incluidos en el repositorio. |
| `Assets/Tests/EditMode` | Pruebas del sistema de persistencia. |
| `Packages` | Dependencias y versiones resueltas por Unity Package Manager. |
| `ProjectSettings` | Versión del editor y ajustes del proyecto. |

## Licencia

Consulta [`LICENSE`](LICENSE). Los recursos y bibliotecas de terceros conservan sus condiciones de licencia correspondientes.
