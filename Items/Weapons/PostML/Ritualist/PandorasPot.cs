using Microsoft.Xna.Framework.Graphics;
using ParticleLibrary.Utilities;
using Redemption.Base;
using Redemption.DamageClasses;
using Redemption.Globals;
using Redemption.Globals.Players;
using Redemption.Globals.Projectiles;
using Redemption.Particles;
using Redemption.Projectiles.Ritualist;
using System;
using System.Collections.Generic;
using Terraria;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace Redemption.Items.Weapons.PostML.Ritualist
{
    public class PandorasPot : ModItem
    {
        public override void SetStaticDefaults()
        {
            Item.ResearchUnlockCount = 1;
        }
        public override void SetDefaults()
        {
            Item.width = 28;
            Item.height = 32;
            Item.rare = ItemRarityID.Red;
            Item.value = Item.sellPrice(0, 20);

            Item.useTime = 60;
            Item.useAnimation = 60;
            Item.useStyle = ItemUseStyleID.HoldUp;
            Item.UseSound = null;
            Item.autoReuse = true;

            Item.DamageType = GetInstance<RitualistClass>();
            Item.damage = 150;
            Item.knockBack = 5;
            Item.channel = true;
            Item.noMelee = true;
            Item.noUseGraphic = true;

            Item.shootSpeed = 10;
            Item.shoot = ProjectileType<PandorasPot_HoldOut>();
        }
        public override bool WeaponPrefix() => true;
        public override bool CanUseItem(Player player) => player.GetModPlayer<RitualistPlayer>().UsableSpiritGauge() >= 1;
        public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            Projectile.NewProjectile(source, position, velocity, type, damage, knockback, player.whoAmI, 0, 0, player.GetModPlayer<RitualistPlayer>().SpiritLevel);
            player.GetModPlayer<RitualistPlayer>().ModifySpiritGauge(-7);
            return false;
        }
        public override void ModifyTooltips(List<TooltipLine> tooltips)
        {
            int tooltipLocation = tooltips.FindIndex(TooltipLine => TooltipLine.Name.Equals("Tooltip2"));
            if (tooltipLocation != -1)
            {
                bool shift = Main.keyState.PressingShift();
                if (!shift)
                {
                    TooltipLine line = new(Mod, "HoldShift", Language.GetTextValue("Mods.Redemption.SpecialTooltips.SpiritLevelViewer"))
                    {
                        OverrideColor = new Color(150, 170, 200),
                    };
                    tooltips.Insert(tooltipLocation + 1, line);
                }
                for (int i = 5; i >= 1; i--)
                {
                    if (shift)
                        tooltips.Insert(tooltipLocation + 1, new(Mod, "SpiritLevelLine", RitualistPlayer.SpiritLevelString(i + 2, "PandorasPot")));
                }
            }
        }
    }
    public class PandorasPot_HoldOut : ModProjectile
    {
        private Player Owner => Main.player[Projectile.owner];
        private ref float Timer => ref Projectile.ai[0];
        private ref float SLWhenUsed => ref Projectile.ai[2];
        public override string Texture => "Redemption/Items/Weapons/PostML/Ritualist/PandorasPot";
        public override bool ShouldUpdatePosition() => false;
        public override void SetStaticDefaults()
        {
            ElementID.ProjCelestial[Type] = true;
        }
        public override void SetDefaults()
        {
            Projectile.DamageType = GetInstance<RitualistClass>();
            Projectile.width = 28;
            Projectile.height = 32;
            Projectile.penetrate = -1;
            Projectile.hostile = false;
            Projectile.friendly = false;
            Projectile.tileCollide = false;
        }
        private int maxTime;
        public override void OnSpawn(IEntitySource source)
        {
            maxTime = (int)(Owner.HeldItem.useTime / Owner.GetWeaponAttackSpeed(Owner.HeldItem));
            Projectile.timeLeft = maxTime * (int)(SLWhenUsed - 1);
        }
        public override void AI()
        {
            if (Owner.noItems || Owner.CCed || Owner.dead || !Owner.active)
                Projectile.Kill();

            Owner.heldProj = Projectile.whoAmI;
            Owner.itemTime = 2;
            Owner.itemAnimation = 2;
            Owner.ChangeDir(Projectile.direction);
            Owner.itemRotation = (Projectile.velocity * Projectile.direction).ToRotation();

            Vector2 playerCenter = Owner.RotatedRelativePoint(Owner.MountedCenter);
            if (Projectile.OwnedLocally)
            {
                Vector2 aim = playerCenter.DirectionTo(Main.MouseWorld);
                Projectile.velocity = new(aim.X, 0);
            }
            Projectile.Center = playerCenter + new Vector2(15 * Owner.direction, -16);
            Projectile.spriteDirection = Projectile.direction;

            int dust = Dust.NewDust(Projectile.Center + new Vector2(-3, -28), 4, 16, DustID.Phantasmal, 0, -2 - 2 * MathF.Floor(Timer / maxTime));
            Main.dust[dust].noGravity = true;
            Main.dust[dust].scale = 0.5f + 0.2f * MathF.Floor(Timer / maxTime);
            Main.dust[dust].position += Projectile.velocity;

            if (Projectile.timeLeft / (float)maxTime == MathF.Floor(Projectile.timeLeft / (float)maxTime))
            {
                DrawParticle();
                DrawParticle();
                DrawParticle();
                DrawParticle();
                DrawParticle();
            }
            if (Projectile.timeLeft <= maxTime)
                Release();

            Timer++;
        }
        private void DrawParticle()
        {
            Vector2 dir = Vector2.UnitX.RotatedBy(Main.rand.NextFloat(1, 3.14f - 1f));
            Vector2 spawnPos = Projectile.Center - dir * Main.rand.Next(50, 150);
            Vector2 endPos = Projectile.Center - dir * 40;
            RedeParticleManager.CreateChargeParticle(spawnPos, endPos, 10, Color.LightSkyBlue, 10, Projectile, 10);
        }
        private bool released;
        private void Release()
        {
            if (released)
                return;

            if (SLWhenUsed <= 2)
            {
                float rotation = Main.rand.NextFloatDirection();
                for (int i = 0; i < 6; i++)
                {
                    Vector2 dir = Vector2.UnitX.RotatedBy(i / 6f * MathHelper.TwoPi + rotation);
                    Projectile.NewProjectile(Projectile.GetSource_FromAI(), Projectile.Center, dir * 15, ProjectileType<PhantasmalEye_Sphere>(), Projectile.damage, Projectile.knockBack, Projectile.owner, 0, 0, SLWhenUsed);
                }
            }
            if (SLWhenUsed == 3)
            {
                float rotation = Main.rand.NextFloatDirection();
                for (int i = 0; i < 6; i++)
                {
                    Vector2 dir = Vector2.UnitX.RotatedBy(i / 6f * MathHelper.TwoPi + rotation);
                    Vector2 pos = Projectile.Center;
                    Projectile.NewProjectile(Projectile.GetSource_FromAI(), pos, dir * 15, ProjectileType<PhantasmalEye_Sphere>(), Projectile.damage, Projectile.knockBack, Projectile.owner, 0, 0, SLWhenUsed);
                    Projectile.NewProjectile(Projectile.GetSource_FromAI(), pos, dir * 15, ProjectileType<PhantasmalEye_Sphere>(), Projectile.damage, Projectile.knockBack, Projectile.owner, 0, 1, SLWhenUsed);
                }
            }
            if (SLWhenUsed == 4)
            {
                Projectile.NewProjectile(Projectile.GetSource_FromAI(), Projectile.Center, Vector2.UnitY * -10, ProjectileType<PhantasmalEye_Minion>(), Projectile.damage, Projectile.knockBack, Projectile.owner, 0, 0, SLWhenUsed);
            }
            if (SLWhenUsed == 5)
            {
                Projectile.NewProjectile(Projectile.GetSource_FromAI(), Projectile.Center, Vector2.UnitY.RotatedBy(1) * -10, ProjectileType<PhantasmalEye_Minion>(), Projectile.damage, Projectile.knockBack, Projectile.owner, 0, 0, SLWhenUsed);
                Projectile.NewProjectile(Projectile.GetSource_FromAI(), Projectile.Center, Vector2.UnitY.RotatedBy(-1) * -10, ProjectileType<PhantasmalEye_Minion>(), Projectile.damage, Projectile.knockBack, Projectile.owner, 0, 0, SLWhenUsed);
            }
            if (SLWhenUsed >= 6)
            {
                Projectile.NewProjectile(Projectile.GetSource_FromAI(), Projectile.Center, Vector2.UnitY.RotatedBy(1) * -10, ProjectileType<PhantasmalEye_Minion>(), Projectile.damage, Projectile.knockBack, Projectile.owner, 0, 0, SLWhenUsed);
                Projectile.NewProjectile(Projectile.GetSource_FromAI(), Projectile.Center, Vector2.UnitY.RotatedBy(-1) * -10, ProjectileType<PhantasmalEye_Minion>(), Projectile.damage, Projectile.knockBack, Projectile.owner, 0, 0, SLWhenUsed);
                Projectile.NewProjectile(Projectile.GetSource_FromAI(), Projectile.Center, Vector2.UnitY * 10, ProjectileType<PhantasmalEye_Minion>(), Projectile.damage, Projectile.knockBack, Projectile.owner, 0, 0, SLWhenUsed);
            }
            released = true;
            Projectile.timeLeft = maxTime;
        }
        public override void OnKill(int timeLeft)
        {
            if (!released)
                Owner.GetModPlayer<RitualistPlayer>().ModifySpiritGauge(SLWhenUsed);
        }
        public float drawTimer;
        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D texture = TextureAssets.Projectile[Projectile.type].Value;
            SpriteEffects spriteEffects = Projectile.spriteDirection == 1 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;
            Rectangle rect = texture.Frame();
            Vector2 drawOrigin = rect.Size() * 0.5f;
            Main.EntitySpriteDraw(texture, Projectile.Center - Main.screenPosition, rect, Projectile.GetAlpha(lightColor), Projectile.rotation, drawOrigin, Projectile.scale, spriteEffects, 0);
            DrawLight();
            return false;
        }
        public void DrawLight()
        {
            Texture2D glow = Request<Texture2D>("Redemption/Textures/BigFlare").Value;
            Rectangle rect2 = glow.Frame();
            Vector2 origin2 = rect2.Size() * 0.5f;

            float opacity = Utils.GetLerpValue(0, maxTime * 4f, Timer, true);
            float scale = 0.1f;
            Color c = BaseUtility.MultiLerpColor(Main.rand.NextFloat(), new Color(40, 255, 40), new Color(40, 255, 200));
            Color edge = c;
            Color core = Color.White;
            Vector2 position = Projectile.Center - Main.screenPosition;

            Main.spriteBatch.End();
            Main.spriteBatch.BeginAdditive();
            Main.spriteBatch.Draw(glow, position, new Rectangle?(rect2), edge * opacity, 0, origin2, 2 * scale, 0, 0);
            Main.spriteBatch.Draw(glow, position, new Rectangle?(rect2), core * opacity, 0, origin2, 2 * scale, 0, 0);
            Main.spriteBatch.End();
            Main.spriteBatch.BeginDefault(true);
        }
    }
}
