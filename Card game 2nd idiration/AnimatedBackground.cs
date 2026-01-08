using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Card_game_2nd_idiration
{
    internal class AnimatedBackground
    {

        private AnimatedBackground animatedBackground;
        private Texture2D[] textures;  // Array of textures
        private int currentIndex = 0;
        private float timer = 0;
        private GameWindow window;

        public AnimatedBackground(Texture2D[] textures, GameWindow window)
        {
            this.textures = textures;
            this.window = window;
        }

        public void Update(GameTime gameTime)
        {
            timer += (float)gameTime.ElapsedGameTime.TotalSeconds;

            // Change image every 0.5 second
            if (timer >= 0.5f)
            {
                currentIndex = (currentIndex + 1) % textures.Length;
                timer = 0;
            }
        }

        public void Draw(SpriteBatch spriteBatch)
        {
            spriteBatch.Draw(
                textures[currentIndex],
                new Rectangle(0, 0, window.ClientBounds.Width, window.ClientBounds.Height),
                Color.White
            );
        }
    }
}
