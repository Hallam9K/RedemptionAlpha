using Microsoft.Xna.Framework.Graphics;
using Redemption.Base;
using Redemption.Buffs.Debuffs;
using Redemption.Globals;
using Redemption.Globals.Projectiles;
using System;
using Terraria;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.Projectiles.Magic
{
    public class ShadeTreble_Proj : ModProjectile
    {
        public override void SetStaticDefaults()
        {
            // DisplayName.SetDefault("Song of the Abyss");
            ElementID.ProjShadow[Type] = true;
            ElementID.ProjArcane[Type] = true;
        }
        public override void SetDefaults()
        {
            Projectile.width = 18;
            Projectile.height = 50;
            Projectile.DamageType = DamageClass.Magic;
            Projectile.hostile = false;
            Projectile.friendly = true;
            Projectile.tileCollide = false;
            Projectile.alpha = 20;
            Projectile.penetrate = 1;
            Projectile.timeLeft = 300;
        }
        public override void AI()
        {
            Player player = Main.player[Projectile.owner];
            Projectile.velocity *= 0.96f;
            Projectile.rotation = Projectile.velocity.X * 0.05f;
            if (Projectile.localAI[0] == 0)
            {
                if (Projectile.OwnedLocally)
                {
                    switch (Main.rand.Next(3))
                    {
                        case 0:
                            int degrees = 0;
                            for (int i = 0; i < 2; i++)
                            {
                                degrees += 180;
                                Projectile.NewProjectile(Terraria.Entity.InheritSource(player), Projectile.Center, Vector2.Zero, ProjectileType<SongDust>(), Projectile.damage / 3, 0, Projectile.owner, Projectile.whoAmI, degrees);
                            }
                            break;
                        case 1:
                            int degrees2 = 0;
                            for (int i = 0; i < 4; i++)
                            {
                                degrees2 += 90;
                                Projectile.NewProjectile(Terraria.Entity.InheritSource(player), Projectile.Center, Vector2.Zero, ProjectileType<SongDust>(), Projectile.damage / 3, 0, Projectile.owner, Projectile.whoAmI, degrees2);
                            }
                            break;
                        case 2:
                            int degrees3 = 0;
                            for (int i = 0; i < 6; i++)
                            {
                                degrees3 += 60;
                                Projectile.NewProjectile(Terraria.Entity.InheritSource(player), Projectile.Center, Vector2.Zero, ProjectileType<SongDust>(), Projectile.damage / 3, 0, Projectile.owner, Projectile.whoAmI, degrees3);
                            }
                            break;
                    }
                }
                Projectile.localAI[0] = 1;
            }
        }
        public override Color? GetAlpha(Color lightColor)
        {
            return BaseUtility.MultiLerpColor(Main.LocalPlayer.miscCounter % 100 / 100f, Color.GhostWhite, Color.Black, Color.GhostWhite, Color.DarkSlateBlue, Color.GhostWhite, Color.Indigo, Color.GhostWhite);
        }
        public override void OnKill(int timeLeft)
        {
            for (int i = 0; i < 5; i++)
            {
                int dustIndex = Dust.NewDust(Projectile.position, Projectile.width, Projectile.height, DustID.AncientLight, Scale: 2f);
                Main.dust[dustIndex].noGravity = true;
            }
        }
        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            if (Projectile.OwnedLocally)
            {
                switch (Projectile.ai[0])
                {
                    case 0:
                        for (int i = 0; i < 4; i++)
                            Projectile.NewProjectile(Projectile.GetSource_FromAI(), Projectile.Center, RedeHelper.PolarVector(14, MathHelper.PiOver2 * i), ProjectileType<ShadeNote_Proj>(), Projectile.damage / 2, 0, Projectile.owner, target.whoAmI);
                        break;
                    case 1:
                        for (int i = 0; i < 4; i++)
                            Projectile.NewProjectile(Projectile.GetSource_FromAI(), Projectile.Center, RedeHelper.PolarVector(14, (MathHelper.PiOver2 * i) + MathHelper.PiOver4), ProjectileType<ShadeNote_Proj>(), Projectile.damage / 2, 0, Projectile.owner, target.whoAmI, 1);
                        break;
                }
            }
            target.AddBuff(BuffType<BlackenedHeartDebuff>(), 120);
        }
    }
    public class SongDust : ModProjectile
    {
        public override string Texture => Redemption.EMPTY_TEXTURE;
        public override void SetStaticDefaults()
        {
            // DisplayName.SetDefault("Song of the Abyss");
        }
        public override void SetDefaults()
        {
            Projectile.width = 4;
            Projectile.height = 4;
            Projectile.tileCollide = false;
            Projectile.friendly = true;
            Projectile.hostile = false;
            Projectile.alpha = 255;
            Projectile.penetrate = 1;
        }
        readonly double dist = 30;
        public override void AI()
        {
            Projectile host = Main.projectile[(int)Projectile.ai[0]];
            if (!host.active || host.type != ProjectileType<ShadeTreble_Proj>())
                Projectile.localAI[0] = 1;

            Dust dust = Dust.NewDustDirect(Projectile.position, 2, 2, DustID.AncientLight, 0, 0, 100);
            dust.velocity *= 0f;
            dust.noGravity = true;

            if (Projectile.localAI[0] == 0)
            {
                double deg = Projectile.ai[1];
                double rad = deg * (Math.PI / 180);
                Projectile.position.X = host.Center.X - (int)(Math.Cos(rad) * dist) - Projectile.width / 2;
                Projectile.position.Y = host.Center.Y - (int)(Math.Sin(rad) * dist) - Projectile.height / 2;
                Projectile.ai[1] += 4f;
            }
            else
            {
                NPC target = null;
                if (RedeHelper.ClosestNPC(ref target, 300, Projectile.Center))
                    Projectile.Move(target.Center, 10, 5);
                else
                    Projectile.Kill();
            }
        }
    }
    public class ShadeNote_Proj : ModProjectile
    {
        public override void SetStaticDefaults()
        {
            // DisplayName.SetDefault("Song of the Abyss");
            ProjectileID.Sets.CultistIsResistantTo[Projectile.type] = true;
            ElementID.ProjShadow[Type] = true;
            ElementID.ProjArcane[Type] = true;
        }
        public override void SetDefaults()
        {
            Projectile.width = 18;
            Projectile.height = 24;
            Projectile.friendly = false;
            Projectile.hostile = false;
            Projectile.tileCollide = false;
            Projectile.penetrate = 1;
            Projectile.DamageType = DamageClass.Magic;
            Projectile.timeLeft = 180;
        }
        public override void AI()
        {
            NPC target = Main.npc[(int)Projectile.ai[0]];
            if (!RedeHelper.AttachToNPC(target))
                Projectile.Kill();

            Projectile.rotation = Projectile.velocity.X * 0.05f;
            if (Projectile.timeLeft > 150)
                Projectile.velocity *= 0.94f;
            else
            {
                Projectile.friendly = true;
                Projectile.Move(target.Center, Projectile.timeLeft > 50 ? 30 : 50, 20);
            }
        }
        public override Color? GetAlpha(Color lightColor)
        {
            if (Projectile.ai[1] == 1)
                return BaseUtility.MultiLerpColor(Main.LocalPlayer.miscCounter % 100 / 100f, Color.Indigo, Color.GhostWhite, Color.Indigo);

            return BaseUtility.MultiLerpColor(Main.LocalPlayer.miscCounter % 100 / 100f, Color.GhostWhite, Color.DarkSlateBlue, Color.GhostWhite);
        }
        public override void OnKill(int timeLeft)
        {
            for (int i = 0; i < 5; i++)
            {
                int dustIndex = Dust.NewDust(Projectile.position, Projectile.width, Projectile.height, DustID.AncientLight, Scale: 2f);
                Main.dust[dustIndex].noGravity = true;
            }
        }
        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D texture = TextureAssets.Projectile[Projectile.type].Value;
            if (Projectile.ai[1] == 1)
                texture = Request<Texture2D>(Texture + "2").Value;

            Vector2 drawOrigin = new(texture.Width / 2, texture.Height / 2);
            var effects = Projectile.spriteDirection == -1 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;

            Main.EntitySpriteDraw(texture, Projectile.Center - Main.screenPosition, null, Projectile.GetAlpha(lightColor), Projectile.rotation, drawOrigin, Projectile.scale, effects, 0);
            return false;
        }
        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            target.AddBuff(BuffType<BlackenedHeartDebuff>(), 120);
        }
    }
}
