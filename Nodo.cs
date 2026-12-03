using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;

namespace recuperatorio_arboles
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