using Clases;
using System;

namespace Ejecucion
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // para que las tildes, la ñ y los recuadros se vean bien en la consola
            try
            {
                Console.OutputEncoding = System.Text.Encoding.UTF8;
                Console.Title = "Planchado y Pintura";
            }
            catch { }

            // se arma el taller igual que en semana 15: grafo -> matriz -> aristas
            Grafo taller = new Grafo();
            taller.GenerarMatriz();
            taller.CrearGrafo();

            int opcion = 0;

            do
            {
                Console.Clear();
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine("===============================================");
                Console.WriteLine("     TALLER DE PLANCHADO Y PINTURA SAN JUAN    ");
                Console.WriteLine("===============================================");

                Console.WriteLine("1. Registrar Vehículo");
                Console.WriteLine("2. Revisar Vehículo (Diagnóstico y Tarifas)");
                Console.WriteLine("3. Buscar Vehículo");
                Console.WriteLine("4. Mostrar Vehículos");
                Console.WriteLine("5. Reporte General");
                Console.WriteLine("6. Mostrar Grafo");
                Console.WriteLine("7. Mostrar Matriz de Adyacencia");
                Console.WriteLine("8. Sacar Carro");
                Console.WriteLine("9. Salir");
                Console.WriteLine("===============================================");

                Console.Write("Seleccione una opción: ");
                Console.ResetColor();

                if (!int.TryParse(Console.ReadLine(), out opcion))
                {
                    Console.WriteLine("Debe ingresar un número.");
                    Console.ReadKey();
                    continue;
                }

                switch (opcion)
                {
                    case 1:
                        Console.Clear();
                        taller.RegistrarVehiculo();
                        break;

                    case 2:
                        Console.Clear();
                        taller.RevisarVehiculo();
                        break;

                    case 3:
                        Console.Clear();
                        taller.BuscarVehiculo();
                        break;

                    case 4:
                        Console.Clear();
                        taller.MostrarVehiculos();
                        break;

                    case 5:
                        Console.Clear();
                        taller.MostrarReporte();
                        break;

                    case 6:
                        Console.Clear();
                        taller.MostrarGrafo();
                        break;

                    case 7:
                        Console.Clear();
                        taller.MostrarMatriz();
                        break;

                    case 8:
                        Console.Clear();
                        taller.SacarCarro();
                        break;

                    case 9:
                        Console.WriteLine("\nGracias por utilizar el sistema.");
                        break;

                    default:
                        Console.WriteLine("Opción incorrecta.");
                        break;
                }

                if (opcion != 9)
                {
                    Console.WriteLine();
                    Console.Write("Presione una tecla para regresar al menú...");
                    Console.ReadKey();
                }

            } while (opcion != 9);

        }
    }
}
