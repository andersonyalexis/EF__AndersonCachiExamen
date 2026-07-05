using System;

namespace Clases
{
    // COLA (FIFO): el primero que llega es el primero que se atiende
    public class Cola
    {
        public NodoCola frente = null;
        public NodoCola fin = null;

        public void Encolar(Carro c)
        {
            NodoCola nuevo = new NodoCola();
            nuevo.dato = c;

            if (frente == null)
            {
                frente = nuevo;
                fin = nuevo;
            }
            else
            {
                fin.sig = nuevo;
                fin = nuevo;
            }
        }

        public Carro Desencolar()
        {
            if (frente == null) return null;

            Carro c = frente.dato;
            frente = frente.sig;
            if (frente == null) fin = null;
            return c;
        }

        public bool EstaVacia()
        {
            return frente == null;
        }

        // busca un carro por placa sin sacarlo de la cola
        public Carro BuscarPorPlaca(string placa)
        {
            NodoCola temp = frente;
            while (temp != null)
            {
                if (temp.dato.placa == placa) return temp.dato;
                temp = temp.sig;
            }
            return null;
        }

        // saca de la cola el carro con esa placa (este donde este)
        public Carro SacarPorPlaca(string placa)
        {
            if (frente == null) return null;

            // si esta al frente, es un desencolado normal
            if (frente.dato.placa == placa)
            {
                return Desencolar();
            }

            NodoCola ant = frente;
            NodoCola temp = frente.sig;
            while (temp != null)
            {
                if (temp.dato.placa == placa)
                {
                    ant.sig = temp.sig;
                    if (temp == fin) fin = ant;
                    return temp.dato;
                }
                ant = temp;
                temp = temp.sig;
            }
            return null;
        }

        public void Mostrar()
        {
            NodoCola temp = frente;
            while (temp != null)
            {
                Console.WriteLine("  • [Placa: " + temp.dato.placa + "] - Propietario: " + temp.dato.propietario + " | Costo Acumulado: S/. " + temp.dato.total.ToString("F2"));
                temp = temp.sig;
            }
        }
    }
}
