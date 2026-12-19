using Microsoft.Xna.Framework.Graphics;
using Redemption.Base;
using Redemption.Buffs.Minions;
using Redemption.Dusts.Tiles;
using Redemption.Globals;
using ReLogic.Content;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.Projectiles.Minions
{
    public class RulgonParasite : ModProjectile
    {
        public override void SetStaticDefaults()
        {
            Main.projFrames[Projectile.type] = 7;
            Main.projPet[Projectile.type] = true;

            ProjectileID.Sets.MinionSacrificable[Projectile.type] = true;
            ProjectileID.Sets.CultistIsResistantTo[Projectile.type] = true;
            ProjectileID.Sets.MinionTargettingFeature[Projectile.type] = true;

            ElementID.ProjBlood[Type] = true;
            ElementID.ProjShadow[Type] = true;
            ElementID.ProjPsychic[Type] = true;
        }

        public override void SetDefaults()
        {
            Projectile.width = 36;
            Projectile.height = 36;
            Projectile.tileCollide = true;
            Projectile.decidesManualFallThrough = true;

            Projectile.friendly = true;
            Projectile.minion = true;
            Projectile.ignoreWater = true;
            Projectile.DamageType = DamageClass.Summon;
            Projectile.minionSlots = 1f;
            Projectile.penetrate = -1;
            Projectile.usesLocalNPCImmunity = true;
        }

        public override bool? CanCutTiles() => false;
        public override bool MinionContactDamage() => Projectile.frame == 1;
        public override bool? CanHitNPC(NPC target)
        {
            return target == npcInside || npcInside == null ? null : false;
        }

        private NPC npcInside;

        public override void AI()
        {
            Lighting.AddLight(Projectile.Center, .6f * (Projectile.ai[1] + 1), .1f * (Projectile.ai[1] + 1), .6f * (Projectile.ai[1] + 1));

            Target();
            Player projOwner = Main.player[Projectile.owner];

            if (!CheckActive(projOwner))
                return;

            if (Projectile.velocity.Y == 0)
            {
                Projectile.rotation = 0;
                if (Projectile.velocity.X >= -0.2f && Projectile.velocity.X <= 0.2f)
                {
                    Projectile.frameCounter = 0;
                    Projectile.frame = 0;
                }
                else
                {
                    if (Projectile.frame < 2)
                        Projectile.frame = 2;

                    Projectile.frameCounter++;
                    if (Projectile.frameCounter >= 4)
                    {
                        Projectile.frameCounter = 0;
                        Projectile.frame++;

                        if (Projectile.frame >= Main.projFrames[Projectile.type])
                            Projectile.frame = 2;
                    }
                }
            }
            else
            {
                Projectile.rotation += Projectile.velocity.X * 0.05f;
                Projectile.frame = 1;
            }

            if (npcInside != null && (!npcInside.active || npcInside.life <= 0 || !npcInside.Hitbox.Intersects(Projectile.Hitbox)))
                npcInside = null;

            if (npcInside != null)
            {
                Projectile.frame = 1;
                if (Projectile.ai[1] <= -0.9f)
                    Projectile.Center = npcInside.Center;
                else
                {
                    for (int i = 0; i < 4; i++)
                    {
                        int d = Dust.NewDust(Projectile.position, Projectile.width, Projectile.height, DustID.t_Slime, 0, 0, 0, new Color(69, 52, 79));
                        Main.dust[d].velocity *= .25f;
                        Main.dust[d].fadeIn = 120;
                    }
                    int d2 = Dust.NewDust(Projectile.position, Projectile.width, Projectile.height, DustID.t_Slime, 0, 0, 0, new Color(199, 45, 204));
                    Main.dust[d2].velocity *= .25f;

                    npcInside.HitEffect(dmg: 1);
                    Projectile.Move(npcInside.Center, 10, 1);
                }
                Projectile.ai[1] -= 0.05f;
            }
            else
            {
                Projectile.ai[1] += 0.05f;

                Projectile.localAI[0]--;
                Projectile.localAI[0] = MathHelper.Clamp(Projectile.localAI[0], 0, 30);
                if (Projectile.localAI[0] <= 0 && BaseAI.HitTileOnSide(Projectile, 3) && RedeHelper.ClosestNPC(ref target2, 600, Projectile.Center, false, projOwner.MinionAttackTargetNPC))
                {
                    Projectile.velocity += RedeHelper.GetArcVel(Projectile, target2.Center + (target2.velocity * 2), .4f, 40, maxXvel: 10);
                    Projectile.localAI[0] = 30;
                }

                if (Main.myPlayer == projOwner.whoAmI && Projectile.DistanceSQ(projOwner.Center) > 2000 * 2000)
                {
                    Projectile.position = projOwner.Center;
                    Projectile.velocity *= 0.1f;
                    Projectile.netUpdate = true;
                }

                BaseAI.AIMinionFighter(Projectile, ref Projectile.ai, projOwner, false, 16, 14, 30, 1400, 2000, 0.1f, 6, 10, (proj, owner) => { return target == projOwner ? null : target; });
            }
            Projectile.ai[1] = MathHelper.Clamp(Projectile.ai[1], -0.9f, 0);
        }

        private Entity target;
        private NPC target2;
        public void Target()
        {
            Player projOwner = Main.player[Projectile.owner];
            if (RedeHelper.ClosestNPC(ref target2, 600, Projectile.Center, false, projOwner.MinionAttackTargetNPC))
                target = target2;
            else
                target = projOwner;
        }

        private bool CheckActive(Player owner)
        {
            if (owner.dead || !owner.active)
            {
                owner.ClearBuff(BuffType<RulgonParasiteBuff>());

                return false;
            }

            if (owner.HasBuff(BuffType<RulgonParasiteBuff>()))
                Projectile.timeLeft = 2;

            return true;
        }
        public override void ModifyHitNPC(NPC target, ref NPC.HitModifiers modifiers)
        {
            if (target == npcInside)
            {
                modifiers.ArmorPenetration += 100;
                modifiers.DisableKnockback();
            }
        }
        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            Projectile.localNPCImmunity[target.whoAmI] = 20;
            target.immune[Projectile.owner] = 0;
            if (target == npcInside)
            {
                Projectile.localNPCImmunity[target.whoAmI] = 40;

                if (Main.rand.NextBool())
                    SoundEngine.PlaySound(SoundID.NPCHit13.WithPitchOffset(-.5f).WithVolumeScale(0.5f), Projectile.position);
                else
                    SoundEngine.PlaySound(SoundID.NPCHit18.WithPitchOffset(-.5f).WithVolumeScale(0.5f), Projectile.position);

                if (target.life <= 0)
                {
                    SoundEngine.PlaySound(SoundID.NPCDeath21.WithPitchOffset(-.5f).WithVolumeScale(0.5f), Projectile.position);
                    for (int i = 0; i < 60; i++)
                    {
                        int d = Dust.NewDust(Projectile.position, Projectile.width, Projectile.height, DustID.t_Slime, 0, 0, 0, new Color(69, 52, 79), Scale: Main.rand.NextFloat(1, 2));
                        Main.dust[d].velocity *= 2;
                        Main.dust[d].fadeIn = 120;
                    }
                    for (int i = 0; i < 30; i++)
                    {
                        int d2 = Dust.NewDust(Projectile.position, Projectile.width, Projectile.height, DustID.t_Slime, 0, 0, 0, new Color(199, 45, 204));
                        Main.dust[d2].velocity *= 2;
                    }
                }
            }

            if (npcInside == null && !NPCLists.Inorganic.Contains(target.type) && !NPCLists.Spirit.Contains(target.type))
            {
                if (target.lifeMax - 200 > damageDone)
                    SoundEngine.PlaySound(CustomSounds.BloodWard.WithPitchOffset(.5f).WithVolumeScale(0.5f), Projectile.position);
                npcInside = target;
            }
        }
        Asset<Texture2D> glow;
        public override bool PreDraw(ref Color lightColor)
        {
            Asset<Texture2D> texture = TextureAssets.Projectile[Type];
            glow ??= Request<Texture2D>(Texture + "_Glow");
            Rectangle rect = texture.Frame(1, 7, 0, Projectile.frame);
            Vector2 drawOrigin = rect.Size() / 2;
            var effects = Projectile.spriteDirection == 1 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;

            Main.EntitySpriteDraw(texture.Value, Projectile.Center + new Vector2(0, 3) - Main.screenPosition, rect, Projectile.GetAlpha(lightColor), Projectile.rotation, drawOrigin, Projectile.scale + Projectile.ai[1], effects, 0);
            Main.EntitySpriteDraw(glow.Value, Projectile.Center + new Vector2(0, 3) - Main.screenPosition, rect, Projectile.GetAlpha(RedeColor.COLOR_GLOWPULSE), Projectile.rotation, drawOrigin, Projectile.scale + Projectile.ai[1], effects, 0);
            return false;
        }
        public override bool OnTileCollide(Vector2 oldVelocity)
        {
            if (Projectile.penetrate == 0)
                Projectile.Kill();
            return false;
        }
    }
}