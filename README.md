
# Práctica de Movimiento Rectilíneo 3D en Unity

Este proyecto explora los fundamentos del movimiento 3D en Unity. El objetivo es crear scripts de movimiento rectilíneo, aprender a gestionar direcciones y objetivos, y aplicar técnicas para que el movimiento sea consistente y suave.

El personaje principal utilizado para las pruebas es un modelo de Espartano, y el objetivo es un objeto genérico.

_(Aquí iría img1: Se muestra el setup del espartano sobre un plano vacío en la escena.)_

## Tarea 1: Movimiento Básico con `Translate`

La primera tarea consistió en experimentar con el método `transform.Translate` usando un vector público.

Se comprobó que si `Translate` se usa en `Start()`, el objeto se mueve una sola vez. Si se usa en `Update()`, el objeto se mueve en cada fotograma, resultando en una velocidad altísima que depende de los fotogramas por segundo (FPS) del ordenador.

También se experimentó con el apartado (e) del ejercicio: duplicar la magnitud del vector.

_(Aquí iría gif1: Se muestra el resultado en ejecución de los valores del apartado e del primer ejercicio sin duplicar.)_

Al duplicar los valores del vector, el movimiento se vuelve el doble de rápido, demostrando que este método no es consistente, ya que la velocidad depende de la "magnitud" (longitud) del vector.

_(Aquí iría gif2: Lo mismo que en el gif1, pero con los valores duplicados.)_

## Tarea 2: Movimiento Consistente y Normalizado

Para solucionar los problemas de la Tarea 1 (velocidad inconsistente y dependencia de los FPS), se aplicaron los conceptos de normalización y `Time.deltaTime`, como explica el documento.

El script se modificó para que el movimiento siga la fórmula: `direccion.normalized * velocidad * Time.deltaTime`.

1.  **`.normalized`**: Asegura que solo nos importa la dirección del vector, ignorando su magnitud.
    
2.  **`velocidad`**: Una nueva variable pública `float` que permite controlar la velocidad en unidades por segundo.
    
3.  **`Time.deltaTime`**: Asegura que el movimiento sea suave e independiente de los fotogramas por segundo.
    

_(Aquí iría gif3: Se muestra el movimiento logrado al final del ejercicio 2 en ejecución.)_

## Tarea 3: Mover Hacia un Objetivo Real

En esta tarea, en lugar de moverse en una dirección fija, el personaje (Espartano) debe perseguir a un objeto "objetivo" real en la escena (asignado a un `Transform` público).

Para ello, el script debe girar para encarar al objetivo (`LookAt`) y luego calcular la dirección (`direccion = objetivo.position - transform.position`) para moverse hacia él.

_(Aquí iría gif4: Se muestra en ejecución el primer script de llegar a un objetivo.)_

## Tarea 4: Depuración con `Debug.DrawRay`

Para verificar que el cálculo de la dirección era correcto, se añadió la función `Debug.DrawRay`. Esto dibuja una línea roja visible en la vista de "Scene" que va desde el personaje hasta el objetivo, confirmando que el vector de dirección es el correcto.

_(Aquí iría gif5: lo mismo que el cuatro pero con el debugdrawray.)_

## Tarea 5: Persecución de Objetivo Móvil

Esta tarea combinó los ejercicios anteriores. Se creó un script simple para mover el "objetivo" por la escena usando las teclas de flecha.

El script del Espartano se modificó para que, en lugar de ejecutarse una vez, persiga al objetivo continuamente en cada `Update`. Además, se añadió una función para que, al pulsar la barra espaciadora, la variable `velocidad` del personaje aumente, permitiéndole acelerar.

_(Aquí iría gif6: Se muestra en ejecución al espartano siguiendo el cubo moviéndose.)_

## Tarea 6: Experimentos (Espacio Local vs. Mundial)

Este ejercicio fue crucial para entender _por qué_ el script de persecución debe usar `Space.World`.

-   **Prueba 6.a (LookAt + Vector3.forward):** Se comprobó que girar (`LookAt`) y moverse en el eje Z local (`Translate(Vector3.forward...`) funciona, ya que el "adelante" del personaje siempre apunta al objetivo.
    
-   **Prueba 6.b (LookAt + Dirección Local):** Se comprobó que calcular la dirección mundial y aplicarla en el espacio local (`Translate(direccion...`) falla. El personaje gira bien, pero se mueve de forma errática.
    
-   **Prueba 6.c (LookAt + Dirección Mundial):** Esta es la solución correcta. El script gira al personaje (`LookAt`) y aplica el vector de dirección normalizado usando `Space.World`. Esto funciona porque el movimiento se calcula en las coordenadas del mundo, independientemente de la rotación local del personaje.
    

_(Aquí iría gif7: Se muestra lo de la rotación en lo de world con la dirección normalizada.)_

## Tarea 7: Evitar el "Jittering" (Vibración)

Se solucionó el problema del "temblor" (jittering) que ocurre cuando el personaje alcanza al objetivo pero sigue intentando moverse.

El documento proponía dos soluciones. La implementada fue comprobar la magnitud de la dirección (`direccion.magnitude`). El movimiento y el giro solo se ejecutan si la distancia al objetivo es mayor que una variable pública de "precisión" o tolerancia (ej. 0.5 unidades).

_(Aquí iría gif8: Se muestra lo del arreglo del jittering pero solo con el script de lo de la magnitud.)_

## Tarea 8: Rotación Suave (Slerp)

Para que el giro del Espartano no fuera instantáneo y brusco (causado por `LookAt`), se implementó una rotación suave usando `Quaternion.Slerp`.

En lugar de girar de golpe, el script ahora calcula la rotación deseada y usa `Slerp` para interpolar suavemente desde la rotación actual hasta la rotación objetivo a lo largo de varios fotogramas, controlado por una nueva variable `velocidadGiro`.

_(Aquí iría gif9: Se muestra el resultado de lo del Quaternion.Slerp.)_

## Tarea 10: Sistema Básico de Waypoints

La tarea final consistió en crear un circuito de patrulla. Se crearon varios objetos 3D en la escena y se les asignó la etiqueta "waypoint".

_(Aquí iría img2: Se muestra el script final en el inspector, con las variables y los waypoints añadidos.)_

El script del Espartano se modificó para que acepte una colección (un array) de estos `Transform` (waypoints). El personaje utiliza la lógica de persecución suave (de las tareas 7 y 8) para moverse hacia el primer punto. Una vez que llega, actualiza su objetivo al siguiente punto de la lista, y así sucesivamente, creando una patrulla infinita.

_(Aquí iría gif10: Se muestra el resultado con el circuito final.)
