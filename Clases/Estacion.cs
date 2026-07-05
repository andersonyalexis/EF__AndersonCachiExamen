namespace Clases
{
    // ESTACION: cada punto del taller (es el dato de un vertice del grafo)
    public class Estacion
    {
        public string nombre = "";
        public bool filtros_hermeticos = false; // solo la cabina de pintura los tiene
        public Cola carros = new Cola(); // COLA FIFO: los carros se atienden por orden de llegada

        public override string ToString()
        {
            if (filtros_hermeticos)
            {
                return nombre + " (Cabina hermética - filtros activos)";
            }
            return nombre;
        }
    }
}
