using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;

namespace recuperatorio_arboles
{
    public class Datos
    {
        public int id { get; set; }
        public string nombre { get; set; }
        public string genero { get; set; }
        public string titulo_1 { get; set; }
        public string titulo_2 { get; set; }
        public string titulo_3 { get; set; }

        public Datos(int id, string nombre, string genero, string titulo_1, string titulo_2, string titulo_3)
        {
            this.id = id;
            this.nombre = nombre;
            this.genero = genero;
            this.titulo_1 = titulo_1;
            this.titulo_2 = titulo_2;
            this.titulo_3 = titulo_3;
        }
        public void Mostrar()
        {
            Console.WriteLine("personaje: " +id+ " nombre: " +nombre+ " genero: " +genero+ " titulo 1: " +titulo_1+ " titulo 2: " +titulo_2+ " titulo 3: " +titulo_3);
        }
    }
}
