using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Monogame1
{
    public class Game1 : Game
    {
        private GraphicsDeviceManager _graphics;
        private SpriteBatch _spriteBatch;

        Entrenador Ash;
        Entrenador Gary;

        Entrenador entrenadorActual;

        string[] nombres = {
        "Bulbasur", "Pikachu", "Charmander",
        "Charizard", "squirtle", "mewtwo"
    };

        string[] nombresFrente = {
        "Bulbasurfrente", "Pikachufrente",
        "Charmanderfrente", "Charizardfrente",
        "squirtlefrente", "mewtwofrente"
    };

        string[] nombresDetras = {
        "Bulbasurdetras", "Pikachudetras",
        "Charmanderdetras", "CharizardDetras",
        "squirtledetras", "mewtwodetras"
    };

        Pokemon[] equipoAsh;
        Pokemon[] equipoGary;

        public Game1()
        {
            _graphics = new GraphicsDeviceManager(this);
            Content.RootDirectory = "Content";
            IsMouseVisible = true;
        }

        protected override void Initialize()
        {
            base.Initialize();
        }

        protected override void LoadContent()
        {
            _spriteBatch = new SpriteBatch(GraphicsDevice);

            equipoAsh = new Pokemon[6];
            equipoGary = new Pokemon[6];

            for (int i = 0; i < 6; i++)
            {
                Texture2D frente = Content.Load<Texture2D>(nombresFrente[i]);
                Texture2D detras = Content.Load<Texture2D>(nombresDetras[i]);

                Sprite spriteFrente = new Sprite(frente, Vector2.Zero);
                Sprite spriteDetras = new Sprite(detras, Vector2.Zero);

                equipoAsh[i] = new Pokemon(
                    nombres[i], 10, 100, 101, 23, 23, 23, 34, 243,
                    spriteFrente, spriteDetras
                );

                equipoGary[i] = new Pokemon(
                    nombres[i], 15, 120, 110, 30, 25, 28, 35, 200,
                    spriteFrente, spriteDetras
                );
            }

            Ash = new Entrenador("Ash", 500, equipoAsh);
            Gary = new Entrenador("Gary", 750, equipoGary);

            entrenadorActual = Ash;
        }

        protected override void Update(GameTime gameTime)
        {
            if (GamePad.GetState(PlayerIndex.One).Buttons.Back == ButtonState.Pressed ||
                Keyboard.GetState().IsKeyDown(Keys.Escape))
            {
                Exit();
            }

            KeyboardState teclado = Keyboard.GetState();

            if (teclado.IsKeyDown(Keys.D1))
            {
                entrenadorActual = Ash;
            }

            if (teclado.IsKeyDown(Keys.D2))
            {
                entrenadorActual = Gary;
            }

            base.Update(gameTime);
        }

        protected override void Draw(GameTime gameTime)
        {
            GraphicsDevice.Clear(Color.CornflowerBlue);

            _spriteBatch.Begin(samplerState: SamplerState.PointClamp);

            int x = 30;
            int y = 100;

            for (int i = 0; i < entrenadorActual.equipo.Length; i++)
            {
                Rectangle posicion = new Rectangle(x, y, 100, 100);

                _spriteBatch.Draw(
                    entrenadorActual.equipo[i].frente.textura,
                    posicion,
                    Color.White
                );

                x += 120;

                if (i == 2)
                {
                    x = 30;
                    y += 130;
                }
            }

            _spriteBatch.End();

            base.Draw(gameTime);
        }
    }
}
