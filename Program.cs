using System;

class Program
{
    static void Main(string[] args)
    {
        ArbolRecetas arbol = new ArbolRecetas();
        int opcion = 0;

        do
        {
            Console.Clear();
            Console.WriteLine("=== MENÚ PRINCIPAL - REPOSTERÍA ===");
            Console.WriteLine("1. Ver estructura completa del árbol");
            Console.WriteLine("2. Navegar por categorías y recetas");
            Console.WriteLine("3. Salir");
            Console.Write("Selecciona una opción: ");

            opcion = int.Parse(Console.ReadLine());

            switch (opcion)
            {
                case 1:
                    Console.Clear();
                    arbol.Recorrer(arbol.Raiz);
                    Console.WriteLine("\nPresiona ENTER para volver...");
                    Console.ReadLine();
                    break;

                case 2:
                    arbol.Navegar();
                    break;
            }

        } while (opcion != 3);

        Console.WriteLine("Gracias por usar el sistema.");
    }
}
