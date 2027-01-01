## 🛠️ Configuración del entorno de desarrollo

Para trabajar en este proyecto, es necesario configurar el entorno de desarrollo con las siguientes herramientas.

### 1. Instalar .NET 10 SDK

Descarga e instala el **SDK de .NET 10** desde la página oficial de Microsoft:

[Descargar .NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0)

Una vez instalado, comprueba que está disponible ejecutando en una terminal:

```bash
dotnet --version
```

### 2. Instalar Visual Studio Code y C# Dev Kit

Descarga Visual Studio Code desde su sitio oficial:

[Descargar VS Code](https://code.visualstudio.com/)

Abre VS Code y accede a la pestaña **Extensiones**, situada en la barra lateral izquierda (icono de cuatro cuadrados) o utiliza el atajo `Ctrl + Shift + X`. Busca **C# Dev Kit**, selecciona la extensión oficial de Microsoft y pulsa **Instalar**.

### 3. Restaurar las dependencias del proyecto

Una vez clonado el repositorio, abre una terminal desde la carpeta que contiene el archivo `.csproj` y ejecuta:

```bash
dotnet restore
```

Este comando instalará de forma automática las dependencias declaradas en el proyecto, incluida **Raylib-cs 8.1.0**. No es necesario ejecutar `dotnet add package raylib-cs`.

### 4. Ejecutar el proyecto

Desde la misma carpeta en la terminal, ejecuta:

```bash
dotnet run
```

Esto compilará y ejecutará el videojuego de inmediato.
## Laboratorio de pruebas

Pulsa **T** en el menú principal. El laboratorio comienza vacío, con suelo
y sin puerta de victoria; utiliza la misma simulación, jugador, enemigos,
objetos y ataques que el nivel normal.

| Tecla | Acción |
|---|---|
| 1 | Crear enemigo básico |
| 2 | Crear enemigo volador |
| 3 | Crear enemigo saltarín |
| 4 | Crear enemigo tirador |
| 5 | Crear recogible de espada |
| 6 | Crear recogible de boomerang |
| 7 | Crear recogible de pistola |
| 8 | Crear recogible de vida |
| A/D o flechas | Mover |
| Espacio | Saltar |
| Q | Atacar con el arma recogida |
| L | Limpiar las entidades del laboratorio (conserva el jugador y el arma equipada) |
| R | Reiniciar las pruebas, incluida la vida y el arma del jugador |
| ESC | Pausar y reanudar |
| B | Regresar al menú principal |

Las teclas de generación se pueden pulsar varias veces. Tras la derrota el
laboratorio queda congelado; R inicia otra prueba. El modo normal conserva
su propia victoria, derrota y recorrido, pero comienza sin enemigos ni recogibles.
Los enemigos y recogibles pueden generarse en el laboratorio.

## Object Pool

El jugador y los enemigos tiradores comparten una reserva de 32 proyectiles
por escena. La reserva se crea al iniciar la escena y reutiliza sus instancias
al impactar, salir del mundo o limpiar el laboratorio. Si se agota, se omite
el disparo sin crear otra instancia. Espadas y boomerangs mantienen su sistema
anterior.

En el laboratorio, recoge la pistola (7), pulsa Q repetidamente y, después,
espera a que los disparos salgan del escenario. Comprueba que `Pool` disminuye
y que `Reusos` aumenta cuando vuelves a disparar. Pulsa 4 para generar tiradores
que utilizan la misma reserva. L libera todos los proyectiles y conserva el
pool; R reinicia la escena con una reserva nueva.

## UML

La carpeta `UMLs/` contiene únicamente los ocho diagramas originales del
proyecto, conservados sin modificaciones como referencia de la revisión
anterior. No describen necesariamente el código actual. Se actualizarán
cuando se termine de implementar los patrones previstos.

## Tres niveles provisionales

Desde J (jugar), selecciona 1, 2 o 3. Sin datos guardados solo se habilita
el primero. Completar un nivel mediante su puerta habilita el siguiente
en el selector; desde la pantalla de victoria también puede continuarse
con C al siguiente nivel (si existe). R en victoria o
derrota reinicia el mismo nivel; B regresa al menú principal. El desbloqueo
se conserva al cerrar y volver a abrir el juego.

Los niveles 2 y 3 tienen trazados provisionales de plataformas con anchuras
diferentes. Los tres recorridos normales permanecen sin enemigos y recogibles
por ahora; se mantienen en el laboratorio para pruebas. Todavía deberán
incorporarse los enemigos, objetos, manzanas y pinchos exigidos por los
requisitos de la versión final. No se ha añadido un jefe.

## Dirty Flag: guardado del progreso

`ProgresoNiveles` carga una vez el nivel máximo desbloqueado desde
`Juego_IDV/progreso.json` dentro de la carpeta de datos locales del usuario
(`%LOCALAPPDATA%\Juego_IDV\progreso.json` en Windows). Al superar por primera
vez un nivel que desbloquea el siguiente, el cambio marca `Sucio = true`.
Las transiciones de escena y el cierre del juego solicitan el guardado;
si la bandera está limpia no hay escritura. Si la escritura se completa,
se limpia la bandera. En ausencia de archivo válido se empieza desde el nivel 1.

Prueba: completa el primer nivel, cierra con X, vuelve a abrir y comprueba
que Nivel 2 sigue disponible. Repite el nivel 1 y comprueba que la fecha de
modificación del JSON no cambia. Completa el nivel 2 y verifica que el 3 se
habilita tras reiniciar. El laboratorio no altera el progreso.

El requisito anterior de progreso solo durante la sesión (HU20/RF60)
queda ampliado por la decisión de conservarlo entre sesiones; el Excel
original permanece intacto hasta la revisión de requisitos.

También se incluye una prueba de integración independiente de Raylib:
`dotnet run --project Pruebas/DirtyFlag/DirtyFlag.csproj` desde la raíz.
Usa un directorio temporal y no modifica las partidas del usuario.

## Eliminar progreso

Desde el menú inicial entra en **O - Opciones** y pulsa **R - Eliminar
progreso**. Pulsa **S** para confirmar o **N** (también Esc o B) para cancelar.
Al confirmar se desbloquea únicamente el nivel 1 y se guarda este estado
con Dirty Flag. Los datos no se eliminan por pulsar R una sola vez. Si el
guardado falla, el menú lo indica; puedes confirmar de nuevo para reintentar.

## Continuar al siguiente nivel

En la pantalla de victoria, C inicia la carga del siguiente nivel si existe.
R repite el nivel actual y B vuelve al menú. Tras el tercer nivel no existe
la opción C. El nuevo comportamiento amplía el requisito RF95 original;
el Excel y los UML originales se conservan hasta la revisión final.
