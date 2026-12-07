using System;
using Microsoft.EntityFrameworkCore;
using Pomelo.EntityFrameworkCore;
namespace tp_22
{
    public class Program
    {
        //en xamp CREATE DATABASE PuntosDB;
        static string conexion = "Server=localhost;Database=PuntosDB;Trusted_Connection=True;TrustServerCertificate=True;";

        static void Insertar(Punto2D punto, int id)
        {
            using (SqlConnection conectar = new SqlConnection(conexion))
            {
                conectar.Open();

                string consulta = "INSERT INTO Puntos (id, X, Y) VALUES (@id, @X, @Y)";

                SqlCommand comando = new SqlCommand(consulta, conectar);

                comando.Parameters.AddWithValue("@id", id);
                comando.Parameters.AddWithValue("@X", punto.X);
                comando.Parameters.AddWithValue("@Y", punto.Y);

                comando.ExecuteNonQuery();
            }
        }

        static void Actualizar(Punto2D punto)
        {
            using (SqlConnection conectar = new SqlConnection(conexion))
            {
                conectar.Open();

                string consulta = "UPDATE Puntos SET X = @X, Y = @Y WHERE id = 3";

                SqlCommand comando = new SqlCommand(consulta, conectar);

                comando.Parameters.AddWithValue("@X", punto.X);
                comando.Parameters.AddWithValue("@Y", punto.Y);

                comando.ExecuteNonQuery();
            }
        }

        static void Eliminar()
        {
            using (SqlConnection conectar = new SqlConnection(conexion))
            {
                conectar.Open();

                string consulta = "DELETE FROM Puntos WHERE id = 1";

                SqlCommand comando = new SqlCommand(consulta, conectar);

                comando.ExecuteNonQuery();
            }
        }

        static void MostrarPuntos()
        {
            using (SqlConnection conectar = new SqlConnection(conexion))
            {
                conectar.Open();

                string consulta = "SELECT * FROM Puntos";

                SqlCommand comando = new SqlCommand(consulta, conectar);

                SqlDataReader lector = comando.ExecuteReader();

                while (lector.Read())
                {
                    Console.WriteLine("ID: " + lector["id"] +
                        " X: " + lector["X"] +
                        " Y: " + lector["Y"]);
                }
            }
        }

        static void Main(string[] args)
        {
            Punto2D punto1 = new Punto2D(
                PedirNumero("Ingrese X del primer punto: "),
                PedirNumero("Ingrese Y del primer punto: ")
            );

            Punto2D punto2 = new Punto2D(
                PedirNumero("Ingrese X del segundo punto: "),
                PedirNumero("Ingrese Y del segundo punto: ")
            );

            Punto2D punto3 = new Punto2D(
                PedirNumero("Ingrese X del tercer punto: "),
                PedirNumero("Ingrese Y del tercer punto: ")
            );

            Console.WriteLine();

            punto1.Mostrar();
            punto2.Mostrar();
            punto3.Mostrar();

            using (SqlConnection conectar = new SqlConnection(conexion))
            {
                conectar.Open();

                string consulta = @"IF OBJECT_ID('Puntos', 'U') IS NULL
                                CREATE TABLE Puntos (
                                    id INT PRIMARY KEY,
                                    X INT,
                                    Y INT
                                )";

                SqlCommand comando = new SqlCommand(consulta, conectar);
                comando.ExecuteNonQuery();
            }

            Insertar(punto1, 1);
            Insertar(punto2, 2);
            Insertar(punto3, 3);

            Console.WriteLine("\nIngrese los nuevos datos del tercer punto:");

            Punto2D puntoactualizado = new Punto2D(
                PedirNumero("Nuevo X: "),
                PedirNumero("Nuevo Y: ")
            );

            Actualizar(puntoactualizado);

            Eliminar();

            Console.WriteLine("\nLos puntos que quedaron en la base de datos son:");

            MostrarPuntos();
        }

        static int PedirNumero(string mensaje)
        {
            Console.Write(mensaje);
            return int.Parse(Console.ReadLine());
        }
    }
}
