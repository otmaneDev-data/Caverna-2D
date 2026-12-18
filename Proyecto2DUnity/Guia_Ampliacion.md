# Guía de la ampliación del videojuego 2D

## 1. Base utilizada

La ampliación parte de la copia de `Proyecto2DUnity-final/Proyecto2DUnity` que contiene `Assets/Scenes/EntregaFinal.unity`. Se conserva esa escena y se crea `Assets/Scenes/Juego.unity` a partir de ella. El terreno, la cámara, el jugador, los enemigos, los checkpoints, los trampolines, las plataformas y las trampas existentes siguen formando parte del recorrido.

Los cuatro archivos de escena incluidos en la configuración de compilación son `MenuPrincipal`, `Juego`, `Niveles` y `Resultados`. No se ha añadido una mecánica de teletransporte. Se conserva la reaparición del jugador en el último checkpoint que ya tenía la base.

## 2. Abrir la copia

1. Descomprime el ZIP en una carpeta nueva.
2. En Unity Hub, añade la carpeta `Proyecto2DUnity` que contiene `Assets`, `Packages` y `ProjectSettings`.
3. Usa Unity 6.3 LTS, versión `6000.3.24f1`, que es la indicada en el proyecto.
4. Espera a que termine la importación. Abre `Assets/Scenes/MenuPrincipal.unity` y pulsa Play.
5. Para editar el recorrido, abre `Assets/Scenes/Juego.unity`. En la jerarquía, los objetos nuevos están dentro de `Ampliación`. El objeto `Progreso del nivel` contiene la configuración general.

La escena ampliada ya está montada. El antiguo menú de Editor `Videojuegos 2D > Crear o actualizar escena final` modifica la escena original `EntregaFinal`, por lo que no hace falta ejecutarlo para usar esta ampliación.

## 3. Animaciones

`Assets/Ampliacion/Scripts/AnimacionEstados2D.cs` muestra una secuencia de sprites según el estado del objeto. En el jugador consulta la velocidad del `Rigidbody2D` y `EnSuelo` del controlador existente. En los enemigos consulta la pausa de `PatrolEnemy`. `Golpear()` muestra temporalmente la secuencia de golpe. El pisotón del jugador y el contacto lateral del enemigo llaman a este método desde `PlayerController2D`.

En `Juego`, selecciona el jugador o un enemigo. En el componente **Animacion Estados 2D** puedes cambiar las listas `Quieto`, `Movimiento`, `Subida`, `Caida` y `Golpe`, así como los fotogramas por segundo. En enemigos se usan `Quieto`, `Movimiento` y `Golpe`. Los fotogramas preparados están en `Assets/Ampliacion/Art/Animaciones`. Los dibujos proceden de los recursos de Warped Caves incluidos en la base y se ajustaron al tamaño del personaje original. La animación de golpe del jugador es una pose visual para el pisotón y no crea proyectiles.

Para añadir otro estado, incorpora otra lista de sprites y una condición en `Update()`. Mantén las imágenes de cada personaje con el mismo tamaño y punto de apoyo.

## 4. Plataformas aéreas

`PlataformaAerea.cs` mueve un `Rigidbody2D` cinemático con `MovePosition` en `FixedUpdate`. La distancia y la velocidad controlan el recorrido horizontal. El `PlayerController2D` detecta el contacto superior y suma la velocidad horizontal de la plataforma al movimiento del jugador mientras está apoyado. Al saltar se elimina ese arrastre.

En `Juego > Ampliación > Plataformas aéreas`, selecciona una plataforma y cambia `Distancia` o `Velocidad` en el Inspector. Su `BoxCollider2D` define la superficie y debe permanecer en la capa `Suelo` para la comprobación del salto. El sprite rosa se encuentra en `Assets/Ampliacion/Art/Plataforma.png`.

## 5. Trampas y colisiones

Se conserva `TimedTrap.cs` de la base. La trampa usa un `BoxCollider2D` de tipo Trigger y comprueba el contacto con `OnTriggerStay2D`. Si el jugador está dentro durante la fase peligrosa, llama a `Respawn()` del controlador. El aviso amarillo precede a la fase roja.

Selecciona una trampa en `Juego` y modifica `Safe Time`, `Warning Time` y `Danger Time`. `NivelActual.cs` reduce ligeramente el tiempo seguro en los niveles posteriores. El aviso debe durar menos que el tiempo seguro.

## 6. Power Orbs, puertas y meta

`PowerOrb.cs` mueve cada esfera suavemente con un cuerpo cinemático. Cuando el jugador entra en su Trigger, suma un orbe al contador de `NivelActual.cs` y desactiva la esfera. Cada orbe vale 100 puntos. `NivelActual` actualiza el HUD y muestra avisos breves.

`PuertaOrbes.cs` mantiene activo su collider hasta alcanzar `Orbes Necesarios`. Después oculta la puerta y permite pasar. Las dos puertas de energía exigen 3 y 7 orbes. El interruptor y la puerta originales siguen funcionando con E.

`LevelGoal.cs` comprueba si se han recogido todos los orbes antes de terminar. Si faltan, muestra un aviso. Al completar el recorrido, guarda los datos de la partida y abre `Resultados`.

Para colocar más orbes, duplica uno dentro de `Ampliación > Power Orbs`, muévelo y ajusta `Nivel Mínimo` y `Nivel Máximo`. `NivelActual` calcula el total al comenzar. Revisa que se pueda llegar a todos y que los umbrales de las puertas se puedan alcanzar antes de llegar a ellas.

## 7. Escenas, niveles y resultados

`Progreso.cs` guarda el nivel seleccionado y los datos del último resultado mientras se cambia de escena. El nivel desbloqueado se conserva con `PlayerPrefs`. `Pantallas.cs` crea la interfaz de menú, selector y resultados usando `Interfaz2D.cs` para los textos, botones y paneles.

El menú permite jugar, entrar al selector, cambiar la música y consultar los créditos. El selector muestra los tres niveles conectados y bloquea los que aún no se han completado. Los tres usan el mismo recorrido base con más orbes, enemigos y plataformas más rápidos y menos tiempo seguro en las trampas. Los niveles tienen 10, 12 y 14 orbes respectivamente. Los campos `Aumento Velocidad` y `Reducción Tiempo Seguro` del objeto `Progreso del nivel` ajustan la diferencia de dificultad.

El jugador comienza con tres vidas. Cada daño o caída consume una. Si quedan vidas, reaparece en el último checkpoint. Al perder la última vida se abre Resultados con el título Fin de partida. Resultados muestra el nivel, los orbes, los puntos, el tiempo y las caídas. Sus botones permiten reintentar, continuar al siguiente nivel, volver al selector o al menú. El siguiente nivel solo se desbloquea al completar el actual.

## 8. Música

`MusicaFondo.cs` crea un `AudioSource` con reproducción en bucle y conserva el objeto entre escenas mediante `DontDestroyOnLoad`. El botón de música del menú activa o pausa la reproducción y guarda la elección con `PlayerPrefs`. Un segundo `AudioSource` reproduce efectos al saltar, rebotar, recoger un orbe, activar un interruptor, recibir daño, derrotar un enemigo, ganar y perder.

La música es una melodía original de estilo arcade con bajo, percusión y sonidos de sintetizador. Está en `Assets/Ampliacion/Resources/Audio/Ambiente.wav`. Para cambiarla, sustituye ese archivo manteniendo el nombre. Los efectos están en `Assets/Ampliacion/Resources/Audio/Efectos`.

## 9. Partículas, fondo y enemigos

`ParticulasOrbe.cs` crea una emisión breve de partículas rosas y cian al recoger un orbe. `FondoParallax.cs` mueve el fondo y el plano intermedio a distintas velocidades respecto a la cámara. Usa los recursos visuales de Warped Caves ya incluidos en la base. El sprite del plano intermedio está asignado en `Progreso del nivel`.

`PatrolEnemy.cs` conserva la patrulla y las pausas. Cuando detecta al jugador dentro de su distancia y encuentra suelo libre delante, lo persigue. En el Inspector se pueden cambiar `Distancia Detección` y `Velocidad Persecución`. La persecución se activa en la escena Juego mediante `NivelActual.cs`.

## 10. Archivos que conectan con la base

Se han modificado `PlayerController2D.cs`, `PatrolEnemy.cs`, `LevelGoal.cs`, `SwitchDoor.cs` y el editor `CrearEscenaEntrega.cs`. El controlador comunica contactos, caídas, golpes y arrastre de plataformas. La meta consulta los orbes. El editor conserva las cuatro escenas en la configuración al regenerar la escena original.

Los scripts nuevos están en `Assets/Ampliacion/Scripts`. Las escenas conservan las referencias a sus componentes y sprites en archivos `.meta`. El proyecto se preparó con las bibliotecas de Unity 6.3 y los scripts se compilaron con esas bibliotecas. La importación completa en el Editor y el recorrido en Play quedan pendientes de comprobar porque el cliente de licencia no se inició en el entorno de preparación.

## 11. Archivos necesarios para adaptar la integración a otra copia

Si tu copia actual contiene cambios posteriores a `EntregaFinal`, comparte `Assets/Scenes/EntregaFinal.unity` y su `.meta`, `Assets/Scripts/PlayerController2D.cs`, `PatrolEnemy.cs`, `LevelGoal.cs`, `TimedTrap.cs`, `SwitchDoor.cs` y sus `.meta`. También hacen falta `Assets/Actions/ControlesJugador.inputactions`, `ProjectSettings/TagManager.asset`, `ProjectSettings/EditorBuildSettings.asset` y `Packages/manifest.json`. Si utilizas otros sprites, incluye sus archivos y `.meta`.

## 12. Recorrido de uso

1. En el menú, entra en Jugar. A y D o las flechas mueven al jugador, Espacio salta y E activa el interruptor cercano.
2. Recoge los orbes rosas. Las puertas de energía desaparecen al alcanzar su mínimo.
3. Usa las plataformas aéreas y evita las trampas cuando los pinchos estén rojos.
4. Recoge todos los orbes y llega al portal original. La pantalla de resultados ofrece las opciones de salida.
5. Entra en Niveles para ver el desbloqueo del siguiente recorrido.
