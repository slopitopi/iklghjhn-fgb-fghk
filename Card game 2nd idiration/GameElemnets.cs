using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Xna.Framework.Audio;
using System.Numerics;
using System.Reflection.Metadata;

namespace Card_game_2nd_idiration
{
    /// <summary>
    /// This contains all the statesd the game can be in and manages them
    /// </summary>
    internal static class GameElemnets
    {

        //public enum GameState { Menu, Run, HighScore, Quit };

        //public static GameState CurrentState { get; private set; } = GameState.Menu;
        //public enum GameState { Menu, LvlSelect, BtlGround1, BtlGround2, BtlGround3, BtlGround4 };
        //public static GameState CurrentState { get; private set; } = GameState.Menu;

        static GamePadState pad1;
        static int gameState;
        const int MENU = 0, LvlSelect = 1, BtlGround1 = 2, BtlGround2 = 3, BtlGround3 = 4, BtlGround4 = 5;

        // UI Elements
        //static Menu menu;
        static AnimatedBackground _animatedBackground;
        // At the top of your class
        static InteractSprite _interactSprite;

        //static PrintText printText;

        // Game Variables
        static int score = 0;
        static int level = 0;
        static float gameTime = 0f;
        //static Vector2 menuPosition;


        static MouseState mouse;
        static Texture2D _StartTexture;
        static Rectangle _rect = new Rectangle(100, 100, 100, 100);
        static Color _backcolor;


        // Input States


        // Game Window
        static GameWindow gameWindow;

        public static void InitializeGE(GameWindow window)
        {
            gameWindow = window;
            gameState = MENU;
        }



        public static void LoadContentGE(ContentManager content, GameWindow window)
        {
            gameWindow = window;


            //________Background__________//
            Texture2D[] bgTextures = new Texture2D[]
            {
                content.Load<Texture2D>("images/Menu/bg1"),
                content.Load<Texture2D>("images/Menu/bg2"),
                content.Load<Texture2D>("images/Menu/bg3")
            };

            // Create simple animated background
            _animatedBackground = new AnimatedBackground(bgTextures, window);
            //________Background END__________//






            //__________TEST PLANE_____________//
            _StartTexture = content.Load<Texture2D>("images/Menu/start");
            //__________TEST PLANE END_____________//










            //________Menu__________//

            //________Menu END__________//






        }

        public static void UpdateGE(GameTime gameTime)
        {
            //________Background__________//
            _animatedBackground.Update(gameTime);
            //________Background END__________//


            //________Mouse__________//
            //________Mouse END__________//








            //__________TEST PLANE_____________//

            InteractSprite _interactSprite;
            ////System.Diagnostics.Debug.WriteLine($"X:{mouse.X} Y:{mouse.Y}");

            //if (_rect.Contains(mouse.X, mouse.Y))
            //{
            //    //// Outputs if the mouse was clicked inside the rectangle
            //    //if (mouse.LeftButton == ButtonState.Pressed)
            //    //{
            //    //    System.Diagnostics.Debug.WriteLine("Clicked!");
            //    //}

            //    //// Outputs the mouse position when inside the rectangle
            //    //System.Diagnostics.Debug.WriteLine($"X:{mouse.X} Y:{mouse.Y}");

            //    ////Change color on hover
            //    //_backcolor = Color.Red;


            //}

            //else
            //    _backcolor = Color.White;

            // In UpdateGE(GameTime gameTime), replace the mouse/rect interaction block with:

            mouse = Mouse.GetState();

            // Check if mouse is over the rectangle
            if (_rect.Contains(mouse.X, mouse.Y))
            {
                // Change color on hover
                _backcolor = Color.Red;

                // If left mouse button is pressed, change game state
                if (mouse.LeftButton == ButtonState.Pressed)
                {
                    if (gameState == MENU)
                    {
                        gameState = LvlSelect;
                    }
                    else
                    {
                        gameState = MENU;
                    }
                }
            }
            else
            {
                _backcolor = Color.White;
            }

            System.Diagnostics.Debug.WriteLine($"State:{gameState}");

            //__________TEST PLANE END_____________//





            //________Menu__________//
            //________Menu END__________//
        }



        //________Background Methods___________
        public static void DrawGE(SpriteBatch spriteBatch)
        {
            //________Background__________//
            _animatedBackground.Draw(spriteBatch);
            //________Background END__________//


            //__________TEST PLANE_____________//
            spriteBatch.Draw(_StartTexture, _rect, _backcolor);  // Example of drawing a texture
                                                                 //__________TEST PLANE END_____________//                                                      // Draw other game elements here as needed

            //________Menu__________//
            //________Menu END__________//




        }





        //BUTTON STYLE ELEMENTS
        //public static void LoadMenuButtons(ContentManager content)
        //{
        //    MenuButtons.Clear();
        //    MenuButtons.Add(new Button(content.Load<Texture2D>("images/Menu/start"), 100, 100, () => CurrentState = GameState.Run));
        //    MenuButtons.Add(new Button(content.Load<Texture2D>("images/Menu/highscore"), 100, 200, () => CurrentState = GameState.HighScore));
        //    MenuButtons.Add(new Button(content.Load<Texture2D>("images/Menu/exit"), 100, 300, () => CurrentState = GameState.Quit));
        //}

    }
}
