using Microsoft.Xna.Framework.Graphics;
using Redemption.BaseExtension;
using Redemption.Buffs.Debuffs;
using Redemption.Globals;
using Redemption.Globals.Projectiles;
using Redemption.Projectiles;
using System;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.NPCs.Bosses.Cleaver
{
    public class PhantomCleaver : ModRedeProjectile
    {
        public override void SetStaticDefaults()
        {
            // DisplayName.SetDefault("Phantom Cleaver");
            ProjectileID.Sets.TrailCacheLength[Projectile.type] = 5;
            ProjectileID.Sets.TrailingMode[Projectile.type] = 0;
        }
        public override void SetDefaults()
        {
            Projectile.width = 70;
            Projectile.height = 280;
            Projectile.penetrate = -1;
            Projectile.hostile = true;
            Projectile.friendly = true;
            Projectile.ignoreWater = true;
            Projectile.tileCollide = false;
            Projectile.alpha = 255;
            Projectile.Redemption().friendlyHostile = true;
        }
        public float rot;
        public override void AI()
        {
            NPC host = Main.npc[(int)Projectile.ai[2]];
            Entity attacker = HostAttacker();

            Lighting.AddLight(Projectile.Center, Projectile.Opacity * 0.5f, 0f, 0f);
            switch (Projectile.localAI[0])
            {
                case 0:
                    if (attacker != null)
                        Projectile.rotation = Projectile.DirectionTo(attacker.Center).ToRotation() + 1.57f;
                    rot = Projectile.rotation;
                    Projectile.alpha -= 5;
                    Projectile.velocity *= 0.97f;
                    if (Projectile.velocity.Length() < 1 && Projectile.alpha <= 0)
                    {
                        Projectile.velocity *= 0;
                        Projectile.localAI[0] = 1;
                    }
                    break;
                case 1:
                    Projectile.hostile = true;
                    Projectile.rotation = rot;
                    rot.SlowRotation(Projectile.velocity.ToRotation() + 1.57f, (float)Math.PI / 30f);
                    if (Projectile.localAI[1] == 0)
                    {
                        if (attacker != null)
                        {
                            SoundEngine.PlaySound(SoundID.Item74, Projectile.position);
                            Projectile.velocity = Projectile.DirectionTo(attacker.Center) * 30;
                        }
                        Projectile.localAI[1] = 1;
                    }
                    Projectile.alpha += 3;
                    if (Projectile.alpha >= 255)
                        Projectile.Kill();
                    break;
            }
        }
        public override bool? SafeCanHitNPC(NPC target) => Projectile.localAI[0] == 1 ? null : false;
        public override bool CanHitPlayer(Player target) => Projectile.localAI[0] == 1;
        public override void OnHitPlayer(Player target, Player.HurtInfo info)
        {
            target.AddBuff(BuffType<SnippedDebuff>(), Main.expertMode ? 400 : 200);
        }
        public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox)
        {
            Vector2 unit = new Vector2(1.5f, 0).RotatedBy(Projectile.rotation + -MathHelper.PiOver2);
            float point = 0f;
            if (Collision.CheckAABBvLineCollision(targetHitbox.TopLeft(), targetHitbox.Size(), Projectile.Center - unit * 72,
                Projectile.Center + unit * 72, 66, ref point))
                return true;
            return false;
        }
        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D texture = TextureAssets.Projectile[Projectile.type].Value;
            Vector2 drawOrigin = new(texture.Width / 2, Projectile.height / 2);
            for (int k = 0; k < Projectile.oldPos.Length; k++)
            {
                Vector2 drawPos = Projectile.oldPos[k] - Main.screenPosition + drawOrigin;
                Color color = Projectile.GetAlpha(RedeColor.RedPulse) * ((Projectile.oldPos.Length - k) / (float)Projectile.oldPos.Length);
                Main.EntitySpriteDraw(texture, drawPos, null, color, Projectile.rotation, drawOrigin, Projectile.scale, SpriteEffects.None, 0);
            }
            Main.EntitySpriteDraw(texture, Projectile.Center - Main.screenPosition, null, Projectile.GetAlpha(RedeColor.RedPulse), Projectile.rotation, drawOrigin, Projectile.scale, SpriteEffects.None, 0);
            return false;
        }
    }
    public class PhantomCleaver_F : ModProjectile
    {
        public override string Texture => "Redemption/NPCs/Bosses/Cleaver/PhantomCleaver";
        public override void SetStaticDefaults()
        {
            // DisplayName.SetDefault("Phantom Cleaver");
            ProjectileID.Sets.TrailCacheLength[Projectile.type] = 5;
            ProjectileID.Sets.TrailingMode[Projectile.type] = 0;
        }
        public override void SetDefaults()
        {
            Projectile.width = 70;
            Projectile.height = 280;
            Projectile.penetrate = -1;
            Projectile.hostile = false;
            Projectile.friendly = false;
            Projectile.ignoreWater = true;
            Projectile.tileCollide = false;
            Projectile.alpha = 255;
        }
        public ref float TargetRot => ref Projectile.ai[1];
        public override void AI()
        {
            Lighting.AddLight(Projectile.Center, Projectile.Opacity * 0.5f, 0f, 0f);
            switch (Projectile.localAI[0])
            {
                case 0:
                    if (Projectile.OwnedLocally)
                    {
                        TargetRot = Projectile.DirectionTo(Main.MouseWorld).ToRotation() + 1.57f;
                        Projectile.netUpdate = true;
                    }
                    Projectile.alpha -= 5;
                    Projectile.velocity *= 0.97f;
                    Projectile.rotation = TargetRot;
                    if (Projectile.velocity.Length() < 1 && Projectile.alpha <= 0)
                    {
                        SoundEngine.PlaySound(SoundID.Item74, Projectile.position);
                        if (Projectile.OwnedLocally)
                        {
                            Projectile.velocity = Projectile.DirectionTo(Main.MouseWorld) * 30;
                            Projectile.netUpdate = true;
                        }
                        Projectile.localAI[0] = 1;
                    }
                    break;
                case 1:
                    Projectile.rotation.SlowRotation(Projectile.velocity.ToRotation() + 1.57f, MathF.PI / 30f);
                    Projectile.friendly = true;
                    Projectile.alpha += 3;
                    if (Projectile.alpha >= 255)
                        Projectile.Kill();
                    break;
            }
        }
        public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox)
        {
            Vector2 unit = new Vector2(1.5f, 0).RotatedBy(Projectile.rotation + -MathHelper.PiOver2);
            float point = 0f;
            if (Collision.CheckAABBvLineCollision(targetHitbox.TopLeft(), targetHitbox.Size(), Projectile.Center - unit * 72,
                Projectile.Center + unit * 72, 66, ref point))
                return true;
            return false;
        }

        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D texture = TextureAssets.Projectile[Projectile.type].Value;
            Vector2 drawOrigin = new(texture.Width / 2, Projectile.height / 2);
            for (int k = 0; k < Projectile.oldPos.Length; k++)
            {
                Vector2 drawPos = Projectile.oldPos[k] - Main.screenPosition + drawOrigin;
                Color color = Projectile.GetAlpha(RedeColor.RedPulse) * ((Projectile.oldPos.Length - k) / (float)Projectile.oldPos.Length);
                Main.EntitySpriteDraw(texture, drawPos, null, color, Projectile.rotation, drawOrigin, Projectile.scale, SpriteEffects.None, 0);
            }
            Main.EntitySpriteDraw(texture, Projectile.Center - Main.screenPosition, null, Projectile.GetAlpha(RedeColor.RedPulse), Projectile.rotation, drawOrigin, Projectile.scale, SpriteEffects.None, 0);
            return false;
        }
    }
    public class PhantomCleaver2_Spawner : ModProjectile
    {
        public override string Texture => Redemption.EMPTY_TEXTURE;
        public override void SetStaticDefaults()
        {
            // DisplayName.SetDefault("Phantom Cleaver");
        }
        public override void SetDefaults()
        {
            Projectile.width = 98;
            Projectile.height = 280;
            Projectile.penetrate = -1;
            Projectile.hostile = false;
            Projectile.friendly = false;
            Projectile.ignoreWater = true;
            Projectile.tileCollide = false;
            Projectile.alpha = 255;
            Projectile.timeLeft = 16;
        }
        public override void AI()
        {
            if (Projectile.localAI[0] % 3 == 0 && Projectile.OwnedLocally)
            {
                var source = Projectile.GetSource_FromAI();
                if (Projectile.ai[2] >= 0 & Main.npc[(int)Projectile.ai[2]].active)
                    source = Main.npc[(int)Projectile.ai[2]].GetSource_FromAI();

                Projectile.localAI[1] += 5;
                Projectile.NewProjectile(source, Projectile.Center, new Vector2(Projectile.localAI[1], 0), ProjectileType<PhantomCleaver2>(), Projectile.damage, Projectile.knockBack, Projectile.owner, ai2: Projectile.ai[2]);
                Projectile.NewProjectile(source, Projectile.Center, new Vector2(-Projectile.localAI[1], 0), ProjectileType<PhantomCleaver2>(), Projectile.damage, Projectile.knockBack, Projectile.owner, ai2: Projectile.ai[2]);
            }
        }
    }
    public class PhantomCleaver2 : ModRedeProjectile
    {
        public override string Texture => "Redemption/NPCs/Bosses/Cleaver/PhantomCleaver";
        public override void SetStaticDefaults()
        {
            // DisplayName.SetDefault("Phantom Cleaver");
            ProjectileID.Sets.TrailCacheLength[Projectile.type] = 5;
            ProjectileID.Sets.TrailingMode[Projectile.type] = 0;
        }
        public override void SetDefaults()
        {
            Projectile.width = 70;
            Projectile.height = 280;
            Projectile.penetrate = -1;
            Projectile.hostile = false;
            Projectile.friendly = false;
            Projectile.ignoreWater = true;
            Projectile.tileCollide = false;
            Projectile.alpha = 255;
            Projectile.Redemption().friendlyHostile = true;
        }
        public float rot;
        public override void AI()
        {
            Lighting.AddLight(Projectile.Center, Projectile.Opacity * 0.5f, 0f, 0f);
            Projectile.rotation = (float)Math.PI;
            switch (Projectile.localAI[0])
            {
                case 0:
                    Projectile.alpha -= 5;
                    Projectile.velocity *= 0.97f;
                    if (Projectile.velocity.Length() < 1 && Projectile.alpha <= 0)
                    {
                        Projectile.velocity *= 0;
                        Projectile.localAI[0] = 1;
                    }
                    break;
                case 1:
                    Projectile.hostile = true;
                    Projectile.friendly = true;
                    if (Projectile.localAI[1] == 0)
                    {
                        SoundEngine.PlaySound(SoundID.Item74, Projectile.position);
                        Projectile.velocity.Y = 20;
                        Projectile.localAI[1] = 1;
                    }
                    Projectile.alpha += 3;
                    if (Projectile.alpha >= 255)
                        Projectile.Kill();
                    break;
            }
        }
        public override void OnHitPlayer(Player target, Player.HurtInfo info)
        {
            target.AddBuff(BuffType<SnippedDebuff>(), Main.expertMode ? 400 : 200);
        }
        public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox)
        {
            Vector2 unit = new Vector2(1.5f, 0).RotatedBy(Projectile.rotation + -MathHelper.PiOver2);
            float point = 0f;
            if (Collision.CheckAABBvLineCollision(targetHitbox.TopLeft(), targetHitbox.Size(), Projectile.Center - unit * 72,
                Projectile.Center + unit * 72, 66, ref point))
                return true;
            return false;
        }
        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D texture = TextureAssets.Projectile[Projectile.type].Value;
            Vector2 drawOrigin = new(texture.Width / 2, Projectile.height / 2);
            for (int k = 0; k < Projectile.oldPos.Length; k++)
            {
                Vector2 drawPos = Projectile.oldPos[k] - Main.screenPosition + drawOrigin;
                Color color = Projectile.GetAlpha(RedeColor.RedPulse) * ((Projectile.oldPos.Length - k) / (float)Projectile.oldPos.Length);
                Main.EntitySpriteDraw(texture, drawPos, null, color, Projectile.rotation, drawOrigin, Projectile.scale, SpriteEffects.None, 0);
            }
            Main.EntitySpriteDraw(texture, Projectile.Center - Main.screenPosition, null, Projectile.GetAlpha(RedeColor.RedPulse), Projectile.rotation, drawOrigin, Projectile.scale, SpriteEffects.None, 0);
            return false;
        }
    }
}