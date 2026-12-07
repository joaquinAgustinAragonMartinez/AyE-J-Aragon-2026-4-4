namespace simulacro_arbol
{
    using System;
    using System.Collections.Generic;
    using System.Linq;

    internal class Program
    {
        static void Main(string[] args)
        {
            Arbol arbol = CargarArbol();

            int opcion = 0;

            while (opcion != 8)
            {
                Console.WriteLine();
                Console.WriteLine("1. Buscar jugador por ID");
                Console.WriteLine("2. Mostrar todos los jugadores");
                Console.WriteLine("3. Agregar jugador");
                Console.WriteLine("4. Actualizar jugador");
                Console.WriteLine("5. Eliminar jugador");
                Console.WriteLine("6. Ordenar jugadores por nombre");
                Console.WriteLine("7. Ordenar jugadores por mundiales jugados");
                Console.WriteLine("8. Salir");

                Console.Write("Opcion: ");

                if (!int.TryParse(Console.ReadLine(), out opcion))
                {
                    Console.WriteLine("Ingrese un numero valido");
                    continue;
                }

                switch (opcion)
                {
                    case 1:
                        Console.Write("ID a buscar: ");

                        if (int.TryParse(Console.ReadLine(), out int id))
                        {
                            arbol.Buscar(id);
                        }
                        else
                        {
                            Console.WriteLine("ID invalido");
                        }

                        break;

                    case 2:
                        arbol.MostrarTodos();
                        break;

                    case 3:
                        Agregar();
                        arbol = CargarArbol();
                        break;

                    case 4:
                        Actualizar();
                        arbol = CargarArbol();
                        break;

                    case 5:
                        Eliminar();
                        arbol = CargarArbol();
                        break;

                    case 6:
                        List<Datos> listaNombre = CargarLista();
                        OrdenarNombre(listaNombre);
                        MostrarLista(listaNombre);
                        break;

                    case 7:
                        List<Datos> listaMundiales = CargarLista();
                        OrdenarMundiales(listaMundiales);
                        MostrarLista(listaMundiales);
                        break;

                    case 8:
                        Console.WriteLine("Hasta luego");
                        break;

                    default:
                        Console.WriteLine("Opcion inexistente");
                        break;
                }
            }
        }

        static Arbol CargarArbol()
        {
            Arbol arbol = new Arbol();

            using (AppDbContext db = new AppDbContext())
            {
                List<Datos> jugadores = db.goleadores_mundial.ToList();

                foreach (Datos jugador in jugadores)
                {
                    arbol.Insertar(jugador);
                }
            }

            return arbol;
        }

        static List<Datos> CargarLista()
        {
            using (AppDbContext db = new AppDbContext())
            {
                return db.goleadores_mundial.ToList();
            }
        }

        static void Agregar()
        {
            Console.Write("ID: ");
            int id = int.Parse(Console.ReadLine());

            Console.Write("Nombre: ");
            string nombre = Console.ReadLine();

            Console.Write("Apellido: ");
            string apellido = Console.ReadLine();

            Console.Write("Pais: ");
            string pais = Console.ReadLine();

            Console.Write("Posicion: ");
            string posicion = Console.ReadLine();

            Console.Write("Goles: ");
            int goles = int.Parse(Console.ReadLine());

            Console.Write("Mundiales jugados: ");
            int mundiales = int.Parse(Console.ReadLine());

            using (AppDbContext db = new AppDbContext())
            {
                Datos jugador = new Datos(id, nombre, apellido, pais, posicion, goles, mundiales);

                db.goleadores_mundial.Add(jugador);
                db.SaveChanges();
            }

            Console.WriteLine("Jugador agregado");
        }

        static void Actualizar()
        {
            Console.Write("ID del jugador a actualizar: ");
            int id = int.Parse(Console.ReadLine());

            using (AppDbContext db = new AppDbContext())
            {
                Datos jugador = db.goleadores_mundial.Find(id);

                if (jugador == null)
                {
                    Console.WriteLine("No existe ese jugador");
                    return;
                }

                Console.Write("Nuevo nombre: ");
                jugador.nombre = Console.ReadLine();

                Console.Write("Nuevo apellido: ");
                jugador.apellido = Console.ReadLine();

                Console.Write("Nuevo pais: ");
                jugador.pais = Console.ReadLine();

                Console.Write("Nueva posicion: ");
                jugador.posicion = Console.ReadLine();

                Console.Write("Nuevos goles: ");
                jugador.goles = int.Parse(Console.ReadLine());

                Console.Write("Nuevos mundiales jugados: ");
                jugador.mundiales_jugados = int.Parse(Console.ReadLine());

                db.SaveChanges();
            }

            Console.WriteLine("Jugador actualizado");
        }

        static void Eliminar()
        {
            Console.Write("ID del jugador a eliminar: ");
            int id = int.Parse(Console.ReadLine());

            using (AppDbContext db = new AppDbContext())
            {
                Datos jugador = db.goleadores_mundial.Find(id);

                if (jugador == null)
                {
                    Console.WriteLine("No existe ese jugador");
                    return;
                }

                db.goleadores_mundial.Remove(jugador);
                db.SaveChanges();
            }

            Console.WriteLine("Jugador eliminado");
        }

        static void OrdenarNombre(List<Datos> lista)
        {
            for (int i = 0; i < lista.Count - 1; i++)
            {
                for (int j = 0; j < lista.Count - 1 - i; j++)
                {
                    string nombre1 = lista[j].apellido + lista[j].nombre;
                    string nombre2 = lista[j + 1].apellido + lista[j + 1].nombre;

                    if (string.Compare(nombre1, nombre2, StringComparison.OrdinalIgnoreCase) > 0)
                    {
                        Datos aux = lista[j];
                        lista[j] = lista[j + 1];
                        lista[j + 1] = aux;
                    }
                }
            }
        }

        static void OrdenarMundiales(List<Datos> lista)
        {
            for (int i = 0; i < lista.Count - 1; i++)
            {
                for (int j = 0; j < lista.Count - 1 - i; j++)
                {
                    if (lista[j].mundiales_jugados > lista[j + 1].mundiales_jugados)
                    {
                        Datos aux = lista[j];
                        lista[j] = lista[j + 1];
                        lista[j + 1] = aux;
                    }
                }
            }
        }

        static void MostrarLista(List<Datos> lista)
        {
            foreach (Datos jugador in lista)
            {
                jugador.Mostrar();
            }
        }
    }
}
