using System;

namespace SistemaGestionAportes
{
    class Program
    {
        static void Main(string[] args)
        {
            SistemaAportes sistema = new SistemaAportes();

            int opcion = 0;

            do
            {
                Console.Clear();

                Console.WriteLine("======================================");
                Console.WriteLine("    SISTEMA DE GESTION DE APORTES");
                Console.WriteLine("======================================");
                Console.WriteLine("1. Registrar integrante");
                Console.WriteLine("2. Registrar aporte mensual");
                Console.WriteLine("3. Visualizar integrantes");
                Console.WriteLine("4. Consultar integrante y aportes");
                Console.WriteLine("5. Mostrar reporte general");
                Console.WriteLine("6. Salir");
                Console.WriteLine("======================================");

                Console.Write("Seleccione una opcion: ");

                if (!int.TryParse(Console.ReadLine(), out opcion))
                {
                    Console.WriteLine("Error: ingrese un numero.");
                    Console.ReadKey();
                    continue;
                }

                try
                {
                    switch (opcion)
                    {
                        case 1:
                            sistema.RegistrarIntegrante();
                            break;

                        case 2:
                            sistema.RegistrarAporte();
                            break;

                        case 3:
                            sistema.VisualizarIntegrantes();
                            break;

                        case 4:
                            sistema.ConsultarIntegrante();
                            break;

                        case 5:
                            sistema.MostrarReporte();
                            break;

                        case 6:
                            Console.WriteLine("Gracias por utilizar el sistema.");
                            break;

                        default:
                            Console.WriteLine("Error: opcion no valida.");
                            break;
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Error: " + ex.Message);
                }

                if (opcion != 6)
                {
                    Console.WriteLine("\nPresione una tecla para continuar...");
                    Console.ReadKey();
                }

            } while (opcion != 6);
        }
    }
}