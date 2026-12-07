namespace simulacro_struct
{
    public class Program
    {
        static Stack<Ubicacion> historialUbicaciones = new Stack<Ubicacion>();

        static void VolverEnElTiempo()
        {
            if (historialUbicaciones.Count > 0)
            {
                Ubicacion lugaratras = historialUbicaciones.Pop();

                Console.WriteLine("la ultima ubicacion eliminada es: " + lugaratras.NombreZona +
                    " X: " + lugaratras.X + " Y: " + lugaratras.Y);
            }
        }

        static void MostrarUbicacionActual()
        {
            Ubicacion ubicacionactual = historialUbicaciones.Peek();

            Console.WriteLine("la ubicacion actual es: " + ubicacionactual.NombreZona +
                " X: " + ubicacionactual.X + " Y: " + ubicacionactual.Y);
        }

        static void Main(string[] args)
        {
            Ubicacion ubicacion1 = new Ubicacion(10, 20, "Bosque");
            Ubicacion ubicacion2 = new Ubicacion(30, 40, "Cueva");
            Ubicacion ubicacion3 = new Ubicacion(50, 60, "Castillo");

            historialUbicaciones.Push(ubicacion1);
            historialUbicaciones.Push(ubicacion2);
            historialUbicaciones.Push(ubicacion3);

            Console.WriteLine("las ubicaciones del historial son:");

            foreach (Ubicacion ubicacion in historialUbicaciones)
            {
                Console.WriteLine("Zona: " + ubicacion.NombreZona +
                    " X: " + ubicacion.X + " Y: " + ubicacion.Y);
            }

            Console.WriteLine();

            VolverEnElTiempo();

            Console.WriteLine();

            MostrarUbicacionActual();
        }
    }
}
