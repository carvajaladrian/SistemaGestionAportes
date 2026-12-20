using System;

namespace SistemaGestionAportes
{
    public class SistemaAportes
    {
        // Capacidad maxima del sistema
        private const int Capacidad = 100;

        // Vector de integrantes
        private Integrante?[] integrantes =
            new Integrante?[Capacidad];

        // Matriz de aportes: integrantes y meses
        private Aporte[,] aportes =
            new Aporte[Capacidad, 12];

        // Contador de integrantes registrados
        private int cantidad = 0;

        // Vector de meses
        private string[] meses =
        {
            "Enero", "Febrero", "Marzo",
            "Abril", "Mayo", "Junio",
            "Julio", "Agosto", "Septiembre",
            "Octubre", "Noviembre", "Diciembre"
        };

        // Constructor
        public SistemaAportes()
        {
            for (int i = 0; i < Capacidad; i++)
            {
                for (int j = 0; j < 12; j++)
                {
                    aportes[i, j] =
                        new Aporte(j + 1, 0m, 'N', false);
                }
            }
        }

        // Metodo para mostrar la capacidad
        public void MostrarCapacidad()
        {
            Console.WriteLine("Capacidad maxima: " + Capacidad);
            Console.WriteLine("Integrantes registrados: " + cantidad);
            Console.WriteLine("Meses disponibles: " + meses.Length);
            Console.WriteLine("Filas de la matriz: " +
                aportes.GetLength(0));
            Console.WriteLine("Columnas de la matriz: " +
                aportes.GetLength(1));
        }

        // Buscar integrante por cedula
        private int BuscarIntegrante(string cedula)
        {
            for (int i = 0; i < cantidad; i++)
            {
                if (integrantes[i]?.Cedula == cedula)
                {
                    return i;
                }
            }

            return -1;
        }

        // Registrar un nuevo integrante
        public void RegistrarIntegrante()
        {
            Console.WriteLine("\nREGISTRO DE INTEGRANTES");
            Console.WriteLine("----------------------------");

            if (cantidad >= Capacidad)
            {
                Console.WriteLine("El sistema esta lleno.");
                return;
            }

            Console.Write("Ingrese la cedula: ");
            string cedula = Console.ReadLine()?.Trim() ?? "";

            // Validar cedula
            if (cedula.Length != 10 ||
                !long.TryParse(cedula, out _) ||
                !System.Linq.Enumerable.All(cedula, c => c >= '0' && c <= '9'))
            {
                Console.WriteLine("Error: ingrese 10 digitos numericos.");
                return;
            }

            // Verificar registros duplicados
            if (BuscarIntegrante(cedula) != -1)
            {
                Console.WriteLine("Error: la cedula ya esta registrada.");
                return;
            }

            Console.Write("Ingrese los nombres: ");
            string nombres = Console.ReadLine()?.Trim() ?? "";

            if (string.IsNullOrWhiteSpace(nombres))
            {
                Console.WriteLine("Error: los nombres son obligatorios.");
                return;
            }

            Console.Write("Ingrese el cargo: ");
            string cargo = Console.ReadLine()?.Trim() ?? "";

            if (string.IsNullOrWhiteSpace(cargo))
            {
                Console.WriteLine("Error: el cargo es obligatorio.");
                return;
            }

            // Almacenar el integrante en el vector
            integrantes[cantidad] =
                new Integrante(cedula, nombres, cargo);

            cantidad++;

            Console.WriteLine("\nIntegrante registrado correctamente.");
        }

        // Visualizar integrantes registrados
        public void VisualizarIntegrantes()
        {
            Console.WriteLine("\nINTEGRANTES REGISTRADOS");
            Console.WriteLine("----------------------------");

            if (cantidad == 0)
            {
                Console.WriteLine("No existen integrantes registrados.");
                return;
            }

            for (int i = 0; i < cantidad; i++)
            {
                Console.WriteLine("\nIntegrante N. " + (i + 1));

                integrantes[i]?.MostrarInformacion();

                Console.WriteLine("----------------------------");
            }

            Console.WriteLine("Total de integrantes: " + cantidad);
        }

        // Registrar aporte mensual
        public void RegistrarAporte()
        {
            Console.WriteLine("\nREGISTRO DE APORTES");
            Console.WriteLine("----------------------------");

            if (cantidad == 0)
            {
                Console.WriteLine("No existen integrantes registrados.");
                return;
            }

            Console.Write("Ingrese la cedula del integrante: ");
            string cedula = Console.ReadLine()?.Trim() ?? "";

            int posicion = BuscarIntegrante(cedula);

            if (posicion == -1)
            {
                Console.WriteLine("Error: integrante no encontrado.");
                return;
            }

            Console.WriteLine("Integrante: " +
                integrantes[posicion]?.Nombres);

            // Validar y convertir el mes
            Console.Write("Ingrese el mes (1-12): ");

            if (!int.TryParse(Console.ReadLine(), out int mes)
                || mes < 1 || mes > 12)
            {
                Console.WriteLine("Error: mes no valido.");
                return;
            }

            // Evitar aportes duplicados
            if (aportes[posicion, mes - 1].Estado)
            {
                Console.WriteLine("Este mes ya se encuentra pagado.");
                return;
            }

            // Validar y convertir el valor
            Console.Write("Ingrese el valor del aporte: $");

            if (!decimal.TryParse(Console.ReadLine(), out decimal valor)
                || valor <= 0)
            {
                Console.WriteLine("Error: valor no valido.");
                return;
            }

            // Validar forma de pago
            Console.Write("Forma de pago (E: efectivo, T: transferencia): ");

            if (!char.TryParse(Console.ReadLine(), out char formaPago))
            {
                Console.WriteLine("Error: ingrese una sola letra.");
                return;
            }

            formaPago = char.ToUpper(formaPago);

            if (formaPago != 'E' && formaPago != 'T')
            {
                Console.WriteLine("Error: forma de pago no valida.");
                return;
            }

            // Almacenar el aporte en la matriz
            aportes[posicion, mes - 1] =
                new Aporte(mes, valor, formaPago, true);

            Console.WriteLine("\nAporte registrado correctamente.");
            Console.WriteLine("Mes: " + meses[mes - 1]);
            Console.WriteLine("Valor: $" + valor.ToString("F2"));
            Console.WriteLine("Estado: Al dia");
        }

        // Consultar integrante y sus aportes
        public void ConsultarIntegrante()
        {
            Console.WriteLine("\nCONSULTA DE INTEGRANTES");
            Console.WriteLine("----------------------------");

            Console.Write("Ingrese la cedula: ");
            string cedula = Console.ReadLine()?.Trim() ?? "";

            int posicion = BuscarIntegrante(cedula);

            if (posicion == -1)
            {
                Console.WriteLine("Error: integrante no encontrado.");
                return;
            }

            integrantes[posicion]?.MostrarInformacion();

            Console.WriteLine("\nHISTORIAL DE APORTES");
            Console.WriteLine("----------------------------");

            decimal total = 0;
            int pagados = 0;

            for (int j = 0; j < 12; j++)
            {
                Aporte aporte = aportes[posicion, j];

                string estado = aporte.Estado
                    ? "Al dia" : "Pendiente";

                Console.WriteLine(
                    $"{meses[j],-12} ${aporte.Valor,8:F2}  {estado}");

                total += aporte.Valor;

                if (aporte.Estado)
                {
                    pagados++;
                }
            }

            Console.WriteLine("----------------------------");
            Console.WriteLine($"Total aportado: ${total:F2}");
            Console.WriteLine("Meses pagados: " + pagados);
            Console.WriteLine("Meses pendientes: " + (12 - pagados));
        }

        // Reporte general de aportes
        public void MostrarReporte()
        {
            Console.WriteLine("\nREPORTE GENERAL DE APORTES");
            Console.WriteLine("----------------------------");

            if (cantidad == 0)
            {
                Console.WriteLine("No existen integrantes registrados.");
                return;
            }

            decimal totalGeneral = 0;
            int totalPagos = 0;

            // Totales por integrante
            Console.WriteLine("\nAPORTES POR INTEGRANTE");

            for (int i = 0; i < cantidad; i++)
            {
                decimal totalIntegrante = 0;
                int pagos = 0;

                for (int j = 0; j < 12; j++)
                {
                    totalIntegrante += aportes[i, j].Valor;

                    if (aportes[i, j].Estado)
                    {
                        pagos++;
                    }
                }

                decimal promedio = pagos > 0
                    ? totalIntegrante / pagos : 0;

                Console.WriteLine("\nIntegrante: " +
                    integrantes[i]?.Nombres);

                Console.WriteLine($"Total: ${totalIntegrante:F2}");
                Console.WriteLine($"Promedio por pago: ${promedio:F2}");
                Console.WriteLine("Meses pagados: " + pagos);
                Console.WriteLine("Meses pendientes: " + (12 - pagos));

                totalGeneral += totalIntegrante;
                totalPagos += pagos;
            }

            // Totales por mes
            Console.WriteLine("\nRECAUDACION MENSUAL");
            Console.WriteLine("----------------------------");

            for (int j = 0; j < 12; j++)
            {
                decimal totalMes = 0;

                for (int i = 0; i < cantidad; i++)
                {
                    totalMes += aportes[i, j].Valor;
                }

                Console.WriteLine($"{meses[j],-12} ${totalMes,8:F2}");
            }

            // Resumen general
            decimal promedioGeneral = totalPagos > 0
                ? totalGeneral / totalPagos : 0;

            Console.WriteLine("\nRESUMEN GENERAL");
            Console.WriteLine("----------------------------");
            Console.WriteLine("Total integrantes: " + cantidad);
            Console.WriteLine("Total pagos: " + totalPagos);
            Console.WriteLine($"Total recaudado: ${totalGeneral:F2}");
            Console.WriteLine($"Promedio por pago: ${promedioGeneral:F2}");
            Console.WriteLine($"Promedio mensual: ${totalGeneral / 12:F2}");
        }
    }
}