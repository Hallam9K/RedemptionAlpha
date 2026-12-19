using Microsoft.Xna.Framework.Graphics;
using Redemption.Globals;
using Redemption.WorldGeneration.Soulless;
using ReLogic.Content;
using SubworldLibrary;
using Terraria;

namespace Redemption.Backgrounds
{
    public class SoullessCavernsBG : HookGroup
    {
        public override void Load()
        {
            if (Main.dedServ)
                return;

            On_Main.DrawBackgroundBlackFill += DrawUndergroundBG;
        }
        public override void Unload()
        {
            if (Main.dedServ)
                return;

            On_Main.DrawBackgroundBlackFill -= DrawUndergroundBG;
        }

        public static float Transparency;

        private static void DrawUndergroundBG(On_Main.orig_DrawBackgroundBlackFill orig, Main self)
        {
            if (Main.gameMenu || Main.screenPosition.Y + Main.screenHeight < ((int)Main.worldSurface) * 16f)
            {
                Transparency = 0f;
                orig(self);
                return;
            }

            orig(self);

            if (GetInstance<RedeTileCount>().SoullessTileCount >= 200 && SubworldSystem.IsActive<SoullessSub>())
            {
                Transparency += 0.02f;
                if (Transparency > 1f)
                    Transparency = 1f;
            }
            else
            {
                Transparency -= 0.02f;
                if (Transparency < 0f)
                    Transparency = 0f;
            }

            if (Transparency > 0f && Main.BackgroundEnabled)
            {
                if (SoullessArea.InAquaductArea(Main.LocalPlayer))
                {
                    Vector2 vector = Main.screenPosition + new Vector2((Main.screenWidth >> 1), (Main.screenHeight >> 1));
                    float num = (Main.GameViewMatrix.Zoom.Y - 1f) * 0.5f * 200f;

                    for (int Layers = 3; Layers >= 1; Layers--)
                    {
                        //get each background texture
                        Asset<Texture2D> BGTexture;
                        if (Layers == 3)
                            BGTexture = Request<Texture2D>("Redemption/Backgrounds/SoullessCavernsBG2");
                        else if (Layers == 2)
                            BGTexture = Request<Texture2D>("Redemption/Backgrounds/SoullessAquaductBG1");
                        else
                            BGTexture = Request<Texture2D>("Redemption/Backgrounds/SoullessAquaductBG0");

                        var Scale = Layers switch
                        {
                            0 => 1f,
                            2 => 1.5f,
                            3 => 1.2f,
                            _ => 1.75f,
                        };
                        Vector2 vector2 = BGTexture.Size() * .5f;
                        float num2 = Layers * 1 + 3f;
                        Vector2 vector3 = new(1f / num2);
                        Rectangle rectangle = new(0, 0, BGTexture.Width(), BGTexture.Height());
                        Vector2 zero = Vector2.Zero;

                        vector2 *= Scale;

                        zero.Y -= num;
                        float num5 = Scale * rectangle.Width;
                        int num6 = (int)((vector.X * vector3.X - vector2.X + zero.X - (Main.screenWidth >> 1)) / num5);
                        float num5Y = Scale * rectangle.Height;
                        int num6Y = (int)((vector.Y * vector3.Y - vector2.Y + zero.Y - (Main.screenHeight >> 1)) / num5Y);

                        for (int j = num6 - 2; j < num6 + 4 + (int)(Main.screenWidth / num5); j++)
                        {
                            Vector2 drawPosition;
                            int height;

                            var frame = rectangle;
                            var clr = new Color(255, 255, 255) * Transparency;
                            if (Layers == 3)
                                clr = new Color(150, 150, 150) * Transparency;

                            if (Layers == 3)
                            {
                                for (int k = num6Y - 2; k < num6Y + 4 + (int)(Main.screenHeight / num5Y); k++)
                                {
                                    drawPosition = (new Vector2(j * Scale * (rectangle.Width / vector3.X), k * Scale * (rectangle.Height / vector3.Y)) + vector2 - vector) * vector3 + vector - Main.screenPosition - vector2 + zero;

                                    frame = rectangle;
                                    clr = new Color(80, 80, 80) * Transparency;

                                    Main.spriteBatch.Draw(BGTexture.Value, drawPosition, frame, clr, 0f, zero, Scale, SpriteEffects.None, 0f);
                                }
                            }
                            else
                            {
                                // Platforming Section
                                if (Main.LocalPlayer.Center.X >= (600 + SoullessArea.Offset.X) * 16 && Main.LocalPlayer.Center.Y <= (1540 + SoullessArea.Offset.Y) * 16 && Layers != 2)
                                {
                                    height = 1580 + SoullessArea.Offset.Y - 160;
                                    drawPosition = (new Vector2(j * Scale * (rectangle.Width / vector3.X), height * 16f) + vector2 - vector) * vector3 + vector - Main.screenPosition - vector2 + zero;

                                    Main.spriteBatch.Draw(BGTexture.Value, drawPosition, frame, clr, 0f, zero, Scale, SpriteEffects.None, 0f);
                                    height = 1580 + SoullessArea.Offset.Y - 160 + 242;
                                    drawPosition = (new Vector2(j * Scale * (rectangle.Width / vector3.X), height * 16f) + vector2 - vector) * vector3 + vector - Main.screenPosition - vector2 + zero;

                                    Main.spriteBatch.Draw(BGTexture.Value, drawPosition, frame, clr, 0f, zero, Scale, SpriteEffects.None, 0f);
                                }
                                //

                                height = 1640 + SoullessArea.Offset.Y;
                                if (Layers == 2)
                                    height = 1600 + SoullessArea.Offset.Y;

                                drawPosition = (new Vector2(j * Scale * (rectangle.Width / vector3.X), height * 16f) + vector2 - vector) * vector3 + vector - Main.screenPosition - vector2 + zero;

                                Main.spriteBatch.Draw(BGTexture.Value, drawPosition, frame, clr, 0f, zero, Scale, SpriteEffects.None, 0f);
                                if (Layers != 2)
                                {
                                    height = 1640 + SoullessArea.Offset.Y + 242;
                                    drawPosition = (new Vector2(j * Scale * (rectangle.Width / vector3.X), height * 16f) + vector2 - vector) * vector3 + vector - Main.screenPosition - vector2 + zero;

                                    Main.spriteBatch.Draw(BGTexture.Value, drawPosition, frame, clr, 0f, zero, Scale, SpriteEffects.None, 0f);

                                    height = 1640 + SoullessArea.Offset.Y + (242 * 2);
                                    drawPosition = (new Vector2(j * Scale * (rectangle.Width / vector3.X), height * 16f) + vector2 - vector) * vector3 + vector - Main.screenPosition - vector2 + zero;

                                    Main.spriteBatch.Draw(BGTexture.Value, drawPosition, frame, clr, 0f, zero, Scale, SpriteEffects.None, 0f);
                                }
                            }
                        }
                    }
                }
                else
                {
                    Vector2 vector = Main.screenPosition + new Vector2((Main.screenWidth >> 1), (Main.screenHeight >> 1));
                    float num = (Main.GameViewMatrix.Zoom.Y - 1f) * 0.5f * 200f;
                    float Scale = 1.2f;

                    for (int Layers = 2; Layers >= 0; Layers--)
                    {
                        //get each background texture
                        Asset<Texture2D> BGTexture = Request<Texture2D>("Redemption/Backgrounds/SoullessCavernsBG" + Layers);

                        Vector2 vector2 = BGTexture.Size() * .5f;
                        float num2 = Layers * 1 + 3f;
                        Vector2 vector3 = new(1f / num2);
                        Rectangle rectangle = new(0, 0, BGTexture.Width(), BGTexture.Height());
                        Vector2 zero = Vector2.Zero;

                        vector2 *= Scale;

                        zero.Y -= num;
                        float num5 = Scale * rectangle.Width;
                        int num6 = (int)((vector.X * vector3.X - vector2.X + zero.X - (Main.screenWidth >> 1)) / num5);
                        float num5Y = Scale * rectangle.Height;
                        int num6Y = (int)((vector.Y * vector3.Y - vector2.Y + zero.Y - (Main.screenHeight >> 1)) / num5Y);

                        for (int j = num6 - 2; j < num6 + 4 + (int)(Main.screenWidth / num5); j++)
                        {
                            for (int k = num6Y - 2; k < num6Y + 4 + (int)(Main.screenHeight / num5Y); k++)
                            {
                                Vector2 drawPosition = (new Vector2(j * Scale * (rectangle.Width / vector3.X), k * Scale * (rectangle.Height / vector3.Y)) + vector2 - vector) * vector3 + vector - Main.screenPosition - vector2 + zero;

                                var frame = rectangle;
                                var clr = new Color(240, 240, 240) * Transparency;

                                Main.spriteBatch.Draw(BGTexture.Value, drawPosition, frame, clr, 0f, zero, Scale, SpriteEffects.None, 0f);
                            }
                        }
                    }
                }
            }
        }
    }
}