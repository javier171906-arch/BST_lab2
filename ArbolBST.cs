using System.Text;

namespace BST_Javier_Velasquez
{
    public class ArbolBST
    {
        // Referencia a la raíz del árbol.
        private Nodo? raiz;

        public ArbolBST()
        {
            raiz = null;
        }

        //  INSERCIÓN
        public bool insertar(int valor)
        {
            bool insertado;
            raiz = añadir(raiz, valor, out insertado);
            return insertado;
        }

        private Nodo? añadir(Nodo? nodoActual, int valor, out bool insertado)
        {
            // Caso base: se encontró la posición vacía donde debe ir el nuevo valor
            if (nodoActual == null)
            {
                insertado = true;
                return new Nodo(valor);
            }

            if (valor < nodoActual.Valor)
            {
                // El valor es menor: se inserta en el subárbol izquierdo
                nodoActual.Izquierdo = añadir(nodoActual.Izquierdo, valor, out insertado);
            }
            else if (valor > nodoActual.Valor)
            {
                // El valor es mayor: se inserta en el subárbol derecho
                nodoActual.Derecho = añadir(nodoActual.Derecho, valor, out insertado);
            }
            else
            {
                // Valor duplicado: no se inserta
                insertado = false;
            }

            return nodoActual;
        }

        //  BÚSQUEDA
        public bool Buscar(int valor)
        {
            return busqueda(raiz, valor);
        }

        private bool busqueda(Nodo? nodoActual, int valor)
        {
            // Caso base: el valor no existe
            if (nodoActual == null)
            {
                return false;
            }

            if (valor == nodoActual.Valor)
            {
                // Caso base: el valor fue encontrado
                return true;
            }
            else if (valor < nodoActual.Valor)
            {
                // Buscar en el subárbol izquierdo
                return busqueda(nodoActual.Izquierdo, valor);
            }
            else
            {
                // Buscar en el subárbol derecho
                return busqueda(nodoActual.Derecho, valor);
            }
        }

        //  RECORRIDOS
        public List<int> inorden()
        {
            List<int> resultado = new List<int>();
            inorden(raiz, resultado);
            return resultado;
        }

        private void inorden(Nodo? nodoActual, List<int> resultado)
        {
            if (nodoActual == null) return; // Caso base

            inorden(nodoActual.Izquierdo, resultado); 
            resultado.Add(nodoActual.Valor);                    
            inorden(nodoActual.Derecho, resultado);    
        }

        public List<int> preorden()
        {
            List<int> resultado = new List<int>();
            preorden(raiz, resultado);
            return resultado;
        }

        private void preorden(Nodo? nodoActual, List<int> resultado)
        {
            if (nodoActual == null) return; // Caso base

            resultado.Add(nodoActual.Valor);                   
            preorden(nodoActual.Izquierdo, resultado); 
            preorden(nodoActual.Derecho, resultado);   
        }

        public List<int> posorden()
        {
            List<int> resultado = new List<int>();
            posorden(raiz, resultado);
            return resultado;
        }

        private void posorden(Nodo? nodoActual, List<int> resultado)
        {
            if (nodoActual == null) return; // Caso base

            posorden(nodoActual.Izquierdo, resultado); 
            posorden(nodoActual.Derecho, resultado);   
            resultado.Add(nodoActual.Valor);                    
        }

        public bool vacio()
        {
            return raiz == null;
        }

        public static string listaCadena(List<int> lista)
        {
            StringBuilder sb = new StringBuilder();
            for (int i = 0; i < lista.Count; i++)
            {
                sb.Append(lista[i]);
                if (i < lista.Count - 1) sb.Append(' ');
            }
            return sb.ToString();
        }
    }
}
