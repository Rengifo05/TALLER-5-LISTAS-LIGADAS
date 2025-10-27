using System;
using System.Text;

namespace ListasLigadas.Core
{
    public class ListaLigada
    {
        private Nodo? cabeza;

        public ListaLigada()
        {
            cabeza = null;
        }

        public void InsertarInicio(int valor)
        {
            Nodo nuevo = new Nodo(valor);
            nuevo.Siguiente = cabeza;
            cabeza = nuevo;
        }

        public void InsertarFinal(int valor)
        {
            Nodo nuevo = new Nodo(valor);
            if (cabeza == null)
            {
                cabeza = nuevo;
                return;
            }

            Nodo actual = cabeza;
            while (actual.Siguiente != null)
                actual = actual.Siguiente;

            actual.Siguiente = nuevo;
        }

        public bool Eliminar(int valor)
        {
            if (cabeza == null) return false;

            if (cabeza.Dato == valor)
            {
                cabeza = cabeza.Siguiente;
                return true;
            }

            Nodo actual = cabeza;
            while (actual.Siguiente != null && actual.Siguiente.Dato != valor)
                actual = actual.Siguiente;

            if (actual.Siguiente == null) return false;

            actual.Siguiente = actual.Siguiente.Siguiente;
            return true;
        }

        public bool Buscar(int valor)
        {
            Nodo? actual = cabeza;
            while (actual != null)
            {
                if (actual.Dato == valor)
                    return true;
                actual = actual.Siguiente;
            }
            return false;
        }

        public string Mostrar()
        {
            if (cabeza == null) return "La lista está vacía.";

            StringBuilder sb = new StringBuilder();
            Nodo? actual = cabeza;
            while (actual != null)
            {
                sb.Append(actual.Dato);
                if (actual.Siguiente != null)
                    sb.Append(" -> ");
                actual = actual.Siguiente;
            }
            return sb.ToString();
        }
    }
}