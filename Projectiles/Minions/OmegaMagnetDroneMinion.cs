using Microsoft.Xna.Framework.Graphics;
using ParticleLibrary.Utilities;
using Redemption.Base;
using Redemption.BaseExtension;
using Redemption.Buffs.Minions;
using Redemption.Dusts;
using Redemption.Globals;
using Redemption.Globals.Projectiles;
using Redemption.NPCs.Bosses.Obliterator;
using Redemption.Particles;
using Redemption.Textures;
using System;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.Projectiles.Minions
{
    public class OmegaMagnetDroneMinion : ModProjectile
    {
        public override void SetStaticDefaults()
        {
            Main.projFrames[Type] = 12;
            Main.projPet[Projectile.type] = true;

            ProjectileID.Sets.MinionSacrificable[Projectile.type] = true;
            ProjectileID.Sets.CultistIsResistantTo[Projectile.type] = true;
            ProjectileID.Sets.MinionTargettingFeature[Projectile.type] = true;
        }
        public override void SetDefaults()
        {
            Projectile.width = 14;
            Projectile.height = 78;
            Projectile.penetrate = -1;
            Projectile.minion = true;
            Projectile.DamageType = DamageClass.Summon;
            Projectile.hostile = false;
            Projectile.friendly = true;
            Projectile.tileCollide = false;
            Projectile.ignoreWater = true;
            Projectile.minionSlots = 1;
        }

        NPC target;
        private bool charged;
        public ref float Charge => ref Projectile.ai[2];
        private Player Owner => Main.player[Projectile.owner];
        public override void AI()
        {
            if (!CheckActive(Owner))
                return;

            ProjHelper.OverlapCheck(Projectile);

            if (Charge == 1)
            {
                if (RedeHelper.ClosestNPC(ref target, 900, Projectile.Center, true, Owner.MinionAttackTargetNPC))
                {
                    SoundEngine.PlaySound(SoundID.DD2_BetsyFireballShot, Projectile.position);

                    Vector2 startPos = Projectile.Center - Vector2.UnitY * 15;
                    Vector2 directionTo = startPos.DirectionTo(target.Center);
                    Projectile.NewProjectile(Projectile.GetSource_FromAI(), startPos + directionTo * 50, directionTo, ProjectileType<OmegaMagnetDrone_Beam>(), Projectile.damage, Projectile.knockBack, Owner.whoAmI, Projectile.whoAmI);
                }
            }
            Charge -= .02f;
            Charge = MathHelper.Max(Charge, 0);

            if (++Projectile.frameCounter >= 6)
            {
                Projectile.frameCounter = 0;
                if (++Projectile.frame >= 12)
                    Projectile.frame = 8;
            }

            Projectile.AI_GetMyGroupIndexAndFillBlackList(null, out int index, out int _);
            Vector2 DefaultPos = new Vector2(Owner.Center.X + (20 + index * 40) * -Owner.direction, Owner.Center.Y - 42);

            if (RedeHelper.ClosestNPC(ref target, 900, Projectile.Center, true, Owner.MinionAttackTargetNPC))
            {
                Vector2 startPos = Projectile.Center - Vector2.UnitY * 15;
                Vector2 directionTo = startPos.DirectionTo(target.Center);

                Projectile.rotation = SmoothRotation(Projectile.rotation, target);
                Projectile.LookAtEntity(target);

                if (Projectile.DistanceSQ(target.Center) >= 400 * 400 || !Collision.CanHitLine(Projectile.position, Projectile.width, Projectile.height, target.position, target.width, target.height))
                {
                    Projectile.Move(target.Center + Vector2.UnitY * 20, 20, 5);
                }
                else if (Projectile.DistanceSQ(target.Center) <= 100 * 100)
                {
                    Projectile.Move(target.Center + Vector2.UnitY * 20, 20, 5, false, true);
                }
                else
                    Projectile.velocity *= 0.98f;

                if (Projectile.ai[0]++ % 30 == 0 && Charge <= 0)
                {
                    Projectile.NewProjectile(Projectile.GetSource_FromAI(), startPos + directionTo * 20, directionTo * 10, ProjectileType<MagnetDrone_Laser>(), Projectile.damage, Projectile.knockBack, Owner.whoAmI);

                    RedeParticleManager.CreateImpactParticle(startPos + directionTo * 5, directionTo * 4, 0.2f, Color.Salmon, 8, -0.1f);
                    if (!Main.dedServ)
                        SoundEngine.PlaySound(CustomSounds.Laser1 with { Pitch = 0.3f, Volume = 0.5f }, Projectile.position);
                }
                Projectile.ai[1] = 1;
            }
            else
            {
                Projectile.rotation = 0;
                Projectile.ai[1] = 0;
                Projectile.Move(DefaultPos, 30, 10);
            }
            if (Projectile.OwnedLocally && Projectile.DistanceSQ(Owner.Center) > 2000 * 2000)
            {
                Projectile.position = Owner.Center;
                Projectile.velocity *= 0.1f;
                Projectile.netUpdate = true;
            }
        }
        private float SmoothRotation(float angle, NPC target)
        {
            float aim = target.Center.DirectionFrom(Projectile.Center).ToRotation() - MathHelper.PiOver2;
            aim = MathHelper.Lerp(angle, aim, 0.08f);
            angle = aim;
            return angle;
        }
        private bool CheckActive(Player owner)
        {
            if (owner.dead || !owner.active)
            {
                owner.ClearBuff(BuffType<OmegaMagnetDroneBuff>());
                return false;
            }
            if (owner.HasBuff(BuffType<OmegaMagnetDroneBuff>()))
                Projectile.timeLeft = 2;
            return true;
        }
        public override bool MinionContactDamage() => false;
        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D texture = TextureAssets.Projectile[Projectile.type].Value;
            Texture2D glow = Request<Texture2D>(Texture + "_Glow").Value;
            Rectangle rect = texture.Frame(1, 12, 0, Projectile.frame);
            Vector2 drawOrigin = rect.Size() / 2;
            var effects = Projectile.spriteDirection == -1 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;

            if (Charge > 0)
                DrawFlare();

            Main.EntitySpriteDraw(texture, Projectile.Center - Main.screenPosition, new Rectangle?(rect), Projectile.GetAlpha(lightColor), 0, drawOrigin, Projectile.scale, effects, 0);
            Main.EntitySpriteDraw(glow, Projectile.Center - Main.screenPosition, new Rectangle?(rect), Projectile.GetAlpha(Color.White), 0, drawOrigin, Projectile.scale, effects, 0);

            if (Charge > 0)
            {
                float scale = 1 + EaseFunction.EaseQuadIn.Ease(Charge);
                float opacity = BaseUtility.MultiLerp(Charge, 0, 1, 0);
                Main.EntitySpriteDraw(texture, Projectile.Center - Main.screenPosition, new Rectangle?(rect), Projectile.GetAlpha(new Color(255, 255, 255, 0)) * opacity, 0, drawOrigin, Projectile.scale * scale, effects, 0);
            }
            return false;
        }
        public void DrawFlare()
        {
            Texture2D flare = CommonTextures.BigFlare.Value;
            Rectangle rect = new(0, 0, flare.Width, flare.Height);
            Vector2 origin = new(flare.Width / 2, flare.Height / 2);
            Vector2 position = Projectile.Center - Vector2.UnitY * 15 - Main.screenPosition;
            Color col = Color.Salmon * Charge;
            Main.spriteBatch.End();
            Main.spriteBatch.BeginAdditive();

            Main.EntitySpriteDraw(flare, position, new Rectangle?(rect), Projectile.GetAlpha(col), 0, origin, 0.5f, SpriteEffects.None, 0);

            Main.spriteBatch.End();
            Main.spriteBatch.BeginDefault();
        }
    }
    public class OmegaMagnetDrone_WhipCollision : GlobalProjectile
    {
        public override bool InstancePerEntity => true;
        public override bool AppliesToEntity(Projectile entity, bool lateInstantiation)
        {
            return ProjectileID.Sets.IsAWhip[entity.type];
        }
        public override bool PreAI(Projectile projectile)
        {
            foreach (Projectile proj in Main.ActiveProjectiles)
            {
                if (!(proj.type == ProjectileType<OmegaMagnetDroneMinion>() && proj.ai[2] == 0))
                    continue;

                for (int n = 0; n < projectile.WhipPointsForCollision.Count; n++)
                {
                    var point = projectile.WhipPointsForCollision[n].ToPoint();
                    var myRect = new Rectangle(0, 0, projectile.width, projectile.height);
                    myRect.Location = new Point(point.X - myRect.Width / 2, point.Y - myRect.Height / 2);

                    if (myRect.Intersects(proj.Hitbox))
                    {
                        SoundEngine.PlaySound(SoundID.NPCHit34, proj.position);
                        proj.ai[2] = 1;
                        break;
                    }
                }
            }
            return base.PreAI(projectile);
        }
    }
    public class OmegaMagnetDrone_Beam : LaserProjectile
    {
        public override void SetSafeStaticDefaults()
        {
            ElementID.ProjFire[Type] = true;
            ProjectileID.Sets.MinionShot[Projectile.type] = true;
        }

        public override void SetSafeDefaults()
        {
            Projectile.friendly = true;
            Projectile.penetrate = -1;
            Projectile.tileCollide = false;
            Projectile.DamageType = DamageClass.Summon;
            Projectile.timeLeft = 60;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = 10;
            LaserWidth = 14;
            StopsOnTiles = false;
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            for (int i = 0; i < 3; i++)
            {
                int dust = Dust.NewDust(target.Center + Main.rand.NextVector2Square(-2, 2), 1, 1, DustType<GlowDust>(), 0, 0, 0, default, 1f);
                Main.dust[dust].noGravity = true;
                Main.dust[dust].velocity *= 0;
                Color dustColor = new(255, 176, 70) { A = 0 };
                Main.dust[dust].color = dustColor;
            }
        }
        public void MakeParticle()
        {
            float randomVel = Main.rand.NextFloat(1.5f, 3) * 10;
            Vector2 direction = Projectile.velocity.RotateRandom(0);
            Vector2 position = Projectile.Center + direction * randomVel * 1;
            RedeParticleManager.CreateAdditiveGlowParticle(position, direction, new(1, 0.25f), Color.Salmon, 12);
            RedeParticleManager.CreateAdditiveGlowParticle(position, direction, new(1, 0.25f), Color.Salmon, 12);
            RedeParticleManager.CreateAdditiveGlowParticle(position, direction, new(1, 0.25f), Color.Salmon, 12);
            RedeParticleManager.CreateAdditiveGlowParticle(position, direction, new(1, 0.25f), Color.Salmon, 12);
        }
        public override void AI()
        {
            Player player = Main.player[Projectile.owner];
            Projectile host = Main.projectile[(int)Projectile.ai[0]];
            player.heldProj = host.whoAmI;
            Projectile.rotation = host.rotation + MathHelper.PiOver2;
            Projectile.velocity = RedeHelper.PolarVector(1f, Projectile.rotation);

            if (host.ai[1] == 0)
                Projectile.Kill();

            #region Beginning And End Effects
            if (AITimer == 0)
                LaserScale = 0.1f;
            else
                Projectile.Center = host.Center - Vector2.UnitY * 15;

            if (AITimer <= 10)
            {
                LaserScale += 0.12f;
            }
            else if (Projectile.timeLeft < 10 || !player.active)
            {
                if (Projectile.timeLeft > 10)
                {
                    Projectile.timeLeft = 10;
                }
                LaserScale -= 0.2f;
            }
            #endregion

            LaserLength = MaxLaserLength;
            ++AITimer;
            if (Main.myPlayer != player.whoAmI)
                CheckHits();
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
        public override bool PreDraw(ref Color lightColor)
        {
            Main.spriteBatch.End();
            Main.spriteBatch.BeginAdditive();

            DrawLaser(TextureAssets.Projectile[Projectile.type].Value, Projectile.Center + (new Vector2(Projectile.width, 0).RotatedBy(Projectile.rotation) * LaserScale), new Vector2(1f, 0).RotatedBy(Projectile.rotation) * LaserScale, -1.57f, LaserScale, LaserLength - LaserSegmentLength * 2, Color.White, (int)FirstSegmentDrawDist);

            Main.spriteBatch.End();
            Main.spriteBatch.BeginDefault();
            return false;
        }
        #endregion
    }
    public class MagnetDrone_Laser : OO_Laser
    {
        public override string Texture => "Redemption/NPCs/Bosses/Obliterator/OO_Laser";
        public override void SetStaticDefaults()
        {
            ProjectileID.Sets.MinionShot[Projectile.type] = true;
            ProjectileID.Sets.DontCancelChannelOnKill[Type] = true;
            Main.projFrames[Projectile.type] = 8;
        }
        public override void SetDefaults()
        {
            base.SetDefaults();
            Projectile.DamageType = DamageClass.Summon;
            Projectile.friendly = true;
            Projectile.hostile = false;
            Projectile.penetrate = 1;
            Projectile.timeLeft = 120;
            Projectile.extraUpdates = 1;
            Projectile.Redemption().friendlyHostile = false;
        }
    }
}
