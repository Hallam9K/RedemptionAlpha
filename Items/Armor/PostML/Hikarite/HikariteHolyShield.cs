using Microsoft.Xna.Framework.Graphics;
using ParticleLibrary.Utilities;
using Redemption.Base;
using Redemption.BaseExtension;
using Redemption.Globals;
using Redemption.Globals.Players;
using Redemption.Globals.Projectiles;
using Redemption.Textures;
using ReLogic.Content;
using System;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.GameContent.Drawing;
using Terraria.ID;

namespace Redemption.Items.Armor.PostML.Hikarite
{
    public class HikariteHolyShield : TrueMeleeProjectile
    {
        public const int MAX_BASH = 5;
        public override void SetStaticDefaults()
        {
            ElementID.ProjHoly[Type] = true;
        }
        public override void SetSafeDefaults()
        {
            Projectile.aiStyle = -1;
            Projectile.width = 72;
            Projectile.height = 72;
            Projectile.tileCollide = false;
            Projectile.ignoreWater = true;
            Projectile.noEnchantmentVisuals = true;
        }
        public Player Owner => Main.player[Projectile.owner];
        public ref float Timer => ref Projectile.ai[1];
        public Vector2 positionVector;
        public bool shieldDisabled;
        public NPC parriedNPC;
        public Projectile parriedProj;
        public override void AI()
        {
            Vector2 playerCenter = Owner.RotatedRelativePoint(Owner.MountedCenter) + Vector2.UnitY * -10;
            bool parryActive = false;
            if (Projectile.OwnedLocally)
            {
                switch (Projectile.ai[0])
                {
                    case 0:
                        if (Timer == 0)
                            Projectile.timeLeft = 60 * Projectile.MaxUpdates;

                        if (Owner.immune)
                            shieldDisabled = true;

                        if (Timer++ <= Owner.Redemption().parryDuration * Projectile.MaxUpdates)
                        {
                            ParticleOrchestrator.RequestParticleSpawn(true, ParticleOrchestraType.PaladinsHammer, new ParticleOrchestraSettings
                            {
                                PositionInWorld = Projectile.Center,
                                MovementVector = Vector2.Zero
                            });
                            if (!shieldDisabled)
                            {
                                parryActive = true;
                                ProjHelper.Parry(Projectile, Owner, ref parriedNPC, ref parriedProj);
                            }
                        }

                        if (Owner.Redemption().parried)
                        {
                            if (!Main.dedServ)
                                SoundEngine.PlaySound(CustomSounds.SwordClash.WithVolumeScale(.5f), Owner.position);

                            positionVector = Vector2.UnitX;
                            if (parriedNPC != null)
                            {
                                positionVector = Owner.DirectionTo(parriedNPC.Center);
                                Owner.velocity.X += 4 * Owner.RightOfDir(parriedNPC);
                                if (parriedNPC.active)
                                {
                                    BaseAI.DamageNPC(parriedNPC, 2000, 9, Owner);
                                }
                            }
                            if (parriedProj != null)
                            {
                                positionVector = Owner.DirectionTo(parriedProj.Center);
                                Owner.velocity.X += 4 * Owner.RightOfDir(parriedProj);
                                if (parriedProj.active && !ProjReflect.ProjBlockBlacklist(parriedProj))
                                {
                                    parriedProj.timeLeft = 2;
                                }
                            }
                            Projectile.rotation = positionVector.ToRotation();
                            Projectile.timeLeft = 40 * Projectile.MaxUpdates;

                            Owner.AddBuff(BuffID.ParryDamageBuff, 120);
                            Owner.GetModPlayer<BuffPlayer>().hikariteCharge++;
                            Owner.immune = true;
                            Owner.immuneTime = (int)MathHelper.Max(Owner.immuneTime, 30);

                            if (Owner.GetModPlayer<BuffPlayer>().hikariteCharge >= MAX_BASH)
                            {
                                SoundEngine.PlaySound(CustomSounds.EmpyreanAegis);
                            }

                            Projectile.ai[0]++;
                            Timer = 0;
                        }
                        break;
                    case 1:
                        if (Timer++ == 0)
                        {
                            RedeDraw.SpawnExplosion(Projectile.Center, Color.White, shakeAmount: 0, scale: 1, noDust: true, tex: "Redemption/Textures/HolyGlow2");
                            ParticleOrchestrator.RequestParticleSpawn(true, ParticleOrchestraType.Excalibur, new ParticleOrchestraSettings
                            {
                                PositionInWorld = Projectile.Center,
                                MovementVector = Vector2.Zero
                            });

                            ParticleOrchestrator.RequestParticleSpawn(true, ParticleOrchestraType.PaladinsHammer, new ParticleOrchestraSettings
                            {
                                PositionInWorld = Projectile.Center,
                                MovementVector = Vector2.Zero
                            });

                            if (!Main.dedServ)
                            {
                                SoundEngine.PlaySound(CustomSounds.Slam2, Owner.position);
                                SoundEngine.PlaySound(CustomSounds.ShieldBash, Owner.position);
                            }
                            Owner.RedemptionScreen().ScreenShakeIntensity = 6;
                        }
                        if (Timer > 40 * Projectile.MaxUpdates)
                        {
                            Projectile.Kill();
                        }
                        break;
                }
            }
            Owner.Redemption().CreateParryWindow(Projectile.Hitbox, ref parryActive);

            Projectile.Center = playerCenter + positionVector * 30;
        }

        float drawTimer;
        public override bool PreDraw(ref Color lightColor)
        {
            var effects = positionVector.X > 0 ? SpriteEffects.None : SpriteEffects.FlipVertically;
            Asset<Texture2D> texture = TextureAssets.Projectile[Type];
            Asset<Texture2D> flare = CommonTextures.WhiteFlare;
            Rectangle rect = texture.Frame();
            Vector2 drawOrigin = rect.Size() / 2;
            if (Projectile.ai[0] == 0)
            {
                float progress = MathF.Min(1, Timer / (20 * Projectile.MaxUpdates));
                Vector2 drawPos = Projectile.Center + Vector2.UnitX * (20 + 10 * EaseFunction.EaseQuinticOut.Ease(progress));
                Color c = Color.White.WithAlpha(0) * EaseFunction.EaseQuadIn.Ease(1 - progress);

                Main.EntitySpriteDraw(texture.Value, drawPos - Main.screenPosition, new Rectangle?(rect), c, Projectile.rotation, drawOrigin, 1, 0, 0);
                Main.EntitySpriteDraw(texture.Value, drawPos - Main.screenPosition, new Rectangle?(rect), c, Projectile.rotation, drawOrigin, 1.2f, 0, 0);

                Main.EntitySpriteDraw(flare.Value, drawPos - Main.screenPosition, null, c, Main.GlobalTimeWrappedHourly * 2, flare.Size() / 2, 2 * EaseFunction.EaseQuadIn.Ease(1 - progress), 0, 0);

                drawPos = Projectile.Center - Vector2.UnitX * (20 + 10 * EaseFunction.EaseQuinticOut.Ease(progress));

                Main.EntitySpriteDraw(texture.Value, drawPos - Main.screenPosition, new Rectangle?(rect), c, Projectile.rotation + 3.14f, drawOrigin, 1, SpriteEffects.FlipVertically, 0);
                Main.EntitySpriteDraw(texture.Value, drawPos - Main.screenPosition, new Rectangle?(rect), c, Projectile.rotation + 3.14f, drawOrigin, 1.2f, SpriteEffects.FlipVertically, 0);

                Main.EntitySpriteDraw(flare.Value, drawPos - Main.screenPosition, null, c, (-Main.GlobalTimeWrappedHourly * 2) + 3.14f, flare.Size() / 2, 2 * EaseFunction.EaseQuadIn.Ease(1 - progress), 0, 0);
            }
            if (Projectile.ai[0] == 1)
            {
                float progress = Timer / (40 * Projectile.MaxUpdates);
                Color c = Color.White.WithAlpha(0) * EaseFunction.EaseQuadIn.Ease(1 - progress);
                float scale = 1f + EaseFunction.EaseQuadOut.Ease(progress);

                RedeDraw.DrawTreasureBagEffect(Main.spriteBatch, texture.Value, ref drawTimer, Projectile.Center - Main.screenPosition, new Rectangle?(rect), c, Projectile.rotation, drawOrigin, 1, effects, EaseFunction.EaseQuadIn.Ease(1 - progress));
                RedeDraw.DrawTreasureBagEffect(Main.spriteBatch, texture.Value, ref drawTimer, Projectile.Center - Main.screenPosition, new Rectangle?(rect), c, Projectile.rotation, drawOrigin, scale, effects, EaseFunction.EaseQuadIn.Ease(1 - progress));

                Main.EntitySpriteDraw(texture.Value, Projectile.Center - Main.screenPosition, new Rectangle?(rect), c, Projectile.rotation, drawOrigin, 1, effects, 0);
                Main.EntitySpriteDraw(texture.Value, Projectile.Center - Main.screenPosition, new Rectangle?(rect), c, Projectile.rotation, drawOrigin, scale, effects, 0);
            }
            return false;
        }
        public override void OnKill(int timeLeft)
        {
        }
    }
}