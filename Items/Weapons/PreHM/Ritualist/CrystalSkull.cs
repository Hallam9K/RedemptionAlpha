using log4net.Core;
using Microsoft.Xna.Framework.Graphics;
using ParticleLibrary.Core;
using ParticleLibrary.Utilities;
using Redemption.BaseExtension;
using Redemption.DamageClasses;
using Redemption.Globals;
using Redemption.Globals.Players;
using Redemption.Items.Materials.PreHM;
using Redemption.Particles;
using Redemption.Textures;
using System;
using System.Collections.Generic;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace Redemption.Items.Weapons.PreHM.Ritualist
{
    //1 : spawn psychic orb on kill
    //2 : larger radius
    //3 : ignore tiles
    //4 : spawn psychic orb on hit, drains spirit gauge marginally
    public class CrystalSkull : ModItem
    {
        public override void SetDefaults()
        {
            Item.width = 22;
            Item.height = 30;
            Item.rare = ItemRarityID.Blue;
            Item.value = Item.sellPrice(0, 0, 40);

            Item.useStyle = ItemUseStyleID.Shoot;
            Item.useTime = 39;
            Item.useAnimation = 39;
            Item.UseSound = null;
            Item.autoReuse = true;

            Item.DamageType = GetInstance<RitualistClass>();
            Item.damage = 40;
            Item.knockBack = 5;
            Item.noMelee = true;
            Item.noUseGraphic = true;
            Item.channel = true;

            Item.shootSpeed = 1;
            Item.shoot = ProjectileType<CrystalSkull_Held>();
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
                for (int i = 2; i >= 0; i--)
                {
                    if (shift || RitualistPlayer.SpiritLevelCheck(i + 2))
                        tooltips.Insert(tooltipLocation + 1, new(Mod, "SpiritLevelLine", RitualistPlayer.SpiritLevelString(i + 2, "CrystalSkull")) { OverrideColor = RitualistPlayer.SpiritLineColor(i + 2) });
                }
            }
        }
        public override void ModifyShootStats(Player player, ref Vector2 position, ref Vector2 velocity, ref int type, ref int damage, ref float knockback)
        {
            position = player.Center;
        }
        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ItemID.MeteoriteBar, 8)
                .AddIngredient<LostSoul>(2)
                .AddTile(TileID.Anvils)
                .Register();
        }
    }
    public class CrystalSkull_Held : ModProjectile
    {
        private Player Owner => Main.player[Projectile.owner];
        private ref float Timer => ref Projectile.ai[0];
        private ref float SL => ref Projectile.ai[2];

        private float flareOpacity;
        public override bool ShouldUpdatePosition() => false;
        public override void SetStaticDefaults()
        {
            ElementID.ProjArcane[Type] = true;
            ElementID.ProjPsychic[Type] = true;
            ElementID.ProjCelestial[Type] = true;
        }
        public override void SetDefaults()
        {
            Projectile.width = 34;
            Projectile.height = 32;

            Projectile.DamageType = GetInstance<RitualistClass>();
            Projectile.Redemption().TechnicallyMelee = true;
            Projectile.hostile = false;
            Projectile.friendly = false;
            Projectile.penetrate = 8;
            Projectile.stopsDealingDamageAfterPenetrateHits = true;

            Projectile.tileCollide = false;
            Projectile.ignoreWater = true;

            Projectile.ownerHitCheck = true;
            Projectile.ownerHitCheckDistance = 200;
        }
        public override void OnSpawn(IEntitySource source)
        {
        }
        private int maxTime;
        public override void AI()
        {
            if(maxTime <= 0)
            {
                maxTime = Owner.TotalUseTime / 3;
                Projectile.spriteDirection = Owner.direction;
            }
            if (Owner.noItems || Owner.CCed || Owner.dead || !Owner.active)
                Projectile.Kill();

            CheckSpiritLevel();

            Vector2 playerCenter = Owner.RotatedRelativePoint(Owner.MountedCenter);
            ProjHelper.HoldOutProjBasics(Projectile, Owner, playerCenter);
            Projectile.direction = Projectile.velocity.X > 0 ? 1 : -1;
            Projectile.Center = playerCenter + Vector2.UnitX * Projectile.direction * 15;
            Projectile.spriteDirection = Projectile.direction;
            Projectile.timeLeft = 2;

            Owner.heldProj = Projectile.whoAmI;
            Owner.ChangeDir(Projectile.direction);
            Owner.itemRotation = (float)Math.Atan2(Projectile.velocity.Y * Projectile.direction, Projectile.velocity.X * Projectile.direction);

            Lighting.AddLight(Projectile.Center, 0.5f, 0.5f, 1);


            Projectile.friendly = Timer == maxTime;
            if (Timer++ > maxTime)
            {
                SoundEngine.PlaySound(CustomSounds.NerveSpasm.WithVolumeScale(.6f).WithPitchOffset(.5f), playerCenter);
                Owner.GetModPlayer<RitualistPlayer>().ModifySpiritGauge(-0.01f);
                Timer = -maxTime * 2;
                flareOpacity = 1;
            }

            if (flareOpacity == 1 && Timer == -1)
                Projectile.Kill();
        }
        public override bool? CanCutTiles() => false;

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            Projectile.NewProjectile(Projectile.GetSource_FromAI(), target.Center, Vector2.Zero, ProjectileType<CrystalSkull_Laser>(), Projectile.damage, Projectile.knockBack, Projectile.owner, Projectile.whoAmI);

            if (Main.netMode != NetmodeID.Server)
            {
                if (target.life <= 0 && target.lifeMax > 5)
                {
                    Projectile.NewProjectile(target.GetSource_FromAI(), target.Center, RedeHelper.Spread(16), ProjectileType<CrystalSkull_Orb>(), Projectile.damage / 2, Projectile.knockBack, Projectile.owner, 0, 0, SL);
                }
                if (SL >= 3)
                {
                    Owner.GetModPlayer<RitualistPlayer>().ModifySpiritGauge(-0.05f * (SL - 2));
                    Projectile.NewProjectile(target.GetSource_FromAI(), target.Center, RedeHelper.Spread(16), ProjectileType<CrystalSkull_Orb>(), Projectile.damage / 4, Projectile.knockBack, Projectile.owner, 0, 0, SL);
                }
            }
        }
        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D texture = TextureAssets.Projectile[Projectile.type].Value;
            SpriteEffects spriteEffects = Projectile.spriteDirection == 1 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;
            Rectangle rect = texture.Frame();
            Vector2 drawOrigin = rect.Size() * 0.5f;
            Main.EntitySpriteDraw(texture, Projectile.Center - Main.screenPosition, rect, Projectile.GetAlpha(lightColor), Projectile.rotation, drawOrigin, Projectile.scale, spriteEffects, 0);
            return false;
        }
        public override void PostDraw(Color lightColor)
        {
            Texture2D texture = CommonTextures.BigFlare.Value;
            Rectangle rect = texture.Frame();
            Vector2 drawOrigin = rect.Size() * 0.5f;
            Color c = new Color(150, 255, 255) * Utils.GetLerpValue(-1, -maxTime * 2, Timer, true) * flareOpacity;
            Vector2 scale = new Vector2(1, 1) * Projectile.scale * 0.3f;
            Vector2 pos = Projectile.Center + new Vector2(4 * Owner.direction, 0) - Main.screenPosition;

            Main.spriteBatch.End();
            Main.spriteBatch.BeginAdditive();
            Main.EntitySpriteDraw(texture, pos, rect, c, 0, drawOrigin, scale, 0, 0);
            Main.EntitySpriteDraw(texture, pos, rect, c, 0, drawOrigin, scale, 0, 0);
            Main.spriteBatch.End();
            Main.spriteBatch.BeginDefault(true);
        }
        public void CheckSpiritLevel()
        {
            SL = Owner.GetModPlayer<RitualistPlayer>().SpiritLevel;
            if (SL == 0)
            {
                Projectile.width = 400;
                Projectile.height = 400;
                Projectile.ownerHitCheck = true;
                Projectile.ownerHitCheckDistance = 400;
            }
            else if (SL == 1)
            {
                Projectile.width = 800;
                Projectile.height = 800;
                Projectile.ownerHitCheck = true;
                Projectile.ownerHitCheckDistance = 800;
            }
            else
            {
                Projectile.width = 800;
                Projectile.height = 800;
                Projectile.ownerHitCheck = false;
            }
        }
    }
    public class CrystalSkull_Laser : ModProjectile
    {
        public ref Projectile Host => ref Main.projectile[(int)Projectile.ai[0]];
        public override string Texture => "Terraria/Images/Projectile_536";
        public override bool ShouldUpdatePosition() => false;
        public override void SetStaticDefaults()
        {
            ElementID.ProjArcane[Type] = true;
            ElementID.ProjPsychic[Type] = true;
            ElementID.ProjCelestial[Type] = true;
        }
        public override void SetDefaults()
        {
            Projectile.width = 20;
            Projectile.height = 20;
            Projectile.hide = true;

            Projectile.DamageType = GetInstance<RitualistClass>();
            Projectile.hostile = false;
            Projectile.friendly = false;
            Projectile.penetrate = -1;

            Projectile.tileCollide = false;
            Projectile.ignoreWater = true;

            Projectile.timeLeft = 20;
        }
        public override void AI()
        {
            Projectile.Opacity = Projectile.timeLeft / 20f;
            Projectile.rotation = Projectile.velocity.ToRotation();
        }
        public override void DrawBehind(int index, List<int> behindNPCsAndTiles, List<int> behindNPCs, List<int> behindProjectiles, List<int> overPlayers, List<int> overWiresUI)
        {
            overPlayers.Add(index);
        }
        public override bool PreDraw(ref Color lightColor)
        {
            DrawBeam();
            Texture2D texture = CommonTextures.SoftGlow.Value;
            Rectangle rect = texture.Frame();
            Vector2 drawOrigin = rect.Size() * 0.5f;
            Color c = new Color(150, 255, 255) * Projectile.Opacity;
            Vector2 scale = new Vector2(1, 1) * Projectile.scale * 0.4f;
            Vector2 pos = Host.Center - Main.screenPosition;

            Main.spriteBatch.End();
            Main.spriteBatch.BeginAdditive();
            Main.EntitySpriteDraw(texture, pos, rect, c, 0, drawOrigin, scale, 0, 0);
            Main.spriteBatch.End();
            Main.spriteBatch.BeginDefault();
            return false;
        }
        public void DrawBeam()
        {
            Texture2D texture = CommonTextures.SoftGlow.Value;
            Vector2 origin = texture.Size() / 2f;
            Vector2 drawPos = Host.Center - Main.screenPosition;
            Vector2 scale = new Vector2(1, 1) * 0.5f * Projectile.scale;
            Color c = new(70, 176, 255);

            Main.spriteBatch.End();
            Main.spriteBatch.BeginAdditive();

            for (int k = 0; k < 90; k++)
            {
                drawPos = Vector2.Lerp(Host.Center, Projectile.Center, k / 60f) - Main.screenPosition;
                float opacity = Utils.GetLerpValue(60, 0, k);
                Main.EntitySpriteDraw(texture, drawPos, null, Projectile.GetAlpha(c) * opacity, Projectile.rotation + MathF.PI * 0.5f, origin, scale, 0);
                Main.EntitySpriteDraw(texture, drawPos, null, Projectile.GetAlpha(c) * opacity, Projectile.rotation + MathF.PI * 0.5f, origin, scale, 0);
                Main.EntitySpriteDraw(texture, drawPos, null, Projectile.GetAlpha(c) * opacity, Projectile.rotation + MathF.PI * 0.5f, origin, scale, 0);
            }

            Main.spriteBatch.End();
            Main.spriteBatch.BeginDefault();
        }
    }
    public class CrystalSkull_Orb : ModProjectile
    {
        private Player Owner => Main.player[Projectile.owner];
        private ref float AttackState => ref Projectile.ai[0];
        private ref float SL => ref Projectile.ai[2];
        public override string Texture => Redemption.EMPTY_TEXTURE;
        public override void SetStaticDefaults()
        {
            ProjectileID.Sets.CultistIsResistantTo[Projectile.type] = true;
            ElementID.ProjArcane[Type] = true;
            ElementID.ProjPsychic[Type] = true;
            ElementID.ProjCelestial[Type] = true;
        }
        public override void SetDefaults()
        {
            Projectile.width = 16;
            Projectile.height = 16;

            Projectile.DamageType = GetInstance<RitualistClass>();
            Projectile.friendly = true;
            Projectile.hostile = false;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = 10;

            Projectile.tileCollide = false;
            Projectile.penetrate = 2;

            Projectile.timeLeft = 360;
            Projectile.extraUpdates = 1;
        }
        public override void AI()
        {
            Vector2 playerCenter = Owner.RotatedRelativePoint(Owner.MountedCenter);
            NPC target = null;
            if (AttackState == 0)
            {
                Projectile.Move(playerCenter, 16);
                if (Projectile.Distance(playerCenter) < 50)
                    AttackState = 1;
            }
            else if (AttackState == 1)
            {
                if (RedeHelper.ClosestNPC(ref target, 600, Projectile.Center, true))
                    Projectile.Move(target.Center, 16);
                else
                    AttackState = 2;
            }
            else
            {
                Vector2 targetPos = playerCenter + Projectile.velocity.SafeNormalize(default).RotatedBy(0.2f) * 50;
                if (Projectile.Distance(targetPos) > 50)
                    Projectile.Move(targetPos, 16);
                else
                    Projectile.velocity *= 1.02f;

                if (RedeHelper.ClosestNPC(ref target, 600, Projectile.Center, true))
                    AttackState = 1;
            }
            RedeParticleManager.CreateAdditiveGlowParticle(Projectile.Center, Projectile.velocity * 0.5f, new Vector2(1f, 0.5f), new Color(150, 255, 255), 20);
        }
        public override bool? CanHitNPC(NPC target) => !target.friendly && AttackState == 1 ? null : false;
        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            AttackState = 0;
        }
        public override void OnKill(int timeLeft)
        {
        }
    }
}
