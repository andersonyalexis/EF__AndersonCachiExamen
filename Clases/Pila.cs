using System;

namespace Clases
{
    // PILA (LIFO): la ultima reparacion agregada queda en la cima
    public class Pila
    {
        public Reparacion cima = null;

        public void Apilar(string desc, double costo)
        {
            Reparacion nuevo = new Reparacion();
            nuevo.descripcion = desc;
            nuevo.costo = costo;

            nuevo.sig = cima;
            cima = nuevo;
        }

        public Reparacion Desapilar()
        {
            if (cima == null) return null;

            Reparacion temp = cima;
            cima = cima.sig;
            return temp;
        }

        public bool EstaVacia()
        {
            return cima == null;
        }

        public void Mostrar()
        {
            Reparacion temp = cima;
            while (temp != null)
            {
                Console.WriteLine("• " + temp.descripcion + " (S/. " + temp.costo.ToString("F2") + ")");
                temp = temp.sig;
            }
        }
    }
}
