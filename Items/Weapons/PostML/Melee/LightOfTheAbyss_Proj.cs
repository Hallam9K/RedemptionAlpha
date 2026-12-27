using Microsoft.Xna.Framework.Graphics;
using ParticleLibrary.Core;
using Redemption.Base;
using Redemption.BaseExtension;
using Redemption.Buffs.NPCBuffs;
using Redemption.Globals;
using Redemption.Globals.Projectiles;
using Redemption.Helpers;
using Redemption.Particles;
using Redemption.Projectiles.Melee;
using System;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.Items.Weapons.PostML.Melee
{
    public class LightOfTheAbyss_Proj : TrueMeleeProjectile
    {
        public override void SetStaticDefaults()
        {
            // DisplayName.SetDefault("Light of the Abyss");
            ElementID.ProjShadow[Type] = true;
            ElementID.ProjFire[Type] = true;
        }
        public override void SetSafeDefaults()
        {
            Projectile.aiStyle = -1;
            Projectile.width = 40;
            Projectile.height = 40;
            Projectile.friendly = true;
            Projectile.penetrate = -1;
            Projectile.scale = 1f;
            Projectile.extraUpdates = 4;
            Projectile.alpha = 255;
            Projectile.tileCollide = false;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = 30;
        }
        Rectangle extensionBox = new();
        private Vector2 positionVector;
        private Vector2 startVector;
        public Player Owner => Main.player[Projectile.owner];
        public ref float Length => ref Projectile.localAI[0];
        public ref float Rot => ref Projectile.localAI[1];
        private float SwingSpeed;
        private int Timer;
        private float progress;
        public override void AI()
        {
            Owner.heldProj = Projectile.whoAmI;
            Owner.itemTime = 2;
            Owner.itemAnimation = 2;
            
            SwingSpeed = 1 / Owner.GetTotalAttackSpeed(DamageClass.Melee);
            progress = Timer / (200 * SwingSpeed);

            Vector2 armCenter = Owner.RotatedRelativePoint(Owner.MountedCenter) + new Vector2(Owner.direction * -4, -4);
            Projectile.timeLeft = 2;
            Projectile.spriteDirection = Owner.direction;

            GetExtensionHitbox(out extensionBox);

            if (Timer > 0)
                Projectile.alpha = 0;

            Lighting.AddLight(Projectile.Center, 1, 1, 1);

            if (Projectile.OwnedLocally)
            {
                if (Timer++ == 0)
                {
                    if (!Main.dedServ)
                        SoundEngine.PlaySound(SoundID.Item1 with { Volume = 2f }, Projectile.position);
                    Projectile.scale = Projectile.ai[2];
                    startVector = RedeHelper.PolarVector(1, Projectile.velocity.ToRotation());
                }
                if (Timer == 2)
                {
                    if (ignitionCount > 3)
                    {
                        int amt = ignitionCount - 3;
                        amt = (int)MathHelper.Min(amt, 4);
                        for (int i = 0; i < amt; i++)
                        {
                            int p = Projectile.NewProjectile(Projectile.GetSource_FromAI(), Projectile.Center, (Owner.Center.DirectionTo(Main.MouseWorld) * 6) * (1 + (i / 6f)) * MathF.Pow(amt, 0.25f), ProjectileType<CandleLight_Proj>(), Projectile.damage / 2, 0, Owner.whoAmI);
                            Main.projectile[p].DamageType = DamageClass.Melee;
                        }
                    }
                }
                if (progress <= 0.1f)
                {
                    Length = 60 + progress * 1000;
                    positionVector = startVector * Length * Projectile.ai[2];
                }
                else if (progress <= 0.5f)
                {
                    if (!dust)
                        MakeDust();

                    Length = 160;
                    positionVector = startVector * Length * Projectile.ai[2];
                }
                else if (progress < 1f)
                {
                    float modifiedProgress = (progress - 0.5f) * 2;
                    Length = 160 - 100 * modifiedProgress * modifiedProgress;
                    positionVector = startVector * Length * Projectile.ai[2];
                }
                else
                {
                    if (!Owner.channel)
                        Projectile.Kill();
                    else
                    {
                        Timer = 0;
                        dust = false;
                        Owner.ChangeDir(Owner.Center.DirectionTo(Main.MouseWorld).X > 0 ? 1 : -1);
                        Projectile.velocity = Owner.Center.DirectionTo(Main.MouseWorld);
                        startVector = RedeHelper.PolarVector(1, Projectile.velocity.ToRotation());
                    }
                }
            }
            Projectile.Center = armCenter + positionVector;
            if (Projectile.spriteDirection == 1)
                Projectile.rotation = (Projectile.Center - armCenter).ToRotation() + MathHelper.PiOver4;
            else
                Projectile.rotation = (Projectile.Center - armCenter).ToRotation() - MathHelper.Pi - MathHelper.PiOver4;
            Owner.SetCompositeArmFront(true, Length >= 130 ? Player.CompositeArmStretchAmount.Full : Player.CompositeArmStretchAmount.Quarter, (armCenter - Projectile.Center).ToRotation() + MathHelper.PiOver2);
        }
        bool dust;
        public void MakeDust()
        {
            dust = true;
            float speed = 2 + (float)ignitionCount / 7f;
            Vector2 dirVec = positionVector.SafeNormalize(default);
            for (int i = 0; i < 10; i++)
            {
                Vector2 position = Projectile.Center - dirVec * 50 + dirVec * i * 5;
                Dust dust = Main.dust[Dust.NewDust(Projectile.position, 4, 4, DustID.SnowSpray)];
                dust.position = position;
                dust.velocity = dirVec * speed * (2f + i / 5f) + dirVec.RotatedBy(1.57) * (15 - i) / 3;
                dust.fadeIn = .5f;
                dust.noGravity = true;
                dust = Main.dust[Dust.NewDust(Projectile.position, 4, 4, DustID.SnowSpray)];
                dust.position = position;
                dust.velocity = dirVec * speed * (2f + i / 5f) + dirVec.RotatedBy(-1.57) * (15 - i) / 3;
                dust.fadeIn = .5f;
                dust.noGravity = true;
            }
        }

        public float size;
        public int ignitionCount;
        public bool GetExtensionHitbox(out Rectangle extensionBox)
        {
            if (Owner.HeldItem.ModItem is LightOfTheAbyss spear)
                ignitionCount = spear.debuffStack;

            float modifiedProgress = 1 / (1 + MathF.Pow(3, -15 * (progress - 0.1f)));
            float num7 = ignitionCount * 10f * modifiedProgress;
            size = ignitionCount * modifiedProgress;
            float Rot = Projectile.velocity.ToRotation();
            Vector2 center = Projectile.Center + Rot.ToRotationVector2() * num7;

            extensionBox = default;
            extensionBox = Utils.CenteredRectangle(center, new Vector2(size, size));
            return true;
        }
        public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox)
        {
            bool check1 = extensionBox.Intersects(targetHitbox);
            bool check2 = projHitbox.Intersects(targetHitbox);
            bool check3 = MiscHelper.CheckLinearCollision(Projectile.Center, Projectile.Center + Projectile.velocity.SafeNormalize(default) * size * 4, targetHitbox, out Vector2 intersect);
            bool check4 = progress <= 0.15f;
            if ((check1 || check2 || check3) && check4)
                return true;
            return false;
        }
        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            target.AddBuff(BuffType<CandleIgnition>(), 300);
            if (Owner.HeldItem.ModItem is LightOfTheAbyss spear)
                target.RedemptionNPCBuff().ignitionCount = spear.debuffStack + 1;
        }
        public float angle;
        public SpriteEffects dir;
        public override bool PreDraw(ref Color lightColor)
        {
            Player player = Main.player[Projectile.owner];
            Texture2D texture = TextureAssets.Projectile[Projectile.type].Value;
            Rectangle rect = new(0, 0, texture.Width, texture.Height);
            Vector2 drawOrigin = new(texture.Width / 2, texture.Height / 2);
            var effects = Projectile.spriteDirection == -1 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;
            Vector2 armCenter = Owner.RotatedRelativePoint(Owner.MountedCenter) + new Vector2(-Owner.direction * 3, 3);
            Vector2 drawPos = Projectile.Center - RedeHelper.PolarVector(80, (Projectile.Center - armCenter).ToRotation());
            Main.EntitySpriteDraw(texture, drawPos - Main.screenPosition, new Rectangle?(rect), Projectile.GetAlpha(lightColor), Projectile.rotation, drawOrigin, Projectile.scale, effects, 0);
            rect.Offset((int)(0f - Main.screenPosition.X), (int)(0f - Main.screenPosition.Y));
            ExtensionDraw(extensionBox);
            return false;
        }
        public void ExtensionDraw(Rectangle extensionBox)
        {
            Player player = Main.player[Projectile.owner];
            float Hitbox = extensionBox.Size().Length() / Projectile.Hitbox.Size().Length();

            float x = (progress - 0.1f) * 15f;
            float modifiedProgress = 1 / (1 + x * x);

            Texture2D Ray = Request<Texture2D>("Redemption/Textures/Ray").Value;
            Vector2 origin = new(Ray.Size().X / 2, 0);
            Color color = new(214, 218, 235, 0);
            float offset = player.direction == 1 ? -3 * MathHelper.PiOver4 : MathHelper.PiOver4 * 3;
            float rotation = Projectile.rotation + offset;
            float pulse = BaseUtility.MultiLerp(Main.LocalPlayer.miscCounter % 40 / 40f, 0.9f, 1.1f, 0.9f, 1.1f, 0.9f);

            Texture2D flare = Request<Texture2D>("Redemption/Textures/WhiteFlare").Value;
            Vector2 origin3 = flare.Size() / 2f;
            Vector2 scale = new Vector2(1f, 2f) * 2.5f * Hitbox;
            float flareScale = MathHelper.Lerp(0.4f, 0.9f, (float)ignitionCount / 30);

            Main.EntitySpriteDraw(flare, Projectile.Center - Main.screenPosition, null, Projectile.GetAlpha(color), rotation, origin3, 0.75f * pulse * flareScale, dir);
            Main.EntitySpriteDraw(Ray, Projectile.Center - Main.screenPosition, null, color * modifiedProgress, rotation, origin, scale, dir);
            Main.EntitySpriteDraw(Ray, Projectile.Center - Main.screenPosition, null, color * modifiedProgress, rotation, origin, scale * 0.9f, dir);
            extensionBox.Offset((int)(0f - Main.screenPosition.X), (int)(0f - Main.screenPosition.Y));
        }
    }

    public class LightOfTheAbyssCandle : ModProjectile
    {
        public override string Texture => "Redemption/Textures/WhiteFlare";
        public override void SetDefaults()
        {
            Projectile.aiStyle = -1;
            Projectile.width = 18;
            Projectile.height = 18;
            Projectile.friendly = false;
            Projectile.extraUpdates = 0;
            Projectile.penetrate = -1;
            Projectile.scale = 1f;
            Projectile.tileCollide = false;
        }
        public int Timer;
        public override void AI()
        {
            Projectile.timeLeft = 2;

            flareScale += Main.rand.NextFloat(-.02f, .02f);
            flareScale = MathHelper.Clamp(flareScale, .9f, 1.1f);
            flareOpacity += Main.rand.NextFloat(-.1f, .1f);
            flareOpacity = MathHelper.Clamp(flareOpacity, 0.6f, 0.8f);

            Player player = Main.player[Projectile.owner];
            Projectile.Center = player.Center;
            Counter();

            if (player.HeldItem.ModItem is LightOfTheAbyss spear)
            {
                spear.debuffStack = (int)count;
                float percent = Utils.GetLerpValue(0, 29, count, true);
                Color c = BaseUtility.MultiLerpColor(Main.rand.NextFloat(), RedeParticleManager.soulColors[0], RedeParticleManager.soulColors[1], RedeParticleManager.soulColors[2]);
                Vector2 pos = player.Top + new Vector2(0, percent * -30);
                Vector2 vel = Vector2.UnitY.RotateRandom(0.05f) * percent * -7;
                int length = (int)count / 4;
                if (Main.LocalPlayer.miscCounter % 4 == 0)
                    ParticleSystem.NewParticle(pos, vel, new FlameParticle3(Projectile, 30, 0, 1, 0.2f, 0.1f, 2), c, percent * 0.08f);
            }
            else
                Projectile.Kill();
            Timer++;
        }
        public float count = 0;
        public float Counter()
        {
            int num = 0;
            foreach(NPC npc in Main.ActiveNPCs)
            {
                if (!npc.active || !npc.HasBuff(BuffType<CandleIgnition>()))
                    continue;

                num += npc.RedemptionNPCBuff().ignitionCount;
            }
            count = MathHelper.Clamp(num, 0, 29);
            return count;
        }
        private float flareScale;
        private float flareOpacity;
        public override bool PreDraw(ref Color lightColor)
        {
            Player player = Main.player[Projectile.owner];
            Texture2D texture = TextureAssets.Projectile[Projectile.type].Value;
            Rectangle rect = new(0, 0, texture.Width, texture.Height);
            Vector2 drawOrigin = new(texture.Width / 2, texture.Height / 2);
            float percent = Utils.GetLerpValue(0, 29, count, true);
            Vector2 pos = player.Top + new Vector2(0, percent * -40 - 10);

            Main.spriteBatch.End();
            Main.spriteBatch.BeginAdditive();

            Main.EntitySpriteDraw(texture, pos + new Vector2(Main.rand.NextFloat(-0.2f, 0.2f)) - Main.screenPosition, rect, Color.White * flareOpacity, 0f, drawOrigin, count / 25 * flareScale, SpriteEffects.None, 0f);
            Main.EntitySpriteDraw(texture, pos + new Vector2(Main.rand.NextFloat(-0.2f, 0.2f)) - Main.screenPosition, rect, Color.White * flareOpacity, 0f, drawOrigin, count / 30 * flareScale, SpriteEffects.None, 0f);

            Main.spriteBatch.End();
            Main.spriteBatch.BeginDefault();
            return false;
        }
    }
}
