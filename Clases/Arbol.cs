using System;

namespace Clases
{
    // ARBOL BINARIO DE BUSQUEDA (ABB): inventario global de carros ordenado por placa
    public class Arbol
    {
        public NodoArbol raiz = null;

        public void Insertar(Carro c)
        {
            raiz = InsertarRec(raiz, c);
        }

        private NodoArbol InsertarRec(NodoArbol nodo, Carro c)
        {
            if (nodo == null)
            {
                NodoArbol nuevo = new NodoArbol();
                nuevo.dato = c;
                return nuevo;
            }

            if (string.Compare(c.placa, nodo.dato.placa) < 0)
            {
                nodo.izq = InsertarRec(nodo.izq, c);
            }
            else
            {
                nodo.der = InsertarRec(nodo.der, c);
            }
            return nodo;
        }

        public Carro Buscar(string placa)
        {
            return BuscarRec(raiz, placa);
        }

        private Carro BuscarRec(NodoArbol nodo, string placa)
        {
            if (nodo == null) return null;

            if (nodo.dato.placa == placa) return nodo.dato;

            if (string.Compare(placa, nodo.dato.placa) < 0)
            {
                return BuscarRec(nodo.izq, placa);
            }
            return BuscarRec(nodo.der, placa);
        }

        public bool EstaVacio()
        {
            return raiz == null;
        }

        // recorrido InOrden: imprime los carros ordenados por placa y va sumando la caja
        public void InOrden(ref double total)
        {
            InOrdenRec(raiz, ref total);
        }

        private void InOrdenRec(NodoArbol nodo, ref double total)
        {
            if (nodo == null) return;

            InOrdenRec(nodo.izq, ref total);
            Console.WriteLine("• Vehículo: " + nodo.dato.placa + " | Propietario: " + nodo.dato.propietario + " | Cuenta Actual: S/. " + nodo.dato.total.ToString("F2"));
            total = total + nodo.dato.total;
            InOrdenRec(nodo.der, ref total);
        }
    }
}
