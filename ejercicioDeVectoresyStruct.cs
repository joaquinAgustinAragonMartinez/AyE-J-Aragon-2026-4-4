namespace ejercicio_vectores_struct
{
    internal class Program
    {
        public struct Pokemon
        {
            public string nombre { get; set; }
            public int nivel { get; set; }
            public int ps { get; set; }
            public int ataque { get; set; }
            public int defensa { get; set; }
            public int ae { get; set; }
            public int de { get; set; }
            public int velocidad { get; set; }
            public string estado { get; set; }

            public Pokemon(string nombre, int nivel, int ps, int ataque, int defensa, int ae, int de, int velocidad, string estado)
            {
                this.nombre = nombre;
                this.nivel = nivel;
                this.ps = ps;
                this.ataque = ataque;
                this.defensa = defensa;
                this.ae = ae;
                this.de = de;
                this.velocidad = velocidad;
                this.estado = estado;
            }
        }

        public struct Entrenador
        {
            public string nombre { get; set; }
            public int pokedolares { get; set; }
            public string[] medallas { get; set; }
            public Pokemon[] equipo { get; set; }

            public Entrenador(string nombre, int pokedolares, string[] medallas, Pokemon[] equipo)
            {
                this.nombre = nombre;
                this.pokedolares = pokedolares;
                this.medallas = medallas;
                this.equipo = equipo;
            }

            public int CalcularNivel()
            {
                int total = 0;

                for (int i = 0; i < equipo.Length; i++)
                {
                    total += equipo[i].nivel;
                }

                return total;
            }
        }

        public static string ComprarPocion(Entrenador entrenador)
        {
            if (entrenador.pokedolares >= 200)
            {
                entrenador.pokedolares -= 200;
                return "Se compro una pocion. Le quedan " + entrenador.pokedolares + " pokedolares";
            }

            return "No tiene suficientes pokedolares";
        }

        public static Entrenador MasMedallas(Entrenador e1, Entrenador e2)
        {
            if (e1.medallas.Length >= e2.medallas.Length)
            {
                return e1;
            }

            return e2;
        }

        public static Entrenador MasAlterados(Entrenador e1, Entrenador e2)
        {
            int alterados1 = 0;
            int alterados2 = 0;

            for (int i = 0; i < e1.equipo.Length; i++)
            {
                if (e1.equipo[i].estado != "Normal")
                {
                    alterados1++;
                }
            }

            for (int i = 0; i < e2.equipo.Length; i++)
            {
                if (e2.equipo[i].estado != "Normal")
                {
                    alterados2++;
                }
            }

            if (alterados1 > alterados2)
            {
                return e1;
            }

            return e2;
        }

        public static int SumarNiveles(Entrenador entrenador)
        {
            int suma = 0;

            for (int i = 0; i < entrenador.equipo.Length; i++)
            {
                suma = suma + entrenador.equipo[i].nivel;
            }

            return suma;
        }

        public static Entrenador CompararNiveles(Entrenador e1, Entrenador e2)
        {
            int nivel1 = SumarNiveles(e1);
            int nivel2 = SumarNiveles(e2);

            if (nivel1 > nivel2)
            {
                return e1;
            }
            else if (nivel2 > nivel1)
            {
                return e2;
            }

            Console.WriteLine("Los dos entrenadores tienen el mismo nivel");
            return e1;
        }

        public static Entrenador CambiarEstado(Entrenador entrenador)
        {
            for (int i = 0; i < entrenador.equipo.Length; i++)
            {
                Console.WriteLine(i + " - " + entrenador.equipo[i].nombre + " : " + entrenador.equipo[i].estado);
            }

            Console.WriteLine("Seleccione el numero del pokemon:");
            int eleccion = int.Parse(Console.ReadLine());

            string[] estados = {
            "Paralizado",
            "Quemado",
            "Envenenado",
            "Gravemente envenenado",
            "Dormido",
            "Congelado"
        };

            Console.WriteLine("Seleccione el nuevo estado:");

            for (int i = 0; i < estados.Length; i++)
            {
                Console.WriteLine(i + " - " + estados[i]);
            }

            int nuevoEstado = int.Parse(Console.ReadLine());

            if (eleccion >= 0 && eleccion < entrenador.equipo.Length &&
                nuevoEstado >= 0 && nuevoEstado < estados.Length)
            {
                Console.WriteLine(entrenador.equipo[eleccion].nombre + " cambio su estado de "
                    + entrenador.equipo[eleccion].estado + " a " + estados[nuevoEstado]);

                Pokemon pokemon = entrenador.equipo[eleccion];
                pokemon.estado = estados[nuevoEstado];
                entrenador.equipo[eleccion] = pokemon;
            }
            else
            {
                Console.WriteLine("Numero incorrecto");
            }

            return entrenador;
        }

        public static int PokemonSinControlar(Entrenador entrenador)
        {
            int nivelMaximo = entrenador.medallas.Length * 10 + 20;
            int controlados = 0;

            if (nivelMaximo <= 99)
            {
                for (int i = 0; i < entrenador.equipo.Length; i++)
                {
                    if (entrenador.equipo[i].nivel <= nivelMaximo)
                    {
                        Console.WriteLine("Puede controlar a " + entrenador.equipo[i].nombre);
                        controlados++;
                    }
                }
            }

            return entrenador.equipo.Length - controlados;
        }

        public static int CalcularPeligrosidad(Pokemon pokemon)
        {
            int resultado = (pokemon.ataque + pokemon.ae + pokemon.velocidad) / 3;

            return resultado;
        }

        public static Entrenador MasPeligrosos(Entrenador e1, Entrenador e2)
        {
            int cantidad1 = 0;
            int cantidad2 = 0;

            for (int i = 0; i < e1.equipo.Length; i++)
            {
                if (CalcularPeligrosidad(e1.equipo[i]) > 60)
                {
                    cantidad1++;
                }
            }

            for (int i = 0; i < e2.equipo.Length; i++)
            {
                if (CalcularPeligrosidad(e2.equipo[i]) > 60)
                {
                    cantidad2++;
                }
            }

            if (cantidad1 > cantidad2)
            {
                return e1;
            }
            else if (cantidad2 > cantidad1)
            {
                return e2;
            }

            Console.WriteLine("Los dos tienen la misma cantidad de pokemones peligrosos");
            return e1;
        }

        public static void CurarEquipo(Pokemon[] equipo)
        {
            for (int i = 0; i < equipo.Length; i++)
            {
                Console.WriteLine(equipo[i].nombre + " tiene " + equipo[i].ps + " PS");
            }
        }

        public static string ControlarPokemon(Entrenador entrenador)
        {
            int nivelMaximo = entrenador.medallas.Length * 10 + 20;

            for (int i = 0; i < entrenador.equipo.Length; i++)
            {
                Console.WriteLine(i + " - " + entrenador.equipo[i].nombre
                    + " Nivel: " + entrenador.equipo[i].nivel);
            }

            Console.WriteLine("Elija un pokemon:");
            int opcion = int.Parse(Console.ReadLine());

            if (opcion >= 0 && opcion < entrenador.equipo.Length)
            {
                if (entrenador.equipo[opcion].nivel <= nivelMaximo)
                {
                    return "El entrenador puede controlar a este pokemon";
                }
                else
                {
                    return "El entrenador no puede controlar a este pokemon";
                }
            }

            return "Opcion incorrecta";
        }

        public static void BatallaPokemon(Entrenador e1, Entrenador e2)
        {
            int actual1 = 0;
            int actual2 = 0;

            Console.WriteLine("Comienza la batalla entre " + e1.nombre + " y " + e2.nombre);

            while (actual1 < e1.equipo.Length && actual2 < e2.equipo.Length)
            {
                Pokemon p1 = e1.equipo[actual1];
                Pokemon p2 = e2.equipo[actual2];

                if (p1.ps <= 0)
                {
                    Console.WriteLine(p1.nombre + " ya no puede combatir");
                    actual1++;
                    continue;
                }

                if (p2.ps <= 0)
                {
                    Console.WriteLine(p2.nombre + " ya no puede combatir");
                    actual2++;
                    continue;
                }

                Console.WriteLine("\nTurno de " + e1.nombre);
                Console.WriteLine("Pokemon: " + p1.nombre + " PS: " + p1.ps);
                Console.WriteLine("1 - Ataque normal: " + p1.ataque);
                Console.WriteLine("2 - Ataque especial: " + p1.ae);

                int opcion1 = int.Parse(Console.ReadLine());
                int dano1 = 0;

                if (opcion1 == 1)
                {
                    dano1 = p1.ataque - (p1.ataque * p2.defensa / 100);
                }
                else if (opcion1 == 2)
                {
                    dano1 = p1.ae - (p1.ae * p2.de / 100);
                }
                else
                {
                    Console.WriteLine("Opcion incorrecta");
                    continue;
                }

                if (dano1 < 0)
                {
                    dano1 = 0;
                }

                p2.ps -= dano1;

                Console.WriteLine(p2.nombre + " recibio " + dano1 + " de daño");
                Console.WriteLine("Le quedan " + p2.ps + " PS");

                e2.equipo[actual2] = p2;

                if (p2.ps <= 0)
                {
                    Console.WriteLine(p2.nombre + " fue derrotado");
                    actual2++;
                    continue;
                }

                Console.WriteLine("\nTurno de " + e2.nombre);
                Console.WriteLine("Pokemon: " + p2.nombre + " PS: " + p2.ps);
                Console.WriteLine("1 - Ataque normal: " + p2.ataque);
                Console.WriteLine("2 - Ataque especial: " + p2.ae);

                int opcion2 = int.Parse(Console.ReadLine());
                int dano2 = 0;

                if (opcion2 == 1)
                {
                    dano2 = p2.ataque - (p2.ataque * p1.defensa / 100);
                }
                else if (opcion2 == 2)
                {
                    dano2 = p2.ae - (p2.ae * p1.de / 100);
                }
                else
                {
                    Console.WriteLine("Opcion incorrecta");
                    continue;
                }

                if (dano2 < 0)
                {
                    dano2 = 0;
                }

                p1.ps -= dano2;

                Console.WriteLine(p1.nombre + " recibio " + dano2 + " de daño");
                Console.WriteLine("Le quedan " + p1.ps + " PS");

                e1.equipo[actual1] = p1;

                if (p1.ps <= 0)
                {
                    Console.WriteLine(p1.nombre + " fue derrotado");
                    actual1++;
                }
            }

            if (actual1 >= e1.equipo.Length)
            {
                Console.WriteLine("Gano " + e2.nombre);
            }
            else
            {
                Console.WriteLine("Gano " + e1.nombre);
            }
        }

        static void Main(string[] args)
        {
            Pokemon[] equipo1 = new Pokemon[]
            {
            new Pokemon("Pikachu", 150, 150, 90, 55, 110, 50, 90, "Normal"),
            new Pokemon("Charizard", 55, 180, 84, 78, 109, 85, 100, "Alterado"),
            new Pokemon("Blastoise", 252, 175, 83, 100, 85, 105, 78, "Normal"),
            new Pokemon("Venusaur", 351, 170, 82, 83, 100, 100, 80, "Alterado"),
            new Pokemon("Snorlax", 48, 160, 110, 65, 55, 55, 45, "Normal"),
            new Pokemon("Gengar", 120, 130, 65, 60, 130, 110, 110, "Normal")
            };

            Pokemon[] equipo2 = new Pokemon[]
            {
            new Pokemon("Dragonite", 52, 160, 134, 95, 70, 100, 80, "Normal"),
            new Pokemon("Alakazam", 50, 140, 50, 70, 135, 115, 120, "Normal"),
            new Pokemon("Gyarados", 49, 200, 130, 60, 95, 85, 65, "Normal"),
            new Pokemon("Rhydon", 53, 155, 110, 96, 83, 85, 45, "Normal"),
            new Pokemon("Jolteon", 50, 135, 110, 100, 50, 70, 130, "Normal"),
            new Pokemon("Starmie", 51, 145, 105, 75, 100, 90, 115, "Normal")
            };

            string[] medallas1 = new string[]
            {
            "Medalla Roca",
            "Medalla Cascada",
            "Medalla Trueno",
            "Medalla Arcoiris"
            };

            string[] medallas2 = new string[]
            {
            "Medalla Roca",
            "Medalla Cascada",
            "Medalla Trueno",
            "Medalla Arcoiris",
            "Medalla Alma",
            "Medalla Pantano",
            "Medalla Volcan",
            "Medalla Tierra"
            };

            Entrenador entrenador1 = new Entrenador("Ash", 500, medallas1, equipo1);
            Entrenador entrenador2 = new Entrenador("Pepe", 100, medallas2, equipo2);

            // Comparacion de niveles

            if (entrenador1.CalcularNivel() > entrenador2.CalcularNivel())
            {
                Console.WriteLine(entrenador1.nombre + " tiene mas nivel");
            }
            else if (entrenador2.CalcularNivel() > entrenador1.CalcularNivel())
            {
                Console.WriteLine(entrenador2.nombre + " tiene mas nivel");
            }
            else
            {
                Console.WriteLine("Tienen el mismo nivel");
            }

            // Comprar pociones

            Console.WriteLine(ComprarPocion(entrenador1));
            Console.WriteLine(ComprarPocion(entrenador2));

            // Comparar medallas

            Entrenador ganadorMedallas = MasMedallas(entrenador1, entrenador2);

            Console.WriteLine("El entrenador con mas medallas es " + ganadorMedallas.nombre);

            // Comparar estados alterados

            Entrenador ganadorAlterados = MasAlterados(entrenador1, entrenador2);

            Console.WriteLine("El entrenador con mas pokemones alterados es " + ganadorAlterados.nombre);

            // Cambiar estado de un pokemon

            entrenador1 = CambiarEstado(entrenador1);

            // Pokemon que puede controlar

            Console.WriteLine(ControlarPokemon(entrenador1));

            // Comparar niveles de entrenadores

            Entrenador mayorNivel = CompararNiveles(entrenador1, entrenador2);

            Console.WriteLine("El entrenador con mayor nivel es " + mayorNivel.nombre);

            // Comparar peligrosidad

            Entrenador masPeligroso = MasPeligrosos(entrenador1, entrenador2);

            Console.WriteLine("El entrenador con mas pokemones peligrosos es " + masPeligroso.nombre);

            // Mostrar pokemones sin controlar

            Console.WriteLine("Pokemones que no puede controlar: " + PokemonSinControlar(entrenador1));

            // Mostrar equipo

            CurarEquipo(entrenador1.equipo);

            // Batalla

            BatallaPokemon(entrenador1, entrenador2);
        }
    }
}
