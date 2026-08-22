namespace BST_lab2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            ArbolBST arbol = new ArbolBST();

            bool continuar = true;

            while (continuar)
            {
                MostrarMenu();
                int opcion = LeerOpcion();

                switch (opcion)
                {
                    case 1:
                        Insertar(arbol);
                        break;
                    case 2:
                        Buscar(arbol);
                        break;
                    case 3:
                        Inorden(arbol);
                        break;
                    case 4:
                        Preorden(arbol);
                        break;
                    case 5:
                        Postorden(arbol);
                        break;
                    case 6:
                        continuar = false;
                        Console.WriteLine("Adios!");
                        break;
                    default:
                        Console.WriteLine("Opción inválida. Presione una tecla para continuar...");
                        Console.ReadKey();
                        break;
                }
            }
        }

        static void MostrarMenu()
        {
            Console.Clear();
            Console.WriteLine("BST");
            Console.WriteLine();
            Console.WriteLine("1. Insertar Nodo");
            Console.WriteLine("2. Buscar Nodo");
            Console.WriteLine("3. Mostrar Recorrido Inorden");
            Console.WriteLine("4. Mostrar Recorrido Preorden");
            Console.WriteLine("5. Mostrar Recorrido Postorden");
            Console.WriteLine("6. Salir");
            Console.WriteLine();
            Console.Write("Seleccione una opción: ");
        }

        static int LeerOpcion()
        {
            string? entrada = Console.ReadLine();
            if (int.TryParse(entrada, out int opcion))
            {
                return opcion;
            }
            return -1;
        }

        static void Insertar(ArbolBST arbol)
        {
            Console.Clear();
            Console.Write("Ingrese el nodo a insertar: ");
            string? entrada = Console.ReadLine();

            if (int.TryParse(entrada, out int valor))
            {
                bool insertado = arbol.insertar(valor);
                if (insertado)
                {
                    Console.WriteLine("Nodo insertado correctamente");
                }
                else
                {
                    Console.WriteLine("El valor ya existe en el árbol.");
                }
            }
            else
            {
                Console.WriteLine("Entrada inválida. Debe ingresar un número entero.");
            }

            Console.WriteLine();
            Console.WriteLine("Presione una tecla para continuar...");
            Console.ReadKey();
        }

        static void Buscar(ArbolBST arbol)
        {
            Console.Clear();
            Console.Write("Ingrese el valor a buscar: ");
            string? entrada = Console.ReadLine();

            if (int.TryParse(entrada, out int valor))
            {
                bool existe = arbol.Buscar(valor);
                Console.WriteLine();
                if (existe)
                {
                    Console.WriteLine("Resultado: El valor ya existe en el árbol.");
                }
                else
                {
                    Console.WriteLine("Resultado: El valor no existe en el árbol.");
                }
            }
            else
            {
                Console.WriteLine("Entrada inválida.");
            }

            Console.WriteLine();
            Console.WriteLine("Presione una tecla para continuar...");
            Console.ReadKey();
        }

        static void Inorden(ArbolBST arbol)
        {
            Console.Clear();
            Console.WriteLine("Recorrido Inorden");

            if (arbol.vacio())
            {
                Console.WriteLine("El árbol está vacío.");
            }
            else
            {
                var recorrido = arbol.inorden();
                Console.WriteLine(ArbolBST.listaCadena(recorrido));
            }

            Console.WriteLine();
            Console.WriteLine("Presione una tecla para continuar...");
            Console.ReadKey();
        }

        static void Preorden(ArbolBST arbol)
        {
            Console.Clear();
            Console.WriteLine("Recorrido Preorden");

            if (arbol.vacio())
            {
                Console.WriteLine("El árbol está vacío.");
            }
            else
            {
                var recorrido = arbol.preorden();
                Console.WriteLine(ArbolBST.listaCadena(recorrido));
            }

            Console.WriteLine();
            Console.WriteLine("Presione una tecla para continuar...");
            Console.ReadKey();
        }

        static void Postorden(ArbolBST arbol)
        {
            Console.Clear();
            Console.WriteLine("Recorrido Postorden");

            if (arbol.vacio())
            {
                Console.WriteLine("El árbol está vacío.");
            }
            else
            {
                var recorrido = arbol.posorden();
                Console.WriteLine(ArbolBST.listaCadena(recorrido));
            }

            Console.WriteLine();
            Console.WriteLine("Presione una tecla para continuar...");
            Console.ReadKey();
        }
    }
}
