using System;
using System.Collections.Generic;
using System.Text;

namespace simulacro_arbol
{
    public class Arbol
    {
        public Nodo raiz;

        public Arbol()
        {
            raiz = null;
        }

        public void Insertar(Datos jugador)
        {
            raiz = InsertarRecursivo(jugador, raiz);
        }

        public Nodo InsertarRecursivo(Datos jugador, Nodo nodoActual)
        {
            if (nodoActual == null)
            {
                return new Nodo(jugador);
            }

            if (jugador.id == nodoActual.Datos.id)
            {
                Console.WriteLine("El ID ya existe");
                return nodoActual;
            }

            if (jugador.id < nodoActual.Datos.id)
            {
                nodoActual.izquierda = InsertarRecursivo(jugador, nodoActual.izquierda);
            }
            else
            {
                nodoActual.derecha = InsertarRecursivo(jugador, nodoActual.derecha);
            }

            return nodoActual;
        }

        public void Buscar(int id)
        {
            BuscarRecursivo(id, raiz);
        }

        public void BuscarRecursivo(int id, Nodo nodoActual)
        {
            if (nodoActual == null)
            {
                Console.WriteLine("El jugador no existe");
                return;
            }

            if (nodoActual.Datos.id == id)
            {
                Console.WriteLine("Jugador encontrado:");
                nodoActual.Datos.Mostrar();
                return;
            }

            if (id > nodoActual.Datos.id)
            {
                BuscarRecursivo(id, nodoActual.derecha);
            }
            else
            {
                BuscarRecursivo(id, nodoActual.izquierda);
            }
        }

        public void MostrarTodos()
        {
            MostrarEnOrden(raiz);
        }

        private void MostrarEnOrden(Nodo nodoActual)
        {
            if (nodoActual == null)
            {
                return;
            }

            MostrarEnOrden(nodoActual.izquierda);
            nodoActual.Datos.Mostrar();
            MostrarEnOrden(nodoActual.derecha);
        }
    }
}
