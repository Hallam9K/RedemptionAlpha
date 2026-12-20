using Microsoft.Xna.Framework.Graphics;
using Redemption.Globals;
using Redemption.Globals.Players;
using Redemption.Projectiles.Ritualist;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.Items.Accessories.PreHM
{
    public class Kapala : ModItem
    {
        public override void SetStaticDefaults()
        {
            Item.ResearchUnlockCount = 1;
        }
        public override void SetDefaults()
        {
            Item.width = 50;
            Item.height = 40;
            Item.value = Item.sellPrice(0, 1, 50, 0);
            Item.rare = ItemRarityID.Green;
            Item.accessory = true;
        }
        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            player.GetModPlayer<Kapala_Player>().kapala = true;
        }
    }
    public class Kapala_Skull : ModProjectile
    {
        public override void SetDefaults()
        {
            Projectile.width = 26;
            Projectile.height = 26;
            Projectile.aiStyle = -1;
            Projectile.penetrate = -1;
            Projectile.friendly = false;
            Projectile.hostile = false;
            Projectile.tileCollide = false;
            Projectile.ignoreWater = true;
            Projectile.timeLeft = 2;
            Projectile.scale = 1;
        }
        public int maxAbsorb;
        public int absorb;
        public int level;
        public float boiling;
        public override void AI()
        {
            Lighting.AddLight(Projectile.Center, Projectile.Opacity * .1f, Projectile.Opacity * .1f, Projectile.Opacity * .1f);
            Player Player = Main.player[Projectile.owner];

            Vector2 playerCenter = Player.RotatedRelativePoint(Player.MountedCenter);
            playerCenter = new((int)playerCenter.X, (int)playerCenter.Y);
            Projectile.Center = playerCenter + Vector2.UnitY * -40;
            Projectile.timeLeft = 2;

            if (!Player.active || Player.dead || !Player.GetModPlayer<Kapala_Player>().kapala)
                Projectile.Kill();

            for (int i = 0; i < Main.maxProjectiles; i++)
            {
                Projectile blood = Main.projectile[i];
                if (!blood.active || blood.type != ProjectileType<KapalaBlood>())
                    continue;

                blood.Move(Projectile.Center, 40, 10);
                if (Projectile.getRect().Intersects(blood.getRect()))
                {
                    absorb++;
                    blood.Kill();
                }
            }

            level = Player.GetModPlayer<RitualistPlayer>().SpiritLevel;
            switch (level)
            {
                case 0:
                    maxAbsorb = 6;
                    break;
                case 1:
                    maxAbsorb = 18;
                    break;
                case 2:
                    maxAbsorb = 36;
                    break;
                case 3:
                    maxAbsorb = 60;
                    break;
                case 4:
                    maxAbsorb = 90;
                    break;
                case 5:
                    maxAbsorb = 126;
                    break;
                case 6:
                    maxAbsorb = 168;
                    break;
                case 7:
                    maxAbsorb = 216;
                    break;
            }

            if (absorb >= maxAbsorb)
            {
                RedeDraw.SpawnRing(Projectile.Center, Color.DarkRed, 0.2f, glowScale: 2);
                for (int i = 0; i < 20; i++)
                {
                    int dustIndex4 = Dust.NewDust(new Vector2(Projectile.position.X, Projectile.position.Y), Projectile.width, Projectile.height, DustID.Blood, Scale: 3f);
                    Main.dust[dustIndex4].velocity *= 5f;
                }
                Player.GetModPlayer<RitualistPlayer>().ModifySpiritGauge(1);
                Player.GetModPlayer<RitualistPlayer>().SpiritGaugeCD += .5f;
                absorb = 0;
            }

            boiling = (float)absorb / (float)maxAbsorb;
            if (boiling >= 0.3f)
            {
                int dust = Dust.NewDust(Projectile.Top + new Vector2(-16, -4), Projectile.width, 2, DustID.Blood, 0, -2);
                Main.dust[dust].scale = 1f;
                Main.dust[dust].noGravity = true;
                Projectile.position += new Vector2(Main.rand.NextFloat(-1, 1));
            }
            if (boiling > 0.6f)
            {
                int dust = Dust.NewDust(Projectile.Top + new Vector2(-16, -4), Projectile.width, 2, DustID.Blood, 0, -2);
                Main.dust[dust].scale = 2f;
                Main.dust[dust].noGravity = true;
                Projectile.position += new Vector2(Main.rand.NextFloat(-1, 1));
            }
            if (boiling > 0.9f)
            {
                int dust = Dust.NewDust(Projectile.Top + new Vector2(-16, -4), Projectile.width, 2, DustID.Blood, 0, -2);
                Main.dust[dust].scale = 3f;
                Main.dust[dust].noGravity = true;
                Projectile.position += new Vector2(Main.rand.NextFloat(-1, 1));
            }
        }
        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D texture = TextureAssets.Projectile[Projectile.type].Value;
            Vector2 drawOrigin = new(texture.Width / 2, Projectile.height / 2);

            for (int k = 0; k < Projectile.oldPos.Length; k++)
            {
                Vector2 drawPos = Projectile.oldPos[k] - Main.screenPosition + drawOrigin + new Vector2(0f, Projectile.gfxOffY);
                Color color = lightColor * ((Projectile.oldPos.Length - k) / (float)Projectile.oldPos.Length);
                Main.EntitySpriteDraw(texture, drawPos, null, color * Projectile.Opacity, Projectile.rotation, drawOrigin, Projectile.scale, 0, 0);
            }

            Main.EntitySpriteDraw(texture, Projectile.Center - Main.screenPosition, null, lightColor * Projectile.Opacity, Projectile.rotation, drawOrigin, Projectile.scale, 0, 0);
            return false;
        }
    }
    public class Kapala_Player : ModPlayer
    {
        public bool kapala;
        public float accumulatedDamage;
        public override void ResetEffects()
        {
            kapala = false;
        }
        public override void PostUpdate()
        {
            if (kapala && Player.ownedProjectileCounts[ProjectileType<Kapala_Skull>()] == 0)
                Projectile.NewProjectile(Player.GetSource_FromAI(), Player.Top + Vector2.UnitY * -20, Vector2.Zero, ProjectileType<Kapala_Skull>(), 0, 0, Player.whoAmI);
        }
        public override void OnHitNPCWithItem(Item item, NPC target, NPC.HitInfo hit, int damageDone)
        {
            if (kapala)
            {
                if (target.life <= 0 && target.lifeMax > 5)
                {
                    SoundEngine.PlaySound(SoundID.NPCDeath19);
                    if (Main.netMode != NetmodeID.Server)
                        Projectile.NewProjectile(target.GetSource_FromAI(), target.Center, RedeHelper.SpreadUp(14), ProjectileType<KapalaBlood>(), 0, 0, Main.myPlayer);
                }
                if (target.boss)
                {
                    accumulatedDamage += damageDone;
                    if (accumulatedDamage >= target.lifeMax / 100)
                    {
                        accumulatedDamage = 0;
                        if (Main.netMode != NetmodeID.Server)
                            Projectile.NewProjectile(target.GetSource_FromAI(), target.Center, RedeHelper.SpreadUp(14), ProjectileType<KapalaBlood>(), 0, 0, Main.myPlayer);
                    }
                    if (!target.active)
                        accumulatedDamage = 0;
                }
            }
        }
        public override void OnHitNPCWithProj(Projectile proj, NPC target, NPC.HitInfo hit, int damageDone)
        {
            if (kapala)
            {
                if (target.life <= 0 && target.lifeMax > 5)
                {
                    SoundEngine.PlaySound(SoundID.NPCDeath19);
                    if (Main.netMode != NetmodeID.Server)
                        Projectile.NewProjectile(target.GetSource_FromAI(), target.Center, RedeHelper.SpreadUp(14), ProjectileType<KapalaBlood>(), 0, 0, Main.myPlayer);
                }
                if (target.boss)
                {
                    accumulatedDamage += damageDone;
                    if (accumulatedDamage >= target.lifeMax / 100)
                    {
                        accumulatedDamage = 0;
                        if (Main.netMode != NetmodeID.Server)
                            Projectile.NewProjectile(target.GetSource_FromAI(), target.Center, RedeHelper.SpreadUp(14), ProjectileType<KapalaBlood>(), 0, 0, Main.myPlayer);
                    }
                    if (!target.active)
                        accumulatedDamage = 0;
                }
            }
        }
    }
}
