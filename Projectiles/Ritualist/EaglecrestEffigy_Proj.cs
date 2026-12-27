using log4net.Appender;
using Microsoft.Xna.Framework.Graphics;
using ParticleLibrary.Utilities;
using Redemption.Base;
using Redemption.BaseExtension;
using Redemption.Buffs.NPCBuffs;
using Redemption.DamageClasses;
using Redemption.Dusts;
using Redemption.Globals;
using Redemption.Globals.Projectiles;
using Redemption.Items.Weapons.PreHM.Melee;
using Redemption.NPCs.Kingdom;
using Redemption.Projectiles.Minions;
using Redemption.Textures;
using ReLogic.Content;
using System;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.Projectiles.Ritualist
{
    public class EaglecrestEffigy_Proj : ModProjectile
    {
        private ref float Timer => ref Projectile.ai[0];
        private ref float Level => ref Projectile.ai[1];
        private ref float AttackState => ref Projectile.ai[2];
        private Player Owner => Main.player[Projectile.owner];
        private Entity targetEntity;
        private NPC markedNPC;
        private Vector2 targetPos;
        public override void SetStaticDefaults()
        {
            ElementID.ProjEarth[Type] = true;
            ElementID.ProjArcane[Type] = true;
            Main.projFrames[Projectile.type] = 8;
        }
        public override void SetDefaults()
        {
            Projectile.DamageType = GetInstance<RitualistClass>();
            Projectile.width = 42;
            Projectile.height = 54;
            Projectile.hostile = false;
            Projectile.friendly = false;
            Projectile.tileCollide = true;
            Projectile.penetrate = 1;
            Projectile.timeLeft = 1200;
        }
        public override void AI()
        {
            if (Timer == 0)
            {
                float steps = Projectile.Center.Distance(Owner.Center) / 8;
                for (int i = 0; i < steps; i++)
                {
                    Dust dust = Dust.NewDustDirect(Vector2.Lerp(Projectile.Center, Owner.Center, i / steps), 2, 2, DustID.Sandnado, Scale: 2);
                    dust.velocity = -Owner.DirectionTo(dust.position) * 2;
                    dust.noGravity = true;
                }

                for (int i = 0; i < 20; i++)
                {
                    int dust = Dust.NewDust(Projectile.position, Projectile.width, Projectile.height, DustID.Sandnado, 0, 0, Scale: 2);
                    Main.dust[dust].noGravity = true;
                }
            }
            if (Projectile.velocity.Y == 0)
            {
                Projectile.rotation.SlowRotation(0, (float)Math.PI / 10);
                Projectile.frameCounter++;
                if (Projectile.frameCounter >= 5)
                {
                    Projectile.frameCounter = 0;
                    Projectile.frame++;

                    if (Projectile.frame >= Main.projFrames[Projectile.type])
                        Projectile.frame = 0;
                }
            }
            else
            {
                Projectile.rotation += Projectile.velocity.X * 0.07f;
                Projectile.frame = 0;
            }

            if (AttackState is 0 or 1)
            {
                FindTarget();
                Projectile.LookAtEntity(targetEntity);
                DefaultMovement(Projectile, targetEntity.Center - Vector2.UnitY * 10, 0.2f, 10, 18, 18, Projectile.Center.Y - targetEntity.Center.Y > 0 && MathF.Abs(Projectile.Center.X - targetEntity.Center.X) < 100, targetEntity);
            }
            if (AttackState is 1)
            {
                if (BaseAI.HitTileOnSide(Projectile, 3, false))
                {
                    Projectile.velocity = RedeHelper.GetArcVel(Projectile, targetPos, 0.5f, 25, 500, 12);
                    AttackState = 2;
                }
            }
            if (AttackState is 2)
            {
                Projectile.friendly = true;
                Projectile.timeLeft = 2;
                Projectile.velocity.Y += 0.4f;
            }

            if (Level >= 2 && Timer % 40 == 0 && Main.rand.NextBool(2) && targetEntity is NPC targetNPC)
            {
                Vector2 shootPos = Projectile.Center + RedeHelper.OffsetWithRotation(Projectile, 5, -9);
                Vector2 shootVel = RedeHelper.PolarVector(8, (targetNPC.Center - Projectile.Center).ToRotation());

                for (int i = 0; i < 10; i++)
                {
                    int dust = Dust.NewDust(shootPos - new Vector2(4), 8, 8, DustID.Torch);
                    Main.dust[dust].noGravity = true;
                    Main.dust[dust].velocity += shootVel;
                    dust = Dust.NewDust(shootPos - new Vector2(4), 8, 8, DustID.Sandnado);
                    Main.dust[dust].noGravity = true;
                    Main.dust[dust].velocity += shootVel;
                }

                SoundEngine.PlaySound(SoundID.Item109.WithPitchOffset(.5f), Projectile.position);
                Projectile.NewProjectile(Projectile.GetSource_FromAI(), shootPos, shootVel, ProjectileType<RockpileBolt_Proj>(), Projectile.damage / 3, Projectile.knockBack / 2, Projectile.owner);
                flareOpacity = 1;
            }

            if (Level >= 3)
            {
                if (Timer % 20 is 0 && Projectile.OwnedLocally)
                    Projectile.NewProjectile(Projectile.GetSource_FromAI(), Projectile.Center, Vector2.Zero, ProjectileType<EaglecrestEffigy_Spark>(),
                        Projectile.damage / 3, 0, Projectile.owner);

                if (Main.rand.NextBool(5))
                {
                    DustHelper.DrawParticleElectricity(new Vector2(Projectile.position.X, Projectile.position.Y + Main.rand.Next(0, Projectile.height)), new Vector2(Projectile.TopRight.X, Projectile.TopRight.Y + Main.rand.Next(0, Projectile.height)), .5f, 10, 0.2f, 1);
                    DustHelper.DrawParticleElectricity(new Vector2(Projectile.TopRight.X, Projectile.TopRight.Y + Main.rand.Next(0, Projectile.height)), new Vector2(Projectile.position.X, Projectile.position.Y + Main.rand.Next(0, Projectile.height)), .5f, 10, 0.2f, 1);
                }
            }
            Timer++;
            flareOpacity -= .06f;
        }
        public override bool OnTileCollide(Vector2 oldVelocity)
        {
            return AttackState is 2 && Projectile.velocity.Y is 0;
        }
        public override bool TileCollideStyle(ref int width, ref int height, ref bool fallThrough, ref Vector2 hitboxCenterFrac)
        {
            width = 42;
            height = 54;

            if (Projectile.Center.Y < targetEntity.Center.Y - 10)
                fallThrough = true;
            else
                fallThrough = false;

            return true;
        }
        public override void OnKill(int timeLeft)
        {
            SoundEngine.PlaySound(SoundID.NPCHit41, Projectile.position);

            for (int i = 0; i < 25; i++)
            {
                int dustIndex2 = Dust.NewDust(Projectile.position + Projectile.velocity, Projectile.width, Projectile.height, DustID.Stone);
                Main.dust[dustIndex2].velocity *= 4f;
            }
            for (int i = 0; i < 2; i++)
                Gore.NewGore(Projectile.GetSource_FromThis(), Projectile.position, Projectile.velocity, Find<ModGore>("Redemption/EaglecrestRockpileGore" + (i + 1)).Type, 1);

            if (Level >= 1 && Projectile.OwnedLocally)
            {
                for (int i = 0; i < 3; i++)
                {
                    Projectile.NewProjectile(Projectile.GetSource_FromAI(), Projectile.Center, RedeHelper.SpreadUp(7), ProjectileType<EaglecrestEffigy_Pebble>(),
                        Projectile.damage / 4, 1, Projectile.owner);
                }
            }
            if (Level >= 3 && Main.rand.NextBool(3))
            {
                Player player = Main.player[Projectile.owner];
                if (Projectile.DistanceSQ(player.Center) < 800 * 800)
                    player.RedemptionScreen().ScreenShakeIntensity += 5;

                SoundEngine.PlaySound(SoundID.DD2_MonkStaffGroundImpact, Projectile.position);
                for (int i = 0; i < 10; i++)
                    Dust.NewDust(Projectile.position, Projectile.width, Projectile.height, DustID.Stone,
                        -Projectile.velocity.X * 0.01f, -Projectile.velocity.Y * 0.6f, Scale: 2);
                for (int i = 0; i < 3; i++)
                    DustHelper.DrawParticleElectricity(Projectile.Center - new Vector2(0, 400), Projectile.Center, 2f, 30, 0.1f, 1);
                DustHelper.DrawCircle(Projectile.Center - new Vector2(0, 400), DustID.Sandnado, 1, 4, 4, 1, 3, nogravity: true);

                if (!Main.dedServ)
                    SoundEngine.PlaySound(CustomSounds.Thunderstrike.WithVolumeScale(.6f), Projectile.position);
                if (Projectile.OwnedLocally)
                {
                    int proj = Projectile.NewProjectile(Projectile.GetSource_FromAI(), Projectile.Center - new Vector2(0, 400), new Vector2(0, 5), ProjectileType<EaglecrestJavelin_Thunder>(), Projectile.damage / 2, 8, Projectile.owner);
                    Main.projectile[proj].DamageType = GetInstance<RitualistClass>();
                }
            }
        }

        float flareOpacity;
        public override bool PreDraw(ref Color lightColor)
        {
            var effects = Projectile.spriteDirection == -1 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;
            Asset<Texture2D> texture = TextureAssets.Projectile[Type];
            Rectangle rect = texture.Frame(1, 8, 0, Projectile.frame);
            Vector2 drawOrigin = rect.Size() * 0.5f;
            Main.EntitySpriteDraw(texture.Value, Projectile.Center + new Vector2(0, 3) - Main.screenPosition, rect, Projectile.GetAlpha(lightColor), Projectile.rotation, drawOrigin, Projectile.scale, effects, 0);

            if (flareOpacity > 0)
            {
                Asset<Texture2D> flare = CommonTextures.WhiteFlare;
                drawOrigin = flare.Size() / 2;
                Main.EntitySpriteDraw(flare.Value, Projectile.Center + new Vector2(0, 3) + RedeHelper.OffsetWithRotation(Projectile, 6, -9) - Main.screenPosition, null, Projectile.GetAlpha(Color.Orange.WithAlpha(0)) * flareOpacity, 0, drawOrigin, Projectile.scale, effects, 0);
                Main.EntitySpriteDraw(flare.Value, Projectile.Center + new Vector2(0, 3) + RedeHelper.OffsetWithRotation(Projectile, 6, -9) - Main.screenPosition, null, Projectile.GetAlpha(Color.Yellow.WithAlpha(0)) * flareOpacity, 0, drawOrigin, Projectile.scale / 2, effects, 0);
            }

            return false;
        }
        public void FindTarget()
        {
            if (RedeHelper.ClosestNPC(ref markedNPC, 800, Projectile.Center, false))
                targetEntity = markedNPC;
            else
                targetEntity = Owner;

            if (Timer > Main.rand.Next(16, 24) && RedeHelper.ClosestNPC(ref markedNPC, 300, Projectile.Center, false))
            {
                targetPos = markedNPC.Center;
                AttackState = 1;
            }
        }
        public void DefaultMovement(Projectile proj, Vector2 vector, float moveInterval, float moveSpeed, int maxJumpTilesX, int maxJumpTilesY, bool jumpUpPlatforms, Entity target = null, bool jumpUpToVector = true)
        {
            //if velocity is less than -1 or greater than 1...
            if (proj.velocity.X < -moveSpeed || proj.velocity.X > moveSpeed)
            {
                //...and proj is not falling or jumping, slow down x velocity.
                if (proj.velocity.Y == 0f)
                {
                    proj.velocity *= 0.8f;
                }
                else
                {
                    if ((proj.velocity.X < 0 && RedeHelper.RightOf(vector, proj.Center)) || (proj.velocity.X > 0 && RedeHelper.RightOf(proj.Center, vector)))
                        proj.velocity.X *= 0.95f;

                }
            }
            else if (
                proj.velocity.X < moveSpeed &&
                vector.X > proj.Center.X) //handles movement to the right. Clamps at velMaxX.
            {
                proj.velocity.X += moveInterval;
                if (proj.velocity.X > moveSpeed)
                {
                    proj.velocity.X = moveSpeed;
                }
            }
            else if (
                proj.velocity.X > -moveSpeed &&
                vector.X < proj.Center.X) //handles movement to the left. Clamps at -velMaxX.
            {
                proj.velocity.X -= moveInterval;
                if (proj.velocity.X < -moveSpeed)
                {
                    proj.velocity.X = -moveSpeed;
                }
            }
            BaseAI.WalkupHalfBricks(proj, ref proj.gfxOffY, ref Projectile.localAI[0]);
            Tile tileBelow = Framing.GetTileSafely((int)(proj.Bottom.X / 16f), (int)(proj.Bottom.Y / 16f));
            bool fallThrough = target.Center.Y > proj.Bottom.Y && (Main.tileSolidTop[tileBelow.TileType] || !Main.tileSolid[tileBelow.TileType]); //check if the target is below the minion and the below tile is a platform
            //if there's a solid floor under us...
            if (BaseAI.HitTileOnSide(proj, 3))
            {
                if (fallThrough) //go through platforms
                {
                    proj.velocity.Y += 0.35f;
                    proj.position.Y += proj.velocity.Y;
                }
                else
                {
                    int moveDirection = target.Center.X > proj.Center.X ? 1 : -1;
                    int moveDirectionY = target.Center.Y > proj.Center.Y ? 1 : -1;

                    //if the proj's velocity is going in the same direction as the proj's direction...
                    if (proj.velocity.X < 0f && proj.direction == -1 || proj.velocity.X > 0f && proj.direction == 1)
                    {
                        //...attempt to jump if needed.
                        Vector2 newVec = BaseAI.AttemptJump(proj.position, proj.velocity, proj.width, proj.height, moveDirection, moveDirectionY, maxJumpTilesX, maxJumpTilesY, moveSpeed, jumpUpPlatforms, target, jumpUpToVector, vector);
                        Collision.StepUp(ref proj.position, ref proj.velocity, proj.width, proj.height, ref proj.stepSpeed, ref proj.gfxOffY);
                        if (proj.tileCollide)
                        {
                            newVec = Collision.TileCollision(proj.position, newVec, proj.width, proj.height);
                            Vector4 slopeVec = Collision.SlopeCollision(proj.position, newVec, proj.width, proj.height);
                            proj.position = new Vector2(slopeVec.X, slopeVec.Y);
                            proj.velocity = new Vector2(slopeVec.Z, slopeVec.W);
                        }
                        if (proj.velocity != newVec)
                        {
                            proj.velocity = newVec;
                            proj.netUpdate = true;
                        }
                    }
                }
            }
            else
                proj.velocity.Y += 0.35f;
        }
    }
    public class EaglecrestEffigy_Spark : ModProjectile
    {
        public override string Texture => Redemption.EMPTY_TEXTURE;
        public override void SetStaticDefaults()
        {
            ElementID.ProjThunder[Type] = true;
            ElementID.ProjArcane[Type] = true;
        }
        public override void SetDefaults()
        {
            Projectile.DamageType = GetInstance<RitualistClass>();
            Projectile.width = 20;
            Projectile.height = 20;
            Projectile.hostile = false;
            Projectile.friendly = true;
            Projectile.tileCollide = true;
            Projectile.penetrate = -1;
            Projectile.alpha = 255;
            Projectile.timeLeft = 60;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = 10;
        }
        public override void AI()
        {
            if (Main.rand.NextBool(6))
            {
                for (int i = 0; i < 2; i++)
                    DustHelper.DrawParticleElectricity(Projectile.Center, Projectile.Center + RedeHelper.PolarVector(Main.rand.Next(20, 41), RedeHelper.RandomRotation()), .5f, 10, 0.2f, 1);
            }
        }
        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            target.AddBuff(BuffType<ElectrifiedDebuff>(), 300);
        }
    }
    public class EaglecrestEffigy_Pebble : ModProjectile
    {
        public override void SetStaticDefaults()
        {
            ProjectileID.Sets.TrailCacheLength[Projectile.type] = 3;
            ProjectileID.Sets.TrailingMode[Projectile.type] = 0;
            ElementID.ProjEarth[Type] = true;
            ElementID.ProjArcane[Type] = true;
        }
        public override void SetDefaults()
        {
            Projectile.DamageType = GetInstance<RitualistClass>();
            Projectile.width = 16;
            Projectile.height = 16;
            Projectile.penetrate = 2;
            Projectile.hostile = false;
            Projectile.friendly = true;
            Projectile.tileCollide = true;
            Projectile.ignoreWater = false;
            Projectile.timeLeft = 200;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = 20;
        }
        public override void AI()
        {
            Projectile.rotation += Projectile.velocity.X / 40 * Projectile.direction;
            Projectile.velocity.Y += 0.4f;
        }
        public override void OnKill(int timeLeft)
        {
            SoundEngine.PlaySound(SoundID.Dig, Projectile.position);
            for (int i = 0; i < 3; i++)
                Dust.NewDust(Projectile.position, Projectile.width, Projectile.height, DustID.Stone);
        }
        public override bool OnTileCollide(Vector2 oldVelocity)
        {
            Collision.HitTiles(Projectile.position, oldVelocity, Projectile.width, Projectile.height);
            return true;
        }
        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D texture = TextureAssets.Projectile[Projectile.type].Value;
            Vector2 drawOrigin = new(texture.Width / 2, Projectile.height / 2);
            for (int k = 0; k < Projectile.oldPos.Length; k++)
            {
                Vector2 drawPos = Projectile.oldPos[k] - Main.screenPosition + drawOrigin + new Vector2(0f, Projectile.gfxOffY);
                Color color = Projectile.GetAlpha(Color.Pink) * ((Projectile.oldPos.Length - k) / (float)Projectile.oldPos.Length);
                Main.EntitySpriteDraw(texture, drawPos, null, color, Projectile.rotation, drawOrigin, Projectile.scale, SpriteEffects.None, 0);
            }

            Main.EntitySpriteDraw(texture, Projectile.Center - Main.screenPosition, null, Projectile.GetAlpha(lightColor), Projectile.rotation, drawOrigin, Projectile.scale, SpriteEffects.None, 0);
            return false;
        }
    }
    public class RockpileBolt_Proj : ModProjectile
    {
        public override void SetStaticDefaults()
        {
            Main.projFrames[Projectile.type] = 2;
            ProjectileID.Sets.TrailCacheLength[Projectile.type] = 6;
            ProjectileID.Sets.TrailingMode[Projectile.type] = 0;
            ElementID.ProjArcane[Type] = true;
            ElementID.ProjFire[Type] = true;
        }
        public override void SetDefaults()
        {
            Projectile.DamageType = GetInstance<RitualistClass>();
            Projectile.width = 16;
            Projectile.height = 16;
            Projectile.friendly = true;
            Projectile.hostile = false;
            Projectile.penetrate = 1;
            Projectile.tileCollide = true;
            Projectile.timeLeft = 300;
            Projectile.extraUpdates = 2;
            Projectile.scale = .8f;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = 20;
        }
        public override void AI()
        {
            if (++Projectile.frameCounter >= 5)
            {
                Projectile.frameCounter = 0;
                if (++Projectile.frame >= 2)
                    Projectile.frame = 0;
            }

            if (Projectile.timeLeft < 200)
            {
                Projectile.scale -= .01f;
                if (Projectile.scale <= .1f)
                    Projectile.Kill();
            }

            Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver2;
            Lighting.AddLight(Projectile.Center, .7f * Projectile.Opacity, .5f * Projectile.Opacity, .3f * Projectile.Opacity);
        }
        public override void OnKill(int timeLeft)
        {
            for (int i = 0; i < 10; i++)
            {
                int d = Dust.NewDust(Projectile.position, Projectile.width, Projectile.height, DustID.Torch, -Projectile.velocity.X * 0.6f, -Projectile.velocity.Y * 0.6f);
                Main.dust[d].noGravity = true;
                d = Dust.NewDust(Projectile.position, Projectile.width, Projectile.height, DustID.Sandnado, -Projectile.velocity.X * 0.6f, -Projectile.velocity.Y * 0.6f);
                Main.dust[d].noGravity = true;
            }
        }
        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            if (Main.rand.NextBool(4))
                target.AddBuff(BuffID.OnFire, 120);
        }
        public override Color? GetAlpha(Color lightColor)
        {
            return Color.White with { A = 0 } * Projectile.Opacity;
        }
        public override bool PreDraw(ref Color lightColor)
        {
            Vector2 drawOrigin = new(TextureAssets.Projectile[Type].Value.Width * 0.5f, Projectile.height * 0.5f);
            for (int k = 0; k < Projectile.oldPos.Length; k++)
            {
                Vector2 drawPos = Projectile.oldPos[k] - Main.screenPosition + drawOrigin + new Vector2(0f, Projectile.gfxOffY);
                Color color = Projectile.GetAlpha(Color.Orange with { A = 0 }) * ((Projectile.oldPos.Length - k) / (float)Projectile.oldPos.Length);
                float scale = Projectile.scale * ((Projectile.oldPos.Length - k) / (float)Projectile.oldPos.Length);
                Main.EntitySpriteDraw(TextureAssets.Projectile[Type].Value, drawPos, null, color, Projectile.rotation, drawOrigin, scale, 0, 0);
            }
            return true;
        }
    }
}