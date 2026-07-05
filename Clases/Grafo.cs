using System;

namespace Clases
{
    public class Grafo
    {
        //1. Lista de Vertices (las estaciones del taller)
        //2. Matriz de Adyacencia (el flujo entre estaciones)
        //3. ABB con el inventario global de carros (busqueda y reporte por placa)

        ListaSimple l_vertices = new ListaSimple();
        int[,] ma;
        Arbol inventario = new Arbol();

        //datos iniciales de las estaciones del taller
        string[] nom_estaciones = { "RECEPCIÓN Y EVALUACIÓN", "ÁREA DE PLANCHADO", "PREPARACIÓN Y MASILLADO", "CABINA DE PINTURA", "ACABADO Y ENTREGA" };

        public Grafo()
        {
            for (int i = 0; i < nom_estaciones.Length; i++)
            {
                Estacion e = new Estacion();
                e.nombre = nom_estaciones[i];

                if (e.nombre == "CABINA DE PINTURA")
                {
                    e.filtros_hermeticos = true; // estación especializada
                }

                l_vertices.Insertar(e);
            }
            ma = new int[nom_estaciones.Length, nom_estaciones.Length];
        }

        public Vertice GetInicio()
        {
            return l_vertices.primero;
        }

        //matriz: flujo secuencial del taller (aqui no es aleatoria como en semana 15)
        public void GenerarMatriz()
        {
            ma[0, 1] = 1; // Recepción -> Planchado
            ma[1, 2] = 1; // Planchado -> Masillado
            ma[2, 3] = 1; // Masillado -> Pintura
            ma[3, 4] = 1; // Pintura -> Entrega
        }

        public void MostrarMatriz()
        {
            Console.WriteLine("--- MATRIZ DE ADYACENCIA DEL TALLER ---");
            Console.Write("      ");
            for (int i = 0; i < ma.GetLength(0); i++)
            {
                Console.Write("E" + i + "  ");
            }
            Console.WriteLine("\n-------------------------------------");

            for (int i = 0; i < ma.GetLength(0); i++)
            {
                Console.Write("E" + i + " |  ");
                for (int j = 0; j < ma.GetLength(1); j++)
                {
                    Console.Write(ma[i, j] + "   ");
                }
                Console.WriteLine();
            }

            Console.WriteLine("\nLeyenda:");
            Vertice temp = l_vertices.primero;
            int k = 0;
            while (temp != null)
            {
                Console.WriteLine("E" + k + " = " + temp.dato.nombre);
                temp = temp.sig;
                k++;
            }
        }

        public void CrearGrafo()
        {
            Random r = new Random();
            Vertice temp_i = l_vertices.primero;
            for (int i = 0; i < ma.GetLength(0); i++)
            {
                Vertice temp_j = l_vertices.primero;
                for (int j = 0; j < ma.GetLength(1); j++)
                {
                    //i,j
                    //temp_i,temp_j
                    if (ma[i, j] == 1)
                    {
                        //unir temp_i con el temp_j (peso = tiempo estimado en minutos)
                        temp_i.ls.Insertar(temp_j, r.Next(30, 181));
                    }
                    temp_j = temp_j.sig;
                }
                temp_i = temp_i.sig;
            }
        }

        // devuelve el vertice que esta en la posicion pos de la lista
        private Vertice VerticeEn(int pos)
        {
            Vertice temp = l_vertices.primero;
            for (int i = 0; i < pos && temp != null; i++)
            {
                temp = temp.sig;
            }
            return temp;
        }

        // devuelve el indice de la estacion donde esta el carro (-1 si no esta en ninguna)
        private int EstacionDe(string placa)
        {
            Vertice temp = l_vertices.primero;
            int i = 0;
            while (temp != null)
            {
                if (temp.dato.carros.BuscarPorPlaca(placa) != null)
                {
                    return i;
                }
                temp = temp.sig;
                i++;
            }
            return -1;
        }

        public void RegistrarVehiculo()
        {
            Console.WriteLine("===============================================");
            Console.WriteLine("          REGISTRAR NUEVO VEHÍCULO             ");
            Console.WriteLine("===============================================");

            Console.Write("Ingrese Placa: ");
            string placa = (Console.ReadLine() ?? "").Trim().ToUpper();

            if (placa == "")
            {
                Console.WriteLine("\nLa placa no puede estar vacía.");
                return;
            }

            // el ABB no permite registrar dos carros con la misma placa
            if (inventario.Buscar(placa) != null)
            {
                Console.WriteLine("\nYa existe un vehículo registrado con la placa " + placa + ".");
                return;
            }

            Carro nuevo = new Carro();
            nuevo.placa = placa;

            Console.Write("Propietario: ");
            nuevo.propietario = (Console.ReadLine() ?? "").Trim();
            Console.Write("Marca: ");
            nuevo.marca = (Console.ReadLine() ?? "").Trim();
            Console.Write("Modelo: ");
            nuevo.modelo = (Console.ReadLine() ?? "").Trim();
            Console.Write("Color: ");
            nuevo.color = (Console.ReadLine() ?? "").Trim();

            // entra a la COLA de la primera estación del grafo (orden de llegada)
            VerticeEn(0).dato.carros.Encolar(nuevo);
            // y al ABB del inventario global
            inventario.Insertar(nuevo);

            Console.WriteLine("\nVehículo registrado con éxito en la estación: Recepción y Evaluación.");
        }

        public void RevisarVehiculo()
        {
            Console.WriteLine("===============================================");
            Console.WriteLine("       REVISIÓN DE CARRO - DAÑOS Y TARIFAS     ");
            Console.WriteLine("===============================================");
            Console.Write("Ingrese la placa del vehículo a revisar: ");
            string placa = (Console.ReadLine() ?? "").Trim().ToUpper();

            int nodoActual = EstacionDe(placa);

            if (nodoActual == -1)
            {
                if (inventario.Buscar(placa) != null)
                {
                    Console.WriteLine("\nEl vehículo ya fue entregado, no se encuentra en el taller.");
                }
                else
                {
                    Console.WriteLine("\nEl vehículo no se encuentra en ninguna estación activa del taller.");
                }
                return;
            }

            Vertice vActual = VerticeEn(nodoActual);
            Carro carro = vActual.dato.carros.BuscarPorPlaca(placa);

            Console.WriteLine("\nEstación actual en el Grafo: [" + vActual.dato + "]");
            carro.Mostrar();

            int subOpcion = 0;
            do
            {
                Console.WriteLine("\n--- SELECCIONE LOS DAÑOS VERIFICADOS ---");
                Console.WriteLine("1. Choque en la Puerta Delantera (S/. 250)");
                Console.WriteLine("2. Daño en el Techo (S/. 300)");
                Console.WriteLine("3. Parachoques Delantero (S/. 200)");
                Console.WriteLine("4. Parachoques Trasero (S/. 200)");
                Console.WriteLine("5. Puertas Traseras (S/. 250)");
                Console.WriteLine("6. Capota / Capó (S/. 350)");
                Console.WriteLine("7. PLANCHADO Y PINTURA TOTAL DEL CARRO (S/. 3000)");
                Console.WriteLine("8. Terminar revisión de daños");
                Console.Write("Seleccione una opción (1-8): ");

                if (!int.TryParse(Console.ReadLine(), out subOpcion))
                {
                    subOpcion = -1;
                }

                switch (subOpcion)
                {
                    case 1:
                        carro.reparaciones.Apilar("Reparación de Puerta Delantera", 250);
                        carro.total = carro.total + 250;
                        break;
                    case 2:
                        carro.reparaciones.Apilar("Reparación de Techo", 300);
                        carro.total = carro.total + 300;
                        break;
                    case 3:
                        carro.reparaciones.Apilar("Reparación de Parachoques Delantero", 200);
                        carro.total = carro.total + 200;
                        break;
                    case 4:
                        carro.reparaciones.Apilar("Reparación de Parachoques Trasero", 200);
                        carro.total = carro.total + 200;
                        break;
                    case 5:
                        carro.reparaciones.Apilar("Reparación de Puertas Traseras", 250);
                        carro.total = carro.total + 250;
                        break;
                    case 6:
                        carro.reparaciones.Apilar("Reparación de Capota", 350);
                        carro.total = carro.total + 350;
                        break;
                    case 7:
                        carro.reparaciones.Apilar("PLANCHADO Y PINTURA TOTAL", 3000);
                        carro.total = carro.total + 3000;
                        break;
                    case 8:
                        Console.WriteLine("Guardando diagnóstico del coche...");
                        break;
                    default:
                        Console.WriteLine("Opción inválida.");
                        break;
                }

                if (subOpcion >= 1 && subOpcion <= 7)
                {
                    Console.WriteLine("¡Falla agregada correctamente! (se apiló la reparación)");
                }

            } while (subOpcion != 8);

            // siguiendo las aristas de la matriz, el carro avanza a la siguiente estación
            int siguiente = nodoActual + 1;
            if (siguiente < nom_estaciones.Length && ma[nodoActual, siguiente] == 1)
            {
                Vertice vSiguiente = VerticeEn(siguiente);

                vActual.dato.carros.SacarPorPlaca(placa);   // sale de la cola actual
                vSiguiente.dato.carros.Encolar(carro);      // entra a la cola de la siguiente

                Console.WriteLine("\nSiguiendo el flujo de aristas, el vehículo avanza a: [" + vSiguiente.dato.nombre + "].");

                if (vSiguiente.dato.filtros_hermeticos)
                {
                    Console.WriteLine("Cabina hermética: filtros activados para el pintado.");
                }
            }
            else
            {
                Console.WriteLine("\nEl vehículo está en la estación final (Listo para entrega).");
            }
        }

        public void BuscarVehiculo()
        {
            Console.WriteLine("--- BUSCAR VEHÍCULO ---");
            Console.Write("Ingrese Placa: ");
            string placa = (Console.ReadLine() ?? "").Trim().ToUpper();

            // la busqueda se hace en el ABB (por placa)
            Carro c = inventario.Buscar(placa);

            if (c != null)
            {
                string ubicacion = "Entregado / Fuera de Talleres";
                int pos = EstacionDe(placa);
                if (pos != -1)
                {
                    ubicacion = VerticeEn(pos).dato.nombre;
                }
                Console.WriteLine("\nESTACIÓN ACTUAL: " + ubicacion);
                c.Mostrar();
            }
            else
            {
                Console.WriteLine("El vehículo consultado no existe.");
            }
        }

        public void MostrarVehiculos()
        {
            Console.WriteLine("--- VEHÍCULOS ACTUALES EN EL GRAFO ---");
            bool tieneCarros = false;

            Vertice temp = l_vertices.primero;
            while (temp != null)
            {
                if (!temp.dato.carros.EstaVacia())
                {
                    tieneCarros = true;
                    Console.WriteLine("\nEstación Activa: " + temp.dato.nombre + " (en orden de llegada)");
                    temp.dato.carros.Mostrar();
                }
                temp = temp.sig;
            }

            if (!tieneCarros)
            {
                Console.WriteLine("No hay carros procesándose en las estaciones.");
            }
        }

        public void MostrarReporte()
        {
            Console.WriteLine("=================================================");
            Console.WriteLine("         REPORTE GENERAL DE INGRESOS             ");
            Console.WriteLine("=================================================");

            if (inventario.EstaVacio())
            {
                Console.WriteLine("No se registran operaciones hoy.");
                return;
            }

            Console.WriteLine("(ordenado por placa - recorrido InOrden del ABB)\n");
            double totalTaller = 0;
            inventario.InOrden(ref totalTaller);

            Console.WriteLine("-------------------------------------------------");
            Console.WriteLine("TOTAL RECAUDADO EN CAJA: S/. " + totalTaller.ToString("F2"));
            Console.WriteLine("=================================================");
        }

        public void MostrarGrafo()
        {
            Console.WriteLine("--- RECORRIDO COMPLETO DE ESTACIONES ---");
            Vertice temp = l_vertices.primero;
            while (temp != null)
            {
                Console.WriteLine("[" + temp.dato + "]");

                Arista a = temp.ls.primero;
                while (a != null)
                {
                    Console.WriteLine("   ➔ pasa a: " + a.destino.dato.nombre + " (" + a.peso + " min aprox.)");
                    a = a.sig;
                }
                temp = temp.sig;
            }
        }

        public void SacarCarro()
        {
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("  ╔═══════════════════════════════════════════════════════╗");
            Console.WriteLine("  ║              RETIRAR / ENTREGAR VEHÍCULO               ║");
            Console.WriteLine("  ╚═══════════════════════════════════════════════════════╝");
            Console.ResetColor();

            Console.Write("   Ingrese la placa del vehículo a retirar: ");
            string placa = (Console.ReadLine() ?? "").Trim().ToUpper();

            int nodoActual = EstacionDe(placa);

            if (nodoActual == -1)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("\n   El vehículo no se encuentra activo en ninguna estación del taller.");
                Console.ResetColor();
                return;
            }

            Vertice vActual = VerticeEn(nodoActual);
            Carro carro = vActual.dato.carros.BuscarPorPlaca(placa);

            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("\n   Ubicación actual en el Grafo: [ " + vActual.dato.nombre + " ]");
            Console.ResetColor();
            carro.Mostrar();

            // advertencia si intenta retirar el carro antes de la estación de entrega
            if (nodoActual < nom_estaciones.Length - 1)
            {
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine("   [ALERTA]: El vehículo aún no ha llegado a la estación final de 'Acabado y Entrega'.");
                Console.ResetColor();
            }

            Console.Write("\n  ¿Confirmar pago y retiro del vehículo? (S/N): ");
            string rpta = (Console.ReadLine() ?? "").Trim().ToUpper();

            if (rpta == "S")
            {
                Console.WriteLine();
                Console.Write("  Procesando transacción: [");
                for (int i = 0; i < 15; i++)
                {
                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.Write("█");
                    System.Threading.Thread.Sleep(60);
                }
                Console.WriteLine("] ¡Pago Recibido! ✔\n");
                Console.ResetColor();

                // sale de la cola de su estación (el reporte del ABB conserva lo cobrado)
                vActual.dato.carros.SacarPorPlaca(placa);

                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine("  ╔═══════════════════════════════════════════════════════╗");
                Console.WriteLine("  ║              ¡VEHÍCULO ENTREGADO CON ÉXITO!             ║");
                Console.WriteLine("  ╠═══════════════════════════════════════════════════════╣");
                Console.ForegroundColor = ConsoleColor.White;
                Console.WriteLine($"  ║   Placa: {carro.placa,-46} ║");
                Console.WriteLine($"  ║   Cliente: {carro.propietario,-44} ║");
                Console.WriteLine($"  ║   Total Pagado: S/. {carro.total,-35:F2} ║");
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine("  ╚═══════════════════════════════════════════════════════╝");
                Console.ResetColor();
            }
            else
            {
                Console.ForegroundColor = ConsoleColor.DarkGray;
                Console.WriteLine("\n  Operación cancelada. El vehículo permanece en su estación.");
                Console.ResetColor();
            }
        }
    }
}
