namespace Pilas__Stacks_
{

    class NavegadorWebInteractivo
    {
        static Stack<string> historial = new Stack<string>();

        static void Main()
        {
            bool continuar = true;

            while (continuar)
            {
                Console.WriteLine("\n.....Menu Navegador Web.....");
                Console.WriteLine("1 Visitar nueva pagina");
                Console.WriteLine("2 Regresar a la anterior");
                Console.WriteLine("3 Mostrar historial");
                Console.WriteLine("4 Salir");
                Console.Write("Elige una opción ");
                string opcion = Console.ReadLine();

                switch (opcion)
                {
                    case "1":
                        Console.Write("Escribe la URL de la pagina: ");
                        string nuevaPagina = Console.ReadLine();
                        historial.Push(nuevaPagina);
                        Console.WriteLine($"Visitaste: {nuevaPagina}");
                        break;

                    case "2":
                        if (historial.Count > 1)
                        {
                            historial.Pop(); // Sali de la actual
                            Console.WriteLine($"Regresaste a: {historial.Peek()}");
                        }
                        else
                        {
                            Console.WriteLine("No hay paginas anteriores para regresar");
                        }
                        break;

                    case "3":
                        Console.WriteLine("\n.....Historial de Navegacion.....");
                        foreach (var pagina in historial)
                        {
                            Console.WriteLine(pagina);
                        }
                        break;

                    case "4":
                        continuar = false;
                        Console.WriteLine("Saliendo...");
                        break;

                    default:
                        Console.WriteLine("Opcion invalida, intenta de nuevo");
                        break;
                }
            }
        }
    }
}
