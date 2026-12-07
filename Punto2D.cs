using System;
using System.Collections.Generic;
using System.Text;

namespace tp_22
{
    public struct Punto2D
    {
        public int X { get; set; }
        public int Y { get; set; }

        public Punto2D(int X, int Y)
        {
            this.X = X;
            this.Y = Y;
        }

        public void Mostrar()
        {
            Console.WriteLine("(" + X + ", " + Y + ")");
        }
    }
}
