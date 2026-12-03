using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;

namespace simulacro_evalacion_arbol
{
    public class Datos
    {
        public int id { get; set; }
        public string nombre { get; set; }
        public string apellido { get; set; }
        public string pais { get; set; }
        public string posicion { get; set; }
        public int goles { get; set; }
        public int mundiales_jugados { get; set; }

        public Datos(int id, string nombre, string apellido, string pais, string posicion, int goles, int mundiales_jugados)
        {
            this.id = id;
            this.nombre = nombre;
            this.apellido = apellido;
            this.pais = pais;
            this.posicion = posicion;
            this.goles = goles;
            this.mundiales_jugados = mundiales_jugados;
        }
        public void Mostrar()
        {
            Console.WriteLine("personaje: " + id + " nombre: " + nombre + " apellido: " + apellido + " pais: " + pais + " posicion: " + posicion + " goles: " + goles + " mundiales jugados: " + mundiales_jugados);
        }
    }
}
