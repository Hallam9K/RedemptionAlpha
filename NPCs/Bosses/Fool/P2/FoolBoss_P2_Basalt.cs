using Microsoft.Xna.Framework.Graphics;
using Redemption.Base;
using Redemption.BaseExtension;
using Redemption.Buffs.Debuffs;
using Redemption.Dusts.Tiles;
using Redemption.Globals;
using Redemption.Particles;
using Redemption.Projectiles;
using Redemption.Textures;
using System;
using System.Collections.Generic;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.Graphics.Shaders;
using Terraria.ID;

namespace Redemption.NPCs.Bosses.Fool.P2
{
    public class FoolBoss_P2_Basalt : ModRedeProjectile
    {
        public override void SetStaticDefaults()
        {
            Main.projFrames[Type] = 5;

            ElementID.ProjPsychic[Type] = true;
            ElementID.ProjEarth[Type] = true;
            ElementID.ProjFire[Type] = true;
            ProjectileID.Sets.DontAttachHideToAlpha[Type] = true;
        }
        public override void SetDefaults()
        {
            Projectile.width = 30;
            Projectile.height = 30;
            Projectile.frame = Main.rand.Next(5);
            Projectile.rotation = Main.rand.NextFloatDirection() * 2;

            Projectile.hostile = false;
            Projectile.friendly = false;
            Projectile.tileCollide = false;

            Projectile.timeLeft = 600;
            Projectile.penetrate = -1;
            Projectile.GetGlobalProjectile<TimeStopProjectile>().TimeFreezeImmune = true;
        }
        public override bool ShouldUpdatePosition() => true;
        private float glow;
        private float magic;
        public override void AI()
        {
            NPC host = Main.npc[(int)Projectile.ai[2]];
            if (!host.active || host.ModNPC == null || host.ModNPC is not FoolBoss_P2  || host.ai[0] == (float)FoolBoss_P2.ActionState.Defeat)
            {
                Projectile.Kill();
                return;
            }
            Vector2 pos = host.Center - host.direction * Vector2.UnitX * 50;
            Color c = BaseUtility.MultiLerpColor(Main.rand.NextFloat(), Color.OrangeRed, Color.Red);

            if (Projectile.localAI[0] < 2 && Main.rand.NextBool(4))
            {
                int dustIndex = Dust.NewDust(Projectile.position, Projectile.width, Projectile.height, DustType<SlateRubbleDust>(), Scale: Main.rand.NextFloat(.5f, 1.5f));
                Main.dust[dustIndex].noGravity = false;

                int d = Dust.NewDust(Projectile.position, Projectile.width, Projectile.height, DustType<SlateRubbleDust>(), Projectile.velocity.X * .5f, Projectile.velocity.Y * .5f, Scale: Main.rand.NextFloat(.5f, 1.5f));
                Main.dust[d].fadeIn = 300;
            }

            switch (Projectile.localAI[0])
            {
                default:
                    Projectile.velocity.Y += 0.4f;

                    if (Projectile.ai[0] == 0)
                    {
                        for (int i = 0; i < 5; i++)
                        {
                            int dustIndex = Dust.NewDust(Projectile.Left, Projectile.width, 2, DustType<SlateRubbleDust>(), Scale: 1);
                            Main.dust[dustIndex].velocity.Y -= 4f;
                            Main.dust[dustIndex].noGravity = false;
                        }
                        for (int i = 0; i < 5; i++)
                        {
                            int d = Dust.NewDust(Projectile.Left, Projectile.width, 2, DustType<SlateRubbleDust>());
                            Main.dust[d].fadeIn = 300;
                            Main.dust[d].velocity.Y -= Main.rand.Next(1, 4);
                        }
                    }
                    if (Projectile.ai[0] == 40)
                    {
                        SoundEngine.PlaySound(CustomSounds.GravelSnap);
                        magic = 2;
                    }
                    if (Projectile.ai[0]++ > 50)
                    {
                        Projectile.localAI[0] = 1;
                        Projectile.ai[0] = 0;
                    }
                    break;
                case 1:
                    Projectile.Move(pos, 24, 0);
                    Projectile.position += RedeHelper.Spread(2);
                    ProjHelper.OverlapCheck(Projectile);
                    if (Projectile.ai[0]++ > 80)
                    {
                        Projectile.localAI[0] = 2;
                        Projectile.ai[0] = 0;
                    }
                    break;
                case 2:
                    Projectile.Move(pos, 60, 0);
                    Projectile.position += RedeHelper.Spread(4);
                    Projectile.rotation += Main.rand.NextFloat(-0.2f, 0.2f);
                    Projectile.timeLeft = 600;

                    glow = Utils.GetLerpValue(0, 60, Projectile.ai[0]++, true) * 2;

                    Vector2 scale = Vector2.One * glow / 2f;
                    RedeParticleManager.CreateAdditiveGlowParticle(Projectile.Center, RedeHelper.Spread(2), scale, c, 12);
                    RedeParticleManager.CreateAdditiveGlowParticle(Projectile.Center, RedeHelper.Spread(2), scale, c, 12, entity: Projectile);
                    break;
                case 3:
                    if (!Main.dedServ)
                        SoundEngine.PlaySound(CustomSounds.MACEProjectLaunch, Projectile.position);

                    if (HostAttacker() != null)
                        Projectile.velocity = Projectile.DirectionTo(HostAttacker().Center) * 30;
                    else
                        Projectile.velocity = new Vector2(30 * host.spriteDirection, 0);

                    RedeParticleManager.CreatePulseParticle(Projectile.Center, Projectile.velocity * 0.2f, Projectile.velocity.ToRotation(), new Vector2(.5f, 2), Color.OrangeRed, 5, 1, 10);

                    Projectile.tileCollide = true;
                    Projectile.hostile = true;
                    Projectile.ai[0] = 0;
                    Projectile.localAI[0] = 4;
                    break;
                case 4:
                    Projectile.rotation += Projectile.velocity.X;

                    RedeParticleManager.CreateAdditiveGlowParticle(Projectile.Center, RedeHelper.Spread(2), Vector2.One, c, 24);
                    RedeParticleManager.CreateAdditiveGlowParticle(Projectile.Center, RedeHelper.Spread(2), Vector2.One, c, 12, entity: Projectile);
                    break;
                case 5:
                    Projectile.velocity.Y += 0.8f;
                    Projectile.velocity *= 0.98f;

                    if (Projectile.ai[0]++ > Main.rand.Next(40))
                        Projectile.Kill();

                    RedeParticleManager.CreateAdditiveGlowParticle(Projectile.Center, RedeHelper.Spread(2), Vector2.One, c, 16);
                    RedeParticleManager.CreateAdditiveGlowParticle(Projectile.Center, RedeHelper.Spread(2), Vector2.One, c, 16);
                    break;
            }
            magic *= 0.92f;
        }
        public override bool OnTileCollide(Vector2 oldVelocity)
        {
            if (Projectile.velocity.X != oldVelocity.X)
                Projectile.velocity.X = -oldVelocity.X;
            if (Projectile.velocity.Y != oldVelocity.Y)
                Projectile.velocity.Y = -oldVelocity.Y;
            Projectile.velocity = Projectile.velocity.RotateRandom(1f);
            Projectile.localAI[0] = 5;
            return false;
        }
        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            target.AddBuff(BuffID.OnFire3, 600);
        }
        public override void OnHitPlayer(Player target, Player.HurtInfo info)
        {
            target.AddBuff(BuffID.OnFire, 600);
        }
        public override void OnKill(int timeLeft)
        {
            Main.LocalPlayer.RedemptionScreen().ScreenShakeOrigin = Projectile.Center;
            Main.LocalPlayer.RedemptionScreen().ScreenShakeIntensity += 5;

            for (int i = 0; i < 20; i++)
                RedeParticleManager.CreateEmberBurstParticle(Projectile.Center, RedeHelper.Spread(10 * Projectile.scale), 3, Main.rand.Next(30, 61), 0.9f);

            SoundEngine.PlaySound(SoundID.Item100, Projectile.position);
            SoundEngine.PlaySound(CustomSounds.FireExplosion, Projectile.position);

            int boomOrigin = (int)(50 * Projectile.scale);

            Projectile.GetGlobalProjectile<ElementalProjectile>().OverrideElement[ElementID.Explosive] = ElementID.AddElement;

            RedeHelper.PlayerRadiusDamage(boomOrigin, Projectile, NPCHelper.HostileProjDamageInc(Projectile.damage), Projectile.knockBack);
            RedeHelper.NPCRadiusDamage(Host(), boomOrigin, Projectile, Projectile.damage, Projectile.knockBack);
        }
        public override void DrawBehind(int index, List<int> behindNPCsAndTiles, List<int> behindNPCs, List<int> behindProjectiles, List<int> overPlayers, List<int> overWiresUI)
        {
            behindNPCsAndTiles.Add(index);
        }
        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D texture = TextureAssets.Projectile[Projectile.type].Value;
            Rectangle rect = texture.Frame(1, 5, 0, Projectile.frame);
            Vector2 origin = rect.Size() / 2;

            if (magic > 0)
                Main.spriteBatch.Draw(CommonTextures.BigFlare.Value, Projectile.Center - Main.screenPosition, null, Projectile.GetAlpha(new Color(233, 150, 150, 0)) * magic, 0, CommonTextures.BigFlare.Size() / 2, Projectile.scale * .3f, 0, 0);

            Main.EntitySpriteDraw(texture, Projectile.Center - Main.screenPosition, rect, Projectile.GetAlpha(lightColor), Projectile.rotation, origin, Projectile.scale, 0, 0);
            if (Projectile.localAI[0] >= 2)
            {
                int shader = ContentSamples.CommonlyUsedContentSamples.ColorOnlyShaderIndex;
                Main.spriteBatch.End();
                Main.spriteBatch.BeginAdditive(true);
                GameShaders.Armor.ApplySecondary(shader, Main.LocalPlayer, null);

                Main.EntitySpriteDraw(texture, Projectile.Center - Main.screenPosition, rect, Color.Orange * glow, Projectile.rotation, origin, Projectile.scale, 0, 0);

                Main.spriteBatch.End();
                Main.spriteBatch.BeginDefault();
            }
            if (Projectile.localAI[0] >= 5)
            {
                Texture2D tele = Request<Texture2D>("Redemption/Textures/Shockwave").Value;
                Rectangle teleRect = tele.Frame();
                Vector2 teleOrigin = teleRect.Size() * 0.5f;
                Vector2 position = Projectile.Center - Main.screenPosition;
                Color col = new Color(255, 120, 50);
                float opacity = MathF.Min(1, EaseFunction.Linear.Ease(Projectile.ai[0] / 120f)) * 0.5f;
                Main.spriteBatch.End();
                Main.spriteBatch.BeginAdditive();
                Main.spriteBatch.Draw(tele, position, teleRect, col * opacity, 0, teleOrigin, .5f * Projectile.scale, 0, 0);
                Main.spriteBatch.End();
                Main.spriteBatch.BeginDefault();
            }
            return false;
        }
    }
}