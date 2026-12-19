using Microsoft.Xna.Framework.Graphics;
using ParticleLibrary.Utilities;
using Redemption.BaseExtension;
using Redemption.Globals;
using Redemption.Globals.NPCs;
using Redemption.NPCs.Bastion.Noza;
using Redemption.Projectiles;
using Redemption.UI.ChatUI;
using Redemption.WorldGeneration;
using System.Configuration;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.Graphics.CameraModifiers;
using Terraria.ID;

namespace Redemption.NPCs.Templar.Eymen
{
    public class Eymen_IntroNoza : ModRedeProjectile
    {
        public override string Texture => "Redemption/NPCs/Bastion/Noza/Noza_Dash";
        public Vector2[] oldPos = new Vector2[6];
        public override void SetStaticDefaults()
        {
            Main.projFrames[Projectile.type] = 6;
            ProjectileID.Sets.TrailCacheLength[Projectile.type] = 6;
            ProjectileID.Sets.TrailingMode[Projectile.type] = 0;
        }
        public override void SetDefaults()
        {
            Projectile.width = 56;
            Projectile.height = 82;
            Projectile.tileCollide = false;
            Projectile.timeLeft = 6000;
            Projectile.extraUpdates = 3;
            tailChain = new NozaTailPhys();
        }
        private static IPhysChain tailChain;
        public override bool TileCollideStyle(ref int width, ref int height, ref bool fallThrough, ref Vector2 hitboxCenterFrac)
        {
            width = height = 56;
            return true;
        }
        public override void AI()
        {
            Projectile.timeLeft = 10;
            switch (Projectile.ai[0])
            {
                case 0:
                    if (Projectile.velocity.X > 0)
                    {
                        Projectile.spriteDirection = -1;
                        Projectile.direction = -1;
                    }
                    else if (Projectile.velocity.X < 0)
                    {
                        Projectile.spriteDirection = 1;
                        Projectile.direction = 1;
                    }
                    Projectile.ai[1]++;
                    if (Projectile.ai[1] >= 120)
                        Projectile.tileCollide = true;

                    Projectile.rotation = -0.2f * Projectile.spriteDirection;
                    break;
                case 1:
                    Projectile.rotation = 0;

                    Projectile.ai[1]++;
                    Projectile.velocity.Y += 0.02f;
                    Projectile.velocity.X *= 0.99f;

                    Projectile.spriteDirection = RedeGen.bastionLeftSide ? 1 : -1;
                    break;
                case 2 or 3:
                    if (Projectile.ai[1]++ == 30)
                    {
                        string s1 = Mod.GetLocalization("Cutscene.Noza.EymenIntro0").Value;
                        string s2 = Mod.GetLocalization("Cutscene.Noza.EymenIntro1").Value;
                        string s3 = Mod.GetLocalization("Cutscene.Noza.EymenIntro2").Value;

                        DialogueChain chain = new();
                        chain.Add(new(Projectile, s1, Color.IndianRed, Color.DarkRed, Noza.voice, .04f, 2f, 0.5f, true, bubble: Noza.Bubble, endID: 1))
                             .Add(new(Projectile, s2, Color.IndianRed, Color.DarkRed, Noza.voice, .04f, 2f, 0.5f, true, bubble: Noza.Bubble, endID: 2))
                             .Add(new(Projectile, s3, Color.IndianRed, Color.DarkRed, Noza.voice, .02f, 1f, 0.5f, true, bubble: Noza.Bubble, endID: 3));
                        chain.OnSymbolTrigger += Chain_OnSymbolTrigger;
                        chain.OnEndTrigger += Chain_OnEndTrigger;
                        ChatUI.Display();
                        ChatUI.Add(chain);
                    }
                    break;
                case 4:
                    if (Projectile.ai[1]++ == 120)
                    {
                        if (!Main.dedServ)
                            SoundEngine.PlaySound(CustomSounds.Swoosh1.WithPitchOffset(1f), Projectile.position);

                        SwapAnimation(0);
                        Projectile.tileCollide = false;
                        Projectile.velocity = new Vector2(10, -1);
                    }

                    if (Projectile.ai[1] >= 120)
                    {
                        Projectile.tileCollide = false;
                        Projectile.velocity.Y += 0.01f;

                        Projectile.alpha += 1;
                        if (Projectile.alpha >= 255)
                            Projectile.active = false;
                    }
                    break;
            }
            if (Projectile.localAI[0]++ % 4 == 0)
            {
                for (int k = oldPos.Length - 1; k > 0; k--)
                    oldPos[k] = oldPos[k - 1];
                oldPos[0] = Projectile.Center;
            }

            FindFrame();
        }
        private void Chain_OnEndTrigger(Dialogue dialogue, int ID)
        {
            if (ID == 1)
            {
                Projectile.ai[0] = 3;
                Projectile.netUpdate = true;
                return;
            }
            Projectile.ai[1] = 0;
            if (ID == 2)
            {
                Projectile.ai[0] = 4;
            }
            Projectile.netUpdate = true;
        }
        private void Chain_OnSymbolTrigger(Dialogue dialogue, string signature)
        {
            switch (signature)
            {
                case "a":
                    break;
            }
        }
        void FindFrame()
        {
            Projectile.GetGlobalProjectile<ProjPhysChain>().projPhysChain[0] = tailChain;
            Projectile.GetGlobalProjectile<ProjPhysChain>().projPhysChainOffset[0] = new Vector2(4f * Projectile.spriteDirection, 2f);
            Projectile.GetGlobalProjectile<ProjPhysChain>().projPhysChainDir[0] = Projectile.spriteDirection;

            if (aniType == SAD)
            {
                Projectile.frame = 1;
                return;
            }

            int dashing = RedeGen.bastionLeftSide ? 1 : -1;
            if (Projectile.ai[0] == 1)
                dashing = RedeGen.bastionLeftSide ? -1 : 1;

            if (dashing == 1)
            {
                if (Projectile.frame >= 3)
                    Projectile.frame = 0;

                if (++Projectile.frameCounter % 10 == 0)
                {
                    if (++Projectile.frame >= 3)
                        Projectile.frame = 0;
                }
                return;
            }
            else if (dashing == -1)
            {
                if (Projectile.frame < 3)
                    Projectile.frame = 3;

                if (++Projectile.frameCounter % 10 == 0)
                {
                    if (++Projectile.frame >= 6)
                        Projectile.frame = 3;
                }
                return;
            }
            if (Projectile.frame > 3)
                Projectile.frame = 3;

            if (++Projectile.frameCounter % 14 == 0)
            {
                if (++Projectile.frame >= 5)
                {
                    Projectile.frame = 0;
                }
            }
            if (aniType == 0 && ++armCounter >= 14)
            {
                armCounter = 0;
                if (++frameX >= 5)
                {
                    frameX = 0;
                    armCounter = -30;
                }
            }
        }
        public override bool OnTileCollide(Vector2 oldVelocity)
        {
            if (Projectile.ai[0] == 0)
            {
                Main.LocalPlayer.RedemptionScreen().ScreenShakeIntensity += 40;
                if (!Main.dedServ)
                    SoundEngine.PlaySound(CustomSounds.EarthBoom.WithPitchOffset(-0.2f), Projectile.position);

                RedeDraw.SpawnExplosion(Projectile.Center + Projectile.oldVelocity, Color.IndianRed, 0, 0, noDust: true, scale: 3, tex: "Redemption/Textures/BigFlare", rot: MathHelper.PiOver2);

                for (int i = 0; i < 20; i++)
                {
                    int d = Dust.NewDust(Projectile.position, Projectile.width, Projectile.height, DustID.Crimstone, -Projectile.oldVelocity.X * .7f, -Main.rand.NextFloat(3, 5), Scale: 2);
                    Main.dust[d].fadeIn = 120;
                }
                if (Main.netMode != NetmodeID.Server)
                {
                    for (int g = 0; g < 6; g++)
                    {
                        int goreIndex = Gore.NewGore(Projectile.GetSource_FromAI(), Projectile.Center + Projectile.oldVelocity, default, Main.rand.Next(61, 64));
                        Main.gore[goreIndex].velocity.X -= Projectile.oldVelocity.X;
                        Main.gore[goreIndex].velocity.X *= .4f;
                        Main.gore[goreIndex].velocity.Y += 4f;
                        goreIndex = Gore.NewGore(Projectile.GetSource_FromAI(), Projectile.Center + Projectile.oldVelocity, default, Main.rand.Next(61, 64));
                        Main.gore[goreIndex].velocity.X -= Projectile.oldVelocity.X;
                        Main.gore[goreIndex].velocity.X *= .4f;
                        Main.gore[goreIndex].velocity.Y -= 4f;
                    }
                }

                Projectile.velocity.X = Projectile.oldVelocity.X * -0.1f;
                Projectile.velocity.Y = -1;

                Projectile.ai[0] = 1;
                Projectile.ai[1] = 0;
                Projectile.netUpdate = true;
            }
            else if (Projectile.ai[0] == 1 && Projectile.ai[1] >= 30)
            {
                Main.LocalPlayer.RedemptionScreen().ScreenShakeIntensity += 4;
                if (!Main.dedServ)
                    SoundEngine.PlaySound(SoundID.DD2_MonkStaffGroundImpact, Projectile.position);

                for (int i = 0; i < 20; i++)
                {
                    int d = Dust.NewDust(Projectile.BottomLeft - new Vector2(0, 4), 4, 4, DustID.Crimstone, 0, -Projectile.oldVelocity.X * .7f, Scale: 1);
                    Main.dust[d].fadeIn = 120;
                }
                if (Main.netMode != NetmodeID.Server)
                {
                    for (int g = 0; g < 6; g++)
                    {
                        int goreIndex = Gore.NewGore(Projectile.GetSource_FromAI(), Projectile.Bottom, default, Main.rand.Next(61, 64));
                        Main.gore[goreIndex].velocity.Y -= Projectile.oldVelocity.Y;
                        Main.gore[goreIndex].velocity.Y *= .1f;
                    }
                }

                SwapAnimation(SAD, true);
                Projectile.velocity *= 0;

                Projectile.ai[0] = 2;
                Projectile.ai[1] = 0;
                Projectile.netUpdate = true;
            }
            return false;
        }
        public int aniType;
        public const short SAD = 1;
        private void SwapAnimation(int type = 0, bool noResetFrame = false)
        {
            Projectile.frameCounter = 0;
            if (!noResetFrame)
            {
                Projectile.frame = 0;
            }
            aniType = type;
        }

        void SetDrawParam(ref Texture2D texture, ref Rectangle rect, ref Vector2 origin, ref int frameY)
        {
            switch (aniType)
            {
                case 0:
                    bool dashing = true;
                    if (dashing)
                    {
                        texture = Noza.Dash.Value;
                        rect = texture.Frame(1, 6, 0, frameY);
                        origin = rect.Size() / 2 - new Vector2(0, 1);
                        break;
                    }
                    texture = Noza.Idle.Value;
                    rect = texture.Frame(1, 4, 0, frameY);
                    origin = rect.Size() / 2 - new Vector2(0, 2);
                    break;
                case SAD:
                    texture = Noza.Sad.Value;
                    rect = texture.Frame(1, 2, 0, frameY);
                    origin = rect.Size() / 2 - new Vector2(10 * Projectile.spriteDirection, 2);
                    break;
            }
        }
        int frameX;
        int armCounter;
        public override bool PreDraw(ref Color lightColor)
        {
            Vector2 drawCenter = Projectile.Center + new Vector2(0, -6 + Projectile.gfxOffY);
            var effects = Projectile.spriteDirection == -1 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;

            int frameY = Projectile.frame;

            Texture2D texture = TextureAssets.Projectile[Type].Value;
            Rectangle rect = texture.Frame(1, Main.projFrames[Type], 0, frameY);
            Vector2 origin = texture.Size() / 2;

            float rot = 0;

            for (int i = 0; i < oldPos.Length; i++)
            {
                SetDrawParam(ref texture, ref rect, ref origin, ref frameY);
                Color color = Color.Red.WithAlpha(0) * ((oldPos.Length - i) / (float)oldPos.Length);
                Main.EntitySpriteDraw(texture, oldPos[i] - Main.screenPosition + new Vector2(0, -6 + Projectile.gfxOffY), rect, Projectile.GetAlpha(color), Projectile.rotation + rot, origin, Projectile.scale, effects, 0);
            }

            frameY = Projectile.frame;
            SetDrawParam(ref texture, ref rect, ref origin, ref frameY);

            Main.EntitySpriteDraw(texture, drawCenter - Main.screenPosition, rect, Projectile.GetAlpha(lightColor), Projectile.rotation + rot, origin, Projectile.scale, effects, 0f);
            switch (aniType)
            {
                case 0:
                    rect = Noza.Idle_Arm.Frame(1, 5, 0, frameX);
                    origin = rect.Size() / 2 - new Vector2(-3 * Projectile.spriteDirection, 21);
                    Main.EntitySpriteDraw(Noza.Idle_Arm.Value, drawCenter - Main.screenPosition, rect, Projectile.GetAlpha(lightColor), Projectile.rotation + rot, origin, Projectile.scale, effects, 0f);
                    break;
            }
            return false;
        }
    }
}