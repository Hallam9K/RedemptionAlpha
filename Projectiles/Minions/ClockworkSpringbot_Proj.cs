using Microsoft.Xna.Framework.Graphics;
using Redemption.Base;
using Redemption.Buffs.Minions;
using Redemption.Dusts;
using Redemption.Globals;
using Redemption.Particles;
using Redemption.Textures;
using ReLogic.Content;
using System;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.GameContent.Drawing;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.Projectiles.Minions
{
    public class ClockworkSpringbot_Proj : ModProjectile
    {
        public override void SetStaticDefaults()
        {
            Main.projFrames[Projectile.type] = 17;
            Main.projPet[Projectile.type] = true;

            ProjectileID.Sets.CultistIsResistantTo[Projectile.type] = true;
            ProjectileID.Sets.MinionTargettingFeature[Projectile.type] = true;
        }

        public override void SetDefaults()
        {
            Projectile.width = 32;
            Projectile.height = 48;
            Projectile.tileCollide = true;
            Projectile.decidesManualFallThrough = true;

            Projectile.friendly = true;
            Projectile.minion = true;
            Projectile.ignoreWater = true;
            Projectile.DamageType = DamageClass.Summon;
            Projectile.minionSlots = 0f;
            Projectile.penetrate = -1;
            Projectile.usesLocalNPCImmunity = true;
        }
        public override bool? CanCutTiles() => false;

        public ref float AITimer => ref Projectile.localAI[1];
        private float ArmRotation;
        private float SawbladeRotation;
        private int BowFrame;
        public override void AI()
        {
            Target();
            Player projOwner = Main.player[Projectile.owner];
            if (!CheckActive(projOwner))
                return;

            if (Projectile.timeLeft <= 1)
            {
                Projectile.GetGlobalProjectile<ElementalProjectile>().OverrideElement[ElementID.Explosive] = ElementID.AddElement;

                RedeHelper.NPCRadiusDamage(Projectile.Center, 300, Projectile, Projectile.damage * 3, Projectile.knockBack * 2, 0);
                SoundEngine.PlaySound(SoundID.DD2_ExplosiveTrapExplode, Projectile.position);
                RedeDraw.SpawnExplosion(Projectile.Center, Color.Orange, scale: 2f);
                if (Main.netMode != NetmodeID.Server)
                {
                    for (int g = 0; g < 20; g++)
                    {
                        int goreIndex = Gore.NewGore(Projectile.GetSource_FromThis(), Projectile.Center, default, Main.rand.Next(61, 64));
                        Main.gore[goreIndex].velocity *= Main.rand.NextFloat(2f, 4f);
                    }
                    for (int g = 0; g < 15; g++)
                    {
                        int goreIndex = Gore.NewGore(Projectile.GetSource_FromThis(), Projectile.Center, default, Main.rand.Next(61, 64));
                        Main.gore[goreIndex].velocity.X *= .1f;
                        Main.gore[goreIndex].velocity.Y -= 3;
                        Main.gore[goreIndex].velocity *= Main.rand.NextFloat(2f, 4f);
                    }
                }
            }

            Projectile.rotation = Projectile.velocity.X * 0.05f;
            if (Projectile.velocity.X >= -0.1f && Projectile.velocity.X <= 0.1f)
            {
                if (++Projectile.frameCounter >= 10)
                {
                    Projectile.frameCounter = 0;
                    if (++Projectile.frame >= 4)
                        Projectile.frame = 0;
                }
            }
            else
            {
                if (Projectile.frame < 4)
                    Projectile.frame = 4;
                Projectile.frameCounter += (int)Projectile.velocity.X;
                if (Projectile.frameCounter is >= 8 or <= -8)
                {
                    if (Projectile.velocity.Y == 0)
                    {
                        for (int i = 0; i < 5; i++)
                        {
                            int d = Dust.NewDust(Projectile.Bottom + Projectile.velocity, 2, 2, DustType<DustSpark>(),
                                -Projectile.velocity.X, -Projectile.velocity.Y, 0, new Color(255, 230, 60) * 0.8f, Scale: 1);
                            Main.dust[d].velocity.Y *= .5f;
                            Main.dust[d].noGravity = true;
                        }
                    }
                    Projectile.frameCounter = 0;
                    if (++Projectile.frame >= 17)
                    {
                        if (Projectile.velocity.Y == 0)
                            SoundEngine.PlaySound(SoundID.Item22.WithPitchOffset(.5f + (Math.Abs(Projectile.velocity.X) / 10)).WithVolumeScale(.2f), Projectile.Bottom);

                        Projectile.frame = 4;
                    }
                }
            }

            switch (Projectile.ai[2])
            {
                default:
                    if (AITimer == 0 && RedeHelper.ClosestNPC(ref target2, 60, Projectile.Center, false, projOwner.MinionAttackTargetNPC))
                    {
                        SoundEngine.PlaySound(SoundID.Item1.WithPitchOffset(.3f), Projectile.position);
                        AITimer = 1;
                    }
                    if (AITimer > 0)
                    {
                        // Sword rotates
                        if (AITimer++ <= 11)
                        {
                            flareIntensity = MathHelper.Lerp(.5f, 0, EaseFunction.EaseQuadInOut.Ease((AITimer - 1) / 10f));
                            ArmRotation = MathHelper.Lerp(-3f * Projectile.spriteDirection, MathHelper.ToRadians(100 * Projectile.spriteDirection), EaseFunction.EaseQuinticOut.Ease((AITimer - 1) / 10f));
                        }
                        if (AITimer >= 2 && AITimer < 6)
                        {
                            Vector2 pos = Projectile.Center + new Vector2(0f, 19 + Projectile.gfxOffY);
                            Vector2 pos2 = pos + RedeHelper.OffsetWithRotation(Projectile, 7, -26);
                            Vector2 swordCenter = pos2 + RedeHelper.OffsetWithRotation(ArmRotation, 18 * Projectile.spriteDirection, 4);

                            Rectangle slashRect = new((int)swordCenter.X - 20, (int)swordCenter.Y - 14, 40, 28);

                            foreach (NPC npc in Main.ActiveNPCs)
                            {
                                if (!npc.active || npc.friendly || npc.dontTakeDamage)
                                    continue;

                                if (Projectile.localNPCImmunity[npc.whoAmI] > 0 || !npc.Hitbox.Intersects(slashRect))
                                    continue;

                                int hitDirection = npc.RightOfDir(Projectile);
                                BaseAI.DamageNPC(npc, Projectile.damage, Projectile.knockBack, hitDirection, Projectile);
                                Projectile.localNPCImmunity[npc.whoAmI] = 10;
                            }
                        }
                        if (AITimer > 11)
                        {
                            ArmRotation = 0;
                            AITimer = 0;
                        }
                    }
                    break;
                case SAW:
                    SawbladeRotation += 0.4f * Projectile.spriteDirection;
                    if (RedeHelper.ClosestNPC(ref target2, 1000, Projectile.Center, false, projOwner.MinionAttackTargetNPC))
                    {
                        Vector2 diff = Projectile.Center - target.Center;
                        ArmRotation = diff.ToRotation() + (Projectile.spriteDirection == 1 ? MathHelper.Pi : 0);

                        Vector2 pos = Projectile.Center + new Vector2(0f, 19 + Projectile.gfxOffY);
                        Vector2 pos2 = pos + RedeHelper.OffsetWithRotation(Projectile, 7, -26);
                        Vector2 sawCenter = pos2 + RedeHelper.OffsetWithRotation(ArmRotation, 25 * Projectile.spriteDirection, 13);

                        Rectangle slashRect = new((int)sawCenter.X - 20, (int)sawCenter.Y - 20, 40, 40);

                        foreach (NPC npc in Main.ActiveNPCs)
                        {
                            if (!npc.active || npc.friendly || npc.dontTakeDamage)
                                continue;

                            if (Projectile.localNPCImmunity[npc.whoAmI] > 0 || !npc.Hitbox.Intersects(slashRect))
                                continue;

                            int hitDirection = npc.RightOfDir(Projectile);
                            BaseAI.DamageNPC(npc, Projectile.damage, Projectile.knockBack, hitDirection, Projectile);
                            Projectile.velocity.X *= .8f;
                            Projectile.localNPCImmunity[npc.whoAmI] = 2;
                        }
                    }
                    else
                    {
                        ArmRotation = 0;
                    }
                    break;
                case BOW:
                    if (RedeHelper.ClosestNPC(ref target2, 1800, Projectile.Center, false, projOwner.MinionAttackTargetNPC))
                    {
                        Vector2 diff = Projectile.Center - target.Center;
                        ArmRotation = diff.ToRotation() + (Projectile.spriteDirection == 1 ? MathHelper.Pi : 0);

                        if (AITimer++ >= 60 && AITimer % 6 == 0)
                        {
                            SoundEngine.PlaySound(SoundID.Item89.WithPitchOffset(1f), Projectile.position);
                            Projectile.NewProjectile(Projectile.GetSource_FromAI(), Projectile.Center, RedeHelper.PolarVector(8, (target.Center - Projectile.Center).ToRotation()), ProjectileType<ClockworkSpringbot_Bolt>(), Projectile.damage, Projectile.knockBack, projOwner.whoAmI);
                            Projectile.velocity.X -= Main.rand.NextFloat() * Projectile.spriteDirection;

                            BowFrame = 2;
                        }
                        if (BowFrame > 0 && AITimer % 5 == 0)
                            BowFrame--;

                        if (AITimer > 90)
                        {
                            AITimer = 0;
                        }
                    }
                    else
                    {
                        BowFrame = 0;
                        ArmRotation = 0;
                    }
                    break;
            }
            if (Main.myPlayer == projOwner.whoAmI && Projectile.DistanceSQ(projOwner.Center) > 2000 * 2000)
            {
                Projectile.position = projOwner.Center;
                Projectile.velocity *= 0.1f;
                Projectile.netUpdate = true;
            }
            if (Projectile.ai[2] == BOW)
            {
                Projectile.LookAtEntity(target);
                BaseAI.AIMinionPigmy(Projectile, ref Projectile.ai, projOwner, false, 20, 30, 80, 1800, 1800, 2000, 0.2f, 14, 24, (proj, owner) => { return target == projOwner ? null : target; });
            }
            else
            {
                BaseAI.AIMinionFighter(Projectile, ref Projectile.ai, projOwner, false, 20, 30, 80, 1800, 2000, 0.2f, 14, 24, (proj, owner) => { return target == projOwner ? null : target; });
            }

            ProjHelper.OverlapCheck(Projectile, .2f);
        }
        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            switch (Projectile.ai[2])
            {
                default:
                    ProjHelper.Decapitation(target, ref damageDone, ref hit.Crit);

                    Player player = Main.player[Projectile.owner];

                    ParticleOrchestrator.RequestParticleSpawn(clientOnly: true, ParticleOrchestraType.PaladinsHammer, new ParticleOrchestraSettings
                    {
                        PositionInWorld = RedeHelper.RandAreaInEntity(target),
                        MovementVector = Vector2.Zero
                    });

                    SoundEngine.PlaySound(CustomSounds.Slice4 with { Volume = .1f, Pitch = .7f }, Projectile.position);

                    Vector2 dir = Projectile.Center.DirectionFrom(target.Center);
                    Vector2 drawPos = Vector2.Lerp(Projectile.Center, target.Center, 0.9f);
                    RedeParticleManager.CreateSlashParticle(drawPos, dir.RotateRandom(1f) * 90, 1f, Color.LightGoldenrodYellow, 8);
                    break;
                case SAW:
                    Vector2 pos = Projectile.Center + new Vector2(0f, 19 + Projectile.gfxOffY);
                    Vector2 pos2 = pos + RedeHelper.OffsetWithRotation(Projectile, 7, -26);
                    Vector2 sawCenter = pos2 + RedeHelper.OffsetWithRotation(ArmRotation, 25 * Projectile.spriteDirection, 13);

                    SoundEngine.PlaySound(SoundID.Item23 with { Pitch = 1f, Volume = 2f }, Projectile.position);
                    Vector2 directionTo = target.DirectionTo(sawCenter);
                    drawPos = Vector2.Lerp(target.Center, sawCenter, 0.3f);
                    for (int i = 0; i < 5; i++)
                        Dust.NewDustPerfect(drawPos, DustType<DustSpark>(), directionTo.RotatedBy(Main.rand.NextFloat(-0.6f, 0.6f) + 3.14f) * -Main.rand.NextFloat(0.5f, 5f), 0, new Color(255, 230, 60) * 0.8f, 2f);
                    break;
            }
        }

        private Entity target;
        private NPC target2;
        public void Target()
        {
            Player projOwner = Main.player[Projectile.owner];
            if (RedeHelper.ClosestNPC(ref target2, 1800, Projectile.Center, false, projOwner.MinionAttackTargetNPC))
                target = target2;
            else
                target = projOwner;
        }

        private bool CheckActive(Player owner)
        {
            if (owner.dead || !owner.active)
            {
                owner.ClearBuff(BuffType<ClockworkSpringbotBuff>());
                return false;
            }
            if (!owner.HasBuff(BuffType<ClockworkSpringbotBuff>()))
                Projectile.Kill();
            return true;
        }

        const int SWORD = 0, SAW = 1, BOW = 2;
        float flareIntensity;

        Asset<Texture2D> bowTex;
        Asset<Texture2D> sawTex;
        Asset<Texture2D> sawBladeTex;
        Asset<Texture2D> swordTex;
        public override bool PreDraw(ref Color lightColor)
        {
            Asset<Texture2D> texture = TextureAssets.Projectile[Type];
            bowTex ??= Request<Texture2D>(Texture + "_Bow");
            sawTex ??= Request<Texture2D>(Texture + "_Saw");
            sawBladeTex ??= Request<Texture2D>(Texture + "_Sawblade");
            swordTex ??= Request<Texture2D>(Texture + "_Sword");

            Rectangle rect = texture.Frame(1, 17, 0, Projectile.frame);
            Vector2 drawOrigin = rect.Size() / 2 + new Vector2(0, 16);
            var effects = Projectile.spriteDirection == 1 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;

            Vector2 pos = Projectile.Center + new Vector2(0f, 19 + Projectile.gfxOffY);

            int bobOffset = Projectile.frame switch
            {
                4 or 5 or 6 or 9 or 10 or 13 or 14 => 2,
                _ => 0,
            };
            switch (Projectile.ai[2])
            {
                default:
                    Vector2 drawOrigin2 = swordTex.Size() / 2 + new Vector2(-14 * Projectile.spriteDirection, -4);
                    Vector2 pos2 = pos + RedeHelper.OffsetWithRotation(Projectile, 7, -26 + bobOffset);
                    Vector2 posGlow = pos2 + RedeHelper.OffsetWithRotation(ArmRotation, 31 * Projectile.spriteDirection, -3);

                    Main.EntitySpriteDraw(swordTex.Value, pos2 - Main.screenPosition, null, Projectile.GetAlpha(lightColor), ArmRotation, drawOrigin2, Projectile.scale, effects, 0);

                    Main.EntitySpriteDraw(CommonTextures.WhiteFlare.Value, posGlow - Main.screenPosition, null, Projectile.GetAlpha(new Color(242, 245, 191, 0)) * flareIntensity, 0, CommonTextures.WhiteFlare.Size() / 2, (Projectile.scale * .5f) + flareIntensity, effects, 0);
                    Main.EntitySpriteDraw(CommonTextures.WhiteFlare.Value, posGlow - Main.screenPosition, null, Projectile.GetAlpha(new Color(242, 245, 191, 0)) * flareIntensity, MathHelper.PiOver2, CommonTextures.WhiteFlare.Size() / 2, (Projectile.scale * .3f) + flareIntensity, effects, 0);

                    break;
                case SAW:
                    drawOrigin2 = sawTex.Size() / 2 + new Vector2(-10 * Projectile.spriteDirection, -6);
                    pos2 = pos + RedeHelper.OffsetWithRotation(Projectile, 7, -26 + bobOffset);
                    Vector2 posBlade = pos2 + RedeHelper.OffsetWithRotation(ArmRotation, 25 * Projectile.spriteDirection, 13);

                    Main.EntitySpriteDraw(sawBladeTex.Value, posBlade - Main.screenPosition, null, Projectile.GetAlpha(lightColor), ArmRotation + SawbladeRotation, sawBladeTex.Size() / 2, Projectile.scale, effects, 0);

                    Main.EntitySpriteDraw(sawTex.Value, pos2 - Main.screenPosition, null, Projectile.GetAlpha(lightColor), ArmRotation, drawOrigin2, Projectile.scale, effects, 0);
                    break;
                case BOW:
                    Rectangle rect2 = bowTex.Frame(1, 3, 0, BowFrame);
                    drawOrigin2 = rect2.Size() / 2 + new Vector2(-6 * Projectile.spriteDirection, 11);
                    Main.EntitySpriteDraw(bowTex.Value, pos + RedeHelper.OffsetWithRotation(Projectile, 7, -26 + bobOffset) - Main.screenPosition, rect2, Projectile.GetAlpha(lightColor), ArmRotation + (MathHelper.PiOver2 * Projectile.spriteDirection), drawOrigin2, Projectile.scale, effects, 0);
                    break;
            }

            Main.EntitySpriteDraw(texture.Value, pos - Main.screenPosition, rect, Projectile.GetAlpha(lightColor), Projectile.rotation, drawOrigin, Projectile.scale, effects, 0);
            return false;
        }
        public override bool OnTileCollide(Vector2 oldVelocity)
        {
            if (Projectile.penetrate == 0)
                Projectile.Kill();
            return false;
        }
        public override bool MinionContactDamage() => false;
    }
}
