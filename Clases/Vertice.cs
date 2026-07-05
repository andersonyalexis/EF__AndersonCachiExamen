namespace Clases
{
    //VERTICE = NODO (una estación del taller)
    public class Vertice
    {
        public Estacion dato;
        //lista simple
        public Vertice sig = null;

        //grafo
        public ListaAristas ls = new ListaAristas();
    }
}
