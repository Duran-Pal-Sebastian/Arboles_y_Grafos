# Estructuras de Datos || ARBOLES Y GRAFOS

## Datos de los alumnos (GUAYABA´S TEAM)

Nombre: Sebastián Durán Palma 25410172

Nombre: Diego Alexander Nevárez Rodríguez 25410149

Nombre: Luis Emilio Coronado Silva 25410163

Carrera: Ingeniería en Sistemas Computacionales

Materia: Estructuras de Datos

Docente: Myrna Villegas Gaytán

Semestre: 3°

## Proyecto 01 Árbol Binario de Búsqueda (ABB)

### Descripción
Programa desarrollado en C# que permite administrar números enteros mediante un árbol binario de búsqueda, una estructura de datos no lineal y dinámica construida con nodos enlazados. Cada nodo almacena un dato y dos referencias: un nodo izquierdo, que contiene valores menores, y un nodo derecho, que contiene valores mayores. El programa permite insertar, buscar y eliminar números (sin aceptar valores repetidos) y recorrer el árbol en preorden, inorden y postorden, todo desde un menú en consola con validación de la entrada de datos.

### Lenguaje
C#

### IDE
Visual Studio

### Funcionalidades
- Inserción de números enteros, con rechazo de valores repetidos.
- Búsqueda de un número en el árbol.
- Eliminación de un número, contemplando los tres casos posibles: nodo hoja, nodo con un hijo y nodo con dos hijos.
- Recorrido en preorden (raíz, izquierdo, derecho).
- Recorrido en inorden (izquierdo, raíz, derecho).
- Recorrido en postorden (izquierdo, derecho, raíz).
- Validación de la entrada con `int.TryParse` y aviso cuando el árbol está vacío.

### Estructura del proyecto
- Clase `Nodo`: representa un nodo del árbol, con el dato y las referencias al nodo izquierdo y al nodo derecho.
- Clase `ArbolBinario`: contiene la raíz del árbol y los métodos de inserción, búsqueda, eliminación y los tres recorridos.
- Clase `program`: menú principal en consola y manejo de la entrada del usuario.

### Análisis del algoritmo
- Propiedad del árbol binario de búsqueda: para cada nodo, todos los valores de su subárbol izquierdo son menores y todos los de su subárbol derecho son mayores. Por eso el recorrido inorden siempre entrega los datos ordenados de menor a mayor.
- Inserción (recursiva): se compara el dato con el nodo actual y se desciende por la izquierda o por la derecha hasta encontrar una posición vacía, donde se crea el nuevo nodo.
- Búsqueda (iterativa): en cada comparación se descarta uno de los dos subárboles, por lo que no se recorre todo el árbol.
- Eliminación (recursiva), según el caso:
  - Nodo hoja: se elimina directamente.
  - Nodo con un hijo: se reemplaza por ese hijo.
  - Nodo con dos hijos: se reemplaza su dato por el del sucesor inorden (el menor valor del subárbol derecho) y después se elimina ese sucesor.
- Recorridos: los tres se implementan de forma recursiva y solo cambia el momento en que se visita la raíz (antes, en medio o después de los subárboles).
- La forma del árbol depende del orden de inserción de los datos.
- Complejidad temporal de la inserción, búsqueda y eliminación: O(log n) en promedio, y O(n) en el peor caso, cuando los datos se insertan ya ordenados y el árbol se degenera en una lista.

### Ejemplo de ejecución
Insertando los números 50, 30, 70, 20, 40, 60 y 80 en ese orden, el 50 es la raíz, el 30 y el 70 son sus hijos, y el 20, 40, 60 y 80 son las hojas.

| Recorrido | Resultado |
|---|---|
| Preorden | 50 30 20 40 70 60 80 |
| Inorden | 20 30 40 50 60 70 80 |
| Postorden | 20 40 30 60 80 70 50 |

Casos de eliminación sobre ese árbol:

| Caso | Operación | Resultado |
|---|---|---|
| Nodo hoja | Eliminar 20 | Inorden: 30 40 50 60 70 80 |
| Nodo con un hijo | Después de eliminar el 20, eliminar 30 | Preorden: 50 40 70 60 80 |
| Nodo con dos hijos | Eliminar 30 en el árbol original (lo reemplaza su sucesor, el 40) | Preorden: 50 40 20 70 60 80 |
| Raíz con dos hijos | Después del caso anterior, eliminar 50 (lo reemplaza el 60) | Inorden: 20 40 60 70 80, con raíz 60 |

### Conceptos utilizados
- Estructuras de datos no lineales: árbol binario de búsqueda
- Nodo raíz, nodo izquierdo y nodo derecho
- Referencias entre objetos y estructuras dinámicas enlazadas
- Recursividad (inserción, eliminación y recorridos)
- Recorridos de árboles: preorden, inorden y postorden
- Programación Orientada a Objetos (Clases `Nodo`, `ArbolBinario`, `program`)
- Estructuras de control (`do-while`, `while`, `switch`, condicionales y operador ternario)
- Validación de entrada de datos (`int.TryParse`)

---

## Proyecto 02 Grafo Ponderado y Ruta Más Corta (Algoritmo de Dijkstra)

### Descripción
Programa desarrollado en C# que representa diferentes ciudades mediante un grafo ponderado y encuentra la ruta más corta entre dos de ellas utilizando el algoritmo de Dijkstra. Las ciudades son los vértices del grafo, las carreteras que las conectan son las aristas y la distancia en kilómetros es el peso de cada arista. El grafo se almacena en una matriz de adyacencia. El programa permite consultar las ciudades y la matriz, y calcular la ruta más corta entre dos ciudades, mostrando el recorrido, la distancia total y las distancias mínimas desde el origen hacia todas las demás ciudades, con un modo paso a paso opcional que muestra cómo trabaja el algoritmo, todo desde un menú en consola.

### Lenguaje
C#

### IDE
Visual Studio

### Funcionalidades
- Representación de 5 ciudades (Durango, Chihuahua, Monterrey, Guadalajara y CD. México) como vértices de un grafo no dirigido y ponderado.
- Construcción del grafo mediante la agregación de aristas con su distancia en kilómetros, con validación de los datos de cada arista.
- Visualización de la lista de ciudades y de la matriz de adyacencia.
- Búsqueda de la ruta más corta entre dos ciudades elegidas por el usuario, con validación de la entrada y aviso cuando el origen y el destino son la misma ciudad.
- Visualización de la ruta ciudad por ciudad, la distancia total y las distancias mínimas desde el origen hacia todas las ciudades.
- Modo paso a paso que muestra qué ciudad elige el algoritmo en cada paso y qué distancias actualiza.
- Manejo del caso en que no existe ninguna ruta entre dos ciudades.

### Estructura del proyecto
- `Grafo.cs`: clase que contiene la matriz de adyacencia, el arreglo de ciudades y los métodos para agregar aristas, mostrar las ciudades y la matriz, ejecutar el algoritmo de Dijkstra, reconstruir la ruta y mostrar el resultado.
- `Program.cs`: menú principal, lectura y validación de los datos del usuario.

### Análisis del algoritmo
- Matriz de adyacencia: matriz de n x n donde la posición [i, j] guarda la distancia en kilómetros entre las ciudades i y j. El valor 0 representa la misma ciudad y el valor -1 indica que no hay conexión directa. Al ser un grafo no dirigido, la matriz es simétrica.
- Dijkstra utiliza tres arreglos: la distancia mínima conocida desde el origen hacia cada ciudad (inicialmente infinita), si la ciudad ya fue visitada y la ciudad previa en el mejor camino.
- En cada paso se elige la ciudad no visitada con la menor distancia conocida y se intenta mejorar la distancia de sus vecinas pasando por ella (relajación de aristas). Cuando se visitan todas las ciudades alcanzables, las distancias quedan definitivas.
- La ruta se reconstruye recorriendo el arreglo de ciudades previas desde el destino hasta el origen.
- Dijkstra solo funciona con pesos no negativos, por eso el programa rechaza aristas con distancia menor o igual a cero.
- Las distancias del programa son valores de ejemplo y se pueden modificar en el constructor de la clase `Grafo`.
- Complejidad temporal con matriz de adyacencia: O(V²), donde V es el número de ciudades.

### Ejemplo de ejecución
Conexiones del grafo (matriz de adyacencia, en kilómetros; -1 significa sin conexión directa):

| | 1 Durango | 2 Chihuahua | 3 Monterrey | 4 Guadalajara | 5 CD. México |
|---|---|---|---|---|---|
| 1 Durango | 0 | 220 | -1 | -1 | 290 |
| 2 Chihuahua | 220 | 0 | 10 | 20 | -1 |
| 3 Monterrey | -1 | 10 | 0 | 15 | -1 |
| 4 Guadalajara | -1 | 20 | 15 | 0 | 310 |
| 5 CD. México | 290 | -1 | -1 | 310 | 0 |

Rutas más cortas obtenidas:

| Origen | Destino | Ruta | Distancia |
|---|---|---|---|
| Durango | Monterrey | Durango, Chihuahua, Monterrey | 230 km |
| Durango | Guadalajara | Durango, Chihuahua, Guadalajara | 240 km |
| Durango | CD. México | Directa | 290 km |
| CD. México | Monterrey | CD. México, Guadalajara, Monterrey | 325 km |
| CD. México | Chihuahua | CD. México, Guadalajara, Chihuahua | 330 km |

### Conceptos utilizados
- Grafos: vértices, aristas y pesos (grafo ponderado no dirigido)
- Matriz de adyacencia (arreglo bidimensional `int[,]`)
- Algoritmo de Dijkstra: distancias mínimas, relajación de aristas y reconstrucción de la ruta
- Arreglos (`int[]`, `bool[]`) y colecciones (`List<int>`)
- Programación Orientada a Objetos (Clases `Grafo` y `Program`)
- Propiedades y métodos públicos y privados
- Estructuras de control (`for`, `while`, `do-while`, `switch`, condicionales)
- Validación de entrada de datos (`int.TryParse`)
