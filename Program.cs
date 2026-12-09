using MySqlConnector;
using System;
using tp_22;

public class Program
{
    static void Main()
    {
        Punto2D p1 = new(Pedir("X1: "), Pedir("Y1: "));
        Punto2D p2 = new(Pedir("X2: "), Pedir("Y2: "));
        Punto2D p3 = new(Pedir("X3: "), Pedir("Y3: "));
        p1.Mostrar(); p2.Mostrar(); p3.Mostrar();

        using var con = new MySqlConnection("Server=localhost;Port=3307;Database=Puntosdb;Uid=root;Pwd=;");
        con.Open();

        void Ejecutar(string sql) => new MySqlCommand(sql, con).ExecuteNonQuery();

        Ejecutar("CREATE TABLE IF NOT EXISTS Puntos (id INT PRIMARY KEY, X INT, Y INT); DELETE FROM Puntos;");
        Ejecutar($"INSERT INTO Puntos VALUES (1, {p1.X}, {p1.Y}), (2, {p2.X}, {p2.Y}), (3, {p3.X}, {p3.Y})");

        Punto2D pNuevo = new(Pedir("\nNuevo X3: "), Pedir("Nuevo Y3: "));
        Ejecutar($"UPDATE Puntos SET X = {pNuevo.X}, Y = {pNuevo.Y} WHERE id = 3");
        Ejecutar("DELETE FROM Puntos WHERE id = 1");

        Console.WriteLine("\nPuntos que quedaron:");
        using var lector = new MySqlCommand("SELECT * FROM Puntos", con).ExecuteReader();
        while (lector.Read())
            Console.WriteLine($"ID: {lector["id"]} X: {lector["X"]} Y: {lector["Y"]}");
    }

    static int Pedir(string txt) { Console.Write(txt); return int.Parse(Console.ReadLine()); }
}