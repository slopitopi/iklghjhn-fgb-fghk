using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using System;

namespace Card_game_2nd_idiration
{
    public class Game1 : Game
    {
        GraphicsDeviceManager _graphics;
        SpriteBatch _spriteBatch;



        public Game1()
        {
            _graphics = new GraphicsDeviceManager(this);
            Content.RootDirectory = "Content";
            IsMouseVisible = true;
        }



        protected override void Initialize()
        {

            base.Initialize();
            GameElemnets.InitializeGE(Window);
        }



        protected override void LoadContent()
        {
            _spriteBatch = new SpriteBatch(GraphicsDevice);
            GameElemnets.LoadContentGE(Content, Window);

        }



        protected override void UnloadContent()
        {
        }



        protected override void Update(GameTime gameTime)
        {
             
            

            GameElemnets.UpdateGE(gameTime);           // Update game logic
            base.Update(gameTime);
        }



        protected override void Draw(GameTime gameTime)
        {
            GraphicsDevice.Clear(Color.CornflowerBlue);
            _spriteBatch.Begin();

            GameElemnets.DrawGE(_spriteBatch); // Draw background


            _spriteBatch.End();
            base.Draw(gameTime);
        }
    }
}
