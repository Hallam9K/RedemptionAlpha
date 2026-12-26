using Microsoft.Xna.Framework.Graphics;
using ParticleLibrary.Utilities;
using Redemption.Buffs.NPCBuffs;
using Redemption.Globals;
using Redemption.Particles;
using ReLogic.Content;
using System;
using System.Collections.Generic;
using System.Net.Sockets;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.Projectiles.Magic
{
    public class CogworkFly_Proj : ModProjectile
    {
        public Vector2[] oldPos = new Vector2[6];
        public override void SetStaticDefaults()
        {
            Main.projFrames[Projectile.type] = 4;
            ProjectileID.Sets.TrailCacheLength[Projectile.type] = 6;
            ProjectileID.Sets.TrailingMode[Projectile.type] = 0;
            ProjectileID.Sets.CultistIsResistantTo[Projectile.type] = true;

            ProjectileID.Sets.DontAttachHideToAlpha[Type] = true;

            ElementID.ProjArcane[Type] = true;
            ElementID.ProjEarth[Type] = true;
        }
        public override void SetDefaults()
        {
            Projectile.width = 26;
            Projectile.height = 26;
            Projectile.DamageType = DamageClass.Magic;
            Projectile.penetrate = -1;
            Projectile.hostile = false;
            Projectile.friendly = true;
            Projectile.tileCollide = false;
            Projectile.timeLeft = 400 * 2;
            Projectile.extraUpdates = 1;
            Projectile.hide = false;
        }
        public override void DrawBehind(int index, List<int> behindNPCsAndTiles, List<int> behindNPCs, List<int> behindProjectiles, List<int> overPlayers, List<int> overWiresUI)
        {
            behindNPCsAndTiles.Add(index);
        }

        float scale = .1f;
        public override bool PreDraw(ref Color lightColor)
        {
            SpriteEffects spriteEffects = Projectile.spriteDirection == 1 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;
            Asset<Texture2D> texture = TextureAssets.Projectile[Type];
            Rectangle rect = texture.Frame(1, 4, 0, Projectile.frame);
            Vector2 origin = rect.Size() / 2;

            if (AIState < 2)
            {
                for (int i = 0; i < oldPos.Length; i++)
                {
                    Vector2 drawPos = oldPos[i] - Main.screenPosition;
                    Color color = lightColor * ((oldPos.Length - i) / (float)oldPos.Length);
                    Main.EntitySpriteDraw(texture.Value, drawPos, rect, Projectile.GetAlpha(color) * .2f, Projectile.rotation, origin, Projectile.scale * scale, spriteEffects, 0);
                }
            }

            Main.EntitySpriteDraw(texture.Value, Projectile.Center - Main.screenPosition, rect, Projectile.GetAlpha(Color.White), Projectile.rotation, origin, Projectile.scale * scale, spriteEffects, 0);

            float heatOpacity = MathHelper.Lerp(1, 0, Projectile.timeLeft / 180f);
            for (int i = 0; i < 4; i++)
            {
                Vector2 rand = RedeHelper.Spread(2);
                Main.EntitySpriteDraw(texture.Value, Projectile.Center + rand - Main.screenPosition, rect, Projectile.GetAlpha(Color.OrangeRed.WithAlpha(0)) * heatOpacity, Projectile.rotation, origin, Projectile.scale * scale, spriteEffects, 0);
            }
            return false;
        }

        public ref float AIState => ref Projectile.ai[0];
        public ref float Timer => ref Projectile.ai[2];
        public int TargetWhoAmI = -1;
        private Vector2 npcOrigin;

        public override void AI()
        {
            Player player = Main.player[Projectile.owner];

            if (++Projectile.frameCounter >= 5)
            {
                Projectile.frameCounter = 0;
                if (++Projectile.frame >= 4)
                    Projectile.frame = 0;
            }
            Lighting.AddLight(Projectile.Center, .5f * Projectile.Opacity, .5f * Projectile.Opacity, .4f * Projectile.Opacity);

            float rotOffset = Projectile.velocity.X * 0.05f;
            rotOffset += MathHelper.Pi + (Projectile.spriteDirection == 1 ? (float)Math.PI : 0);

            switch (AIState)
            {
                case 0:
                    Timer += 1 / 60f;
                    scale = MathHelper.Lerp(0.1f, 1f, EaseFunction.EaseCubicOut.Ease(Timer));
                    Projectile.rotation = MathHelper.Lerp(MathHelper.TwoPi * 2, 0f, EaseFunction.EaseCubicOut.Ease(Timer));
                    if (Timer >= 1f)
                    {
                        SoundEngine.PlaySound(SoundID.NPCDeath6.WithVolumeScale(.6f), Projectile.Center);
                        int steps = (int)Projectile.Distance(player.Center) / 2;
                        for (int i = 0; i < steps; i++)
                        {
                            float scale = MathHelper.Lerp(0.1f, .8f, (float)i / steps);
                            RedeParticleManager.CreateSpiritParticle(Vector2.Lerp(Projectile.Center, player.Center + player.velocity, (float)i / steps), player.DirectionTo(Projectile.position) * 2, scale, Main.rand.Next(10, 20));
                        }
                        for (int k = 0; k < 16; k++)
                        {
                            Vector2 vector;
                            double angle = k * (Math.PI * 2 / 16);
                            vector.X = (float)(Math.Sin(angle) * 60);
                            vector.Y = (float)(Math.Cos(angle) * 60);
                            Dust dust2 = Main.dust[Dust.NewDust(Projectile.Center + vector - new Vector2(1, 1), 2, 2, DustID.DungeonSpirit, 0f, 0f, 100, default, 1f)];
                            dust2.noGravity = true;
                            dust2.velocity = -Projectile.DirectionTo(dust2.position) * 10;
                        }

                        scale = 1;
                        AIState = 1;
                        Projectile.netUpdate = true;
                    }
                    break;
                case 1:
                    if (TargetWhoAmI < 0 || !Main.npc[TargetWhoAmI].CanBeChasedBy())
                    {
                        NPC target = null;
                        if (RedeHelper.ClosestNPC(ref target, 1600, Projectile.Center, false))
                            TargetWhoAmI = target.whoAmI;
                        else
                        {
                            Projectile.LookByVelocity();
                            Projectile.rotation = Projectile.velocity.ToRotation() + rotOffset;

                            if (Projectile.velocity.Length() < 12)
                                Projectile.velocity *= 1.02f;
                            if (Projectile.DistanceSQ(player.Center) >= 100 * 100)
                                Projectile.Move(player.Center, Projectile.DistanceSQ(player.Center) > 700 * 700 ? 24 : 12, 20);
                            else
                                Projectile.velocity *= 0.99f;
                            break;
                        }
                    }

                    if (Timer++ < 20)
                        Projectile.Move(Main.npc[TargetWhoAmI].Center, 5, 30, reverse: true);
                    else
                        Projectile.Move(Main.npc[TargetWhoAmI].Center, 10, 40);

                    Projectile.LookAtEntity(Main.npc[TargetWhoAmI]);
                    Projectile.rotation = (Main.npc[TargetWhoAmI].Center - Projectile.Center).ToRotation() + rotOffset;
                    break;
                case 2:
                    if (TargetWhoAmI < 0 || !Main.npc[TargetWhoAmI].CanBeChasedBy() || Main.npc[TargetWhoAmI].life <= 0)
                    {
                        Projectile.LookByVelocity();
                        Projectile.rotation = Projectile.velocity.ToRotation() + rotOffset;

                        if (Projectile.velocity.Length() < 12)
                            Projectile.velocity *= 1.02f;
                        if (Projectile.DistanceSQ(player.Center) >= 100 * 100)
                            Projectile.Move(player.Center, Projectile.DistanceSQ(player.Center) > 700 * 700 ? 24 : 12, 20);
                        else
                            Projectile.velocity *= 0.99f;

                        if (Projectile.timeLeft > 180 * 2)
                            Projectile.timeLeft = 180 * 2;
                        break;
                    }

                    NPC npc = Main.npc[TargetWhoAmI];
                    Projectile.Center = npc.Center + npcOrigin;
                    Projectile.velocity *= 0;
                    break;
            }

            for (int k = oldPos.Length - 1; k > 0; k--)
                oldPos[k] = oldPos[k - 1];
            oldPos[0] = Projectile.Center;
        }

        public override void OnKill(int timeLeft)
        {
            Projectile.GetGlobalProjectile<ElementalProjectile>().OverrideElement[ElementID.Explosive] = ElementID.AddElement;
            SoundEngine.PlaySound(SoundID.DD2_ExplosiveTrapExplode, Projectile.position);
            RedeDraw.SpawnExplosion(Projectile.Center, Color.Orange, DustID.Torch, 3, scale: 1f, tex: "Redemption/Textures/BigFlare", rot: RedeHelper.RandomRotation());
            RedeHelper.NPCRadiusDamage(Projectile.Center, 200, Projectile, Projectile.originalDamage * 4, Projectile.knockBack * 5, Projectile.CritChance, 60, false);

            for (int i = 0; i < 10; i++)
            {
                int d = Dust.NewDust(Projectile.position, Projectile.width, Projectile.height, DustID.MartianSaucerSpark,
                    Projectile.velocity.X, Projectile.velocity.Y, Scale: 2);
                Main.dust[d].noGravity = true;
            }
        }
        public override bool? CanHitNPC(NPC target)
        {
            return null;
        }
        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            if (AIState >= 2 || !target.CanBeChasedBy())
                return;

            AIState = 2;
            TargetWhoAmI = target.whoAmI;
            npcOrigin = Projectile.Center - target.Center - Projectile.velocity;

            Projectile.damage = 0;
            Projectile.localNPCImmunity[target.whoAmI] = 60;
            target.immune[Projectile.owner] = 0;
            target.AddBuff(BuffType<BrokenArmorDebuff>(), 300);
            if (Projectile.timeLeft > 180 * 2)
                Projectile.timeLeft = 180 * 2;
        }
    }
}