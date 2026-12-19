using Microsoft.Xna.Framework.Graphics;
using Redemption.BaseExtension;
using Redemption.Globals;
using Redemption.Textures;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.NPCs.Soulless.VV
{
    public class VV_ShadowMaw : ModProjectile
    {
        public override string Texture => "Redemption/NPCs/Bosses/Warden/ShadowMaw";
        public override void SetStaticDefaults()
        {
            Main.projFrames[Projectile.type] = 18;
            ElementID.ProjShadow[Type] = true;
            ElementID.ProjArcane[Type] = true;
        }
        public override void SetDefaults()
        {
            Projectile.width = 38;
            Projectile.height = 36;
            Projectile.penetrate = -1;
            Projectile.hostile = false;
            Projectile.friendly = false;
            Projectile.ignoreWater = true;
            Projectile.tileCollide = false;
            Projectile.timeLeft = 900;
            Projectile.scale = 2;
            Projectile.alpha = 255;
            Projectile.Redemption().ParryBlacklist = true;
        }
        public override void AI()
        {
            NPC host = Main.npc[(int)Projectile.ai[2]];
            if (!host.active || host.type != NPCType<VoidVentriloquist>())
            {
                Projectile.alpha += 10;
                if (Projectile.alpha >= 255)
                    Projectile.Kill();
                return;
            }

            Player player = Main.player[host.target];
            Projectile.LookAtEntity(player);
            Projectile.rotation = (player.Center - Projectile.Center).ToRotation() + (Projectile.spriteDirection == 1 ? 0 : MathHelper.Pi);

            if (Projectile.timeLeft < 60)
            {
                Projectile.velocity *= .96f;
                Projectile.alpha += 10;
                if (Projectile.alpha > 100)
                    Projectile.hostile = false;

                return;
            }

            if (player.dead || !player.active)
            {
                if (Projectile.timeLeft > 60)
                    Projectile.timeLeft = 60;
                return;
            }
            switch (Projectile.ai[1])
            {
                case 0:
                    Projectile.LookAtEntity(player);
                    if (++Projectile.frameCounter >= 5)
                    {
                        Projectile.frameCounter = 0;
                        if (++Projectile.frame >= 11)
                            Projectile.frame = 5;
                    }
                    if (Projectile.alpha > 0)
                        Projectile.alpha -= 10;

                    Projectile.Move(player.Center, 24, 120);
                    if (Main.rand.NextBool(3) && Projectile.ai[0] == 0 && !Main.dedServ)
                        SoundEngine.PlaySound(CustomSounds.ShadeMaw, Projectile.position);

                    Projectile.ai[0]++;

                    if (Projectile.ai[0] >= 40)
                    {
                        Projectile.frame = 11;
                        Projectile.ai[1] = 1;
                        Projectile.netUpdate = true;
                    }
                    break;
                case 1:
                    if (++Projectile.frameCounter >= 5)
                    {
                        if (Projectile.frame is 15)
                        {
                            flareOpacity = 1;
                            SoundEngine.PlaySound(SoundID.Item2 with { Pitch = -1f }, Projectile.position);
                            SoundEngine.PlaySound(SoundID.Item177, Projectile.position);
                            Projectile.velocity += Projectile.DirectionTo(player.Center) * 13;
                        }
                        Projectile.frameCounter = 0;
                        if (++Projectile.frame >= 18)
                        {
                            if (Projectile.timeLeft > 60)
                                Projectile.timeLeft = 60;
                            Projectile.frame = 0;
                        }
                    }
                    flareOpacity -= .1f;
                    if (Projectile.frame >= 15)
                        Projectile.hostile = true;
                    else
                        Projectile.hostile = false;
                    break;
            }

            flareOpacity -= .05f;
            flareOpacity = MathHelper.Max(flareOpacity, 0);
        }
        protected float flareOpacity = 1;
        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D texture = TextureAssets.Projectile[Type].Value;
            int height = texture.Height / 18;
            int y = height * Projectile.frame;
            Vector2 position = Projectile.Center - Main.screenPosition;
            Rectangle rect = new(0, y, texture.Width, height);
            Vector2 origin = new(texture.Width / 2f, height / 2f);
            SpriteEffects spriteEffects = Projectile.spriteDirection == -1 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;

            if (flareOpacity > 0)
            {
                Main.EntitySpriteDraw(CommonTextures.BigFlare.Value, position + RedeHelper.OffsetWithRotation(Projectile, -5, -2.5f), null, new Color(167, 255, 255, 0) * Projectile.Opacity * flareOpacity, 0, CommonTextures.BigFlare.Size() / 2, Projectile.scale / 2, 0, 0);
                Main.EntitySpriteDraw(CommonTextures.BigFlare.Value, position + RedeHelper.OffsetWithRotation(Projectile, -5, -2.5f), null, new Color(255, 255, 255, 0) * Projectile.Opacity * flareOpacity, 0, CommonTextures.BigFlare.Size() / 2, Projectile.scale / 4, 0, 0);
            }
            Main.EntitySpriteDraw(texture, position, new Rectangle?(rect), Color.White with { A = 100 } * Projectile.Opacity, Projectile.rotation, origin, Projectile.scale, spriteEffects, 0);
            return false;
        }
    }
    public class VV_ShadowMaw2 : VV_ShadowMaw
    {
        public override void AI()
        {
            NPC host = Main.npc[(int)Projectile.ai[2]];
            if (!host.active || host.type != NPCType<VoidVentriloquist_Hand>())
            {
                Projectile.alpha += 10;
                if (Projectile.alpha >= 255)
                    Projectile.Kill();
                return;
            }

            Player player = Main.player[host.target];
            Projectile.LookAtEntity(player);

            if (Projectile.timeLeft < 60)
            {
                Projectile.velocity *= .96f;
                Projectile.alpha += 10;
                if (Projectile.alpha > 100)
                    Projectile.hostile = false;

                return;
            }

            if (player.dead || !player.active || host.ai[0] != 14)
            {
                if (Projectile.timeLeft > 60)
                    Projectile.timeLeft = 60;
                return;
            }
            switch (Projectile.ai[1])
            {
                case 0:
                    Projectile.LookAtEntity(player);
                    if (++Projectile.frameCounter >= 5)
                    {
                        Projectile.frameCounter = 0;
                        if (++Projectile.frame >= 11)
                            Projectile.frame = 5;
                    }
                    if (Projectile.alpha > 0)
                        Projectile.alpha -= 10;

                    Projectile.velocity *= .9f;
                    if (Projectile.ai[0]++ == 580 && !Main.dedServ)
                        SoundEngine.PlaySound(CustomSounds.ShadeMaw, Projectile.position);

                    if (Projectile.ai[0] >= 620)
                    {
                        Projectile.frame = 11;
                        Projectile.ai[1] = 1;
                        Projectile.netUpdate = true;
                    }
                    break;
                case 1:
                    if (++Projectile.frameCounter >= 5)
                    {
                        if (Projectile.frame is 15)
                        {
                            flareOpacity = 1;
                            SoundEngine.PlaySound(SoundID.Item2 with { Pitch = -1f }, Projectile.position);
                            SoundEngine.PlaySound(SoundID.Item177, Projectile.position);
                            Projectile.velocity += Projectile.DirectionTo(player.Center) * 15;
                        }
                        Projectile.frameCounter = 0;
                        if (++Projectile.frame >= 18)
                        {
                            if (Projectile.timeLeft > 60)
                                Projectile.timeLeft = 60;
                            Projectile.frame = 0;
                        }
                    }
                    flareOpacity -= .1f;
                    if (Projectile.frame >= 15)
                        Projectile.hostile = true;
                    else
                        Projectile.hostile = false;
                    break;
            }

            flareOpacity -= .05f;
            flareOpacity = MathHelper.Max(flareOpacity, 0);
        }
    }
}