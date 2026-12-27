using Microsoft.Xna.Framework.Graphics;
using Redemption.BaseExtension;
using Redemption.Buffs.Debuffs;
using Redemption.Globals;
using Redemption.Globals.Items;
using Redemption.Globals.Players;
using Redemption.Globals.Projectiles;
using Redemption.Helpers;
using Redemption.Items.Materials.PostML;
using Redemption.Rarities;
using System;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.GameContent.Drawing;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace Redemption.Items.Weapons.PostML.Magic
{
    public class HeavenlyTouch : ModItem
    {
        public override LocalizedText Tooltip => base.Tooltip.WithFormatArgs(ElementID.HolyS);
        public override void SetStaticDefaults()
        {
            Item.staff[Item.type] = true;
            Item.ResearchUnlockCount = 1;
        }

        public override void SetDefaults()
        {
            Item.useStyle = ItemUseStyleID.Shoot;
            Item.useAnimation = 30;
            Item.useTime = 30;
            Item.reuseDelay = 5;
            Item.shootSpeed = 40f;
            Item.knockBack = 0.25f;
            Item.width = 70;
            Item.height = 70;
            Item.damage = 190;
            Item.UseSound = CustomSounds.NebSound1;
            Item.mana = 100;
            Item.rare = RarityType<TurquoiseRarity>();
            Item.value = Item.sellPrice(0, 30);
            Item.noMelee = true;
            Item.noUseGraphic = true;
            Item.channel = true;
            Item.DamageType = DamageClass.Magic;
            Item.shoot = ProjectileType<HeavenlyTouchLaser>();
            Item.GetGlobalItem<RedeExtraTooltip>().BuffEffect.Add(BuffType<HolyFireDebuff>());
        }
        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient<HikariteAlloy>(12)
                .AddCondition(RedeConditions.ForgedByTemplar)
                .Register();
        }
        public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            Projectile projectile = Projectile.NewProjectileDirect(source, position, velocity, ProjectileType<HeavenlyTouchHoldout>(), damage, knockback, player.whoAmI);
            projectile.originalDamage = Item.damage;
            return false;
        }
        public override bool CanUseItem(Player player) => player.ownedProjectileCounts[ProjectileType<HeavenlyTouchHoldout>()] <= 0;
    }
    public class HeavenlyTouchHoldout : ModProjectile
    {
        public override string Texture => "Redemption/Items/Weapons/PostML/Magic/HeavenlyTouch";

        public const int NumBeams = 5;
        private float AimResponsiveness = 0.18f;
        private ref float Timer => ref Projectile.ai[0];
        private ref float EndTimer => ref Projectile.ai[1];
        public override void SetStaticDefaults()
        {
            ProjectileID.Sets.NeedsUUID[Projectile.type] = true;
        }
        public override void SetDefaults()
        {
            Projectile.DamageType = DamageClass.Magic;
            Projectile.width = 70;
            Projectile.height = 70;
            Projectile.penetrate = -1;
            Projectile.hostile = false;
            Projectile.friendly = false;
            Projectile.tileCollide = false;
            Projectile.timeLeft = 60;
            Projectile.Redemption().TechnicallyMelee = true;
        }
        public override void AI()
        {
            Player player = Main.player[Projectile.owner];
            Vector2 rrp = player.RotatedRelativePoint(player.MountedCenter) - RedeHelper.PolarVector(50, Projectile.rotation + MathHelper.PiOver2);
            ++Timer;

            UpdatePlayerVisuals(player, rrp);

            if (Projectile.OwnedLocally)
            {
                ProjHelper.HoldOutProj_SlowTurn(Projectile, player, rrp, AimResponsiveness);

                // The Prism immediately stops functioning if the player is Cursed (player.noItems) or "Crowd Controlled", e.g. the Frozen debuff.
                // player.channel indicates whether the player is still holding down the mouse button to use the item.
                bool stillInUse = player.channel && !player.noItems && !player.CCed;

                // Spawn in the Prism's lasers on the first frame if the player is capable of using the item.
                if (stillInUse && Timer == 1)
                {
                    FireBeams();
                }
                else if (!stillInUse)
                {
                    AimResponsiveness = 0.1f;
                    if (EndTimer++ == 0)
                        SoundEngine.PlaySound(SoundID.Item122, Projectile.position);
                    if (EndTimer >= 60)
                        Projectile.Kill();
                }
            }
            Projectile.timeLeft = 2;
        }
        private void UpdatePlayerVisuals(Player player, Vector2 playerHandPos)
        {
            // Place the Prism directly into the player's hand at all times.
            Projectile.Center = playerHandPos;
            // The beams emit from the tip of the Prism, not the side. As such, rotate the sprite by pi/2 (90 degrees).
            Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver2;
            Projectile.spriteDirection = Projectile.direction;

            // The Prism is a holdout Projectile, so change the player's variables to reflect that.
            // Constantly resetting player.itemTime and player.itemAnimation prevents the player from switching items or doing anything else.
            player.ChangeDir(Projectile.direction);
            player.heldProj = Projectile.whoAmI;
            player.itemTime = 2;
            player.itemAnimation = 2;

            // If you do not multiply by Projectile.direction, the player's hand will point the wrong direction while facing left.
            player.itemRotation = (Projectile.velocity * Projectile.direction).ToRotation();
        }
        private void FireBeams()
        {
            // If for some reason the beam velocity can't be correctly normalized, set it to a default value.
            Vector2 beamVelocity = Vector2.Normalize(Projectile.velocity);
            if (beamVelocity.HasNaNs())
            {
                beamVelocity = -Vector2.UnitY;
            }

            // This UUID will be the same between all players in multiplayer, ensuring that the beams are properly anchored on the Prism on everyone's screen.
            int uuid = Projectile.GetByUUID(Projectile.owner, Projectile.whoAmI);

            int damage = Projectile.damage;
            float knockback = Projectile.knockBack;
            for (int b = 0; b < NumBeams; ++b)
            {
                Projectile.NewProjectile(Projectile.GetSource_FromAI(), Projectile.Center, beamVelocity, ProjectileType<HeavenlyTouchLaser>(), damage, knockback, Projectile.owner, b, uuid);
            }

            // After creating the beams, mark the Prism as having an important network event. This will make Terraria sync its data to other players ASAP.
            Projectile.netUpdate = true;
        }
        public override bool PreDraw(ref Color lightColor)
        {
            Player player = Main.player[Projectile.owner];
            Vector2 rrp = player.RotatedRelativePoint(player.MountedCenter);

            SpriteEffects effects = Projectile.spriteDirection == -1 ? SpriteEffects.FlipHorizontally : SpriteEffects.None;
            Texture2D texture = TextureAssets.Projectile[Type].Value;
            Vector2 position = Projectile.Center - rrp.DirectionTo(Projectile.Center) * 8f - Main.screenPosition;
            Color drawColor = Color.White;
            Main.EntitySpriteDraw(texture, position, new Rectangle?(new Rectangle(0, 0, texture.Width, texture.Height)), drawColor, Projectile.rotation - MathHelper.PiOver4 * Projectile.spriteDirection, texture.Size() / 2, Projectile.scale, effects, 0);
            return false;
        }

    }
    public class HeavenlyTouchLaser : LaserProjectile
    {
        public override string Texture => "Redemption/Projectiles/Magic/SunshardRay";
        public override void SetSafeStaticDefaults()
        {
            ElementID.ProjHoly[Type] = true;
            ElementID.ProjArcane[Type] = true;
        }
        public override void SetSafeDefaults()
        {
            Projectile.friendly = false;
            Projectile.penetrate = -1;
            Projectile.tileCollide = false;
            Projectile.DamageType = DamageClass.Magic;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = 10;
            Projectile.alpha = 255;
            LaserScale = 0.5f;
            LaserSegmentLength = 14;
            LaserWidth = 20;
            LaserEndSegmentLength = 14;
            NewCollision = true;
        }
        private ref float Num => ref Projectile.ai[0];
        private ref float HostIndex => ref Projectile.ai[1];
        private ref float Timer2 => ref Projectile.localAI[2];
        private float progress;
        private bool fire = false;
        private float LaserOpacity = 1f;
        private bool charged = false;
        public Player Owner => Main.player[Projectile.owner];
        private int maxTime;
        public override void AI()
        {
            maxTime = Owner.TotalUseTime;
            Projectile host = Main.projectile[(int)HostIndex];
            if (Owner.noItems || Owner.CCed || Owner.dead || !Owner.active)
                Projectile.Kill();

            Projectile.rotation = Projectile.velocity.ToRotation();

            maxTime = (int)MathF.Min(Owner.HeldItem.useTime / Owner.GetWeaponAttackSpeed(Owner.HeldItem), maxTime);
            progress = MathHelper.Clamp(AITimer / maxTime, 0f, 1f);
            if (Owner.channel)
                AITimer += 1f;

            #region length
            // code from slr
            for (int k = 0; k < MaxLaserLength; k++)
            {
                Vector2 posCheck = Projectile.Center + Vector2.UnitX.RotatedBy(Projectile.velocity.ToRotation()) * k * 8;

                if (MiscHelper.PointInTile(posCheck) || k == MaxLaserLength - 1)
                {
                    endPoint = posCheck;
                    break;
                }
            }

            LaserLength = LengthSetting(Projectile, endPoint);
            #endregion

            if (Projectile.OwnedLocally)
            {
                switch (Num)
                {
                    case 0:
                        Projectile.Center = host.Center + RedeHelper.PolarVector(5, host.velocity.ToRotation() - 3 * MathHelper.PiOver4 * MathF.Cos(MathHelper.PiOver2 * progress));
                        Projectile.velocity = RedeHelper.PolarVector(2, host.velocity.ToRotation() - MathHelper.PiOver2 * MathF.Cos(MathHelper.PiOver2 * progress));
                        LaserLength = LengthSetting(Projectile, endPoint);

                        if (!Owner.channel)
                        {
                            fire = true;
                            Projectile.friendly = true;
                            if (Timer2++ == 0)
                            {
                                if (progress == 1)
                                {
                                    LaserScale = 1.5f;
                                }
                                else
                                    LaserScale = 1.2f;
                            }
                            if (Timer2 > 50)
                            {
                                LaserOpacity *= 0.8f;
                                LaserScale *= 0.8f;
                            }
                            if (Timer2 >= 60)
                                Projectile.Kill();
                        }
                        break;
                    case 1:
                        Projectile.Center = host.Center + RedeHelper.PolarVector(5, host.velocity.ToRotation() - MathHelper.PiOver2 * MathF.Cos(MathHelper.PiOver2 * progress));
                        Projectile.velocity = RedeHelper.PolarVector(2, host.velocity.ToRotation() - MathHelper.PiOver4 * MathF.Cos(MathHelper.PiOver2 * progress));
                        LaserLength = LengthSetting(Projectile, endPoint);

                        if (!Owner.channel)
                        {
                            fire = true;
                            Projectile.friendly = true;
                            if (Timer2++ == 0)
                            {
                                if (progress == 1)
                                {
                                    LaserScale = 1.5f;
                                }
                                else
                                    LaserScale = 1.2f;
                            }
                            if (Timer2 > 50)
                            {
                                LaserOpacity *= 0.8f;
                                LaserScale *= 0.8f;
                            }
                            if (Timer2 >= 60)
                                Projectile.Kill();
                        }
                        break;
                    case 2:

                        Projectile.Center = host.Center + RedeHelper.PolarVector(5, host.velocity.ToRotation());
                        Projectile.velocity = RedeHelper.PolarVector(2, host.velocity.ToRotation());
                        LaserLength = LengthSetting(Projectile, endPoint);

                        if (!Owner.channel)
                        {
                            fire = true;
                            Projectile.friendly = true;
                            if (Timer2++ == 0)
                            {
                                if (progress == 1)
                                {
                                    LaserScale = 1.5f;
                                }
                                else
                                    LaserScale = 1.2f;
                            }
                            if (Timer2 > 50)
                            {
                                LaserOpacity *= 0.8f;
                                LaserScale *= 0.8f;
                            }
                            if (Timer2 >= 60)
                                Projectile.Kill();
                        }
                        break;
                    case 3:
                        Projectile.Center = host.Center + RedeHelper.PolarVector(5, host.velocity.ToRotation() + MathHelper.PiOver2 * MathF.Cos(MathHelper.PiOver2 * progress));
                        Projectile.velocity = RedeHelper.PolarVector(2, host.velocity.ToRotation() + MathHelper.PiOver4 * MathF.Cos(MathHelper.PiOver2 * progress));
                        LaserLength = LengthSetting(Projectile, endPoint);

                        if (!Owner.channel)
                        {
                            fire = true;
                            Projectile.friendly = true;
                            if (Timer2++ == 0)
                            {
                                if (progress == 1)
                                {
                                    LaserScale = 1.5f;
                                }
                                else
                                    LaserScale = 1.2f;
                            }
                            if (Timer2 > 50)
                            {
                                LaserOpacity *= 0.8f;
                                LaserScale *= 0.8f;
                            }
                            if (Timer2 >= 60)
                                Projectile.Kill();
                        }
                        break;
                    case 4:
                        Projectile.Center = host.Center + RedeHelper.PolarVector(5, host.velocity.ToRotation() + 3 * MathHelper.PiOver4 * MathF.Cos(MathHelper.PiOver2 * progress));
                        Projectile.velocity = RedeHelper.PolarVector(2, host.velocity.ToRotation() + MathHelper.PiOver2 * MathF.Cos(MathHelper.PiOver2 * progress));
                        LaserLength = LengthSetting(Projectile, endPoint);

                        if (!Owner.channel)
                        {
                            fire = true;
                            Projectile.friendly = true;
                            if (Timer2++ == 0)
                            {
                                if (progress == 1)
                                {
                                    LaserScale = 1.5f;
                                }
                                else
                                    LaserScale = 1.2f;
                            }
                            if (Timer2 > 50)
                            {
                                LaserOpacity *= 0.8f;
                                LaserScale *= 0.8f;

                            }
                            if (Timer2 >= 60)
                                Projectile.Kill();
                        }
                        break;
                }
            }
            LaserScale = MathHelper.Clamp(LaserScale, 0.1f, 2f);
            if (progress == 1f && !charged && Num == 0)
            {
                charged = true;
                Owner.channel = false;

                Vector2 positionInWorld = Projectile.Center + Projectile.velocity * 2f;
                ParticleOrchestraSettings particleOrchestraSettings = default;
                particleOrchestraSettings.PositionInWorld = positionInWorld;
                ParticleOrchestraSettings settings = particleOrchestraSettings;
                ParticleOrchestrator.RequestParticleSpawn(false, ParticleOrchestraType.Excalibur, settings, Projectile.owner);
            }
        }
        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            target.AddBuff(BuffType<HolyFireDebuff>(), 300);

            Vector2 positionInWorld = Main.rand.NextVector2FromRectangle(target.Hitbox);
            ParticleOrchestraSettings particleOrchestraSettings = default;
            particleOrchestraSettings.PositionInWorld = positionInWorld;
            ParticleOrchestraSettings settings = particleOrchestraSettings;
            ParticleOrchestrator.RequestParticleSpawn(false, ParticleOrchestraType.Excalibur, settings, Projectile.owner);
        }

        #region Drawcode
        // The core function of drawing a Laser, you shouldn't need to touch this
        public void DrawLaser(Texture2D texture, Vector2 start, Vector2 unit, float rotation = 0f, float scale = 1f, float maxDist = 2000f, Color color = default, int transDist = 1)
        {
            float r = unit.ToRotation() + rotation;
            // Draws the Laser 'body'
            for (float i = transDist; i <= (maxDist * (1 / LaserScale)); i += LaserSegmentLength)
            {
                var origin = start + i * unit;
                Main.EntitySpriteDraw(texture, origin - Main.screenPosition + new Vector2(0, Projectile.gfxOffY),
                    new Rectangle((int)(LaserWidth * Frame), LaserEndSegmentLength, LaserWidth, LaserSegmentLength), color * 0.5f, r,
                    new Vector2(LaserWidth / 2, LaserSegmentLength / 2), scale, 0, 0);
            }
            // Draws the Laser 'base'
            Main.EntitySpriteDraw(texture, start + unit * (transDist - LaserEndSegmentLength) - Main.screenPosition + new Vector2(0, Projectile.gfxOffY),
                new Rectangle((int)(LaserWidth * Frame), 0, LaserWidth, LaserEndSegmentLength), color * 0.5f, r, new Vector2(LaserWidth / 2, LaserSegmentLength / 2), scale, 0, 0);
            // Draws the Laser 'end'
            Main.EntitySpriteDraw(texture, start + maxDist * (1 / scale) * unit - Main.screenPosition + new Vector2(0, Projectile.gfxOffY),
                new Rectangle((int)(LaserWidth * Frame), LaserSegmentLength + LaserEndSegmentLength, LaserWidth, LaserEndSegmentLength), color * 0.5f, r, new Vector2(LaserWidth / 2, LaserSegmentLength / 2), scale, 0, 0);
        }
        public void DrawLaser2(Texture2D texture, Vector2 start, Vector2 unit, float rotation = 0f, float scale = 1f, float maxDist = 1000f, Color color = default, int transDist = 1)
        {
            int sin = (int)(Math.Sin(Main.LocalPlayer.miscCounter) * 80f);
            color = new Color(255, 160 + sin, 40 + sin / 2);

            float r = unit.ToRotation() + rotation;
            // Draws the Laser 'body'
            for (float i = transDist; i <= (maxDist * (1 / LaserScale)); i += LaserSegmentLength)
            {
                var origin = start + i * unit;
                Main.EntitySpriteDraw(texture, origin - Main.screenPosition + new Vector2(0, Projectile.gfxOffY),
                    new Rectangle((int)(LaserWidth * Frame), LaserEndSegmentLength, LaserWidth, LaserSegmentLength), color, r,
                    new Vector2(LaserWidth / 2, LaserSegmentLength / 2), scale, 0, 0);
            }
            // Draws the Laser 'base'
            Main.EntitySpriteDraw(texture, start + unit * (transDist - LaserEndSegmentLength) - Main.screenPosition + new Vector2(0, Projectile.gfxOffY),
                new Rectangle((int)(LaserWidth * Frame), 0, LaserWidth, LaserEndSegmentLength), color, r, new Vector2(LaserWidth / 2, LaserSegmentLength / 2), scale, 0, 0);
            // Draws the Laser 'end'
            Main.EntitySpriteDraw(texture, start + maxDist * (1 / scale) * unit - Main.screenPosition + new Vector2(0, Projectile.gfxOffY),
                new Rectangle((int)(LaserWidth * Frame), LaserSegmentLength + LaserEndSegmentLength, LaserWidth, LaserEndSegmentLength), color, r, new Vector2(LaserWidth / 2, LaserSegmentLength / 2), scale, 0, 0);
        }
        private float flareRot;
        public override bool PreDraw(ref Color lightColor)
        {
            Projectile host = Main.projectile[(int)HostIndex];

            Main.spriteBatch.End();
            Main.spriteBatch.BeginAdditive();

            flareRot += 0.1f;
            Texture2D flare = Request<Texture2D>("Redemption/Textures/WhiteFlare").Value;
            Rectangle rect = new(0, 0, flare.Width, flare.Height);
            Vector2 origin = new(flare.Width / 2, flare.Height / 2);
            Vector2 position = Projectile.Center + Vector2.UnitX.RotatedBy(Projectile.rotation) * LaserLength - Main.screenPosition;
            int sin = (int)(Math.Sin(Main.LocalPlayer.miscCounter) * 20f);
            Color color = new(255, 160 + sin / 2, 40 + sin / 2);
            float opacity = MathHelper.Clamp(progress * 5, 0, 1);
            float size = 1f;
            if (AITimer >= 2)
                size = 2f;

            if (AITimer >= 0)
            {
                if (!fire)
                    DrawLaser(TextureAssets.Projectile[Projectile.type].Value, Projectile.Center + (new Vector2(Projectile.width, 0).RotatedBy(Projectile.velocity.ToRotation()) * LaserScale), new Vector2(1f, 0).RotatedBy(Projectile.velocity.ToRotation()) * LaserScale, -1.57f, LaserScale, LaserLength - LaserSegmentLength * 2, Color.White * opacity, (int)FirstSegmentDrawDist);
                else
                {
                    DrawLaser(TextureAssets.Projectile[Projectile.type].Value, Projectile.Center + (new Vector2(Projectile.width, 0).RotatedBy(Projectile.velocity.ToRotation()) * LaserScale), new Vector2(1f, 0).RotatedBy(Projectile.velocity.ToRotation()) * LaserScale, -1.57f, LaserScale, LaserLength - LaserSegmentLength * 2, Color.White * LaserOpacity, (int)FirstSegmentDrawDist);
                    DrawLaser2(TextureAssets.Projectile[Projectile.type].Value, Projectile.Center + (new Vector2(Projectile.width, 0).RotatedBy(Projectile.velocity.ToRotation()) * LaserScale), new Vector2(1f, 0).RotatedBy(Projectile.velocity.ToRotation()) * LaserScale, -1.57f, LaserScale, LaserLength - LaserSegmentLength * 2, Color.White * LaserOpacity, (int)FirstSegmentDrawDist);
                }
            }
            if (fire)
            {
                Main.EntitySpriteDraw(flare, position, new Rectangle?(rect), color * LaserOpacity, flareRot, origin, size, SpriteEffects.None, 0);
                Main.EntitySpriteDraw(flare, position, new Rectangle?(rect), color * LaserOpacity, -flareRot, origin, size, SpriteEffects.None, 0);
                Main.EntitySpriteDraw(flare, position, new Rectangle?(rect), color * .4f * LaserOpacity, flareRot, origin, size + 1f, SpriteEffects.None, 0);
                Main.EntitySpriteDraw(flare, position, new Rectangle?(rect), color * .4f * LaserOpacity, -flareRot, origin, size + 1f, SpriteEffects.None, 0);
                Main.EntitySpriteDraw(flare, position, new Rectangle?(rect), color * .1f * LaserOpacity, flareRot, origin, size + 3f, SpriteEffects.None, 0);
                Main.EntitySpriteDraw(flare, position, new Rectangle?(rect), color * .1f * LaserOpacity, -flareRot, origin, size + 3f, SpriteEffects.None, 0);
            }
            Texture2D Glow = Request<Texture2D>("Redemption/Textures/WhiteGlow").Value;
            Rectangle rect2 = new(0, 0, Glow.Width, Glow.Height);
            Vector2 origin2 = new(Glow.Width / 2, Glow.Height / 2);
            float num = fire ? 3 : 1;
            Main.EntitySpriteDraw(Glow, host.Center + Vector2.UnitX.RotatedBy(Projectile.rotation) * 18 - Main.screenPosition, new Rectangle?(rect2), color * .3f * num * LaserOpacity, 0, origin2, 0.18f, SpriteEffects.None, 0);
            Main.EntitySpriteDraw(Glow, host.Center + Vector2.UnitX.RotatedBy(Projectile.rotation) * 12 - Main.screenPosition, new Rectangle?(rect2), color * .25f * num * LaserOpacity, 0, origin2, 0.18f, SpriteEffects.None, 0);
            Main.EntitySpriteDraw(Glow, host.Center + Vector2.UnitX.RotatedBy(Projectile.rotation) * 6 - Main.screenPosition, new Rectangle?(rect2), color * .2f * num * LaserOpacity, 0, origin2, 0.18f, SpriteEffects.None, 0);
            Main.EntitySpriteDraw(Glow, host.Center + Vector2.UnitX.RotatedBy(Projectile.rotation) * 3 - Main.screenPosition, new Rectangle?(rect2), color * .15f * num * LaserOpacity, 0, origin2, 0.18f, SpriteEffects.None, 0);
            Main.spriteBatch.End();
            Main.spriteBatch.BeginDefault();
            return false;
        }
        #endregion
    }
}
