using Microsoft.Xna.Framework.Graphics;
using ParticleLibrary.Utilities;
using Redemption.Buffs.Minions;
using Redemption.Globals;
using Redemption.NPCs.Templar.Eymen;
using Redemption.Textures;
using ReLogic.Content;
using System;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.Projectiles.Minions.HikariteKnight
{
    public class HikariteKnightMinion : ModProjectile
    {
        public override void SetStaticDefaults()
        {
            Main.projFrames[Projectile.type] = 19;
            Main.projPet[Projectile.type] = true;

            ProjectileID.Sets.MinionSacrificable[Projectile.type] = true;
            ProjectileID.Sets.MinionTargettingFeature[Projectile.type] = true;

            ElementID.ProjArcane[Type] = true;
            ElementID.ProjHoly[Type] = true;
        }

        public override void SetDefaults()
        {
            Projectile.width = 72;
            Projectile.height = 82;
            Projectile.tileCollide = false;

            Projectile.friendly = true;
            Projectile.minion = true;
            Projectile.ignoreWater = true;
            Projectile.DamageType = DamageClass.Summon;
            Projectile.minionSlots = 2f;
            Projectile.penetrate = -1;

            randomInstanceTimerOffset = Main.rand.Next(120);

            robeChain = new HikariteKnightRobePhys();
        }
        protected static IPhysChain robeChain;

        public override bool? CanCutTiles() => false;
        public override bool MinionContactDamage() => false;

        private int bowFrame;
        private float bowRotation;
        const float bowRotLimit = (float)Math.PI / 2;
        private float bowOpacity;
        private float flareOpacity;
        private float arrowOpacity;
        private NPC target;

        public Vector2[] oldBowPos = new Vector2[6];
        public float[] oldBowRot = new float[6];

        public override void AI()
        {
            float idleFloat = (float)Math.Sin((Main.GlobalTimeWrappedHourly + randomInstanceTimerOffset) * 1f);
            int clothX = Projectile.frame >= 7 ? -4 : 2;

            Projectile.GetGlobalProjectile<ProjPhysChain>().projPhysChain[0] = robeChain;
            Projectile.GetGlobalProjectile<ProjPhysChain>().projPhysChainOffset[0] = RedeHelper.OffsetWithRotation(Projectile.rotation, clothX * Projectile.spriteDirection, 20 + (idleFloat * 10f));
            Projectile.GetGlobalProjectile<ProjPhysChain>().projPhysChainDir[0] = -Projectile.spriteDirection;

            Player owner = Main.player[Projectile.owner];

            if (!CheckActive(owner))
                return;

            Projectile.frameCounter++;

            ProjHelper.OverlapSameTypeCheck(Projectile);
            Projectile.AI_GetMyGroupIndexAndFillBlackList(null, out int index, out int _);

            if (Projectile.ai[2]-- <= 0 && RedeHelper.ClosestNPC(ref target, 1800, Projectile.Center, true, owner.MinionAttackTargetNPC))
            {
                Projectile.ai[2] = 60;
            }

            if (target != null && target.active && target.CanBeChasedBy())
            {
                if (Projectile.alpha < 150)
                    Projectile.alpha += 3;
                bowOpacity += 0.05f;
                bowRotation = Projectile.DirectionTo(target.Center).ToRotation();
                SnapBowToFiringArea();

                if (Projectile.frame < 6)
                    Projectile.frame = 6;

                Projectile.Center = Vector2.Lerp(Projectile.Center, target.Center + new Vector2((200 + index * 60) * Projectile.RightOfDir(target), 0), 0.1f);
                Projectile.LookAtEntity(target);

                switch (Projectile.ai[0])
                {
                    default:
                        if (Projectile.frameCounter >= 5)
                        {
                            Projectile.frameCounter = 0;
                            Projectile.frame++;
                            bowFrame++;

                            if (Projectile.frame == 8)
                                SoundEngine.PlaySound(CustomSounds.BowPull.WithVolumeScale(0.2f).WithPitchOffset(0.1f), Projectile.position);

                            if (Projectile.frame > 10)
                                Projectile.frame = 10;
                            if (bowFrame > 2)
                                bowFrame = 2;
                        }

                        arrowOpacity = MathHelper.Lerp(0, 1, Projectile.ai[1] / 40f);

                        if (++Projectile.ai[1] >= 40)
                        {
                            Projectile.ai[0] = 1;
                            Projectile.ai[1] = 0;
                            Projectile.netUpdate = true;
                        }
                        break;
                    case 1:
                        if (Projectile.frame < 11)
                            Projectile.frame = 11;

                        if (Projectile.frameCounter >= 5)
                        {
                            Projectile.frameCounter = 0;
                            Projectile.frame++;
                            bowFrame++;

                            if (Projectile.frame > 15)
                                Projectile.frame = 15;
                            if (bowFrame > 5)
                                bowFrame = 5;
                        }

                        if (Projectile.ai[1]++ == 5 && Main.myPlayer == owner.whoAmI)
                        {
                            arrowOpacity = 0;

                            SoundEngine.PlaySound(SoundID.Item89, Projectile.position);
                            SoundEngine.PlaySound(CustomSounds.PlungingJavelin, Projectile.position);

                            flareOpacity = 2;

                            Projectile.velocity -= RedeHelper.PolarVector(15, bowRotation);
                            Projectile.NewProjectile(Projectile.GetSource_FromAI(), Projectile.Center + RedeHelper.OffsetWithRotation(Projectile, 60, 0), RedeHelper.PolarVector(15, bowRotation), ProjectileType<HikariteKnight_Arrow>(), Projectile.damage, Projectile.knockBack, owner.whoAmI);
                        }
                        if (Projectile.ai[1] >= 30)
                        {
                            bowFrame = 0;
                            Projectile.frame = 7;

                            Projectile.ai[0] = 0;
                            Projectile.ai[1] = 0;
                            Projectile.netUpdate = true;
                        }
                        break;
                }
            }
            else
            {
                if (Projectile.alpha > 0)
                    Projectile.alpha -= 6;

                Projectile.ai[0] = 0;
                Projectile.ai[1] = 0;
                Projectile.ai[2] = 0;

                arrowOpacity = 0;
                bowOpacity -= 0.05f;

                if (Projectile.frameCounter >= 5)
                {
                    Projectile.frameCounter = 0;
                    Projectile.frame++;

                    if (Projectile.frame > 5)
                    {
                        if (bowOpacity > 0)
                        {
                            if (Projectile.frame < 16)
                                Projectile.frame = 16;

                            if (Projectile.frame > 18)
                                Projectile.frame = 0;
                        }
                        else
                            Projectile.frame = 0;
                    }
                }

                Projectile.LookAtEntity(owner);

                Vector2 homePos = new(owner.Center.X + (40 + index * 60) * -owner.direction, owner.Center.Y - 42);

                Projectile.Center = Vector2.Lerp(Projectile.Center, homePos, 0.1f);
            }

            Projectile.velocity *= 0.9f;
            flareOpacity -= 0.1f;
            flareOpacity = MathHelper.Clamp(flareOpacity, 0, 1);
            bowOpacity = MathHelper.Clamp(bowOpacity, 0, 1);

            if (Main.myPlayer == owner.whoAmI && Projectile.DistanceSQ(owner.Center) > 2000 * 2000)
            {
                Projectile.position = owner.Center;
                Projectile.velocity *= 0.1f;
                Projectile.netUpdate = true;
            }

            for (int k = oldBowPos.Length - 1; k > 0; k--)
            {
                oldBowPos[k] = oldBowPos[k - 1];
                oldBowRot[k] = oldBowRot[k - 1];
            }
            oldBowPos[0] = Projectile.Center;
            oldBowRot[0] = bowRotation;
        }
        protected void SnapBowToFiringArea()
        {
            float firingRegionCenter = Projectile.spriteDirection == 1 ? 0f : (float)Math.PI;
            float minFiringRegion = firingRegionCenter - bowRotLimit / 2f;
            float maxFiringRegion = firingRegionCenter + bowRotLimit / 2f;

            while (bowRotation < -(float)Math.PI / 2)
            {
                bowRotation += (float)Math.PI * 2f;
            }
            while (bowRotation > 3f * (float)Math.PI / 2f)
            {
                bowRotation -= (float)Math.PI * 2f;
            }

            if (bowRotation > maxFiringRegion || bowRotation < minFiringRegion)
            {
                float distFromMin = RedeHelper.AngularDifference(minFiringRegion, bowRotation);
                float distFromMax = RedeHelper.AngularDifference(maxFiringRegion, bowRotation);

                if (distFromMin < distFromMax)
                {
                    bowRotation = minFiringRegion;
                }
                else
                {
                    bowRotation = maxFiringRegion;
                }
            }
        }

        private int randomInstanceTimerOffset = 0;

        Asset<Texture2D> bowTex;
        public override bool PreDraw(ref Color lightColor)
        {
            Asset<Texture2D> texture = TextureAssets.Projectile[Type];
            bowTex ??= Request<Texture2D>(Texture + "_Bow");
            Rectangle rect = texture.Frame(1, Main.projFrames[Type], 0, Projectile.frame);
            Vector2 origin = rect.Size() / 2;

            float idleFloat = (float)Math.Sin((Main.GlobalTimeWrappedHourly + randomInstanceTimerOffset) * 1f);
            Vector2 drawPos = Projectile.Center + new Vector2(0f, 10f * idleFloat);

            Rectangle bowRect = bowTex.Frame(1, 6, 0, bowFrame);
            Vector2 bowOrigin = bowRect.Size() / 2 + new Vector2(-60 * Projectile.spriteDirection, 0);
            var effects = Projectile.spriteDirection == 1 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;

            if (arrowOpacity > 0 && target != null && target.active)
            {
                Asset<Texture2D> arrow = TextureAssets.Projectile[ProjectileType<Eymen_Spear_Proj>()];
                Vector2 arrowOrigin = arrow.Size() / 2 + new Vector2(0, 60);

                float offset = MathHelper.Lerp(20, -40, EaseFunction.EaseCircularOut.Ease(arrowOpacity));
                float stretch = MathHelper.Lerp(0, .2f, EaseFunction.EaseCircularOut.Ease(arrowOpacity));

                Main.EntitySpriteDraw(arrow.Value, drawPos + RedeHelper.OffsetWithRotation(Projectile, 30 + offset, 0) - Main.screenPosition, null, Projectile.GetAlpha(Color.White.WithAlpha(.5f)) * arrowOpacity, bowRotation + MathHelper.PiOver2, arrowOrigin, new Vector2(Projectile.scale - stretch, Projectile.scale + stretch), effects, 0);
            }

            Main.EntitySpriteDraw(texture.Value, drawPos - Main.screenPosition, rect, Projectile.GetAlpha(lightColor), Projectile.rotation, origin, Projectile.scale, effects, 0);

            if (bowOpacity > 0)
            {
                for (int k = 0; k < oldBowPos.Length; k++)
                {
                    Vector2 drawPos2 = oldBowPos[k] - Main.screenPosition;
                    Color color = Color.Gold.WithAlpha(0) * .5f * ((Projectile.oldPos.Length - k) / (float)Projectile.oldPos.Length);
                    Main.EntitySpriteDraw(bowTex.Value, drawPos2 + new Vector2(0f, 10f * idleFloat), bowRect, Projectile.GetAlpha(color) * bowOpacity, oldBowRot[k] + (Projectile.spriteDirection == -1 ? (float)Math.PI : 0), bowOrigin, Projectile.scale, effects, 0);
                }
                Main.EntitySpriteDraw(bowTex.Value, drawPos - Main.screenPosition, bowRect, Projectile.GetAlpha(lightColor) * bowOpacity, bowRotation + (Projectile.spriteDirection == -1 ? (float)Math.PI : 0), bowOrigin, Projectile.scale, effects, 0);
                if (flareOpacity > 0 && target != null && target.active)
                {
                    for (int i = 0; i < 2; i++)
                        Main.EntitySpriteDraw(bowTex.Value, drawPos - Main.screenPosition, bowRect, Projectile.GetAlpha(Color.Yellow.WithAlpha(0)) * bowOpacity * flareOpacity, bowRotation + (Projectile.spriteDirection == -1 ? (float)Math.PI : 0), bowOrigin, Projectile.scale + (flareOpacity / 10), effects, 0);

                    Asset<Texture2D> flare = CommonTextures.HolyGlow2;
                    Vector2 flareOrigin = flare.Size() / 2;
                    Main.EntitySpriteDraw(flare.Value, drawPos + RedeHelper.OffsetWithRotation(Projectile, 80, 0) - Main.screenPosition, null, Projectile.GetAlpha(Color.White.WithAlpha(0)) * flareOpacity, 0, flareOrigin, Projectile.scale, effects, 0);
                }
            }
            return false;
        }

        private bool CheckActive(Player owner)
        {
            if (owner.dead || !owner.active)
            {
                owner.ClearBuff(BuffType<HikariteKnightBuff>());

                return false;
            }

            if (owner.HasBuff(BuffType<HikariteKnightBuff>()))
                Projectile.timeLeft = 2;

            return true;
        }
    }
    internal class HikariteKnightRobePhys : IPhysChain
    {
        public Texture2D GetTexture()
        {
            return Request<Texture2D>("Redemption/Projectiles/Minions/HikariteKnight/HikariteKnightMinion_Cloth").Value;
        }
        public Texture2D GetGlowmaskTexture() => null;

        public int NumberOfSegments => 20;
        public int MaxFrames => 1;
        public int FrameCounterMax => 0;
        public bool Glow => false;
        public bool HasGlowmask => false;
        public int Shader => 0;
        public int GlowmaskShader => 0;

        public Color GetColor(PlayerDrawSet drawInfo, Color baseColour)
        {
            return baseColour;
        }

        public Vector2 AnchorOffset => new(4, 5);

        public Vector2 OriginOffset(int index) //padding
        {
            return index switch
            {
                _ => new Vector2(-4, 0),
            };
        }

        public int Length(int index)
        {
            return index switch
            {
                0 => 4,
                _ => 4,
            };
        }

        public Rectangle GetSourceRect(Texture2D texture, int index)
        {
            return texture.Frame(NumberOfSegments, 1, NumberOfSegments - 1 - index, 0);
        }

        public Vector2 Force(Player player, int index, int dir, float gravDir, float time, NPC npc = null, Projectile proj = null)
        {
            Vector2 force = new(
                -dir * 0.5f,
                Player.defaultGravity * (0.5f + NumberOfSegments * NumberOfSegments * 0.5f / (1 + index)) // Apply scaling gravity that weakens at the tip of the chain
                );

            if (!Main.gameMenu)
            {
                float windPower = (Main.WindForVisuals * 2);
                float windPower2 = 0.6f * dir * -10;

                if (proj != null)
                {
                    Vector2 force2 = RedeHelper.OffsetWithRotation(proj.rotation, windPower, MathF.Sin(time * 2f * windPower - index * MathF.Sign(force.X)) * 0.25f * windPower * gravDir);
                    // Wave in the wind
                    force.X = force2.X;
                    force -= proj.velocity / 3;
                    force.Y += force2.Y;
                }
                // Wave in the wind
                force.Y += MathF.Sin(time * .5f * windPower2 - index * MathF.Sign(force.X)) * 0.25f * windPower2 * gravDir;
            }
            return force;
        }
    }
}