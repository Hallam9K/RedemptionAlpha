using Microsoft.Xna.Framework.Graphics;
using ParticleLibrary.Core;
using ParticleLibrary.Utilities;
using Redemption.BaseExtension;
using Redemption.Buffs.Debuffs;
using Redemption.DamageClasses;
using Redemption.Globals;
using Redemption.Globals.Items;
using Redemption.Globals.Players;
using Redemption.Globals.Projectiles;
using Redemption.Particles;
using Redemption.Projectiles.Ritualist;
using Redemption.Rarities;
using System;
using System.Collections.Generic;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace Redemption.Items.Weapons.PostML.Ritualist
{
    public class HauntedSkull : ModItem
    {
        public override void SetStaticDefaults()
        {
            ElementID.ItemArcane[Type] = true;
            ElementID.ItemFire[Type] = true;
            ElementID.ItemExplosive[Type] = true;
        }
        public override void SetDefaults()
        {
            Item.width = 58;
            Item.height = 48;
            Item.value = Item.buyPrice(1, 0, 0, 0);
            Item.rare = RarityType<TurquoiseRarity>();

            Item.useStyle = ItemUseStyleID.Shoot;
            Item.useTime = 20;
            Item.useAnimation = 20;
            Item.UseSound = null;
            Item.autoReuse = true;

            Item.DamageType = GetInstance<RitualistClass>();
            Item.damage = 300;
            Item.knockBack = 5;
            Item.channel = true;
            Item.noMelee = true;
            Item.noUseGraphic = true;

            Item.shootSpeed = 1;
            Item.shoot = ProjectileType<HauntedSkull_HoldOut>();

            Item.Redemption().HideElementTooltip[ElementID.Explosive] = true;
            Item.GetGlobalItem<RedeExtraTooltip>().BuffEffect.Add(BuffType<DemonFlameDebuff>());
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
                        tooltips.Insert(tooltipLocation + 1, new(Mod, "SpiritLevelLine", RitualistPlayer.SpiritLevelString(i + 2, "HauntedSkull", ElementID.ExplosiveS)) { OverrideColor = RitualistPlayer.SpiritLineColor(i + 2) });
                }
            }
        }
        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient<Materials.PostML.Shinkite>(14)
                .AddCondition(RedeConditions.ForgedByHollowfire)
                .Register();
        }
    }
    public class HauntedSkull_HoldOut : ModProjectile
    {
        private Player Owner => Main.player[Projectile.owner];
        private ref float Level => ref Projectile.ai[0];
        private ref float Timer => ref Projectile.ai[1];
        public override string Texture => "Redemption/Projectiles/Ritualist/HauntedSkull";
        public override void SetStaticDefaults()
        {
            Main.projFrames[Projectile.type] = 6;
        }
        public override void SetDefaults()
        {
            Projectile.DamageType = GetInstance<RitualistClass>();
            Projectile.width = 22;
            Projectile.height = 22;
            Projectile.penetrate = -1;
            Projectile.hostile = false;
            Projectile.friendly = false;
            Projectile.tileCollide = false;
            Projectile.timeLeft = 60;
        }
        private int maxTime;
        public override void AI()
        {
            if (maxTime <= 0)
            {
                maxTime = Owner.TotalUseTime;
                SoundEngine.PlaySound(SoundID.Item20, Projectile.position);
            }
            if (!Owner.channel || !Owner.active || Owner.dead || Owner.noItems || Owner.CCed)
                Projectile.Kill();

            Vector2 vector = Owner.RotatedRelativePoint(Owner.MountedCenter);
            ProjHelper.HoldOutProj_SlowTurn(Projectile, Owner, vector, 0.2f);
            Projectile.Center = vector;
            Projectile.spriteDirection = Projectile.direction;
            Projectile.timeLeft = 2;
            Projectile.rotation = Projectile.velocity.ToRotation();

            Owner.ChangeDir(Projectile.direction);
            Owner.heldProj = Projectile.whoAmI;
            Owner.itemTime = 2;
            Owner.itemAnimation = 2;
            Owner.itemRotation = (float)Math.Atan2(Projectile.velocity.Y * Projectile.direction, Projectile.velocity.X * Projectile.direction);
            if (Owner.selectItemOnNextUse)
                Projectile.Kill();

            float dmgMult = MathHelper.Clamp(1 - Timer / 360f, 0.5f, 1);
            Vector2 aim = Projectile.velocity.SafeNormalize(default);

            if (Projectile.OwnedLocally)
            {
                Level = Owner.GetModPlayer<RitualistPlayer>().SpiritLevel;
                if (Level is 3 or 4)
                {
                    dmgMult = MathHelper.Clamp(1 - Timer / 360f, 0.75f, 1);
                }
                if (Level is 5 or 6)
                {
                    dmgMult = MathHelper.Clamp(1f + Timer / 360f, 1f, 1.25f);
                }
                if (Level is not 6)
                {
                    float speed = MathF.Sqrt(dmgMult);
                    if (Timer % 2 is 0)
                    {
                        Owner.GetModPlayer<RitualistPlayer>().ModifySpiritGauge(-0.0025f);
                        Projectile.NewProjectile(Projectile.GetSource_FromAI(), Projectile.Center, aim.RotatedByRandom(0.1f) * speed * 35, ProjectileType<HauntedSkull_Breath>(), (int)(Projectile.damage * dmgMult), Projectile.knockBack, Projectile.owner, dmgMult);
                    }
                }
                if (Level is 4 or 5 or 6)
                {
                    if (Timer % maxTime is 0)
                    {
                        Owner.GetModPlayer<RitualistPlayer>().ModifySpiritGauge(-0.01f);
                        Projectile.NewProjectile(Projectile.GetSource_FromAI(), Projectile.Center, aim.RotatedByRandom(0.05f) * 10, ProjectileType<HauntedSkull_Fireball>(), (int)(Projectile.damage * dmgMult), Projectile.knockBack, Projectile.owner, Level);
                    }
                }
                if (Level is 6)
                {
                    Owner.GetModPlayer<RitualistPlayer>().ModifySpiritGauge(-0.005f);
                    if (Owner.ownedProjectileCounts[ProjectileType<HauntedSkull_Laser>()] == 0)
                    {
                        int uuid = Projectile.GetByUUID(Projectile.owner, Projectile.whoAmI);
                        Projectile.NewProjectile(Projectile.GetSource_FromAI(), Projectile.Center, aim, ProjectileType<HauntedSkull_Laser>(), (int)(Projectile.damage * 1.5f), Projectile.knockBack, Projectile.owner, uuid);
                    }
                }
            }

            if (dmgMult <= 0.75f)
            {
                if (++Projectile.frameCounter >= 4)
                {
                    Projectile.frameCounter = 0;
                    if (--Projectile.frame < 0)
                        Projectile.frame = 0;
                }
            }
            else
            {
                if (++Projectile.frameCounter >= 4)
                {
                    Projectile.frameCounter = 0;
                    if (++Projectile.frame >= 12)
                        Projectile.frame = 6;
                }

                Lighting.AddLight(Projectile.Center, 0.8f, 0.8f, 0f);
            }
            Timer++;
        }
        public override bool PreDraw(ref Color lightColor)
        {
            SpriteEffects spriteEffects = Projectile.spriteDirection == 1 ? SpriteEffects.None : SpriteEffects.FlipVertically;
            Texture2D texture = TextureAssets.Projectile[Projectile.type].Value;
            Rectangle rect = texture.Frame(2, 6, Projectile.frame >= 6 ? 1 : 0, Projectile.frame >= 6 ? Projectile.frame - 6 : Projectile.frame);
            Vector2 drawOrigin = rect.Size() / 2;
            Vector2 drawPos = Projectile.Center - RedeHelper.PolarVector(-20, Projectile.velocity.ToRotation());
            float rotation = Projectile.rotation - 0.2f * Projectile.spriteDirection;
            Main.EntitySpriteDraw(texture, drawPos - Main.screenPosition, rect, Projectile.GetAlpha(lightColor), rotation, drawOrigin, Projectile.scale, spriteEffects, 0);
            return false;
        }
    }
}
