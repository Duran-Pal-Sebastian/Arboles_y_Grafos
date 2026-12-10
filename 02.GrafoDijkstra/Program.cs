using System;

namespace proyecto3_grafoDijkstra
{
    class Program
    {
        static Grafo grafo = new Grafo();

        // Main
        static void Main(string[] args)
        {
            int opcion;

            do
            {
                Console.Clear();

                Console.WriteLine("=== RUTA MÁS CORTA ENTRE CIUDADES (DIJKSTRA) ===");
                Console.WriteLine("1. Mostrar ciudades");
                Console.WriteLine("2. Mostrar matriz de adyacencia");
                Console.WriteLine("3. Buscar la ruta más corta entre dos ciudades");
                Console.WriteLine("0. Salir");

                opcion = LeerEntero("Seleccione una opción: ");

                switch (opcion)
                {
                    case 1:
                        grafo.MostrarCiudades();
                        Pausa();
                        break;
                    case 2:
                        grafo.MostrarGrafo();
                        Pausa();
                        break;
                    case 3:
                        BuscarRuta();
                        break;
                    case 0:
                        Console.WriteLine("Saliendo...");
                        break;
                    default:
                        Console.WriteLine("Opción no válida.");
                        Pausa();
                        break;
                }
            } while (opcion != 0);
        }

        // Pausa
        static void Pausa()
        {
            Console.WriteLine();
            Console.WriteLine("Presiona una tecla para continuar...");
            Console.ReadKey();
        }

        // LeerEntero
        static int LeerEntero(string mensaje)
        {
            int valor;
            Console.Write(mensaje);

            while (!int.TryParse(Console.ReadLine(), out valor))
            {
                Console.Write("Dato no válido, intenta de nuevo: ");
            }

            return valor;
        }

        // LeerEnteroEnRango
        static int LeerEnteroEnRango(string mensaje, int min, int max)
        {
            int valor = LeerEntero(mensaje);

            while (valor < min || valor > max)
            {
                valor = LeerEntero($"Debe estar entre {min} y {max}: ");
            }

            return valor;
        }

        // BuscarRuta
        static void BuscarRuta()
        {
            grafo.MostrarCiudades();
            Console.WriteLine();

            int origen = LeerEnteroEnRango($"Número de la ciudad de origen (1-{grafo.Cantidad}): ", 1, grafo.Cantidad);
            int destino = LeerEnteroEnRango($"Número de la ciudad de destino (1-{grafo.Cantidad}): ", 1, grafo.Cantidad);

            if (origen == destino)
            {
                Console.WriteLine("El origen y el destino son la misma ciudad: la distancia es 0 km.");
                Pausa();
                return;
            }

            Console.Write("¿Mostrar el paso a paso del algoritmo? (s/n): ");
            string respuesta = Console.ReadLine();
            bool pasos = respuesta != null && respuesta.Trim().ToLower() == "s";

            grafo.RutaMasCorta(origen - 1, destino - 1, pasos);
            Pausa();
        }
    }
}