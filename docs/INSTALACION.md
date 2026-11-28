# Manual de instalación y puesta en marcha

Guía para que los miembros del tribunal descarguen y prueben el proyecto del TFG en su ordenador. La ejecución se realiza desde el editor de Unity.

## Antes de empezar

Se necesita:

- Un ordenador compatible con Unity 2022.3, con teclado y ratón.
- Conexión a Internet durante la instalación y la primera apertura del proyecto.
- Una cuenta de Unity para iniciar sesión y activar el editor.

La versión del editor que debe utilizarse es **Unity 2022.3.62f3**. Los paquetes necesarios del proyecto se descargan automáticamente al abrirlo.

## Paso 1. Instalar Unity Hub

1. Acceda a la [página oficial de Unity Hub](https://unity.com/unity-hub).
2. Descargue el instalador correspondiente a su sistema operativo.
3. Ejecute el instalador y siga las instrucciones.
4. Abra **Unity Hub**, inicie sesión con su cuenta de Unity y complete la activación de licencia que solicite. Si no dispone de cuenta, puede crearla desde la pantalla de inicio de sesión.

Si ya tiene Unity Hub instalado, continúe con el paso siguiente.

## Paso 2. Instalar la versión de Unity del proyecto

1. En Unity Hub, entre en **Installs** y pulse **Install Editor**.
2. Abra la pestaña **Archive** y busque **2022.3.62f3**.
3. Pulse **Install** junto a esa versión.
4. Siga el asistente de instalación. Para probar el proyecto dentro del editor basta con instalar **Unity Editor**; puede dejar sin seleccionar los módulos opcionales para otras plataformas.
5. Espere a que finalice la instalación y compruebe que **2022.3.62f3** aparece en **Installs**.

Si su versión de Hub no muestra la pestaña **Archive**, acceda al [archivo oficial de descargas de Unity](https://unity.com/releases/editor/archive), localice **2022.3.62f3** y pulse **Install** en la columna de instalación con Hub. Acepte que el navegador abra la aplicación. Estas opciones se describen en la [ayuda oficial de instalación](https://docs.unity.com/en-us/hub/add-editor).

Si esa versión ya está instalada, no es necesario volver a instalarla.

## Paso 3. Descargar el proyecto

1. Abra el [repositorio del proyecto en GitHub](https://github.com/mariolopp/TFG-Videogame-SmartContracts-Training).
2. Pulse el botón **Code** y seleccione **Download ZIP**.
3. Extraiga todo el contenido del archivo ZIP en una carpeta de su ordenador, por ejemplo, dentro de **Documentos**.
4. Abra la carpeta extraída y localice la que contiene las carpetas **Assets**, **Packages** y **ProjectSettings**. Esa es la carpeta del proyecto que se utilizará en el siguiente paso.

## Paso 4. Abrir el proyecto en Unity

1. Abra **Unity Hub** y entre en **Projects**.
2. Despliegue **Add** y seleccione **Add project from disk**.
3. Seleccione la carpeta del proyecto identificada en el paso anterior.
4. Compruebe que el proyecto utiliza **2022.3.62f3** y pulse sobre su nombre para abrirlo.
5. Espere a que Unity termine de preparar el proyecto. La primera apertura puede tardar varios minutos mientras se descargan los paquetes y se importan los archivos. Mantenga la conexión a Internet y espere a que termine el indicador de progreso.

Los nombres de las opciones pueden variar ligeramente según el idioma o la versión de Unity Hub. Puede consultar la [ayuda oficial para añadir proyectos](https://docs.unity.com/en-us/hub/project-manage).

## Paso 5. Iniciar la prueba

1. En el editor de Unity, localice la ventana **Project**. Si no está visible, ábrala desde **Window > General > Project**.
2. Entre en **Assets > Scenes** y haga doble clic en **MainMenu**.
3. Pulse el botón **Play**, identificado con un triángulo ▶ en la barra superior del editor.
4. Seleccione la pestaña **Game** y haga clic dentro de ella para interactuar con el juego.
5. En el menú del juego, pulse **Jugar (sin wallet)**. Si aparece en inglés, el botón se llama **Play (no wallet)**.
6. Siga las indicaciones que aparecen en pantalla para realizar la prueba.

Esta opción permite probar el juego sin conectar una wallet. La partida iniciada de este modo no se conserva al cerrar la sesión.

Para detener la prueba, pulse de nuevo **Play** en la barra superior. Para volver a probar el proyecto otro día, ábralo desde **Projects** en Unity Hub y repita este paso.

## Si aparece algún problema

| Problema | Qué hacer |
| --- | --- |
| Unity Hub indica que falta el editor. | Instale **2022.3.62f3**, como se explica en el paso 2. |
| Unity Hub no reconoce la carpeta. | Compruebe que ha extraído el ZIP y que selecciona la carpeta que contiene **Assets**, **Packages** y **ProjectSettings**. |
| La primera apertura tarda. | Mantenga Internet conectado y espere a que finalice el indicador de progreso. |
| El juego no responde al teclado o al ratón. | Seleccione **Game** y haga clic dentro de la imagen del juego. |
| Al pulsar Play no aparece el menú de inicio. | Detenga la ejecución, abra **Assets > Scenes > MainMenu** y vuelva a pulsar **Play**. |
| Aparece un error que impide ejecutar el juego. | Cierre el editor y vuelva a abrir el proyecto desde Unity Hub. Si persiste, abra **Window > General > Console** y comunique al autor el primer mensaje de error en rojo. |
