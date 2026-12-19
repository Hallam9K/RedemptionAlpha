using CollisionLib;
using Microsoft.Xna.Framework.Graphics;
using Redemption.BaseExtension;
using Redemption.Buffs.Debuffs;
using Redemption.Dusts.Tiles;
using Redemption.Globals;
using Redemption.Projectiles;
using ReLogic.Content;
using System;
using System.Collections.Generic;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.ID;

namespace Redemption.NPCs.Bosses.Fool
{
    public class FoolBoss_Pillar : ModRedeProjectile
    {
        public override void SetStaticDefaults()
        {
            ProjectileID.Sets.DontAttachHideToAlpha[Type] = true;
            ElementID.ProjEarth[Type] = true;
        }
        public CollisionSurface[] colliders = null;
        public override bool PreAI()
        {
            if (Projectile.ai[1] > 65 && (colliders == null || colliders.Length != 4))
            {
                colliders = new CollisionSurface[] {
                    new CollisionSurface(Projectile.TopLeft, Projectile.TopRight, new int[] { 1, 1, 1, 1 }, true),
                    new CollisionSurface(Projectile.TopLeft, Projectile.BottomLeft, new int[] { 1, 1, 1, 1 }, true),
                    new CollisionSurface(Projectile.TopRight, Projectile.BottomRight, new int[] { 1, 1, 1, 1 }, true),
                    new CollisionSurface(Projectile.BottomLeft, Projectile.BottomRight, new int[] { 1, 1, 1, 1 }, true) };
            }
            return true;
        }

        public override void SetDefaults()
        {
            Projectile.width = 34;
            Projectile.height = 110;
            Projectile.hostile = true;
            Projectile.friendly = true;
            Projectile.penetrate = -1;
            Projectile.timeLeft = 180;
            Projectile.alpha = 255;
            Projectile.tileCollide = false;
            Projectile.hide = true;
            Projectile.Redemption().friendlyHostile = true;
            Projectile.GetGlobalProjectile<TimeStopProjectile>().TimeFreezeImmune = true;
        }
        public override bool? SafeCanHitNPC(NPC target) => Projectile.velocity.Length() != 0 ? null : false;
        public override bool CanHitPlayer(Player target) => false;
        public override void DrawBehind(int index, List<int> behindNPCsAndTiles, List<int> behindNPCs, List<int> behindProjectiles, List<int> overPlayers, List<int> overWiresUI)
        {
            behindNPCsAndTiles.Add(index);
        }
        public override void AI()
        {
            if (Projectile.ai[1] < 60)
            {
                int dustIndex = Dust.NewDust(Projectile.position - new Vector2(0, 10), Projectile.width, 2, DustType<SlateRubbleDust>(), Scale: 1);
                Main.dust[dustIndex].noGravity = false;

                int d = Dust.NewDust(Projectile.position - new Vector2(0, 10), Projectile.width, 2, DustType<SlateRubbleDust>());
                Main.dust[d].fadeIn = 300;
            }
            if (++Projectile.ai[1] < 60)
                Projectile.alpha -= 10;
            else
                magicOpacity += .1f;

            magicOpacity = Math.Min(magicOpacity, 1);

            Player player = Main.player[(int)Projectile.ai[0]];
            NPC boss = Main.npc[(int)Projectile.ai[2]];
            if (Projectile.ai[1] < 40)
                Projectile.position.X = MathHelper.Lerp(boss.position.X, player.position.X + (player.velocity.X * 25), EaseFunction.EaseQuadOut.Ease(Projectile.ai[1] / 40f));
            if (Projectile.ai[1] == 60)
            {
                SoundEngine.PlaySound(SoundID.Item14, Projectile.position);
                Main.LocalPlayer.RedemptionScreen().ScreenShakeOrigin = Projectile.Center;
                Main.LocalPlayer.RedemptionScreen().ScreenShakeIntensity += 20;
                for (int i = 0; i < 40; i++)
                {
                    int d = Dust.NewDust(Projectile.position + new Vector2(0, -20), Projectile.width, 2, DustType<SlateRubbleDust>(), Scale: 2);
                    Main.dust[d].fadeIn = 300;
                    Main.dust[d].velocity.Y -= Main.rand.Next(3, 15);
                }

                if (!Main.dedServ)
                    SoundEngine.PlaySound(CustomSounds.EarthBoom, Projectile.position);
                Projectile.velocity.Y -= 20;
            }
            else if (Projectile.ai[1] == 65)
                Projectile.velocity.Y = 0;
            else if (Projectile.ai[1] > 70)
            {
                magicOpacity -= .2f;
                Projectile.alpha += 10;
                if (Projectile.alpha >= 255)
                    Projectile.Kill();
            }
            Projectile.alpha = Math.Max(Projectile.alpha, 0);
            for (int p = 0; p < Main.maxPlayers; p++)
            {
                Player target = Main.player[p];
                if (!target.active || target.dead || Projectile.velocity.Length() == 0 || !Projectile.Hitbox.Intersects(target.Hitbox))
                    continue;

                target.AddBuff(BuffType<StunnedDebuff>(), 120);
                target.velocity.Y = -18;
            }
            if (Projectile.alpha < 100 && Projectile.ai[1] > 65 && !Main.LocalPlayer.HasBuff<StunnedDebuff>() && Helpers.MiscHelper.OnScreen(Projectile.Center - Main.screenPosition) && colliders != null && colliders.Length == 4)
            {
                colliders[0].Update();
                colliders[0].endPoints[0] = Projectile.Center + (Projectile.TopLeft - Projectile.Center).RotatedBy(Projectile.rotation);
                colliders[0].endPoints[1] = Projectile.Center + (Projectile.TopRight - Projectile.Center).RotatedBy(Projectile.rotation);

                colliders[1].Update();
                colliders[1].endPoints[0] = Projectile.Center + (Projectile.TopLeft - Projectile.Center).RotatedBy(Projectile.rotation);
                colliders[1].endPoints[1] = Projectile.Center + (Projectile.BottomLeft - Projectile.Center).RotatedBy(Projectile.rotation);

                colliders[2].Update();
                colliders[2].endPoints[0] = Projectile.Center + (Projectile.TopRight - Projectile.Center).RotatedBy(Projectile.rotation);
                colliders[2].endPoints[1] = Projectile.Center + (Projectile.BottomRight - Projectile.Center).RotatedBy(Projectile.rotation);

                colliders[3].Update();
                colliders[3].endPoints[0] = Projectile.Center + (Projectile.BottomLeft - Projectile.Center).RotatedBy(Projectile.rotation);
                colliders[3].endPoints[1] = Projectile.Center + (Projectile.BottomRight - Projectile.Center).RotatedBy(Projectile.rotation);
            }
        }
        public override void PostAI()
        {
            if (colliders != null)
            {
                foreach (CollisionSurface collider in colliders)
                    collider.PostUpdate();
            }
        }
        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            target.AddBuff(BuffType<StunnedDebuff>(), 180);
            if (target.knockBackResist > 0)
                target.velocity.Y = -20 * target.knockBackResist;
        }
        float drawTimer;
        float magicOpacity;
        Asset<Texture2D> flare;
        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D texture = TextureAssets.Projectile[Projectile.type].Value;
            flare ??= Request<Texture2D>("Redemption/Textures/BigFlare");
            Vector2 drawOrigin = texture.Size() / 2;
            var effects = Projectile.spriteDirection == -1 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;

            Main.EntitySpriteDraw(flare.Value, Projectile.Center - new Vector2(0, Projectile.height / 2) - Main.screenPosition, null, Projectile.GetAlpha(Color.LightGreen with { A = 0 }), MathHelper.PiOver2, flare.Size() / 2, Projectile.scale * .4f, effects, 0);

            RedeDraw.DrawTreasureBagEffect(Main.spriteBatch, texture, ref drawTimer, Projectile.Center - Main.screenPosition, null, Color.LightGreen, Projectile.rotation, drawOrigin, Projectile.scale, effects, magicOpacity);

            Main.EntitySpriteDraw(texture, Projectile.Center - Main.screenPosition, null, Projectile.GetAlpha(lightColor), Projectile.rotation, drawOrigin, Projectile.scale, effects, 0);
            return false;
        }
    }
}