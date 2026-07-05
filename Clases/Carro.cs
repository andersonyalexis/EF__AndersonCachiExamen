using System;

namespace Clases
{
    // CARRO: el vehiculo que ingresa al taller
    public class Carro
    {
        public string placa = "";
        public string propietario = "";
        public string marca = "";
        public string modelo = "";
        public string color = "";
        public double total = 0;
        public Pila reparaciones = new Pila(); // PILA con el historial de reparaciones

        public void Mostrar()
        {
            Console.WriteLine("===============================================");
            Console.WriteLine("PLACA: " + placa);
            Console.WriteLine("PROPIETARIO: " + propietario);
            Console.WriteLine("MARCA/MODELO: " + marca + " " + modelo + " | COLOR: " + color);
            Console.WriteLine("-----------------------------------------------");
            Console.WriteLine("DETALLE DE DAÑOS / REPARACIONES:");
            if (reparaciones.EstaVacia())
            {
                Console.WriteLine("Ingresado para evaluación.");
            }
            else
            {
                reparaciones.Mostrar();
            }
            Console.WriteLine("-----------------------------------------------");
            Console.WriteLine("TOTAL ESTIMADO: S/. " + total.ToString("F2"));
            Console.WriteLine("===============================================");
        }
    }
}
