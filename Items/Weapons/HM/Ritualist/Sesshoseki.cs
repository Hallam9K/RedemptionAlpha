using Microsoft.Xna.Framework.Graphics;
using ParticleLibrary.Core;
using Redemption.Base;
using Redemption.Buffs.Debuffs;
using Redemption.Buffs.NPCBuffs;
using Redemption.DamageClasses;
using Redemption.Globals;
using Redemption.Globals.Items;
using Redemption.Globals.Players;
using Redemption.Globals.Projectiles;
using Redemption.Particles;
using Redemption.Projectiles.Ritualist;
using System;
using System.Collections.Generic;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace Redemption.Items.Weapons.HM.Ritualist
{
    //base: gleam fire on cursor, detonate power based on hit num
    //3: detonation creates flame proj based on hit num
    //4: detonation creates flame wall
    //5: detonation size x1.5
    //6: detonation as a default attack
    public class Sesshoseki : ModItem
    {
        public override void SetStaticDefaults()
        {
            Item.ResearchUnlockCount = 1;
        }
        public override void SetDefaults()
        {
            Item.width = 28;
            Item.height = 28;
            Item.value = Item.sellPrice(0, 20);
            Item.rare = ItemRarityID.Yellow;

            Item.useStyle = ItemUseStyleID.Thrust;
            Item.useTime = 20;
            Item.useAnimation = 20;
            Item.UseSound = null;
            Item.autoReuse = true;

            Item.DamageType = GetInstance<RitualistClass>();
            Item.damage = 99;
            Item.knockBack = 5;
            Item.noMelee = true;
            Item.channel = true;
            Item.noUseGraphic = true;

            Item.shootSpeed = 0;
            Item.shoot = ProjectileType<Sesshoseki_HoldOut>();
            Item.GetGlobalItem<RedeExtraTooltip>().BuffEffect.Add(BuffType<FoxFireDebuff>());
        }
        public override bool WeaponPrefix() => true;
        public override void ModifyTooltips(List<TooltipLine> tooltips)
        {
            int tooltipLocation = tooltips.FindIndex(TooltipLine => TooltipLine.Name.Equals("Tooltip1"));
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
                for (int i = 4; i >= 1; i--)
                {
                    if (shift || RitualistPlayer.SpiritLevelCheck(i + 2))
                        tooltips.Insert(tooltipLocation + 1, new(Mod, "SpiritLevelLine", RitualistPlayer.SpiritLevelString(i + 2, "Sesshoseki")) { OverrideColor = RitualistPlayer.SpiritLineColor(i + 2) });
                }
            }
        }
    }
    public class Sesshoseki_HoldOut : ModProjectile
    {
        public Player Owner => Main.player[Projectile.owner];
        public ref float Timer => ref Projectile.ai[0];
        public ref float ChargeCount => ref Projectile.ai[1];
        public ref float BurstTimer => ref Projectile.ai[2];
        public override string Texture => "Redemption/Items/Weapons/HM/Ritualist/Sesshoseki";
        public override void SetStaticDefaults()
        {
            ElementID.ProjArcane[Type] = true;
            ElementID.ProjFire[Type] = true;
            ElementID.ProjShadow[Type] = true;
        }
        public override void SetDefaults()
        {
            Projectile.DamageType = GetInstance<RitualistClass>();
            Projectile.width = 28;
            Projectile.height = 28;
            Projectile.penetrate = -1;
            Projectile.hostile = false;
            Projectile.friendly = false;
            Projectile.tileCollide = false;
            Projectile.timeLeft = 60;
        }
        public int maxTime;
        public override void OnSpawn(IEntitySource source)
        {
            maxTime = (int)(Owner.HeldItem.useTime / Owner.GetWeaponAttackSpeed(Owner.HeldItem));
        }
        public override void AI()
        {
            if (Owner.noItems || Owner.CCed || Owner.dead || !Owner.active)
                Projectile.Kill();

            if (!Owner.channel || ChargeCount >= 9 || BurstTimer > 0 || Owner.GetModPlayer<RitualistPlayer>().SpiritLevel >= 5)
            {
                if (ChargeCount == 0 && Owner.GetModPlayer<RitualistPlayer>().SpiritLevel < 5)
                {
                    Projectile.Kill();
                    return;
                }
                Burst();
            }
            if (!Owner.active || Owner.dead)
                Projectile.Kill();

            Projectile.timeLeft = 2;
            Projectile.direction = Main.MouseWorld.X > Owner.MountedCenter.X ? 1 : -1;
            Projectile.spriteDirection = Projectile.direction;
            Owner.ChangeDir(Projectile.direction);
            Owner.heldProj = Projectile.whoAmI;
            Owner.itemTime = maxTime;
            Owner.itemAnimation = maxTime;
            Owner.itemRotation = 0;

            if (Projectile.OwnedLocally && BurstTimer == 0)
            {
                Projectile.Center = Main.MouseWorld;
                if (Timer++ > maxTime / 2)
                {
                    Timer = 0;
                    Owner.GetModPlayer<RitualistPlayer>().ModifySpiritGauge(-0.01f);
                    SoundEngine.PlaySound(SoundID.Item20, Projectile.position);
                    Projectile.NewProjectile(Projectile.GetSource_FromAI(), Projectile.Center, Vector2.Zero, ProjectileType<Sesshoseki_Proj>(), Projectile.damage, Projectile.knockBack, Projectile.owner, Projectile.whoAmI, maxTime, Owner.GetModPlayer<RitualistPlayer>().SpiritLevel);
                }
            }
        }
        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D texture = TextureAssets.Projectile[Projectile.type].Value;
            Rectangle rect = new(0, 0, texture.Width, texture.Height);
            Vector2 drawOrigin = rect.Size() / 2;
            SpriteEffects spriteEffects = Projectile.spriteDirection == 1 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;
            Main.EntitySpriteDraw(texture, Owner.RotatedRelativePoint(Owner.MountedCenter) + new Vector2(10 * Owner.direction, 0) - Main.screenPosition, null, Projectile.GetAlpha(Color.White), 0.4f * Projectile.spriteDirection, drawOrigin, Projectile.scale, spriteEffects, 0);
            return false;
        }
        public void DrawCircle()
        {
            Texture2D shockwave = Request<Texture2D>("Redemption/Textures/Shockwave").Value;
            Rectangle rect = shockwave.Frame();
            Vector2 origin = rect.Size() * 0.5f;

            float fluc = Main.LocalPlayer.miscCounter % 100 / 100f;
            float opacity = 0.1f + 0.1f * fluc;
            float shockwaveScale = 0.5f;
            Color c = BaseUtility.MultiLerpColor(Main.rand.NextFloat(), new Color(40, 40, 255), new Color(40, 255, 200));
            Color edge = c * opacity;
            Color core = Color.White * opacity;
            Vector2 position = Projectile.Center - Main.screenPosition;

            Main.spriteBatch.End();
            Main.spriteBatch.BeginAdditive();
            for (int i = 0; i < 1; i++)
            {
                Main.spriteBatch.Draw(shockwave, position, new Rectangle?(rect), edge, 0, origin, shockwaveScale, 0, 0);
                Main.spriteBatch.Draw(shockwave, position, new Rectangle?(rect), core, 0, origin, shockwaveScale, 0, 0);
            }
            Main.spriteBatch.End();
            Main.spriteBatch.BeginDefault();
        }
        public Vector2 detonatePos;
        private void Burst()
        {
            if (BurstTimer == 0)
            {
                Projectile.Center = Main.MouseWorld;
                if (Owner.GetModPlayer<RitualistPlayer>().SpiritLevel >= 5)
                {
                    Owner.GetModPlayer<RitualistPlayer>().ModifySpiritGauge(-0.112f);
                    ChargeCount = 9;
                    for (int i = 0; i < 9; i++)
                        Projectile.NewProjectile(Projectile.GetSource_FromAI(), Projectile.Center, Vector2.Zero, ProjectileType<Sesshoseki_Flame>(), Projectile.damage / 3, Projectile.knockBack, Projectile.owner, Projectile.whoAmI, i, maxTime);
                }
            }
            if (BurstTimer < maxTime * 2)
            {
                Color c = BaseUtility.MultiLerpColor(Main.rand.NextFloat(), new Color(40, 40, 255), new Color(40, 255, 200));
                for (int i = 0; i < 10; i++)
                {
                    float angle = Main.rand.NextFloat(6.28f);
                    Vector2 circle = new Vector2(MathF.Cos(angle), MathF.Sin(angle));
                    Vector2 pos = Projectile.Center + circle * 50;
                    Vector2 vel = circle * 8;
                    RedeParticleManager.CreateAdditiveGlowParticle(pos, vel, new Vector2(1, 0.25f), c, 12, .84f);
                }
                ParticleSystem.NewParticle(Projectile.Center, Vector2.One.RotateRandom(6.28f), new FlameParticle(20, 0.5f, 0.91f, 1, 1), c * 0.1f, 0.2f);
                RedeParticleManager.CreateAdditiveGlowParticle(Projectile.Center, Vector2.Zero, new Vector2(3.5f, 3.5f), c, 20);
            }
            if (BurstTimer == maxTime * 2)
            {
                Projectile.NewProjectile(Projectile.GetSource_FromAI(), Projectile.Center, Vector2.Zero, ProjectileType<Sesshoseki_Explosion>(), Projectile.damage, Projectile.knockBack, Projectile.owner, ChargeCount, 0, Owner.GetModPlayer<RitualistPlayer>().SpiritLevel);
                if (Owner.GetModPlayer<RitualistPlayer>().SpiritLevel >= 3)
                {
                    Projectile.NewProjectile(Projectile.GetSource_FromAI(), Projectile.Center + Vector2.UnitY * -40, Vector2.Zero, ProjectileType<Sesshoseki_FireWall>(), Projectile.damage, Projectile.knockBack, Projectile.owner, ChargeCount, 0, Owner.GetModPlayer<RitualistPlayer>().SpiritLevel);
                }
            }
            if (BurstTimer == maxTime * 2 + 1)
                Projectile.Kill();

            BurstTimer++;
        }
    }
}