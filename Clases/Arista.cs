namespace Clases
{
    //ARISTA = NODO (conexión entre estaciones)
    public class Arista
    {
        public Vertice destino;
        public float peso; // tiempo estimado del proceso en minutos
        //lista simple
        public Arista sig = null;
    }
}
