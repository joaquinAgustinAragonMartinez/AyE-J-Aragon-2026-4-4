using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;

namespace simulacro_evalacion_arbol
{
    public class Arbol
    {
        public Nodo raiz;

        public Arbol()
        {
            raiz = null;
        }

        public void Insertar(Datos PersonajeAInsertar)
        {
            raiz = InsertarRecursivo(PersonajeAInsertar, raiz);
        }

        public Nodo InsertarRecursivo(Datos PersonajeAInsertar, Nodo NodoActual)
        {
            if (NodoActual == null)
            {
                return new Nodo(PersonajeAInsertar);
            }

            if (PersonajeAInsertar.id == NodoActual.Datos.id)
            {
                Console.WriteLine("el id: " + PersonajeAInsertar + " esta repetido");
                return NodoActual;
            }

            if (PersonajeAInsertar.id < NodoActual.Datos.id)
            {
                NodoActual.izquierda = InsertarRecursivo(PersonajeAInsertar, NodoActual.izquierda);
            }
            else
            {
                NodoActual.derecha = InsertarRecursivo(PersonajeAInsertar, NodoActual.derecha);
            }

            return NodoActual;
        }

        public void Buscar(int BuscarNumero)
        {
            BuscarRecursivo(BuscarNumero, raiz);
        }

        public void BuscarRecursivo(int BuscarNumero, Nodo NodoActual)
        {
            if (NodoActual == null)
            {
                Console.WriteLine("Su personaje no existe en la base de datos");
                return;
            }

            if (NodoActual.Datos.id == BuscarNumero)
            {
                Console.WriteLine("Encontrado: " + NodoActual.Datos.id + " su nombre es: " + NodoActual.Datos.nombre + " y su genero es: " + NodoActual.Datos.genero);
                return;
            }

            if (BuscarNumero > NodoActual.Datos.id)
            {
                BuscarRecursivo(BuscarNumero, NodoActual.derecha);
            }
            else
            {
                BuscarRecursivo(BuscarNumero, NodoActual.izquierda);
            }
        }

        public void MostrarTodos()
        {
            MostrarEnOrden(raiz);
        }

        private void MostrarEnOrden(Nodo nodoActual)
        {
            if (nodoActual == null) return;

            MostrarEnOrden(nodoActual.izquierda);
            nodoActual.Datos.Mostrar();
            MostrarEnOrden(nodoActual.derecha);
        }
    }
}
