using Microsoft.Xna.Framework.Graphics;
using ParticleLibrary.Utilities;
using Redemption.BaseExtension;
using Redemption.Buffs.Debuffs;
using Redemption.DamageClasses;
using Redemption.Dusts;
using Redemption.Globals;
using Redemption.Globals.Items;
using Redemption.Globals.Players;
using Redemption.Items.Materials.PostML;
using Redemption.Particles;
using Redemption.Projectiles.Ritualist;
using Redemption.Rarities;
using System;
using System.Collections.Generic;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace Redemption.Items.Weapons.PostML.Ritualist
{
    public class CriesOfGrief : ModItem
    {
        public override void SetStaticDefaults()
        {
            Item.ResearchUnlockCount = 1;
        }
        public override void SetDefaults()
        {
            Item.width = 30;
            Item.height = 38;
            Item.value = Item.buyPrice(1, 0, 0, 0);
            Item.rare = RarityType<SoullessRarity>();

            Item.useStyle = ItemUseStyleID.Shoot;
            Item.useTime = 16;
            Item.useAnimation = 16;
            Item.UseSound = SoundID.Item20;
            Item.autoReuse = true;

            Item.DamageType = GetInstance<RitualistClass>();
            Item.damage = 380;
            Item.knockBack = 5;
            Item.channel = true;
            Item.noMelee = true;
            Item.noUseGraphic = true;

            Item.shootSpeed = 10;
            Item.shoot = ProjectileType<CriesOfGrief_HoldOut>();
            Item.GetGlobalItem<RedeExtraTooltip>().BuffEffect.Add(BuffType<BlackenedHeartDebuff>());
        }
        public override bool WeaponPrefix() => true;
        public override void ModifyTooltips(List<TooltipLine> tooltips)
        {
            int tooltipLocation = tooltips.FindIndex(TooltipLine => TooltipLine.Name.Equals("Tooltip0"));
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
                for (int i = 5; i >= 2; i--)
                {
                    if (shift || RitualistPlayer.SpiritLevelCheck(i + 2))
                        tooltips.Insert(tooltipLocation + 1, new(Mod, "SpiritLevelLine", RitualistPlayer.SpiritLevelString(i + 2, "CriesOfGrief")) { OverrideColor = RitualistPlayer.SpiritLineColor(i + 2) });
                }
            }
        }
        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ItemType<VesselFragment>(), 22)
                .AddIngredient(ItemType<Shadesoul>(), 8)
                .AddTile(TileID.LunarCraftingStation)
                .Register();
        }
    }
    public class CriesOfGrief_HoldOut : ModProjectile
    {
        private Player Owner => Main.player[Projectile.owner];
        private ref float Level => ref Projectile.ai[0];
        private ref float Timer => ref Projectile.ai[1];
        private ref float EndTimer => ref Projectile.ai[2];
        public override string Texture => "Redemption/Items/Weapons/PostML/Ritualist/CriesOfGrief";
        public override void SetStaticDefaults()
        {
            ElementID.ProjShadow[Type] = true;
            ElementID.ProjArcane[Type] = true;
        }
        public override void SetDefaults()
        {
            Projectile.width = 22;
            Projectile.height = 22;
            Projectile.DamageType = GetInstance<RitualistClass>();
            Projectile.penetrate = -1;
            Projectile.hostile = false;
            Projectile.friendly = false;
            Projectile.tileCollide = false;
            Projectile.timeLeft = 60;
            //Projectile.alpha = 255;
        }
        private int maxTime;
        public override void AI()
        {
            Projectile.timeLeft = 2;
            maxTime = Owner.TotalUseTime;

            if (!Owner.active || Owner.dead)
                Projectile.Kill();

            Vector2 playerCenter = Owner.RotatedRelativePoint(Owner.MountedCenter);
            ProjHelper.HoldOutProjBasics(Projectile, Owner, playerCenter);
            Projectile.Center = playerCenter;
            Projectile.spriteDirection = Projectile.direction;
            Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver2 * Owner.direction;

            Owner.ChangeDir(Projectile.direction);
            Owner.heldProj = Projectile.whoAmI;
            Owner.itemTime = 2;
            Owner.itemAnimation = 2;
            Owner.itemRotation = (float)Math.Atan2(Projectile.velocity.Y * Projectile.direction, Projectile.velocity.X * Projectile.direction);
            if (Owner.selectItemOnNextUse)
                Projectile.Kill();

            Vector2 aim = Projectile.velocity.SafeNormalize(default);
            Vector2 pos = Projectile.Center + aim * 30;

            if (!Owner.RedemptionRitualist().criesOfGriefSpecial)
            {
                if (EndTimer == 0)
                {
                    Level = Owner.RedemptionRitualist().SpiritLevel;

                    int speedMult = Level <= 4 ? 2 : 3;

                    if (Timer > maxTime / speedMult)
                    {
                        Timer = 0;
                        Owner.RedemptionRitualist().ModifySpiritGauge(-.001f);
                        Projectile.NewProjectile(Projectile.GetSource_FromAI(), pos, aim.RotateRandom(1.5f) * 5, ProjectileType<CriesOfGrief_Proj1>(), Projectile.damage, Projectile.knockBack, Projectile.owner, Level);
                    }
                    if (!Owner.channel)
                        Projectile.Kill();

                    Timer++;
                }
                else
                {
                    if (EndTimer++ > 10)
                        Projectile.Kill();
                }
            }
            else
            {
                if (Level < 3)
                {
                    Projectile.Kill();
                    return;
                }
                if (Owner.channel)
                {
                    if (Main.LocalPlayer.miscCounter % 4 == 0)
                    {
                        Vector2 dir = aim.RotateRandom(0.75f);
                        Vector2 spawnPos = Projectile.Center + dir * Main.rand.NextFloat(100, 120);
                        Vector2 endPos = Projectile.Center + dir * 40;
                        RedeParticleManager.CreateChargeParticle(spawnPos, endPos, 5, Color.GhostWhite, 12, Projectile, 40);
                    }
                }
                else
                {
                    if (Level >= 3 && Level <= 5)
                    {
                        SoundEngine.PlaySound(SoundID.Item103, Projectile.position);
                        Projectile.NewProjectile(Projectile.GetSource_FromAI(), pos, aim * 12, ProjectileType<CriesOfGrief_Proj2>(), Projectile.damage * 10, Projectile.knockBack, Projectile.owner, Level);
                    } 
                    if (Level == 6)
                    {
                        SoundEngine.PlaySound(SoundID.Item103, Projectile.position);
                        Projectile.NewProjectile(Projectile.GetSource_FromAI(), pos, aim, ProjectileType<CriesOfGrief_Proj3>(), Projectile.damage * 30, Projectile.knockBack, Projectile.owner, Level);
                    }
                    Owner.RedemptionRitualist().criesOfGriefSpecial = false;

                    Vector2 position = Projectile.Center;
                    Vector2 direction = Projectile.velocity.SafeNormalize(default);
                    for (int i = 0; i < 8; i++)
                    {
                        float randomRotation = Main.rand.NextFloat(-0.5f, 0.5f);
                        float randomVel = Main.rand.NextFloat(1f, 2f) * 30;
                        int randomDuration = Main.rand.Next(18, 24);
                        RedeParticleManager.CreateSpeedParticle(position + direction.RotatedBy(randomRotation) * 30, direction.RotatedBy(randomRotation) * randomVel, 4f, Color.GhostWhite.WithAlpha(0), 0.88f, randomDuration, 0, 20);
                    }
                    RedeParticleManager.CreatePulseParticle(Projectile.Center + direction * 45, direction * 3f, direction.ToRotation() + 1.57f, new Vector2(1, 0.3f) * 0.5f, Color.GhostWhite, 3, 0.3f, 10);
                    RedeParticleManager.CreatePulseParticle(Projectile.Center + direction * 25, direction * 3f, direction.ToRotation() + 1.57f, new Vector2(1, 0.3f) * 0.3f, Color.GhostWhite, 3, 0.3f, 10);

                    EndTimer++;
                }
            }
            Vector2 drawPos = Projectile.Center + aim * 25 + aim.RotatedBy(MathHelper.PiOver2 * (Main.rand.NextBool() ? 1 : -1)) * Main.rand.NextFloat(10);
            Dust d = Dust.NewDustPerfect(drawPos, DustType<VoidFlame>(), aim);
            d.noGravity = true;
            d.velocity *= 4f;
        }
        public override void OnKill(int timeLeft)
        {
            Owner.RedemptionRitualist().criesOfGriefSpecial = false;
        }
        public override bool PreDraw(ref Color lightColor)
        {
            SpriteEffects spriteEffects = Projectile.spriteDirection == 1 ? SpriteEffects.None : SpriteEffects.FlipVertically;
            Texture2D texture = TextureAssets.Projectile[Projectile.type].Value;
            Rectangle rect = texture.Frame();
            Vector2 drawOrigin = rect.Size() / 2;
            Vector2 unitVel = RedeHelper.PolarVector(1, Projectile.velocity.ToRotation());
            Vector2 drawPos = Projectile.Center + unitVel * 10 + unitVel.RotatedBy(MathF.PI * (Main.LocalPlayer.miscCounter % 6 < 3 ? -0.5f : 0.5f)) * .5f;
            Main.EntitySpriteDraw(texture, drawPos - Main.screenPosition, rect, Projectile.GetAlpha(lightColor), Projectile.rotation, drawOrigin, Projectile.scale, spriteEffects, 0);
            return false;
        }
    }
}
