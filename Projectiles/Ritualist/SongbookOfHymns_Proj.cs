using Microsoft.Xna.Framework.Graphics;
using ParticleLibrary.Utilities;
using Redemption.Base;
using Redemption.BaseExtension;
using Redemption.Buffs;
using Redemption.Buffs.Debuffs;
using Redemption.DamageClasses;
using Redemption.Dusts;
using Redemption.Globals;
using Redemption.Globals.Projectiles;
using Redemption.Particles;
using Redemption.Projectiles.Misc;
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
    public class SongbookOfHymns_Proj : ModProjectile
    {
        private Player Owner => Main.player[Projectile.owner];
        private ref float Flag => ref Projectile.ai[0];
        private ref float Timer => ref Projectile.ai[1];
        private ref float SLWhenUsed => ref Projectile.ai[2];
        public override string Texture => "Redemption/Projectiles/Ritualist/SongbookOfHymns_Proj";

        public Vector2[] oldPos = new Vector2[6];

        public override void SetStaticDefaults()
        {
            Main.projFrames[Projectile.type] = 7;
            ElementID.ProjHoly[Type] = true;
            ElementID.ProjArcane[Type] = true;
        }
        public override void SetDefaults()
        {
            Projectile.DamageType = GetInstance<RitualistClass>();
            Projectile.Redemption().TechnicallyMelee = true;
            Projectile.Redemption().ParryBlacklist = true;
            Projectile.width = 78;
            Projectile.height = 120;
            Projectile.alpha = 255;
            Projectile.friendly = false;
            Projectile.hostile = false;
            Projectile.tileCollide = false;
            Projectile.ignoreWater = true;
        }
        private float delay;
        private int baseTime;
        private Vector2 positionVector;
        public override void OnSpawn(IEntitySource source)
        {
            SoundEngine.PlaySound(CustomSounds.WailingSoul with { MaxInstances = 5, Volume = 1 }, Projectile.position);
            Projectile.frame = (int)Flag;
            baseTime = Owner.HeldItem.useTime;
            delay = (SLWhenUsed - Flag) * baseTime;
            positionVector = Projectile.Center - Owner.RotatedRelativePoint(Owner.MountedCenter);
        }
        public override void AI()
        {
            if (!Owner.active || Owner.dead || Owner.CCed)
                Projectile.Kill();

            float fadeInProgress = MathF.Min(1, EaseFunction.EaseCubicOut.Ease(Timer / baseTime));
            Projectile.Center = Owner.RotatedRelativePoint(Owner.MountedCenter) + positionVector + Vector2.UnitY * (-100 * fadeInProgress + MathF.Sin(Timer / 200f * 6.28f) * 20);
            Projectile.position.X += MathF.Sin(Timer / 300f * 6.28f) * 20;

            if (Projectile.alpha > 0)
                Projectile.alpha -= 20;

            if (++Projectile.frameCounter >= 10)
            {
                Projectile.frameCounter = 0;
                switch (Flag)
                {
                    default:
                        if (++Projectile.frame >= 7)
                            Projectile.frame = 0;
                        break;
                    case 1:
                        if (Projectile.localAI[0] == 0)
                        {
                            if (++Projectile.frame >= 5)
                            {
                                Projectile.spriteDirection *= -1;

                                Projectile.localAI[0] = 1;
                                Projectile.frame = 3;
                            }
                        }
                        else
                        {
                            if (--Projectile.frame < 0)
                            {
                                Projectile.spriteDirection *= -1;

                                Projectile.localAI[0] = 0;
                                Projectile.frame = 0;
                            }
                        }
                        break;
                    case 2:
                        if (++Projectile.frame >= (frameX == 1 ? 3 : 7))
                        {
                            Projectile.frame = 0;
                            frameX = 0;
                        }
                        break;
                    case 3:
                        if (++Projectile.frame >= 7)
                            Projectile.frame = 0;
                        break;
                    case 4:
                        if (++Projectile.frame >= (frameX == 1 ? 3 : 7))
                        {
                            Projectile.frame = 0;
                            frameX = 0;
                        }
                        break;
                }
            }

            if (Projectile.OwnedLocally)
            {
                if (Timer == delay)
                    Projectile.timeLeft = 3600;

                if (Timer++ > delay)
                {
                    if (Flag == 0)
                    {
                        if (Timer % 20 == 0)
                            SoundEngine.PlaySound(SoundID.Item26.WithPitchVariance(.5f).WithVolumeScale(.5f), Projectile.position);

                        if (Timer % 10 == 0)
                        {
                            Projectile.NewProjectile(Projectile.GetSource_FromAI(), Projectile.Center, RedeHelper.Spread(4), ProjectileType<SongbookOfHymns_String_Proj>(), Projectile.damage, Projectile.knockBack, Projectile.owner);
                        }
                    }
                    if (Flag == 1)
                    {
                        //woodwind
                        Vector2 vel = Projectile.Center.DirectionTo(Main.MouseWorld);
                        if (Timer % 120 == 0)
                            SoundEngine.PlaySound(CustomSounds.Woodwind.WithPitchVariance(1f).WithVolumeScale(.3f), Projectile.position);

                        if (Timer % 10 == 0)
                        {
                            Projectile.NewProjectile(Projectile.GetSource_FromAI(), Projectile.Center, vel * 15, ProjectileType<SongbookOfHymns_WoodWind_Proj>(), Projectile.damage, Projectile.knockBack, Projectile.owner);
                        }
                    }
                    if (Flag == 2)
                    {
                        //brass
                        if (Timer % 200 == 1)
                        {
                            Projectile.frameCounter = 0;
                            Projectile.frame = 0;
                            frameX = 1;
                        }
                        if (Timer % 200 == 21)
                        {
                            SoundEngine.PlaySound(CustomSounds.BrassHorn.WithPitchOffset(-0.5f).WithPitchVariance(.5f).WithVolumeScale(.5f), Projectile.position);

                            if (Main.netMode != NetmodeID.MultiplayerClient)
                            {
                                int succ = Projectile.NewProjectile(Projectile.GetSource_FromAI(), Projectile.Center, Vector2.Zero, ProjectileType<Scream>(), 0, 0f, Projectile.owner, 40f, 600f);
                                Scream succModProj = (Scream)Main.projectile[succ].ModProjectile;
                                succModProj.effectColor = Color.GhostWhite;
                            }
                            Projectile.NewProjectile(Projectile.GetSource_FromAI(), Projectile.Center, RedeHelper.Spread(4), ProjectileType<SongbookOfHymns_Brass_Proj>(), Projectile.damage, Projectile.knockBack, Projectile.owner);
                        }
                    }
                    if (Flag == 3)
                    {
                        //keyboard
                        if (Timer % 30 == 0)
                        {
                            SoundEngine.PlaySound(CustomSounds.PianoNote.WithPitchVariance(1).WithVolumeScale(.5f), Projectile.position);
                            Projectile.NewProjectile(Projectile.GetSource_FromAI(), Projectile.Center, RedeHelper.Spread(4), ProjectileType<SongbookOfHymns_Keyboard_Proj>(), Projectile.damage, Projectile.knockBack, Projectile.owner);
                        }
                    }
                    if (Flag == 4)
                    {
                        //percussion
                        if (Timer % 300 == 0)
                        {
                            Projectile.frameCounter = 0;
                            Projectile.frame = 0;
                            frameX = 1;
                        }
                        if (Timer % 300 == 20)
                        {
                            SoundEngine.PlaySound(SoundID.DrumTomLow, Projectile.position);
                            Projectile.NewProjectile(Projectile.GetSource_FromAI(), Projectile.Center, Vector2.Zero, ProjectileType<SongbookOfHymns_Percussion_Proj>(), Projectile.damage * 5, Projectile.knockBack, Projectile.owner);
                        }
                    }
                }
            }
            if (Timer % (Owner.velocity.Length() > 2 ? 2 : 4) == 0)
            {
                for (int k = oldPos.Length - 1; k > 0; k--)
                {
                    oldPos[k] = oldPos[k - 1];
                }
                oldPos[0] = Projectile.Center;
            }
        }

        public override void OnKill(int timeLeft)
        {
            RedeParticleManager.CreateAdditiveGlowParticle(Projectile.Center, Vector2.Zero, Vector2.One * 2f, Color.White, 30);
        }
        int frameX;

        Asset<Texture2D> WoodwindTex;
        Asset<Texture2D> BrassTex;
        Asset<Texture2D> KeyboardTex;
        Asset<Texture2D> PercussionTex;
        public override bool PreDraw(ref Color lightColor)
        {
            Asset<Texture2D> texture = TextureAssets.Projectile[Type];
            WoodwindTex ??= Request<Texture2D>(Texture + "_Woodwind");
            BrassTex ??= Request<Texture2D>(Texture + "_Brass");
            KeyboardTex ??= Request<Texture2D>(Texture + "_Keyboard");
            PercussionTex ??= Request<Texture2D>(Texture + "_Percussion");

            int horzFrames;
            int vertFrames;
            switch (Flag)
            {
                default:
                    horzFrames = 1;
                    vertFrames = 7;
                    break;
                case 1:
                    texture = WoodwindTex;
                    horzFrames = 1;
                    vertFrames = 5;
                    break;
                case 2:
                    texture = BrassTex;
                    horzFrames = 2;
                    vertFrames = 7;
                    break;
                case 3:
                    texture = KeyboardTex;
                    horzFrames = 1;
                    vertFrames = 7;
                    break;
                case 4:
                    texture = PercussionTex;
                    horzFrames = 2;
                    vertFrames = 7;
                    break;
            }
            var effects = Projectile.spriteDirection == -1 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;

            Rectangle rect = texture.Frame(horzFrames, vertFrames, frameX, Projectile.frame);
            Vector2 origin = rect.Size() / 2;

            for (int i = 0; i < oldPos.Length; i++)
            {
                Vector2 drawPos = oldPos[i] - Main.screenPosition;
                Color color = Color.White * ((oldPos.Length - i) / (float)oldPos.Length);
                Main.EntitySpriteDraw(texture.Value, drawPos, rect, Projectile.GetAlpha(color.WithAlpha(0)) * .3f, Projectile.rotation, origin, Projectile.scale, effects, 0);
            }

            Main.EntitySpriteDraw(texture.Value, Projectile.Center - Main.screenPosition, rect, Projectile.GetAlpha(Color.White.WithAlpha(.5f)), Projectile.rotation, origin, Projectile.scale, effects, 0);
            return false;
        }
    }
    public class SongbookOfHymns_String_Proj : ModProjectile
    {
        public override void SetStaticDefaults()
        {
            ProjectileID.Sets.CultistIsResistantTo[Projectile.type] = true;
            ElementID.ProjHoly[Type] = true;
            ElementID.ProjArcane[Type] = true;
        }
        public override void SetDefaults()
        {
            Projectile.DamageType = GetInstance<RitualistClass>();
            Projectile.Redemption().TechnicallyMelee = true;
            Projectile.Redemption().ParryBlacklist = true;
            Projectile.width = 18;
            Projectile.height = 24;
            Projectile.frame = 1;
            Projectile.friendly = false;
            Projectile.hostile = false;
            Projectile.tileCollide = false;
            Projectile.penetrate = 1;
            Projectile.timeLeft = 180;
            Projectile.extraUpdates = 1;
        }
        public override void OnSpawn(IEntitySource source)
        {
        }
        private Vector2 targetPos;
        public override void AI()
        {
            Projectile.rotation = Projectile.velocity.X * 0.05f;

            NPC target = null;
            if (Projectile.timeLeft >= 150)
            {
                Projectile.velocity *= 0.98f;
                if (RedeHelper.ClosestNPC(ref target, 1000, Projectile.Center, true))
                    targetPos = target.Center;
            }
            else
            {
                Projectile.friendly = true;
                if (targetPos == default)
                    Projectile.velocity *= 0.98f;
                else
                    Projectile.Move(targetPos, 15, 0);
            }
        }
        public override void OnKill(int timeLeft)
        {
        }
        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D texture = TextureAssets.Projectile[Projectile.type].Value;
            Rectangle rect = texture.Frame(1, 2, 0, Projectile.frame);

            Vector2 drawOrigin = rect.Size() / 2;
            var effects = Projectile.spriteDirection == -1 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;

            Color c = BaseUtility.MultiLerpColor(Main.LocalPlayer.miscCounter % 100 / 100f, Color.GhostWhite, Color.PaleGoldenrod, Color.GhostWhite);
            Main.EntitySpriteDraw(texture, Projectile.Center - Main.screenPosition, rect, Projectile.GetAlpha(c), Projectile.rotation, drawOrigin, Projectile.scale, effects, 0);
            return false;
        }
        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            target.AddBuff(BuffType<HolyFireDebuff>(), 120);
        }
    }
    public class SongbookOfHymns_WoodWind_Proj : ModProjectile
    {
        public override string Texture => "Terraria/Images/Item_751";
        public override void SetStaticDefaults()
        {
            ElementID.ProjHoly[Type] = true;
            ElementID.ProjWind[Type] = true;
            ElementID.ProjArcane[Type] = true;
        }
        public override void SetDefaults()
        {
            Projectile.DamageType = GetInstance<RitualistClass>();
            Projectile.width = 36;
            Projectile.height = 36;
            Projectile.rotation = Main.rand.NextFloatDirection();

            Projectile.hostile = false;
            Projectile.friendly = true;
            Projectile.tileCollide = true;
            Projectile.timeLeft = 120;

            Projectile.penetrate = -1;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = -1;
            Projectile.extraUpdates = 1;
        }
        public override void OnSpawn(IEntitySource source)
        {
        }
        public override void AI()
        {
            Projectile.rotation += 1f;
            for (int i = 0; i < 3; i++)
            {
                Vector2 glowPos = Main.rand.NextVector2FromRectangle(Projectile.Hitbox);
                Vector2 glowVel = Projectile.velocity;
                Color c = new Color(75, 75, 75);
                float scale = Main.rand.NextFloat(0.2f, 0.4f);
                int duration = Main.rand.Next(16, 24);
                RedeParticleManager.CreateAdditiveGlowParticle(glowPos, glowVel, Vector2.One * scale * 3, c, duration, 0.8f);
            }
            RedeParticleManager.CreateAdditiveGlowParticle(Projectile.Center, Vector2.Zero, Vector2.One * 1.5f, new(75, 75, 75), 2, 0.8f, entity: Projectile);

            if (!Projectile.friendly)
                Projectile.velocity *= 0.75f;
        }
        public override bool TileCollideStyle(ref int width, ref int height, ref bool fallThrough, ref Vector2 hitboxCenterFrac)
        {
            width = 8;
            height = 8;
            return true;
        }
        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            target.AddBuff(BuffType<HolyFireDebuff>(), 120);
            Projectile.friendly = false;
            Projectile.timeLeft = 10;
        }
        public override void ModifyHitNPC(NPC target, ref NPC.HitModifiers modifiers)
        {
            modifiers.Knockback *= 2;
        }
        public override bool PreDraw(ref Color lightColor)
        {
            return false;
        }
    }
    public class SongbookOfHymns_Brass_Proj : ModProjectile
    {
        public override string Texture => Redemption.EMPTY_TEXTURE;
        public override void SetStaticDefaults()
        {
            ProjectileID.Sets.CultistIsResistantTo[Projectile.type] = true;
            ElementID.ProjHoly[Type] = true;
            ElementID.ProjArcane[Type] = true;
        }
        public override void SetDefaults()
        {
            Projectile.DamageType = GetInstance<RitualistClass>();
            Projectile.Redemption().TechnicallyMelee = true;
            Projectile.Redemption().ParryBlacklist = true;
            Projectile.friendly = false;
            Projectile.hostile = false;
            Projectile.tileCollide = false;
            Projectile.timeLeft = 2;
        }
        public override void AI()
        {
            foreach (Player player in Main.player)
            {
                if (Projectile.Center.Distance(player.Center) < 2000)
                    player.AddBuff(BuffType<SongbookOfHymnsBuff>(), 600);
            }
        }
    }
    public class SongbookOfHymns_Keyboard_Proj : ModProjectile
    {
        public override void SetStaticDefaults()
        {
            ProjectileID.Sets.CultistIsResistantTo[Projectile.type] = true;
            ElementID.ProjHoly[Type] = true;
            ElementID.ProjArcane[Type] = true;
        }
        public override void SetDefaults()
        {
            Projectile.DamageType = GetInstance<RitualistClass>();
            Projectile.Redemption().TechnicallyMelee = true;
            Projectile.Redemption().ParryBlacklist = true;
            Projectile.width = 18;
            Projectile.height = 24;
            Projectile.frame = 0;
            Projectile.friendly = false;
            Projectile.hostile = false;
            Projectile.tileCollide = false;
            Projectile.penetrate = 1;
            Projectile.timeLeft = 180;
            Projectile.extraUpdates = 1;
        }
        public override void OnSpawn(IEntitySource source)
        {
        }
        private Vector2 targetPos;
        public override void AI()
        {
            Projectile.rotation = Projectile.velocity.X * 0.05f;
            if (Projectile.timeLeft >= 150)
            {
                Projectile.velocity *= 0.98f;
            }
            else
            {
                Projectile.friendly = true;
                NPC target = null;
                if (RedeHelper.ClosestNPC(ref target, 1000, Projectile.Center, true))
                    targetPos = target.Center;
                Projectile.Move(targetPos, 15, 20);
            }
        }
        public override void OnKill(int timeLeft)
        {
            for (int i = 0; i < 2; i++)
            {
                Projectile.NewProjectile(Projectile.GetSource_FromAI(), Projectile.Center, RedeHelper.Spread(10), ProjectileType<SongbookOfHymns_String_Proj>(), Projectile.damage, Projectile.knockBack, Projectile.owner);
            }
        }
        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D texture = TextureAssets.Projectile[Projectile.type].Value;
            Rectangle rect = texture.Frame(1, 2, 0, Projectile.frame);

            Vector2 drawOrigin = rect.Size() / 2;
            var effects = Projectile.spriteDirection == -1 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;

            Color c = BaseUtility.MultiLerpColor(Main.LocalPlayer.miscCounter % 100 / 100f, Color.GhostWhite, Color.PaleGoldenrod, Color.GhostWhite);
            Main.EntitySpriteDraw(texture, Projectile.Center - Main.screenPosition, rect, Projectile.GetAlpha(c), Projectile.rotation, drawOrigin, Projectile.scale, effects, 0);
            return false;
        }
        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            target.AddBuff(BuffType<HolyFireDebuff>(), 120);
        }
    }
    public class SongbookOfHymns_Percussion_Proj : ModProjectile
    {
        public float glowTimer;

        public float glowScale = 70;

        public Vector2 origCenter;
        public override string Texture => Redemption.EMPTY_TEXTURE;
        public override void SetStaticDefaults()
        {
            ElementID.ProjHoly[Type] = true;
            ElementID.ProjArcane[Type] = true;
            ElementID.ProjExplosive[Type] = true;
        }
        public override void SetDefaults()
        {
            Projectile.DamageType = GetInstance<RitualistClass>();
            Projectile.width = 2000;
            Projectile.height = 2000;
            Projectile.penetrate = -1;
            Projectile.hostile = false;
            Projectile.friendly = true;
            Projectile.tileCollide = false;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = -1;
            Projectile.timeLeft = 30;
        }
        public override void OnSpawn(IEntitySource source)
        {
            SoundEngine.PlaySound(SoundID.Zombie53, Projectile.position);
            Main.LocalPlayer.RedemptionScreen().ScreenShakeOrigin = Projectile.Center;
            Main.LocalPlayer.RedemptionScreen().ScreenShakeIntensity += 20;

            for (int i = 0; i < 15; i++)
            {
                int dust = Dust.NewDust(Projectile.Center, 1, 1, DustType<GlowDust>(), Scale: 2);
                Main.dust[dust].velocity *= 6;
                Main.dust[dust].noGravity = true;
                Main.dust[dust].color = Color.GhostWhite with { A = 0 };
            }
        }
        public override void AI()
        {
            Lighting.AddLight(Projectile.Center, 0.5f, 0.5f, 0.5f);
            glowTimer += 1;
        }
        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D shockwave = Request<Texture2D>("Redemption/Textures/DreamsongLight_Visual").Value;
            Rectangle rect = shockwave.Frame();
            Vector2 origin = rect.Size() * 0.5f;

            float opacity = Projectile.timeLeft / 30f;
            Color edge = Color.GhostWhite * opacity;

            Vector2 position = Projectile.Center - Main.screenPosition;
            float shockwaveScale = EaseFunction.EaseQuinticOut.Ease(1 - opacity) * 3.5f;
            Main.spriteBatch.End();
            Main.spriteBatch.BeginAdditive();
            Main.spriteBatch.Draw(shockwave, position, new Rectangle?(rect), edge, 0, origin, shockwaveScale, 0, 0);
            Main.spriteBatch.End();
            Main.spriteBatch.BeginDefault();
            return false;
        }
    }
}