using Microsoft.Xna.Framework.Graphics;
using Redemption.Base;
using Redemption.BaseExtension;
using Redemption.Globals;
using Redemption.Globals.Projectiles;
using Redemption.Projectiles;
using System;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.NPCs.Bosses.Warden
{
    public class Warden_GiantMask : ModRedeProjectile
    {
        public override string Texture => "Redemption/NPCs/Bosses/Warden/GiantMask";
        public override void SetStaticDefaults()
        {
            Main.projFrames[Projectile.type] = 4;
            ProjectileID.Sets.TrailCacheLength[Projectile.type] = 5;
            ProjectileID.Sets.TrailingMode[Projectile.type] = 0;
            ElementID.ProjArcane[Type] = true;
        }
        public override void SetDefaults()
        {
            Projectile.width = 106;
            Projectile.height = 172;
            Projectile.friendly = false;
            Projectile.hostile = false;
            Projectile.tileCollide = false;
            Projectile.penetrate = -1;
            Projectile.ignoreWater = true;
            Projectile.alpha = 255;
            Projectile.timeLeft = 1800;
            Projectile.Redemption().friendlyHostile = true;
        }
        public Vector2[] maskPos = new Vector2[5];
        public int[] maskFrame = new int[5];
        public int maskAlpha = 255;
        public override void AI()
        {
            if (Projectile.reflected)
                Projectile.reflected = false;

            int alivePlayer = RedeHelper.GetNearestAlivePlayer(Projectile);
            if (alivePlayer < 0)
                return;
            Player target = Main.player[alivePlayer];
            NPC host = Main.npc[(int)Projectile.ai[2]];
            if (!host.active || (host.type != NPCType<Warden>() && host.type != NPCType<Warden_Echo>()))
            {
                Projectile.Kill();
                return;
            }
            switch (Projectile.ai[1])
            {
                case 0:
                    Projectile.scale = 0.01f;
                    Projectile.ai[1] = 1;
                    break;
                case 1:
                    maskAlpha -= 5;
                    Projectile.localAI[0] += 1;
                    Projectile.localAI[0] *= 1.02f;
                    if (Projectile.localAI[1] < 100)
                        Projectile.localAI[1]++;
                    for (int i = 0; i < 5; i++)
                        maskPos[i] = Projectile.Center + Vector2.One.RotatedBy(MathHelper.ToRadians((360 / 5 * i) + Projectile.localAI[0])) * Projectile.localAI[1];
                    if (maskAlpha <= 0)
                    {
                        Projectile.alpha -= 4;
                        if (Projectile.scale < 1)
                            Projectile.scale += 0.05f;
                    }
                    if (Projectile.alpha < 0 && Projectile.scale >= 1)
                    {
                        for (int i = 0; i < 5; i++)
                        {
                            for (int m = 0; m < 16; m++)
                            {
                                int dustID = Dust.NewDust(new Vector2(maskPos[i].X - 1, maskPos[i].Y - 1), 2, 2, DustID.AncientLight, 0f, 0f, 100, Color.White, 1);
                                Main.dust[dustID].velocity = BaseUtility.RotateVector(default, new Vector2(3f, 0f), m / (float)16 * 6.28f);
                                Main.dust[dustID].noLight = false;
                                Main.dust[dustID].noGravity = true;
                            }
                            if (Projectile.OwnedLocally)
                            {
                                int p = Projectile.NewProjectile(Terraria.Entity.InheritSource(host), maskPos[i], RedeHelper.PolarVector(8, (maskPos[i] - Projectile.Center).ToRotation() + MathHelper.PiOver2), ProjectileType<Warden_GiantMask_Mini>(), (int)(Projectile.damage * .5f), 1, Main.myPlayer, 0, Projectile.whoAmI, host.whoAmI);
                                Main.projectile[p].frame = i;
                            }
                        }
                        maskAlpha = 255;
                        Projectile.alpha = 0;
                        Projectile.scale = 1;
                        Projectile.ai[1] = 2;
                        Projectile.velocity = Projectile.DirectionTo(target.Center) * 6;

                        if (Projectile.ai[0] is 1)
                        {
                            if (Projectile.OwnedLocally)
                            {
                                int p = Projectile.NewProjectile(Terraria.Entity.InheritSource(host), Projectile.Center, -Projectile.velocity, Type, Projectile.damage, 3, Main.myPlayer, 0, 2, host.whoAmI);
                                Main.projectile[p].scale = 1;
                                Main.projectile[p].alpha = 0;
                                Main.projectile[p].netUpdate = true;
                            }
                        }
                        else if (Projectile.ai[0] is 2)
                        {
                            if (Projectile.OwnedLocally)
                            {
                                int p = Projectile.NewProjectile(Terraria.Entity.InheritSource(host), Projectile.Center, Projectile.velocity.RotatedBy(MathHelper.ToRadians(45)), Type, Projectile.damage, 3, Main.myPlayer, 0, 2, host.whoAmI);
                                Main.projectile[p].scale = 1;
                                Main.projectile[p].alpha = 0;
                                Main.projectile[p].netUpdate = true;
                                p = Projectile.NewProjectile(Terraria.Entity.InheritSource(host), Projectile.Center, Projectile.velocity.RotatedBy(-MathHelper.ToRadians(45)), Type, Projectile.damage, 3, Main.myPlayer, 0, 2, host.whoAmI);
                                Main.projectile[p].scale = 1;
                                Main.projectile[p].alpha = 0;
                                Main.projectile[p].netUpdate = true;
                            }
                        }
                    }
                    break;
                case 2:
                    Projectile.hostile = true;
                    Projectile.friendly = true;
                    if (Projectile.frame > 1)
                    {
                        if (Projectile.ai[0]-- <= 0)
                        {
                            Projectile.ai[0] = 0;
                            Projectile.frame = 0;
                        }
                    }
                    else
                    {
                        if (++Projectile.frameCounter >= 15)
                        {
                            Projectile.frameCounter = 0;
                            if (++Projectile.frame >= 2)
                            {
                                Projectile.frame = 0;
                                if (!Main.dedServ)
                                    SoundEngine.PlaySound(CustomSounds.CreepySpiritVoice with { Volume = .5f, Pitch = -1f }, Projectile.position);
                            }
                        }
                        int chance = host.life < host.lifeMax / 4 ? 40 : 200;
                        if (host.life < host.lifeMax / 2 && Main.rand.NextBool(chance))
                        {
                            Projectile.ai[0] = Main.rand.Next(2, 21);
                            Projectile.frame = Main.rand.Next(2, 4);
                        }
                    }

                    if ((Projectile.Center.X > (1641 + SoullessArea.Offset.X) * 16 && Projectile.velocity.X > 0) || (Projectile.Center.X < (1449 + SoullessArea.Offset.X) * 16 && Projectile.velocity.X < 0))
                        Projectile.velocity.X *= -1;
                    if ((Projectile.Center.Y < (1052 + SoullessArea.Offset.Y) * 16 && Projectile.velocity.Y < 0) || (Projectile.Center.Y > (1199 + SoullessArea.Offset.Y) * 16 && Projectile.velocity.Y > 0))
                        Projectile.velocity.Y *= -1;
                    break;
            }
            if (host.ai[0] is 2 && host.localAI[1] is 6 or 8)
            {
                Projectile.alpha += 10;
                Projectile.alpha = (int)MathHelper.Min(Projectile.alpha, 220);
            }
            else
            {
                Projectile.alpha -= 5;
                Projectile.alpha = (int)MathHelper.Max(Projectile.alpha, 0);
            }
            if (Projectile.timeLeft < 60)
            {
                Projectile.hostile = false;
                Projectile.friendly = false;
                Projectile.alpha += 5;
                Projectile.Opacity = MathF.Max(0, Projectile.Opacity - 0.05f);
            }
        }
        public override bool? SafeCanHitNPC(NPC target) => Projectile.alpha < 100 ? null : false;
        public override bool CanHitPlayer(Player target) => Projectile.alpha < 100;
        public override Color? GetAlpha(Color lightColor) => BaseUtility.MultiLerpColor(Main.LocalPlayer.miscCounter % 100 / 100f, lightColor, Color.GhostWhite, lightColor);
        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D texture = TextureAssets.Projectile[Type].Value;
            Texture2D masks = Request<Texture2D>("Redemption/NPCs/Bosses/Warden/Warden_FacesFront").Value;
            int height = texture.Height / 4;
            int y = height * Projectile.frame;
            Vector2 position = Projectile.Center - Main.screenPosition;
            Rectangle rect = new(0, y, texture.Width, height);
            Vector2 origin = new(texture.Width / 2f, height / 2f);

            Main.spriteBatch.End();
            Main.spriteBatch.BeginAdditive();
            for (int k = 0; k < Projectile.oldPos.Length; k++)
            {
                Vector2 drawPos = Projectile.oldPos[k];
                Color color = Projectile.GetAlpha(Color.White) * ((Projectile.oldPos.Length - k) / (float)Projectile.oldPos.Length);
                Main.EntitySpriteDraw(texture, drawPos + Projectile.Size / 2f - Main.screenPosition, new Rectangle?(rect), color * Projectile.Opacity, Projectile.rotation, origin, Projectile.scale * 1.05f, SpriteEffects.None, 0f);
            }
            Main.EntitySpriteDraw(texture, position, new Rectangle?(rect), Projectile.GetAlpha(Color.White) * Projectile.Opacity, Projectile.rotation, origin, Projectile.scale * 1.075f, SpriteEffects.None, 0);
            Main.spriteBatch.End();
            Main.spriteBatch.BeginDefault();

            Main.EntitySpriteDraw(texture, position, new Rectangle?(rect), Projectile.GetAlpha(lightColor) * Projectile.Opacity, Projectile.rotation, origin, Projectile.scale, SpriteEffects.None, 0);
            if (Projectile.ai[1] < 2)
            {
                for (int i = 0; i < 5; i++)
                {
                    int height2 = masks.Height / 5;
                    Vector2 origin2 = new(masks.Width / 2, height2 / 2);
                    maskFrame[i] = i;
                    Main.EntitySpriteDraw(masks, maskPos[i] - Main.screenPosition, new Rectangle?(new Rectangle(0, height2 * maskFrame[i], masks.Width, height2)), Projectile.GetAlpha(lightColor) * ((255 - maskAlpha) / 255f), Projectile.rotation, origin2, 1, SpriteEffects.None, 0);
                }
            }
            return false;
        }
    }
    public class Warden_GiantMask_Mini : ModRedeProjectile
    {
        public override string Texture => "Redemption/NPCs/Bosses/Warden/Warden_FacesFront";
        public override void SetStaticDefaults()
        {
            Main.projFrames[Projectile.type] = 5;
            ProjectileID.Sets.TrailCacheLength[Projectile.type] = 5;
            ProjectileID.Sets.TrailingMode[Projectile.type] = 0;
            ElementID.ProjArcane[Type] = true;
        }
        public override void SetDefaults()
        {
            Projectile.width = 20;
            Projectile.height = 24;
            Projectile.friendly = true;
            Projectile.hostile = true;
            Projectile.tileCollide = false;
            Projectile.penetrate = -1;
            Projectile.ignoreWater = true;
            Projectile.timeLeft = 1800;
            Projectile.Redemption().friendlyHostile = true;
        }
        bool outOfTile;
        public override void AI()
        {
            NPC host = Main.npc[(int)Projectile.ai[2]];
            Projectile giantMask = Main.projectile[(int)Projectile.ai[1]];
            if (!host.active || (host.ModNPC is not Warden) || !giantMask.active || giantMask.type != ProjectileType<Warden_GiantMask>())
            {
                Projectile.Kill();
                return;
            }
            if (host.ai[0] is 2 && host.localAI[1] is 6 or 7)
            {
                Projectile.alpha += 10;
                Projectile.alpha = (int)MathHelper.Min(Projectile.alpha, 220);
            }
            else
            {
                Projectile.alpha -= 5;
                Projectile.alpha = (int)MathHelper.Max(Projectile.alpha, 0);
            }
            if (!outOfTile && !Collision.SolidCollision(Projectile.position, Projectile.width, Projectile.height))
            {
                Projectile.tileCollide = true;
                outOfTile = true;
            }
            if ((Projectile.Center.X > (1641 + SoullessArea.Offset.X) * 16 && Projectile.velocity.X > 0) || (Projectile.Center.X < (1449 + SoullessArea.Offset.X) * 16 && Projectile.velocity.X < 0))
                Projectile.velocity.X *= -1;
            if ((Projectile.Center.Y < (1052 + SoullessArea.Offset.Y) * 16 && Projectile.velocity.Y < 0) || (Projectile.Center.Y > (1199 + SoullessArea.Offset.Y) * 16 && Projectile.velocity.Y > 0))
                Projectile.velocity.Y *= -1;
            if (Projectile.timeLeft < 60)
            {
                Projectile.hostile = false;
                Projectile.friendly = false;
                Projectile.alpha += 5;
            }
        }
        public override bool? SafeCanHitNPC(NPC target) => Projectile.alpha < 100 ? null : false;
        public override bool CanHitPlayer(Player target) => Projectile.alpha < 100;
        public override bool OnTileCollide(Vector2 oldVelocity)
        {
            if (!Main.dedServ)
                SoundEngine.PlaySound(CustomSounds.CreepySpiritVoice with { Volume = .3f, Pitch = -.5f }, Projectile.position);
            for (int m = 0; m < 16; m++)
            {
                int dustID = Dust.NewDust(Projectile.Center - Vector2.One, 2, 2, DustID.AncientLight, 0f, 0f, 100, Color.White, 1);
                Main.dust[dustID].velocity = BaseUtility.RotateVector(default, new Vector2(3f, 0f), m / (float)16 * 6.28f);
                Main.dust[dustID].noLight = false;
                Main.dust[dustID].noGravity = true;
            }
            if (Projectile.velocity.X != oldVelocity.X)
                Projectile.velocity.X = -oldVelocity.X;
            if (Projectile.velocity.Y != oldVelocity.Y)
                Projectile.velocity.Y = -oldVelocity.Y;
            return false;
        }
        public override Color? GetAlpha(Color lightColor) => BaseUtility.MultiLerpColor(Main.LocalPlayer.miscCounter % 100 / 100f, lightColor, Color.GhostWhite, lightColor);
        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D texture = TextureAssets.Projectile[Type].Value;
            int height = texture.Height / 5;
            int y = height * Projectile.frame;
            Vector2 position = Projectile.Center - Main.screenPosition;
            Rectangle rect = new(0, y, texture.Width, height);
            Vector2 origin = new(texture.Width / 2f, height / 2f);

            Main.spriteBatch.End();
            Main.spriteBatch.BeginAdditive();
            for (int k = 0; k < Projectile.oldPos.Length; k++)
            {
                Vector2 drawPos = Projectile.oldPos[k];
                Color color = Projectile.GetAlpha(Color.White) * ((Projectile.oldPos.Length - k) / (float)Projectile.oldPos.Length);
                Main.EntitySpriteDraw(texture, drawPos + Projectile.Size / 2f - Main.screenPosition, new Rectangle?(rect), color * Projectile.Opacity, Projectile.rotation, origin, Projectile.scale, SpriteEffects.None, 0f);
            }
            Main.spriteBatch.End();
            Main.spriteBatch.BeginDefault();

            Main.EntitySpriteDraw(texture, position, new Rectangle?(rect), Projectile.GetAlpha(lightColor) * Projectile.Opacity, Projectile.rotation, origin, Projectile.scale, SpriteEffects.None, 0);
            return false;
        }
    }
}