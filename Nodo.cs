namespace BST_lab2
{
    public class Nodo
    {
        // Valor entero almacenado en el nodo
        public int Valor { get; set; }

        // Referencia al subárbol izquierdo
        public Nodo? Izquierdo { get; set; }

        // Referencia al subárbol derecho
        public Nodo? Derecho { get; set; }

        public Nodo(int valor)
        {
            Valor = valor;
            Izquierdo = null;
            Derecho = null;
        }
    }
}
