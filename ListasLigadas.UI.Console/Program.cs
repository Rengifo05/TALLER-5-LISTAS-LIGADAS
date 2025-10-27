using System;
using ListasLigadas.Core;
namespace ListasLigadas.UI.App
{
    class Program
    {
        static void Main(string[] args)
        {
            var lista = new ListaLigada();
            int opcion;

            do
            {
                System.Console.WriteLine("\n MIENÚ DE LISTA LIGADA");
                System.Console.WriteLine("1. Insertar al inicio");
                System.Console.WriteLine("2. Insertar al final");
                System.Console.WriteLine("3. Eliminar un elemento");
                System.Console.WriteLine("4. Buscar un elemento");
                System.Console.WriteLine("5. Mostrar lista");
                System.Console.WriteLine("0. Salir");
                System.Console.Write("Seleccione una opción: ");

                if (!int.TryParse(System.Console.ReadLine(), out opcion)) opcion = -1;
                System.Console.WriteLine();

                switch (opcion)
                {
                    case 1:
                        System.Console.Write("Ingrese el valor a insertar al inicio: ");
                        if (int.TryParse(System.Console.ReadLine(), out int valInicio))
                            lista.InsertarInicio(valInicio);
                        break;

                    case 2:
                        System.Console.Write("Ingrese el valor a insertar al final: ");
                        if (int.TryParse(System.Console.ReadLine(), out int valFinal))
                            lista.InsertarFinal(valFinal);
                        break;

                    case 3:
                        System.Console.Write("Ingrese el valor a eliminar: ");
                        if (int.TryParse(System.Console.ReadLine(), out int valEliminar))
                        {
                            if (lista.Eliminar(valEliminar))
                                System.Console.WriteLine("Elemento eliminado.");
                            else
                                System.Console.WriteLine("Elemento no encontrado.");
                        }
                        break;

                    case 4:
                        System.Console.Write("Ingrese el valor a buscar: ");
                        if (int.TryParse(System.Console.ReadLine(), out int valBuscar))
                            System.Console.WriteLine(lista.Buscar(valBuscar) ? "Elemento encontrado." : "No se encontró el elemento.");
                        break;

                    case 5:
                        System.Console.WriteLine("Lista actual: " + lista.Mostrar());
                        break;

                    case 0:
                        System.Console.WriteLine("Saliendo del programa...");
                        break;

                    default:
                        System.Console.WriteLine("Opción inválida. Intente nuevamente.");
                        break;
                }

            } while (opcion != 0);
        }
    }
}
