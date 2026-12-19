using Microsoft.Xna.Framework.Graphics;
using ParticleLibrary.Utilities;
using Redemption.DamageClasses;
using Redemption.Dusts;
using Redemption.Globals;
using Redemption.Globals.Players;
using Redemption.Particles;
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
    public class EvilEye : ModItem
    {
        public override void SetDefaults()
        {
            Item.width = 22;
            Item.height = 30;
            Item.rare = ItemRarityID.Blue;
            Item.value = Item.sellPrice(0, 0, 22);

            Item.useStyle = ItemUseStyleID.Shoot;
            Item.useTime = 18;
            Item.useAnimation = 18;
            Item.UseSound = null;
            Item.autoReuse = false;

            Item.DamageType = GetInstance<RitualistClass>();
            Item.damage = 15;
            Item.knockBack = 3;
            Item.noMelee = true;
            Item.noUseGraphic = true;

            Item.shootSpeed = 0;
            Item.shoot = ProjectileType<EvilEye_Proj>();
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
                        tooltips.Insert(tooltipLocation + 1, new(Mod, "SpiritLevelLine", RitualistPlayer.SpiritLevelString(i + 2, "EvilEye")) { OverrideColor = RitualistPlayer.SpiritLineColor(i + 2) });
                }
            }
        }
        public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            if (player.ownedProjectileCounts[ProjectileType<EvilEye_Proj>()] <= 0)
                Projectile.NewProjectile(source, position, velocity * 0, type, damage, knockback, player.whoAmI);
            return false;
        }
    }

    public class EvilEye_Proj : TrueMeleeProjectile
    {
        public ref float Timer => ref Projectile.ai[0];
        public ref float ShootTimer => ref Projectile.ai[1];
        public ref float Level => ref Projectile.ai[2];
        private Player Owner => Main.player[Projectile.owner];

        private float flareTimer;

        private float rotSpeed;

        private float lookDir;

        private int loop;
        public override string Texture => "Redemption/Items/Weapons/PreHM/Ritualist/EvilEye";
        public override void SetStaticDefaults()
        {
            ElementID.ProjArcane[Type] = true;
            ElementID.ProjPsychic[Type] = true;
        }
        public override void SetSafeDefaults()
        {
            Projectile.width = 22;
            Projectile.height = 30;
            Projectile.friendly = false;
            Projectile.hostile = false;
            Projectile.penetrate = -1;
            Projectile.DamageType = GetInstance<RitualistClass>();
            Projectile.ignoreWater = true;
            Projectile.timeLeft = 600;
        }
        private int maxTime;
        public override void OnSpawn(IEntitySource source)
        {
            maxTime = (int)(Owner.HeldItem.useTime / Owner.GetWeaponAttackSpeed(Owner.HeldItem));
        }
        public override void AI()
        {
            Level = Owner.GetModPlayer<RitualistPlayer>().SpiritLevel;
            Vector2 playerCenter = Owner.RotatedRelativePoint(Owner.MountedCenter);
            Projectile.Center = playerCenter + RedeHelper.PolarVector(80, MathHelper.ToRadians(Timer * rotSpeed));

            Timer += 2f;
            flareTimer -= 1;
            switch (Level)
            {
                case 0:
                    rotSpeed = 1;
                    if (Timer * rotSpeed > 360)
                        LoopReset();
                    break;
                case 1:
                    rotSpeed = 1;
                    if (Timer * rotSpeed > 360)
                        LoopReset();
                    break;
                case 2:
                    if (loop == 0)
                    {
                        rotSpeed = 1;
                        if (Timer * rotSpeed > 360)
                        {
                            loop++;
                            Timer = 0;
                            rotSpeed = 2f;
                        }
                    }
                    if (loop == 1)
                    {
                        if (Timer * rotSpeed > 360)
                        {
                            loop++;
                            Timer = 0;
                            rotSpeed = 3f;
                        }
                    }
                    if (loop == 2)
                    {
                        if (Timer * rotSpeed > 360)
                            LoopReset();
                    }
                    break;
                case 3 or 4 or 5 or 6:
                    if (loop == 0)
                    {
                        rotSpeed = 1;
                        if (Timer * rotSpeed > 360)
                        {
                            loop++;
                            Timer = 0;
                            rotSpeed = 2;
                        }
                    }
                    if (loop == 1)
                    {
                        if (Timer * rotSpeed > 360)
                        {
                            loop++;
                            Timer = 0;
                            rotSpeed = 3;
                        }
                    }
                    if (loop == 2)
                    {
                        if (Timer * rotSpeed > 360)
                            LoopReset();
                    }
                    break;
            }

            if (!Owner.active || Owner.dead)
                Projectile.Kill();

            if (Projectile.timeLeft <= 60)
            {
                Projectile.alpha = (int)MathHelper.Lerp(255, 0, Projectile.timeLeft / 60f);
                return;
            }

            if (Owner.HeldItem.ModItem is EvilEye && Owner.controlUseItem)
            {
                int damage = Projectile.damage;
                int useTime = maxTime;
                if (Level >= 3)
                {
                    useTime /= 5;
                    damage /= 2;
                }

                if (ShootTimer >= useTime)
                {
                    if (Level >= 3)
                        Owner.GetModPlayer<RitualistPlayer>().ModifySpiritGauge(-0.02f * (Level - 2));

                    SoundEngine.PlaySound(SoundID.Item12.WithVolumeScale(.5f), Projectile.position);

                    lookDir = Projectile.Center.DirectionTo(Main.MouseWorld).ToRotation();
                    Projectile.rotation = lookDir;

                    for (int i = 0; i <= loop; i++)
                    {
                        Vector2 vel = lookDir.ToRotationVector2();
                        vel *= 20f;
                        vel = vel.RotateRandom(0.02f);
                        Projectile.NewProjectile(Projectile.GetSource_FromAI(), Projectile.Center, vel, ProjectileType<EvilEyeLaser>(), damage, Projectile.knockBack, Projectile.owner, useTime, Projectile.whoAmI, Level);
                    }
                    flareTimer = 10;
                    ShootTimer = 0;
                }
                ShootTimer++;
            }
        }
        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D texture = TextureAssets.Projectile[Projectile.type].Value;
            Vector2 drawOrigin = new(texture.Width / 2, Projectile.height / 2);
            SpriteEffects spriteEffects = Projectile.spriteDirection == 1 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;
            Main.EntitySpriteDraw(texture, Projectile.Center - Main.screenPosition, null, Projectile.GetAlpha(lightColor), Projectile.rotation + MathHelper.PiOver2, drawOrigin, Projectile.scale, spriteEffects, 0);
            DrawFlare();
            return false;
        }
        public void LoopReset()
        {
            if (Projectile.timeLeft <= 60)
                return;
            if (Owner.controlUseItem && Owner.HeldItem.ModItem is EvilEye)
            {
                Projectile.timeLeft = 600;
                Projectile.scale = 1;
                rotSpeed = 1;
                loop = 0;
                Timer = 0;
            }
            else
                Projectile.timeLeft = 60;
        }
        public void DrawFlare()
        {
            Texture2D texture = Request<Texture2D>("Redemption/Textures/BigFlare").Value;
            Vector2 origin = texture.Size() * 0.5f;
            Vector2 drawPos = Projectile.Center + Projectile.rotation.ToRotationVector2() * 10 - Main.screenPosition;
            Color c = new(255, 176, 70);
            float opacity = Utils.GetLerpValue(0, 10, flareTimer, true);
            float scale = 0.175f * Projectile.scale;

            Main.spriteBatch.End();
            Main.spriteBatch.BeginAdditive();

            for(int i = 0; i < 4; i++)
            {
                Main.EntitySpriteDraw(texture, drawPos, null, Projectile.GetAlpha(c) * opacity, 0, origin, scale, 0, 0);
                Main.EntitySpriteDraw(texture, drawPos, null, Projectile.GetAlpha(c) * opacity, MathHelper.PiOver2, origin, scale * 0.75f, 0, 0);
            }

            Main.spriteBatch.End();
            Main.spriteBatch.BeginDefault();
        }
    }
    public class EvilEyeLaser : ModProjectile
    {
        private ref Projectile Host => ref Main.projectile[(int)Projectile.ai[1]];
        private ref float Level => ref Projectile.ai[2];

        private int pierceCap;

        private Vector2[] oldPos = new Vector2[16];
        public override string Texture => "Terraria/Images/Projectile_536";
        public override void SetStaticDefaults()
        {
            ProjectileID.Sets.TrailCacheLength[Projectile.type] = 16;
            ProjectileID.Sets.TrailingMode[Projectile.type] = 0;
            ElementID.ProjArcane[Type] = true;
            ElementID.ProjPsychic[Type] = true;
        }
        public override void SetDefaults()
        {
            Projectile.DamageType = GetInstance<RitualistClass>();
            Projectile.width = 20;
            Projectile.height = 20;
            Projectile.penetrate = -1;
            Projectile.hostile = false;
            Projectile.friendly = true;
            Projectile.tileCollide = false;
            Projectile.ignoreWater = true;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = 10;
            Projectile.timeLeft = 30;
            Projectile.alpha = 255;
        }

        bool spawned;
        public override void AI()
        {
            if (!spawned)
            {
                switch (Level)
                {
                    case 0:
                        pierceCap = 1;
                        break;
                    case 1:
                        pierceCap = 4;
                        break;
                    case 2:
                        pierceCap = 4;
                        break;
                    case >= 3:
                        Projectile.ArmorPenetration += 15;
                        Projectile.timeLeft = (int)(Projectile.ai[0] + 1);
                        pierceCap = 9;
                        break;
                }
                spawned = true;
                Projectile.netUpdate = true;
            }
            if (Level < 3)
            {
                if (Projectile.timeLeft <= 28 && Projectile.friendly)
                {
                    Vector2 vel = Projectile.velocity;
                    Vector2 pos = Projectile.Center;
                    //RedeParticleManager.CreateLaserParticle(pos, vel.SafeNormalize(default) * 0.1f, 1.5f * Projectile.scale, new(255, 176, 70), 5);
                    RedeParticleManager.CreateWhiteGlowParticle(pos, vel * 0.1f, new Vector2(5, 0.5f) * 0.1f * Projectile.scale, new(255, 150, 50, 0), 12);
                    RedeParticleManager.CreateAdditiveGlowParticle(pos, vel * 0.1f, new Vector2(2, 0.5f) * 0.5f * Projectile.scale, new(255, 150, 50), 12);
                }
                if (Projectile.timeLeft <= 20)
                    Projectile.tileCollide = true;
            }
            else
            {
                Projectile.Center = Host.Center;
                Projectile.alpha = 0;
            }
            Projectile.friendly = pierceCap > 0;
            Projectile.rotation = Projectile.velocity.ToRotation();
        }
        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            for (int i = 0; i < 3; i++)
            {
                int dust = Dust.NewDust(target.Center - Vector2.One, 1, 1, DustType<GlowDust>(), 0, 0, 0, default, .5f);
                Main.dust[dust].noGravity = true;
                Main.dust[dust].velocity *= 0;
                Color dustColor = new(255, 176, 70) { A = 0 };
                Main.dust[dust].color = dustColor;
            }

            pierceCap--;
        }
        public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox)
        {
            float point = 0f;
            if(Level < 3)
            {
                Vector2 lineStart = Projectile.Center;
                Vector2 lineEnd = Vector2.Lerp(Projectile.Center - Projectile.velocity, Projectile.Center, 0f);
                if (Collision.CheckAABBvLineCollision(targetHitbox.TopLeft(), targetHitbox.Size(), lineStart, lineEnd, Projectile.height * Projectile.scale, ref point))
                    return true;
            }
            else
            {
                Vector2 lineStart = Projectile.Center;
                Vector2 lineEnd = Projectile.Center + Projectile.velocity * 30;
                if (Collision.CheckAABBvLineCollision(targetHitbox.TopLeft(), targetHitbox.Size(), lineStart, lineEnd, Projectile.height * Projectile.scale, ref point))
                    return true;
            }
            return false;
        }
        public override bool PreDraw(ref Color lightColor)
        {
            if (Level >= 3)
                DrawBeam();
            return false;
        }
        public void DrawBeam()
        {
            Texture2D texture = TextureAssets.Extra[ExtrasID.SharpTears].Value;
            Vector2 origin = texture.Size() / 2f;
            Vector2 drawPos = Projectile.Center - Main.screenPosition;
            Vector2 scale = new Vector2(1, 3) * 0.5f * Projectile.scale;
            Color c = new(255, 176, 70);

            if (Level >= 3)
            {
                Main.spriteBatch.End();
                Main.spriteBatch.BeginAdditive();

                for (int k = 0; k < 60; k++)
                {
                    drawPos += Projectile.velocity * 0.5f;
                    float opacity = Utils.GetLerpValue(60, 0, k);
                    Main.EntitySpriteDraw(texture, drawPos, null, Projectile.GetAlpha(c) * opacity, Projectile.rotation + MathF.PI * 0.5f, origin, scale, 0);
                }
                //Main.EntitySpriteDraw(texture, drawPos, null, Projectile.GetAlpha(c), Projectile.rotation + MathF.PI * 0.5f, origin, scale, 0);

                Main.spriteBatch.End();
                Main.spriteBatch.BeginDefault();
            }
        }
    }
}