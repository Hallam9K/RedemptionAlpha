using Microsoft.Xna.Framework.Graphics;
using ParticleLibrary.Utilities;
using Redemption.Base;
using Redemption.BaseExtension;
using Redemption.Core;
using Redemption.Dusts;
using Redemption.Effects.Trails;
using Redemption.Globals;
using Redemption.Globals.Players;
using Redemption.Globals.Projectiles;
using Redemption.Particles;
using Redemption.Rarities;
using System;
using System.Collections.Generic;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.Graphics.Shaders;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace Redemption.Items.Weapons.PostML.Ranged
{
    public class OmegaTechBlaster : ModItem
    {
        public override LocalizedText Tooltip => base.Tooltip.WithFormatArgs(ElementID.ThunderS);
        public override void SetStaticDefaults()
        {
            ItemID.Sets.ShimmerTransformToItem[Type] = ItemType<OmegaTechPistols>();

            ItemID.Sets.SkipsInitialUseSound[Item.type] = true;
            RedeGlowmask.AddGlowMask(Type, Texture + "_Glow");
            ElementID.ItemThunder[Type] = true;
        }
        public override void PostDrawInWorld(SpriteBatch spriteBatch, Color lightColor, Color alphaColor, float rotation, float scale, int whoAmI) => GlowmaskPlayer.DrawItemGlowMaskWorld(spriteBatch, Item, Request<Texture2D>(Texture + "_Glow").Value, rotation, scale);

        public override void SetDefaults()
        {
            Item.damage = 400;
            Item.DamageType = DamageClass.Ranged;
            Item.width = 62;
            Item.height = 28;
            Item.useTime = 6;
            Item.useAnimation = 6;
            Item.useStyle = ItemUseStyleID.Shoot;
            Item.noMelee = true;
            Item.noUseGraphic = true;
            Item.channel = true;
            Item.knockBack = 4;
            Item.value = Item.sellPrice(0, 30, 0, 0);
            Item.rare = RarityType<GirusRarity>();
            Item.UseSound = SoundID.Item36;
            Item.autoReuse = true;
            Item.shootSpeed = 5;
            Item.shoot = ProjectileID.PurificationPowder;
            Item.useAmmo = AmmoID.Bullet;
        }
        public int Count;
        public bool Charged;
        public bool Ready;
        public override void HoldItem(Player player)
        {
            Count = (int)MathHelper.Clamp(Count, 0, 50);
            if (Count >= 50 && !Ready)
            {
                SoundEngine.PlaySound(SoundID.Item117, player.position);
                Charged = true;
                Ready = true;
            }
            if (Ready)
                Count = 50;
        }
        public override bool CanConsumeAmmo(Item ammo, Player player) => player.ItemUsesThisAnimation != 0;
        public override bool AltFunctionUse(Player player) => Count >= 1;
        public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            if (player.altFunctionUse == 2 && Count >= 1 && EnergyPlayer.HasEnergy(player, 10))
            {
                Projectile.NewProjectile(source, position, velocity, ProjectileType<OmegaTechBlaster_Proj>(), damage, knockback, player.whoAmI, Count);
                EnergyPlayer.ConsumeEnergy(player, 10);
            }
            else
                Projectile.NewProjectile(source, position, velocity, ProjectileType<OmegaTechBlaster_Proj>(), damage, knockback, player.whoAmI);

            return false;
        }
        public override Vector2? HoldoutOffset()
        {
            return new Vector2(-4, 0);
        }
    }
    public class OmegaTechBlasterGlobal : GlobalProjectile //base code from slr, modified
    {
        public override bool InstancePerEntity => true;
        private Item itemSource;
        private bool isHit;
        public bool ShotFrom = false;
        public override void OnSpawn(Projectile projectile, IEntitySource source)
        {
            if (source is EntitySource_Parent proj)
            {
                if (proj.Entity is Projectile proj2 && proj2.ModProjectile is OmegaTechBlaster_Proj && proj2.owner == Main.myPlayer)
                    itemSource = Main.player[proj2.owner].HeldItem;
            }
        }
        public override void OnHitNPC(Projectile projectile, NPC target, NPC.HitInfo hit, int damageDone)
        {
            if (ShotFrom && itemSource != null && itemSource.ModItem is OmegaTechBlaster rifle)
                rifle.Count++;
            isHit = true;
        }
        public override void OnKill(Projectile projectile, int timeLeft)
        {
            if (!isHit && ShotFrom && itemSource != null && itemSource.ModItem is OmegaTechBlaster rifle)
                rifle.Count--;
        }
    }
    public class OmegaTechBlaster_Proj : TrueMeleeProjectile
    {
        private Player Owner => Main.player[Projectile.owner];

        private float offset;

        private float rotOffset;

        private float heatOpacity;

        private int bullet = 1;

        private int shotNum;

        private bool alt;

        public override bool ShouldUpdatePosition() => false;
        public override void SetStaticDefaults()
        {
            Main.projFrames[Projectile.type] = 3;
            ProjectileID.Sets.NeedsUUID[Projectile.type] = true;
        }
        public override void SetSafeDefaults()
        {
            Projectile.width = 62;
            Projectile.height = 28;
            Projectile.friendly = false;
            Projectile.hostile = false;
            Projectile.penetrate = -1;
            Projectile.DamageType = DamageClass.Ranged;
            Projectile.ignoreWater = true;
        }
        private int maxTime;
        public override void AI()
        {
            if (maxTime <= 0)
            {
                maxTime = Owner.TotalUseTime;
                if (Projectile.ai[0] == 0)
                    alt = false;
                else
                    alt = true;
            }

            if (alt)
                LaserHold();
            else
                RegularHold();
        }
        public void RegularHold()
        {
            Vector2 playerCenter = Owner.RotatedRelativePoint(Owner.MountedCenter);
            ProjHelper.HoldOutProjBasics(Projectile, Owner, playerCenter);
            Projectile.timeLeft = 2;
            Owner.ChangeDir(Projectile.direction);
            Owner.heldProj = Projectile.whoAmI;
            Owner.itemTime = 2;
            Owner.itemAnimation = 2;
            Owner.itemRotation = (float)Math.Atan2(Projectile.velocity.Y * Projectile.direction, Projectile.velocity.X * Projectile.direction);

            Vector2 gunPos = Projectile.Center + Projectile.velocity.SafeNormalize(default).RotatedBy(1.57f) * -4 * Projectile.direction + Projectile.velocity.SafeNormalize(default) * 20;

            maxTime = Owner.TotalUseTime;

            offset -= 5;
            rotOffset += 0.1f;
            if (Projectile.OwnedLocally)
            {
                if (Owner.HeldItem.ModItem is OmegaTechBlaster rifle)
                    heatOpacity = rifle.Count / 50f;

                if (!Owner.channel && Projectile.ai[0] is 0)
                    Projectile.Kill();
                else
                {
                    if (++Projectile.localAI[1] % maxTime == 0)
                    {
                        if (Owner.PickAmmo(Owner.HeldItem, out bullet, out float shootSpeed, out int weaponDamage, out float weaponKnockback, out int usedAmmoId, Main.rand.NextBool(3)))
                        {
                            Projectile.frame = 1;

                            offset = 15;

                            float increase = 1;
                            if (Owner.HeldItem.ModItem is OmegaTechBlaster rifle2)
                                increase = 1 + rifle2.Count * 0.01f;

                            Vector2 position = gunPos;
                            SoundEngine.PlaySound(SoundID.Item36.WithVolumeScale(.5f), Projectile.position);
                            Projectile proj = Projectile.NewProjectileDirect(Projectile.GetSource_FromThis(), position, Projectile.velocity.SafeNormalize(default) * shootSpeed, ProjectileType<OmegaTechBlaster_Bolt1>(), (int)(Projectile.damage * increase), Projectile.knockBack, Owner.whoAmI);
                            proj.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver2;
                            proj.GetGlobalProjectile<OmegaTechBlasterGlobal>().ShotFrom = true;
                            if (shotNum++ == 2)
                            {
                                shotNum = 0;
                                TripleShot();
                            }
                        }
                    }
                }
            }
            Vector2 v = RedeHelper.PolarVector(-26 + offset, Projectile.velocity.ToRotation());
            if (heatOpacity >= .5f)
            {
                int dustIndex = Dust.NewDust(Projectile.position - v, Projectile.width, Projectile.height, DustID.Smoke);
                Main.dust[dustIndex].noGravity = true;
                Main.dust[dustIndex].velocity.X = 0f;
                Main.dust[dustIndex].velocity.Y = -2f;
            }
            if (heatOpacity >= 1f)
            {
                int dustIndex = Dust.NewDust(Projectile.position - v, Projectile.width, Projectile.height, DustID.Torch, Scale: 2);
                Main.dust[dustIndex].noGravity = true;
                Main.dust[dustIndex].velocity.X = 0f;
                Main.dust[dustIndex].velocity.Y = -2f;
            }
            Projectile.Center = playerCenter;
            Projectile.spriteDirection = Projectile.direction;
            float num = 0;
            if (Projectile.spriteDirection == -1)
                num = MathHelper.Pi;
            Projectile.rotation = Projectile.velocity.ToRotation() + num;

            offset = MathHelper.Clamp(offset, 0, 20);
            rotOffset = MathHelper.Clamp(rotOffset, -1, 0);

            if (Projectile.frame != 0 && ++Projectile.frameCounter >= 4)
            {
                Projectile.frameCounter = 0;
                if (++Projectile.frame > 2)
                    Projectile.frame = 0;
            }
        }
        public void LaserHold()
        {
            Vector2 rrp = Owner.RotatedRelativePoint(Owner.MountedCenter);

            UpdatePlayerVisuals(Owner, rrp);

            if (Projectile.OwnedLocally)
            {
                UpdateAim(rrp, Owner.HeldItem.shootSpeed);

                bool stillInUse = !Owner.noItems && !Owner.CCed;

                if (stillInUse)
                {
                    FireBeams();
                }
                else
                {
                    ResetHeat();
                    Projectile.Kill();
                }
            }
            Projectile.timeLeft = 2;
        }
        private readonly float AimResponsiveness = 0.01f;
        private void UpdatePlayerVisuals(Player player, Vector2 playerHandPos)
        {
            Projectile.Center = playerHandPos;
            float num = 0;
            if (Projectile.spriteDirection == -1)
                num = MathHelper.Pi;
            Projectile.rotation = Projectile.velocity.ToRotation() + num;
            Projectile.spriteDirection = Projectile.direction;

            player.ChangeDir(Projectile.direction);
            player.heldProj = Projectile.whoAmI;
            player.itemTime = 2;
            player.itemAnimation = 2;
            player.itemRotation = (Projectile.velocity * Projectile.direction).ToRotation();
        }
        private void UpdateAim(Vector2 source, float speed)
        {
            Vector2 aim = Vector2.Normalize(Main.MouseWorld - source);
            if (aim.HasNaNs())
                aim = -Vector2.UnitY;

            aim = Vector2.Normalize(Vector2.Lerp(Vector2.Normalize(Projectile.velocity), aim, AimResponsiveness));
            aim *= speed;

            if (aim != Projectile.velocity)
                Projectile.netUpdate = true;
            Projectile.velocity = aim;
        }
        private void FireBeams()
        {
            offset = 16;
            Vector2 beamVelocity = Vector2.Normalize(Projectile.velocity);
            if (beamVelocity.HasNaNs())
                beamVelocity = -Vector2.UnitY;

            int uuid = Projectile.GetByUUID(Projectile.owner, Projectile.whoAmI);

            float damageBonus = 1 + Projectile.ai[0] / 100;
            int damage = (int)(Projectile.damage * damageBonus);
            float knockback = Projectile.knockBack;

            Vector2 v = RedeHelper.PolarVector(-26, Projectile.velocity.ToRotation());

            int dustIndex = Dust.NewDust(Projectile.position - v, Projectile.width, Projectile.height, DustID.Smoke);
            Main.dust[dustIndex].noGravity = true;
            Main.dust[dustIndex].velocity.X = 0f;
            Main.dust[dustIndex].velocity.Y = -2f;

            int dustIndex2 = Dust.NewDust(Projectile.position - v, Projectile.width, Projectile.height, DustID.Torch, Scale: 2);
            Main.dust[dustIndex2].noGravity = true;
            Main.dust[dustIndex2].velocity.X = 0f;
            Main.dust[dustIndex2].velocity.Y = -2f;

            if (Projectile.ai[0] >= 50)
            {
                if (Projectile.ai[1]++ == 0)
                {
                    heatOpacity = 1.2f;
                    Projectile.NewProjectile(Projectile.GetSource_FromAI(), Projectile.Center, beamVelocity, ProjectileType<OmegaTechBlaster_BigLaser>(), damage * 5, knockback, Projectile.owner, uuid);
                }
                ResetHeat();
            }
            else
            {
                SoundEngine.PlaySound(SoundID.Item149, Owner.position);
                for (int i = 0; i < 8; i++)
                {
                    Projectile.NewProjectile(Projectile.GetSource_FromThis(), Projectile.Center, Vector2.Zero, ProjectileType<OmegaTechBlaster_Orbitals>(), damage, knockback, Projectile.owner, i, 0, Main.rand.NextFloat(0, 10));
                }
                ResetHeat();
                Projectile.Kill();
            }
            Projectile.netUpdate = true;
        }
        public void ResetHeat()
        {
            if (Owner.HeldItem.ModItem is OmegaTechBlaster rifle)
            {
                rifle.Count = 0;
                rifle.Charged = false;
                rifle.Ready = false;
            }
        }
        public void TripleShot()
        {
            if (!Main.dedServ)
                SoundEngine.PlaySound(CustomSounds.Gun1KS.WithVolumeScale(.5f), Projectile.position);

            float increase = 1;
            if (Owner.HeldItem.ModItem is OmegaTechBlaster rifle2)
                increase = 1 + rifle2.Count * 0.01f;

            float numberProjectiles = 3;
            float rotation = MathHelper.ToRadians(10);
            Vector2 gunPos = Projectile.Center + Projectile.velocity.SafeNormalize(default).RotatedBy(1.57f) * -4 * Projectile.direction + Projectile.velocity.SafeNormalize(default) * 20;
            for (int i = 0; i < numberProjectiles; i++)
            {
                Vector2 perturbedSpeed = Projectile.velocity.RotatedBy(MathHelper.Lerp(-rotation, rotation, i / (numberProjectiles - 1)));
                Projectile.NewProjectile(Projectile.GetSource_FromAI(), gunPos, perturbedSpeed * 12, ProjectileType<OmegaTechBlaster_Bolt2>(), (int)(Projectile.damage / 1.5f * increase), Projectile.knockBack, Owner.whoAmI);
            }
            for (int j = 0; j < 4; j++)
            {
                float randomRotation = Main.rand.NextFloat(-0.75f, 0.75f);
                float randomVel = Main.rand.NextFloat(1.5f, 3);
                RedeParticleManager.CreateSpeedParticle(gunPos, Projectile.velocity.RotatedBy(randomRotation) * randomVel * 8, 1, Color.Salmon.WithAlpha(0));
            }
        }
        public override bool PreDraw(ref Color lightColor)
        {
            SpriteEffects spriteEffects = Projectile.spriteDirection == 1 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;
            Texture2D texture = TextureAssets.Projectile[Projectile.type].Value;
            Rectangle rect = texture.Frame(1, 3, 0, Projectile.frame);
            Vector2 drawOrigin = new Vector2(rect.Size().X * (Owner.direction == 1 ? 0.1f : 0.9f), rect.Size().Y * 0.5f);
            Vector2 shake = RedeHelper.Spread(heatOpacity);
            Vector2 v = RedeHelper.PolarVector(-2 + offset, Projectile.velocity.ToRotation()) + shake;
            Vector2 pos = Projectile.Center - v;
            int shader = ContentSamples.CommonlyUsedContentSamples.ColorOnlyShaderIndex;

            Main.EntitySpriteDraw(texture, pos - Main.screenPosition, rect, Projectile.GetAlpha(lightColor), Projectile.rotation + (rotOffset * Projectile.spriteDirection), drawOrigin, Projectile.scale, spriteEffects, 0);

            Main.spriteBatch.End();
            Main.spriteBatch.BeginAdditive();
            GameShaders.Armor.ApplySecondary(shader, Main.LocalPlayer);

            Main.EntitySpriteDraw(texture, pos + RedeHelper.Spread(heatOpacity) - Main.screenPosition, rect, Projectile.GetAlpha(Color.Orange) * (heatOpacity / 2), Projectile.rotation + (rotOffset * Projectile.spriteDirection), drawOrigin, Projectile.scale, spriteEffects, 0);

            Main.spriteBatch.End();
            Main.spriteBatch.BeginDefault(true);
            return false;
        }
    }
    public class OmegaTechBlaster_Bolt1 : ModProjectile
    {
        public override string Texture => "Redemption/NPCs/Bosses/OmegaSlayer/OS_Bullet";
        public override void SetStaticDefaults()
        {
            Main.projFrames[Projectile.type] = 6;
            ElementID.ProjThunder[Type] = true;
        }
        public override void SetDefaults()
        {
            Projectile.width = 20;
            Projectile.height = 20;
            Projectile.friendly = true;
            Projectile.hostile = false;
            Projectile.tileCollide = true;
            Projectile.penetrate = -1;
            Projectile.timeLeft = 600;
            Projectile.extraUpdates = 2;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = -1;
        }
        public override void AI()
        {
            if (fakeTimer > 0)
            {
                FakeKill();
                return;
            }
            if (++Projectile.frameCounter >= 3)
            {
                Projectile.frameCounter = 0;
                if (++Projectile.frame > 5)
                {
                    Projectile.frame = 0;
                }
            }
            Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver2;
            if (Projectile.localAI[0]++ == 0)
                Projectile.velocity *= 3;
            if (Projectile.localAI[0] > 2)
                Projectile.alpha = 0;
            Lighting.AddLight(Projectile.Center, 1, 0, 0);
        }
        public override bool TileCollideStyle(ref int width, ref int height, ref bool fallThrough, ref Vector2 hitboxCenterFrac)
        {
            width = height = 4;
            return true;
        }
        public override bool OnTileCollide(Vector2 oldVelocity)
        {
            FakeKill();
            Collision.HitTiles(Projectile.position, oldVelocity, Projectile.width / 2, Projectile.height / 2);
            return false;
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            Player Player = Main.player[Projectile.owner];
            for (int i = 0; i < 3; i++)
            {
                float randomRotation = Main.rand.NextFloat(-0.6f, 0.6f);
                float randomVel = Main.rand.NextFloat(2f, 3f);
                Vector2 direction = Player.Center.DirectionTo(target.Center);
                Vector2 position = Projectile.Center + Main.rand.NextVector2Square(-5, 5);
                Vector2 velocity = direction.RotatedBy(randomRotation) * randomVel * 5;
                RedeParticleManager.CreateSpeedParticle(position, velocity, 1, Color.Salmon.WithAlpha(0));

                int dust = Dust.NewDust(position, Projectile.width, Projectile.height, DustID.Firework_Red, velocity.X, velocity.Y, Scale: 1);
                Main.dust[dust].velocity *= .7f;
                Main.dust[dust].noGravity = true;
            }
        }
        private int fakeTimer;
        private void FakeKill()
        {
            if (fakeTimer == 0)
            {
                for (int i = 0; i < 8; i++)
                {
                    int dust = Dust.NewDust(Projectile.Center, 2, 2, DustType<GlowDust>());
                    Main.dust[dust].noGravity = true;
                    Main.dust[dust].velocity *= .2f;
                    Color dustColor = new(206, 57, 42) { A = 0 };
                    Main.dust[dust].color = dustColor;
                }
            }
            Projectile.alpha = 255;
            Projectile.friendly = false;
            Projectile.hostile = false;
            Projectile.velocity *= 0.1f;
            Projectile.timeLeft = 2;
            Projectile.tileCollide = false;
            if (fakeTimer++ >= NUMPOINTS)
                Projectile.Kill();
        }
        private readonly int NUMPOINTS = 6;
        public Color baseColor = new(206, 57, 42, 0);
        public Color endColor = new(201, 103, 88, 0);
        public Color edgeColor = new(248, 103, 88, 0);
        private List<Vector2> cache;
        private List<Vector2> cache2;
        private DanTrail trail;
        private DanTrail trail2;
        private readonly float thickness = 4f;
        public override bool PreDraw(ref Color lightColor)
        {
            if (!Main.dedServ && !Main.gamePaused)
            {
                TrailHelper.ManageBasicCaches(ref cache, ref cache2, NUMPOINTS, Projectile.Center);
                TrailHelper.ManageBasicTrail(RedeGraphics.Instance.Primitives, cache, cache2, ref trail, ref trail2, Projectile.Center + Projectile.velocity, baseColor, endColor, edgeColor, thickness);
            }
            Main.spriteBatch.End();
            Effect effect = Terraria.Graphics.Effects.Filters.Scene["MoR:GlowTrailShader"]?.GetShader().Shader;

            Matrix world = Matrix.CreateTranslation(-Main.screenPosition.Vec3());
            Matrix view = Main.GameViewMatrix.ZoomMatrix;
            Matrix projection = Matrix.CreateOrthographicOffCenter(0, Main.screenWidth, Main.screenHeight, 0, -1, 1);

            effect.Parameters["transformMatrix"]?.SetValue(world * view * projection);
            effect.Parameters["sampleTexture"]?.SetValue(Request<Texture2D>("Redemption/Textures/Trails/Trail_4").Value);
            effect.Parameters["time"]?.SetValue(Main.GameUpdateCount * 0.05f);
            effect.Parameters["repeats"]?.SetValue(1f);

            trail?.Render(effect);
            trail2?.Render(effect);

            Main.spriteBatch.BeginDefault();
            return true;
        }

        public override void PostDraw(Color lightColor)
        {
            Main.spriteBatch.End();
            Main.spriteBatch.BeginAdditive();

            Texture2D flare = TextureAssets.Projectile[Projectile.type].Value;
            Rectangle rect = flare.Frame(1, 6);
            Vector2 origin = rect.Size() / 2f;
            Vector2 position = Projectile.Center - Main.screenPosition;
            Color colour = new(248, 103, 88);

            Main.EntitySpriteDraw(flare, position, flare.Frame(1, 6, 0, Projectile.frame), Projectile.GetAlpha(colour), Projectile.rotation, origin, 0.75f, SpriteEffects.None, 0);
            Main.EntitySpriteDraw(flare, position, flare.Frame(1, 6, 0, Projectile.frame), Projectile.GetAlpha(colour) * 0.4f, Projectile.rotation, origin, 1, SpriteEffects.None, 0);

            Main.spriteBatch.End();
            Main.spriteBatch.BeginDefault();
        }
    }
    public class OmegaTechBlaster_Bolt2 : ModProjectile
    {
        public override string Texture => "Redemption/NPCs/Bosses/OmegaSlayer/OS_RifleBolt";
        public override void SetStaticDefaults()
        {
            Main.projFrames[Projectile.type] = 4;
            ElementID.ProjThunder[Type] = true;
        }
        public override void SetDefaults()
        {
            Projectile.width = 20;
            Projectile.height = 20;
            Projectile.friendly = true;
            Projectile.hostile = false;
            Projectile.tileCollide = true;
            Projectile.penetrate = 2;
            Projectile.timeLeft = 600;
            Projectile.extraUpdates = 2;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = -1;
        }
        public override void AI()
        {
            if (fakeTimer > 0)
            {
                FakeKill();
                return;
            }
            if (++Projectile.frameCounter >= 3)
            {
                Projectile.frameCounter = 0;
                if (++Projectile.frame > 3)
                {
                    Projectile.frame = 0;
                }
            }
            Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver2;
            Lighting.AddLight(Projectile.Center, 1, 0, 0);
        }
        public override bool TileCollideStyle(ref int width, ref int height, ref bool fallThrough, ref Vector2 hitboxCenterFrac)
        {
            width = height = 4;
            return true;
        }
        public override bool OnTileCollide(Vector2 oldVelocity)
        {
            FakeKill();
            Collision.HitTiles(Projectile.position, oldVelocity, Projectile.width / 2, Projectile.height / 2);
            return false;
        }
        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            FakeKill();
        }
        public override void OnKill(int timeLeft)
        {
            if (fakeTimer > 0)
                return;
            for (int i = 0; i < 8; i++)
            {
                int dust = Dust.NewDust(Projectile.Center, 2, 2, DustType<GlowDust>());
                Main.dust[dust].noGravity = true;
                Main.dust[dust].velocity *= .2f;
                Color dustColor = new(206, 57, 42) { A = 0 };
                Main.dust[dust].color = dustColor;
            }
        }
        private int fakeTimer;
        private void FakeKill()
        {
            if (fakeTimer == 0)
            {
                for (int i = 0; i < 8; i++)
                {
                    int dust = Dust.NewDust(Projectile.Center, 2, 2, DustType<GlowDust>());
                    Main.dust[dust].noGravity = true;
                    Main.dust[dust].velocity *= .2f;
                    Color dustColor = new(206, 57, 42) { A = 0 };
                    Main.dust[dust].color = dustColor;
                }
            }
            Projectile.alpha = 255;
            Projectile.friendly = false;
            Projectile.hostile = false;
            Projectile.velocity *= 0.2f;
            Projectile.timeLeft = 2;
            Projectile.tileCollide = false;
            if (fakeTimer++ >= NUMPOINTS)
                Projectile.Kill();
        }
        private readonly int NUMPOINTS = 10;
        private readonly float thickness = 7f;
        public Color baseColor = new Color(206, 57, 42, 100);
        public Color endColor = new Color(255, 29, 29, 0);
        public Color edgeColor = new Color(106, 16, 16, 0);
        private List<Vector2> cache;
        private List<Vector2> cache2;
        private DanTrail trail;
        private DanTrail trail2;
        public override bool PreDraw(ref Color lightColor)
        {
            if (!Main.dedServ && !Main.gamePaused)
            {
                TrailHelper.ManageBasicCaches(ref cache, ref cache2, NUMPOINTS, Projectile.Center);
                TrailHelper.ManageBasicTrail(RedeGraphics.Instance.Primitives, cache, cache2, ref trail, ref trail2, Projectile.Center + Projectile.velocity, baseColor, endColor, edgeColor, thickness);
            }
            Main.spriteBatch.End();
            Effect effect = Terraria.Graphics.Effects.Filters.Scene["MoR:GlowTrailShader"]?.GetShader().Shader;

            Matrix world = Matrix.CreateTranslation(-Main.screenPosition.Vec3());
            Matrix view = Main.GameViewMatrix.ZoomMatrix;
            Matrix projection = Matrix.CreateOrthographicOffCenter(0, Main.screenWidth, Main.screenHeight, 0, -1, 1);

            effect.Parameters["transformMatrix"]?.SetValue(world * view * projection);
            effect.Parameters["sampleTexture"]?.SetValue(Request<Texture2D>("Redemption/Textures/Trails/StreakLightning").Value);
            effect.Parameters["time"]?.SetValue(Main.GameUpdateCount * 0.1f);
            effect.Parameters["repeats"]?.SetValue(1f);

            trail?.Render(effect);
            trail2?.Render(effect);
            Main.spriteBatch.BeginAdditive();

            Texture2D flare = TextureAssets.Projectile[Projectile.type].Value;
            Rectangle rect = flare.Frame(1, 4);
            Vector2 origin = rect.Size() / 2f;
            Vector2 position = Projectile.Center - Main.screenPosition;
            Color colour = new(248, 103, 88);

            Main.EntitySpriteDraw(flare, position, flare.Frame(1, 4, 0, Projectile.frame), Projectile.GetAlpha(colour), Projectile.rotation, origin, 0.75f, SpriteEffects.None, 0);
            Main.EntitySpriteDraw(flare, position, flare.Frame(1, 4, 0, Projectile.frame), Projectile.GetAlpha(colour) * 0.4f, Projectile.rotation, origin, 1, SpriteEffects.None, 0);

            Main.spriteBatch.End();
            Main.spriteBatch.BeginDefault();
            return true;
        }
    }
    public class OmegaTechBlaster_BigLaser : LaserProjectile
    {
        public override string Texture => "Redemption/NPCs/Bosses/Obliterator/OmegaMegaBeam";
        private new readonly float FirstSegmentDrawDist = 20;
        public override void SetSafeStaticDefaults()
        {
            ElementID.ProjThunder[Type] = true;
        }
        public override void SetSafeDefaults()
        {
            Projectile.width = 156;
            Projectile.height = 156;
            Projectile.friendly = false;
            Projectile.hostile = false;
            Projectile.penetrate = -1;
            Projectile.tileCollide = false;
            Projectile.timeLeft = 150;
            LaserScale = 1;
            LaserSegmentLength = 96;
            LaserWidth = 156;
            LaserEndSegmentLength = 96;
            MaxLaserLength = 1920;
            maxLaserFrames = 3;
            StopsOnTiles = false;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = 10;
        }
        private ref float HostIndex => ref Projectile.ai[0];
        public override void AI()
        {
            Projectile host = Main.projectile[(int)HostIndex];
            Player player = Main.player[Projectile.owner];
            if (player.noItems || player.CCed || player.dead || !player.active)
                Projectile.Kill();

            Vector2 gunPos = host.Center + RedeHelper.PolarVector(21 * host.spriteDirection, host.rotation) + RedeHelper.PolarVector(-6, host.rotation + MathHelper.PiOver2);
            Projectile.Center = gunPos;
            Projectile.velocity = RedeHelper.PolarVector(2, host.velocity.ToRotation());
            Projectile.rotation = Projectile.velocity.ToRotation();

            #region Beginning And End Effects
            if (AITimer == 0)
            {
                if (!Main.dedServ)
                    SoundEngine.PlaySound(CustomSounds.MegaLaser, Projectile.position);
                LaserScale = 0.05f;
            }

            EnergyPlayer.ConsumeEnergy(player, 1);

            if (AITimer == 48)
                SoundEngine.PlaySound(SoundID.Zombie104, Projectile.position);

            if (AITimer <= 48)
            {
                for (int k = 0; k < 3; k++)
                {
                    Vector2 vector;
                    double angle = Main.rand.NextDouble() * 2d * Math.PI;
                    vector.X = (float)(Math.Sin(angle) * 100);
                    vector.Y = (float)(Math.Cos(angle) * 100);
                    Dust dust = Main.dust[Dust.NewDust(Projectile.Center + vector, 2, 2, DustType<GlowDust>())];
                    dust.noGravity = true;
                    Color dustColor = new(Color.Red.R, Color.Red.G, Color.Red.B) { A = 0 };
                    dust.color = dustColor;
                    dust.velocity = dust.position.DirectionTo(player.Center) * 10f;
                }
            }
            else
            {
                player.RedemptionScreen().ScreenShakeIntensity += 2;
                float randomRotation = Main.rand.NextFloat(-1.5f, 1.5f);
                float randomVel = Main.rand.NextFloat(1.5f, 3);
                Vector2 position = Projectile.Center + host.velocity * 4;
                RedeParticleManager.CreateSpeedParticle(position, -Projectile.velocity.RotatedBy(randomRotation) * randomVel * 5, 1, Color.Salmon.WithAlpha(0));
                RedeParticleManager.CreateSpeedParticle(position + Main.rand.NextVector2Square(-70, 70), Projectile.velocity * randomVel * 25, 1, Color.Salmon.WithAlpha(0));
            }

            if (AITimer > 48 && AITimer <= 60)
            {
                Projectile.friendly = true;
                LaserScale += 0.09f;
            }
            else if (Projectile.timeLeft < 10)
            {
                if (Projectile.timeLeft > 10)
                    Projectile.timeLeft = 10;
                Projectile.friendly = false;
                LaserScale -= 0.1f;
            }

            LaserScale = MathHelper.Clamp(LaserScale, 0.1f, 1);
            Projectile.rotation = Projectile.velocity.ToRotation();
            Projectile.velocity = Vector2.Normalize(Projectile.velocity);

            #endregion

            LaserLength = MaxLaserLength;
            ++Projectile.frameCounter;
            if (Projectile.frameCounter >= LaserFrameDelay)
            {
                Projectile.frameCounter = 0;
                Frame++;
                if (Frame >= maxLaserFrames)
                {
                    Frame = 0;
                }
            }
            ++AITimer;
        }
        public override void OnKill(int timeLeft)
        {
            Projectile host = Main.projectile[(int)HostIndex];
            host.Kill();
        }
        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
        }
        #region Drawcode
        public void DrawLaser(Texture2D texture, Vector2 start, Vector2 unit, float rotation = 0f, float scale = 1f, float maxDist = 2000f, Color color = default, int transDist = 1)
        {
            float pulse = BaseUtility.MultiLerp(Main.LocalPlayer.miscCounter % 100 / 100f, 1.2f, 1.4f, 1.2f, 1.4f, 1.2f);
            float r = unit.ToRotation() + rotation;
            // Draws the Laser 'body'
            for (float i = transDist; i <= (maxDist * (1 / LaserScale)); i += LaserSegmentLength)
            {
                var origin = start + i * unit;
                Main.EntitySpriteDraw(texture, origin - Main.screenPosition + new Vector2(0, Projectile.gfxOffY),
                    new Rectangle((int)(LaserWidth * Frame), LaserEndSegmentLength, LaserWidth, LaserSegmentLength), color, r,
                    new Vector2(LaserWidth / 2, LaserSegmentLength / 2), scale, 0, 0);

                Main.EntitySpriteDraw(texture, origin - Main.screenPosition + new Vector2(0, Projectile.gfxOffY),
                    new Rectangle((int)(LaserWidth * Frame), LaserEndSegmentLength, LaserWidth, LaserSegmentLength), color * 0.5f, r,
                    new Vector2(LaserWidth / 2, LaserSegmentLength / 2), scale * new Vector2(pulse, 1), 0, 0);
            }
            // Draws the Laser 'base'
            Main.EntitySpriteDraw(texture, start + unit * (transDist - LaserEndSegmentLength) - Main.screenPosition + new Vector2(0, Projectile.gfxOffY),
                new Rectangle((int)(LaserWidth * Frame), 0, LaserWidth, LaserEndSegmentLength), color, r, new Vector2(LaserWidth / 2, LaserSegmentLength / 2), scale, 0, 0);
            // Draws the Laser 'end'
            Main.EntitySpriteDraw(texture, start + maxDist * (1 / scale) * unit - Main.screenPosition + new Vector2(0, Projectile.gfxOffY),
                new Rectangle((int)(LaserWidth * Frame), LaserSegmentLength + LaserEndSegmentLength, LaserWidth, LaserEndSegmentLength), color, r, new Vector2(LaserWidth / 2, LaserSegmentLength / 2), scale, 0, 0);

            // Draws the Laser 'base'
            Main.EntitySpriteDraw(texture, start + unit * (transDist - LaserEndSegmentLength) - Main.screenPosition + new Vector2(0, Projectile.gfxOffY),
                new Rectangle((int)(LaserWidth * Frame), 0, LaserWidth, LaserEndSegmentLength), color * 0.5f, r, new Vector2(LaserWidth / 2, LaserSegmentLength / 2), scale * new Vector2(pulse, 1), 0, 0);
            // Draws the Laser 'end'
            Main.EntitySpriteDraw(texture, start + maxDist * (1 / scale) * unit - Main.screenPosition + new Vector2(0, Projectile.gfxOffY),
                new Rectangle((int)(LaserWidth * Frame), LaserSegmentLength + LaserEndSegmentLength, LaserWidth, LaserEndSegmentLength), color * 0.5f, r, new Vector2(LaserWidth / 2, LaserSegmentLength / 2), scale * new Vector2(pulse, 1), 0, 0);
        }
        public override bool PreDraw(ref Color lightColor)
        {
            int shader = GameShaders.Armor.GetShaderIdFromItemId(ItemID.SolarDye);

            Main.spriteBatch.End();
            Main.spriteBatch.BeginAdditive(true);
            GameShaders.Armor.ApplySecondary(shader, Main.LocalPlayer, null);

            DrawLaser(TextureAssets.Projectile[Projectile.type].Value, Projectile.Center + (new Vector2(Projectile.width, 0).RotatedBy(Projectile.rotation) * LaserScale), new Vector2(1f, 0).RotatedBy(Projectile.rotation) * LaserScale, -1.57f, LaserScale, LaserLength, Projectile.GetAlpha(Color.White), (int)FirstSegmentDrawDist);

            Main.spriteBatch.End();
            Main.spriteBatch.BeginDefault();
            return false;
        }
        #endregion
    }
    public class OmegaTechBlaster_Orbitals : ModProjectile
    {
        public override string Texture => "Redemption/NPCs/Bosses/Obliterator/OmegaPlasmaBall";
        public override void SetStaticDefaults()
        {
            Main.projFrames[Projectile.type] = 4;
            ElementID.ProjThunder[Type] = true;
        }
        public override void SetDefaults()
        {
            Projectile.width = 48;
            Projectile.height = 48;
            Projectile.aiStyle = -1;
            Projectile.friendly = true;
            Projectile.hostile = false;
            Projectile.penetrate = -1;
            Projectile.tileCollide = false;
            Projectile.timeLeft = 240;
            Projectile.alpha = 100;
            Projectile.DamageType = DamageClass.Ranged;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = 30;
        }
        public ref float Flag => ref Projectile.ai[0];
        public ref float Timer => ref Projectile.ai[1];
        Player Player => Main.player[Projectile.owner];
        public override void AI()
        {
            if (Player.noItems || Player.CCed || Player.dead || !Player.active)
                Projectile.Kill();

            if (Player.ownedProjectileCounts[ProjectileType<OmegaTechBlaster_Orbitals>()] > 8 && Timer > 1)
                Projectile.Kill();

            if (++Projectile.frameCounter >= 3)
            {
                Projectile.frameCounter = 0;
                if (++Projectile.frame >= 4)
                    Projectile.frame = 0;
            }
            Projectile.Center = Player.Center + RedeHelper.PolarVector(120, MathHelper.ToRadians(Flag * 45 + Timer));

            NPC target = null;
            if (RedeHelper.ClosestNPC(ref target, 600, Projectile.Center))
            {
                if (Projectile.ai[2]++ >= 20 && Projectile.OwnedLocally)
                {
                    Vector2 direction = Projectile.Center.DirectionTo(target.Center);
                    SoundEngine.PlaySound(SoundID.Item115 with { Volume = .5f }, Projectile.position);
                    Projectile.NewProjectile(Projectile.GetSource_FromAI(), Projectile.Center, direction, ProjectileType<OmegaTechBlaster_HitscanLaser>(), Projectile.damage, Projectile.knockBack, Projectile.owner, target.whoAmI, Projectile.whoAmI);
                    BaseAI.DamageNPC(target, Projectile.damage, Projectile.knockBack, Projectile, crit: RedeHelper.HeldItemCrit(Projectile));
                    Projectile.ai[2] = 0;
                }
            }
            Timer++;
        }
        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            float angle = (target.Center - Projectile.Center).ToRotation();
            float randomRotation = Main.rand.NextFloat(-0.3f, 0.3f);
            float randomVel = Main.rand.NextFloat(1f, 3f);
            Vector2 direction = Projectile.Center.DirectionTo(target.Center);
            Vector2 position = target.Center + RedeHelper.PolarVector(30, angle);
            RedeParticleManager.CreateSpeedParticle(position, direction.RotatedBy(randomRotation) * randomVel * 5, 1, Color.Salmon.WithAlpha(0));
        }
        public override void OnKill(int timeLeft)
        {
            for (int i = 0; i < 8; i++)
            {
                int dust = Dust.NewDust(Projectile.Center + Projectile.velocity - Vector2.One, 1, 1, DustType<GlowDust>(), 0, 0, 0, default, 1.3f);
                Main.dust[dust].noGravity = true;
                Main.dust[dust].velocity *= 0;
                Color dustColor = Color.Red with { A = 0 };
                Main.dust[dust].color = dustColor;
            }
        }
        private float drawTimer;
        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D texture = TextureAssets.Projectile[Projectile.type].Value;
            int height = texture.Height / 4;
            int y = height * Projectile.frame;
            Vector2 position = Projectile.Center - Main.screenPosition;
            Rectangle rect = new(0, y, texture.Width, height);
            Vector2 origin = new(texture.Width / 2f, height / 2f);

            RedeDraw.DrawTreasureBagEffect(Main.spriteBatch, texture, ref drawTimer, position, new Rectangle?(rect), RedeColor.RedPulse * 0.3f, Projectile.rotation, origin, Projectile.scale);
            Main.EntitySpriteDraw(texture, position, new Rectangle?(rect), Projectile.GetAlpha(Color.White with { A = 0 }), Projectile.rotation, origin, Projectile.scale, SpriteEffects.None, 0);
            return false;
        }
    }
    public class OmegaTechBlaster_HitscanLaser : ModProjectile
    {
        public override string Texture => "Terraria/Images/Projectile_536";
        public override void SetDefaults()
        {
            Projectile.width = 20;
            Projectile.height = 20;
            Projectile.penetrate = -1;
            Projectile.hostile = false;
            Projectile.friendly = false;
            Projectile.tileCollide = false;
            Projectile.ignoreWater = true;
            Projectile.timeLeft = 100;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = -1;
        }
        Vector2 pos;
        private float progress;
        public override void AI()
        {
            Projectile proj = Main.projectile[(int)Projectile.ai[1]];
            Projectile.Center = proj.Center;
            if (Projectile.localAI[0] == 0)
            {
                pos = Main.npc[(int)Projectile.ai[0]].Center;
            }
            Projectile.alpha += 15;
            progress = 1 - Projectile.Opacity;

            if (Projectile.alpha >= 255)
                Projectile.Kill();
        }
        public override bool PreDraw(ref Color lightColor)
        {
            Player player = Main.player[Projectile.owner];
            SpriteEffects dir = SpriteEffects.None;
            Vector2 startPos = Vector2.Lerp(Projectile.Center, pos, -0.05f + 0.2f * progress);
            Vector2 endPos = Vector2.Lerp(Projectile.Center, pos, 1f + 0.2f * progress);
            float num5 = Utils.Remap(progress, 0f, 0.2f, 0f, 1f) * Utils.Remap(progress, 0.2f, 1f, 1f, 0f);

            Texture2D value3 = TextureAssets.Extra[ExtrasID.SharpTears].Value;
            Vector2 origin = value3.Size() / 2f;
            Color color = Color.Salmon with { A = 0 };
            float rotation = startPos.DirectionTo(endPos).ToRotation() + 1.57f;
            float dist = startPos.Distance(endPos);
            if (player.gravDir < 0f)
            {
                rotation -= (float)Math.PI / 2f * Projectile.spriteDirection;
            }
            for (float num7 = 0f; num7 <= 1f; num7 += MathHelper.Clamp(1 / dist, 0.01f, 0.5f))
            {
                Vector2 drawPos = Vector2.Lerp(startPos, endPos, num7);
                Main.EntitySpriteDraw(value3, drawPos - Main.screenPosition, null, color * num5 * 0.75f, rotation, origin, new Vector2(num5 * 0.5f, num5 * 1.5f) * Projectile.scale, dir);
            }
            return false;
        }
    }
}