using System;
using System.Collections.Generic;

namespace proyecto3_grafoDijkstra
{
    class Grafo
    {
        private int[,] matriz;
        private string[] ciudades;
        private int cantidad;

        public int Cantidad
        {
            get { return cantidad; }
        }

        public Grafo()
        {
            cantidad = 5;

            ciudades = new string[]
            {
                "Durango",
                "Chihuahua",
                "Monterrey",
                "Guadalajara",
                "CD. Mexico"
            };
            matriz = new int[cantidad, cantidad];

            for (int i = 0; i < cantidad; i++)
            {
                for (int j = 0; j < cantidad; j++)
                {
                    matriz[i, j] = i == j ? 0 : -1;
                }
            }

            //Conexiones y distancias
            AgregarArista(0, 1, 220);
            AgregarArista(1, 2, 10);
            AgregarArista(1, 3, 20);
            AgregarArista(0, 4, 290);
            AgregarArista(4, 3, 310);
            AgregarArista(2, 3, 15);
        }

        // AgregarArista
        public void AgregarArista(int origen, int destino, int distancia)
        {
            if (origen < 0 || origen >= cantidad || destino < 0 || destino >= cantidad ||
                origen == destino || distancia <= 0)
            {
                Console.WriteLine("No se pudo agregar la conexión: datos no válidos.");
                return;
            }

            matriz[origen, destino] = distancia;
            matriz[destino, origen] = distancia;
        }

        // MostrarCiudades
        public void MostrarCiudades()
        {
            Console.WriteLine("\n=======Ciudades======");
            for (int i = 0; i < cantidad; i++)
            {
                Console.WriteLine($"{i + 1}. {ciudades[i]}");
            }
        }

        // MostrarGrafo
        public void MostrarGrafo()
        {
            Console.WriteLine("\n=======Matriz de adyacencia======");
            Console.WriteLine("(0 = la misma ciudad, -1 = sin conexión directa, otro número = km)");
            Console.WriteLine();

            Console.Write("".PadRight(16));
            for (int j = 0; j < cantidad; j++)
            {
                Console.Write((j + 1).ToString().PadLeft(6));
            }
            Console.WriteLine();

            for (int i = 0; i < cantidad; i++)
            {
                Console.Write(((i + 1) + ". " + ciudades[i]).PadRight(16));

                for (int j = 0; j < cantidad; j++)
                {
                    Console.Write(matriz[i, j].ToString().PadLeft(6));
                }
                Console.WriteLine();
            }
        }

        // Dijkstra (llena las distancias mínimas desde el origen y el camino previo de cada ciudad)
        public void Dijkstra(int origen, int[] distancia, int[] previo, bool mostrarPasos)
        {
            bool[] visitado = new bool[cantidad];

            for (int i = 0; i < cantidad; i++)
            {
                distancia[i] = int.MaxValue;
                previo[i] = -1;
            }

            distancia[origen] = 0;

            for (int paso = 1; paso <= cantidad; paso++)
            {
                int u = -1;

                for (int i = 0; i < cantidad; i++)
                {
                    if (!visitado[i] && (u == -1 || distancia[i] < distancia[u]))
                        u = i;
                }

                if (u == -1 || distancia[u] == int.MaxValue)
                    break;

                visitado[u] = true;

                if (mostrarPasos)
                    Console.WriteLine($"Paso {paso}: se elige {ciudades[u]} (distancia {distancia[u]} km)");

                for (int v = 0; v < cantidad; v++)
                {
                    if (matriz[u, v] > 0 && !visitado[v])
                    {
                        int nueva = distancia[u] + matriz[u, v];

                        if (nueva < distancia[v])
                        {
                            if (mostrarPasos)
                                Console.WriteLine($"         {ciudades[v]}: {Texto(distancia[v])} -> {nueva} km (pasando por {ciudades[u]})");

                            distancia[v] = nueva;
                            previo[v] = u;
                        }
                    }
                }
            }
        }

        // ConstruirRuta (recorre el camino previo desde el destino hasta el origen)
        public List<int> ConstruirRuta(int[] previo, int destino)
        {
            List<int> ruta = new List<int>();
            int actual = destino;

            while (actual != -1)
            {
                ruta.Insert(0, actual);
                actual = previo[actual];
            }

            return ruta;
        }

        // RutaMasCorta
        public void RutaMasCorta(int origen, int destino, bool mostrarPasos)
        {
            int[] distancia = new int[cantidad];
            int[] previo = new int[cantidad];

            Console.WriteLine();
            if (mostrarPasos)
            {
                Console.WriteLine("PASO A PASO (Dijkstra)");
                Console.WriteLine(new string('-', 60));
            }

            Dijkstra(origen, distancia, previo, mostrarPasos);

            if (mostrarPasos)
                Console.WriteLine(new string('-', 60));

            Console.WriteLine($"RUTA MÁS CORTA: {ciudades[origen]} -> {ciudades[destino]}");

            if (distancia[destino] == int.MaxValue)
            {
                Console.WriteLine("No existe ninguna ruta entre esas dos ciudades.");
            }
            else
            {
                List<int> ruta = ConstruirRuta(previo, destino);
                string texto = "";

                for (int i = 0; i < ruta.Count; i++)
                {
                    texto += ciudades[ruta[i]];

                    if (i < ruta.Count - 1)
                        texto += " -> ";
                }

                Console.WriteLine($"Ruta: {texto}");
                Console.WriteLine($"Distancia total: {distancia[destino]} km");
            }

            Console.WriteLine();
            Console.WriteLine($"Distancias mínimas desde {ciudades[origen]} a todas las ciudades:");
            for (int i = 0; i < cantidad; i++)
            {
                Console.WriteLine($"  {ciudades[i].PadRight(14)} {Texto(distancia[i])}");
            }
        }

        // Texto
        private string Texto(int distancia)
        {
            return distancia == int.MaxValue ? "infinito" : distancia + " km";
        }
    }
}