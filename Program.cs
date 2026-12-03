namespace simulacro_evalacion_arbol
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Arbol arbol = new Arbol();

            using (AppDbContext db = new AppDbContext())
            {
                List<Datos> personajes = db.personajes.ToList();

                foreach (Datos personaje in personajes)
                {
                    arbol.Insertar(personaje);
                }
            }

            int opcion = 0;

            while (opcion != 6)
            {
                Console.WriteLine();
                Console.WriteLine("1. Buscar personaje por id");
                Console.WriteLine("2. Mostrar todos (ordenados por id)");
                Console.WriteLine("3. agregar personaje");
                Console.WriteLine("4. actualizar personaje");
                Console.WriteLine("5. eliminar personaje");
                Console.WriteLine("6. salir");

                Console.Write("Opcion: ");

                if (!int.TryParse(Console.ReadLine(), out opcion))
                {
                    Console.WriteLine("Ingrese un numero que sea valido");
                    continue;
                }

                switch (opcion)
                {
                    case 1:
                        Console.Write("Id a buscar: ");
                        if (int.TryParse(Console.ReadLine(), out int id))
                        {
                            arbol.Buscar(id);
                        }
                        else
                        {
                            Console.WriteLine("Ingrese un id valido");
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
                        Console.WriteLine("hasta luego");
                        break;

                    default:
                        Console.WriteLine("Opcion inexistente");
                        break;
                }
            }

            static Arbol CargarArbol()
            {
                Arbol arbol = new Arbol();
                using (AppDbContext db = new AppDbContext())
                {
                    foreach (Datos p in db.personajes.ToList())
                    {
                        arbol.Insertar(p);
                    }
                }
                return arbol;
            }

            static void Agregar()
            {
                Console.Write("Id: ");
                int id = int.Parse(Console.ReadLine());
                Console.Write("Nombre: ");
                string nombre = Console.ReadLine();
                Console.Write("Genero: ");
                string genero = Console.ReadLine();
                Console.Write("Titulo 1: ");
                string titulo_1 = Console.ReadLine();
                Console.Write("Titulo 2: ");
                string titulo_2 = Console.ReadLine();
                Console.Write("Titulo 3: ");
                string titulo_3 = Console.ReadLine();

                using (AppDbContext db = new AppDbContext())
                {
                    db.personajes.Add(new Datos(id, nombre, genero, titulo_1, titulo_2, titulo_3));
                    db.SaveChanges();
                }
                Console.WriteLine("Personaje agregado");
            }

            static void Actualizar()
            {
                Console.Write("Id del personaje a actualizar: ");
                int id = int.Parse(Console.ReadLine());

                using (AppDbContext db = new AppDbContext())
                {
                    Datos personaje = db.personajes.Find(id);

                    if (personaje == null)
                    {
                        Console.WriteLine("No existe ese personaje");
                        return;
                    }

                    Console.Write("Nuevo nombre: ");
                    personaje.nombre = Console.ReadLine();
                    Console.Write("Nuevo genero: ");
                    personaje.genero = Console.ReadLine();

                    db.SaveChanges();
                }
                Console.WriteLine("Personaje actualizado");
            }

            static void Eliminar()
            {
                Console.Write("Id del personaje a eliminar: ");
                int id = int.Parse(Console.ReadLine());

                using (AppDbContext db = new AppDbContext())
                {
                    Datos personaje = db.personajes.Find(id);
                    if (personaje == null)
                    {
                        Console.WriteLine("No existe ese personaje");
                        return;
                    }

                    db.personajes.Remove(personaje);
                    db.SaveChanges();
                }
                Console.WriteLine("Personaje eliminado");
            }
        }
    }
}
