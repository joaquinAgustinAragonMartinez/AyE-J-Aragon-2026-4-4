using Microsoft.Xna.Framework.Graphics;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Pomelo.EntityFrameworkCore;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Monogame1
{
    internal class Sprite
    {
        public Texture2D textura;
        public Vector2 posicion;
        public Sprite(Texture2D textura, Vector2 posicion)
        {
            this.textura = textura;
            this.posicion = posicion;
        }
    }
}
