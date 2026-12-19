using Microsoft.Xna.Framework.Graphics;
using ParticleLibrary.Utilities;
using Redemption.Buffs.NPCBuffs;
using Redemption.DamageClasses;
using Redemption.Globals;
using Redemption.Globals.Items;
using Redemption.Globals.Players;
using Redemption.Items.Weapons.PreHM.Ritualist;
using Redemption.Particles;
using Redemption.Projectiles.Ritualist;
using System;
using System.Collections.Generic;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace Redemption.Items.Weapons.HM.Ritualist
{
    public class SpectralUrn : ModItem
    {
        public override void SetStaticDefaults()
        {
            ElementID.ItemArcane[Type] = true;
            ElementID.ItemExplosive[Type] = true;
        }
        public override void SetDefaults()
        {
            Item.width = 44;
            Item.height = 44;
            Item.value = Item.sellPrice(0, 7);
            Item.rare = ItemRarityID.Lime;

            Item.useTime = 30;
            Item.useAnimation = 30;
            Item.useStyle = ItemUseStyleID.Shoot;
            Item.UseSound = null;
            Item.autoReuse = true;

            Item.DamageType = GetInstance<RitualistClass>();
            Item.damage = 90;
            Item.knockBack = 4;
            Item.noMelee = true;
            Item.noUseGraphic = true;
            Item.channel = true;

            Item.shootSpeed = 1;
            Item.shoot = ProjectileType<SpectralUrn_HoldOut>();
            Item.GetGlobalItem<RedeExtraTooltip>().BuffEffect.Add(BuffType<Spooked>());
        }
        public override bool WeaponPrefix() => true;
        public override float UseSpeedMultiplier(Player player)
        {
            return player.GetModPlayer<RitualistPlayer>().SpiritLevel >= 5 ? 2 : 1;
        }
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
                for (int i = 4; i >= 1; i--)
                {
                    if (shift || RitualistPlayer.SpiritLevelCheck(i + 2))
                        tooltips.Insert(tooltipLocation + 1, new(Mod, "SpiritLevelLine", RitualistPlayer.SpiritLevelString(i + 2, "SpectralUrn")) { OverrideColor = RitualistPlayer.SpiritLineColor(i + 2) });
                }
            }
        }
        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ItemType<SoulUrn>())
                .AddIngredient(ItemID.Ectoplasm, 10)
                .AddTile(TileID.MythrilAnvil)
                .Register();
        }
    }
    public class SpectralUrn_HoldOut : TrueMeleeProjectile
    {
        public ref float Timer => ref Projectile.ai[0];
        public Player Owner => Main.player[Projectile.owner];
        public override string Texture => "Redemption/Items/Weapons/HM/Ritualist/SpectralUrn";
        public override bool ShouldUpdatePosition() => false;
        public override void SetStaticDefaults()
        {
            ElementID.ProjArcane[Type] = true;
        }
        public override void SetSafeDefaults()
        {
            Projectile.DamageType = GetInstance<RitualistClass>();
            Projectile.width = 28;
            Projectile.height = 34;
            Projectile.friendly = false;
            Projectile.hostile = false;
            Projectile.ignoreWater = true;
            Projectile.penetrate = -1;
        }
        private int maxTime;
        public override void AI()
        {
            Projectile.timeLeft = 2;
            maxTime = Owner.TotalUseTime;

            if (Owner.noItems || Owner.CCed || Owner.dead || !Owner.active)
                Projectile.Kill();

            Vector2 playerCenter = Owner.RotatedRelativePoint(Owner.MountedCenter);
            ProjHelper.HoldOutProjBasics(Projectile, Owner, playerCenter);

            Projectile.Center = playerCenter + Projectile.velocity * MathHelper.Min(Timer * 0.5f + 16, 16);
            Projectile.rotation = Projectile.velocity.RotatedBy(1.57f * Projectile.direction).ToRotation();
            Projectile.spriteDirection = Projectile.direction;

            Owner.ChangeDir(Projectile.direction);
            Owner.heldProj = Projectile.whoAmI;
            Owner.itemRotation = MathF.Atan2(Projectile.velocity.Y * Projectile.direction, Projectile.velocity.X * Projectile.direction);

            int speedBonus = (Owner.GetModPlayer<RitualistPlayer>().SpiritLevel <=  4 ? 2 : 4);
            if (Timer > maxTime / speedBonus)
            {
                Vector2 velocity = Projectile.velocity * (Owner.GetModPlayer<RitualistPlayer>().SpiritLevel < 3 ? 10 : 15);
                Projectile.NewProjectile(Projectile.GetSource_FromAI(), Owner.Center, velocity, ProjectileType<SpectralUrn_Proj>(), Projectile.damage, Projectile.knockBack, Projectile.owner, Owner.GetModPlayer<RitualistPlayer>().SpiritLevel);

                DrawParticle();
                SoundEngine.PlaySound(SoundID.DD2_BetsyFireballShot with { Volume = 1f, Pitch = 0.1f }, Projectile.position);

                float levelMulti = 1;
                if (Owner.GetModPlayer<RitualistPlayer>().SpiritLevel > 4)
                    levelMulti = 1.5f;
                Owner.GetModPlayer<RitualistPlayer>().ModifySpiritGauge(-0.025f * speedBonus * levelMulti);
                Timer = -maxTime / speedBonus;
            }
            Timer++;
            if (Timer == 0)
                Projectile.Kill();
        }
        public override bool PreDraw(ref Color lightColor)
        {
            SpriteEffects spriteEffects = Projectile.spriteDirection == 1 ? SpriteEffects.None : SpriteEffects.FlipVertically;
            Texture2D texture = TextureAssets.Projectile[Projectile.type].Value;
            Rectangle rect = texture.Frame();
            Vector2 drawOrigin = rect.Size() * 0.5f;
            Vector2 drawPos = Projectile.Center - Main.screenPosition;
            Main.EntitySpriteDraw(texture, drawPos, rect, Projectile.GetAlpha(lightColor), Projectile.rotation, drawOrigin, Projectile.scale, spriteEffects, 0);
            return false;
        }
        public void DrawParticle()
        {
            Vector2 position = Projectile.Center;
            Vector2 direction = Projectile.velocity.SafeNormalize(default);
            for (int i = 0; i < 8; i++)
            {
                float randomRotation = Main.rand.NextFloat(-0.6f, 0.6f);
                float randomVel = Main.rand.NextFloat(1f, 2f) * 30;
                RedeParticleManager.CreateSpeedParticle(position + direction.RotatedBy(randomRotation) * 30, direction.RotatedBy(randomRotation) * randomVel, 4f, Color.GhostWhite.WithAlpha(0), 0.88f, 14, 0, 10);
            }
            RedeParticleManager.CreatePulseParticle(Projectile.Center + direction * 30, direction * 2f, direction.ToRotation() + 1.57f, new Vector2(1, 0.3f) * 0.5f, Color.GhostWhite, 3, 0.3f, 10);
            RedeParticleManager.CreatePulseParticle(Projectile.Center + direction * 15, direction * 2f, direction.ToRotation() + 1.57f, new Vector2(1, 0.3f) * 0.3f, Color.GhostWhite, 3, 0.3f, 10);
        }
    }
}
