using System;
namespace ArbolBusqueda
{
    class Nodo
    {
        public int dato;
        public Nodo Izquierdo;
        public Nodo Derecho;
        public Nodo(int dato)
        {
            this.dato = dato;
            Izquierdo = null;
            Derecho = null;
        }
    }
    class ArbolBinario
    {
        public Nodo Raiz;
        public void Insertar(int dato)
        {
            Raiz = InsertarNodo(Raiz, dato);
        }

        private Nodo InsertarNodo(Nodo actual, int dato)
        {
            if (actual == null)
                return new Nodo(dato);

            if (dato < actual.dato)
                actual.Izquierdo = InsertarNodo(actual.Izquierdo, dato);

            else if (dato > actual.dato)
                actual.Derecho = InsertarNodo(actual.Derecho, dato);

            else
                Console.WriteLine("El dato ya existe");


            return actual;
        }
        public bool Buscar(int dato)
        {
            Nodo actual = Raiz;

            while (actual != null)
            {
                if (dato == actual.dato)
                    return true;

                if (dato < actual.dato)
                    actual = actual.Izquierdo;
                else
                    actual = actual.Derecho;
            }
            return false;

        }

        public void Eliminar(int dato)
        {
            Raiz = EliminarNodo(Raiz, dato);
        }

        private Nodo EliminarNodo(Nodo actual, int dato)
        {
            if (actual == null)
                return null;

            if (dato < actual.dato)
                actual.Izquierdo = EliminarNodo(actual.Izquierdo, dato);

            else if (dato > actual.dato)
                actual.Derecho = EliminarNodo(actual.Derecho, dato);

            else
            {
                if (actual.Izquierdo == null)
                    return actual.Derecho;

                if (actual.Derecho == null)
                    return actual.Izquierdo;

                Nodo sucesor = actual.Derecho;
                while (sucesor.Izquierdo != null)
                    sucesor = sucesor.Izquierdo;

                actual.dato = sucesor.dato;

                actual.Derecho = EliminarNodo(actual.Derecho, sucesor.dato);
            }
            return actual;
        }

        //PREORDEN
        public void Preorden(Nodo actual)
        {
            if (actual != null)
            {
                Console.Write(actual.dato + " ");
                Preorden(actual.Izquierdo);
                Preorden(actual.Derecho);
            }
        }

        //INORDEN
        public void Inorden(Nodo actual)
        {
            if (actual != null)
            {
                Inorden(actual.Izquierdo);
                Console.Write(actual.dato + " ");
                Inorden(actual.Derecho);
            }
        }

        //POSTORDEN
        public void Postorden(Nodo actual)
        {
            if (actual != null)
            {
                Postorden(actual.Izquierdo);
                Postorden(actual.Derecho);
                Console.Write(actual.dato + " ");
            }
        }


    }

    class program
    {
        static void Main()
        {
            ArbolBinario arbol = new ArbolBinario();
            int opcion, numero;

            do
            {
                Console.WriteLine("=====ARBOL BINARIO=====");
                Console.WriteLine("1. INSERTAR");
                Console.WriteLine("2. BUSCAR");
                Console.WriteLine("3. ELIMINAR");
                Console.WriteLine("4. RECORRIDO PREORDEN");
                Console.WriteLine("5. RECORRIDO INORDEN");
                Console.WriteLine("6. RECORRIDO POSTORDEN");
                Console.WriteLine("7. SALIR");
                Console.Write("Seleccione opcion: ");

                if (!int.TryParse(Console.ReadLine(), out opcion))
                {
                    Console.WriteLine("Opcion invalida.");
                    Console.WriteLine();
                    continue;
                }
                switch (opcion)
                {
                    case 1:
                        Console.Write("Numero a insertar: ");
                        if (int.TryParse(Console.ReadLine(), out numero))
                        {
                            if (arbol.Buscar(numero))
                                Console.WriteLine("El dato ya existe");
                            else
                            {
                                arbol.Insertar(numero);
                                Console.WriteLine("Numero insertado exitosamente.");
                            }
                        }
                        else
                            Console.WriteLine("Numero invalido.");
                        break;

                    case 2:
                        Console.Write("Numero a buscar: ");
                        if (int.TryParse(Console.ReadLine(), out numero))
                            Console.WriteLine(arbol.Buscar(numero)
                                ? "El numero existe"
                                : "El numero no existe");
                        else
                            Console.WriteLine("Numero invalido.");
                        break;

                    case 3:
                        Console.Write("Numero a eliminar: ");
                        if (int.TryParse(Console.ReadLine(), out numero))
                        {
                            if (arbol.Buscar(numero))
                            {
                                arbol.Eliminar(numero);
                                Console.WriteLine("Numero eliminado exitosamente.");
                            }
                            else
                                Console.WriteLine("No se encontro ningun numero");
                        }
                        else
                            Console.WriteLine("Numero invalido.");
                        break;

                    case 4:
                        if (arbol.Raiz == null)
                        {
                            Console.WriteLine("El arbol esta vacio.");
                            break;
                        }
                        Console.Write("Preorden: ");
                        arbol.Preorden(arbol.Raiz);
                        Console.WriteLine();
                        break;

                    case 5:
                        if (arbol.Raiz == null)
                        {
                            Console.WriteLine("El arbol esta vacio.");
                            break;
                        }
                        Console.Write("Inorden: ");
                        arbol.Inorden(arbol.Raiz);
                        Console.WriteLine();
                        break;

                    case 6:
                        if (arbol.Raiz == null)
                        {
                            Console.WriteLine("El arbol esta vacio.");
                            break;
                        }
                        Console.Write("Postorden: ");
                        arbol.Postorden(arbol.Raiz);
                        Console.WriteLine();
                        break;

                    case 7:
                        Console.WriteLine("Saliendo...");
                        break;

                    default:
                        Console.WriteLine("Opcion invalida.");
                        break;
                }
                Console.WriteLine();
            } while (opcion != 7);
        }
    }
}