using System;
using System.Collections.Generic;
using System.Text;

namespace simulacro_arbol
{
    public class Nodo
    {
        public Nodo derecha { get; set; }
        public Nodo izquierda { get; set; }
        public Datos Datos { get; set; }

        public Nodo(Datos datos)
        {
            derecha = null;
            izquierda = null;
            Datos = datos;
        }
    }
}
