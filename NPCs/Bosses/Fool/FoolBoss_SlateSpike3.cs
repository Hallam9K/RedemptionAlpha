using Microsoft.Xna.Framework.Graphics;
using Redemption.BaseExtension;
using Redemption.Dusts.Tiles;
using Redemption.Globals;
using Redemption.Projectiles;
using System;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.ID;

namespace Redemption.NPCs.Bosses.Fool
{
    public class FoolBoss_SlateSpike3 : ModRedeProjectile
    {
        public Vector2[] oldPos = new Vector2[6];
        public override void SetStaticDefaults()
        {
            ProjectileID.Sets.TrailCacheLength[Projectile.type] = 6;
            ProjectileID.Sets.TrailingMode[Projectile.type] = 0;
            ElementID.ProjEarth[Type] = true;
            ElementID.ProjPsychic[Type] = true;
        }
        public override void SetDefaults()
        {
            Projectile.width = 20;
            Projectile.height = 20;
            Projectile.hostile = true;
            Projectile.friendly = true;
            Projectile.tileCollide = false;
            Projectile.ignoreWater = false;
            Projectile.timeLeft = 600;
            Projectile.extraUpdates = 1;
            Projectile.rotation = RedeHelper.RandomRotation();
            Projectile.Redemption().friendlyHostile = true;
        }
        public override void OnHitPlayer(Player target, Player.HurtInfo info)
        {
            Projectile.Kill();
        }
        public override bool? SafeCanHitNPC(NPC target) => Projectile.ai[1] > 1 ? null : false;
        public override bool CanHitPlayer(Player target) => Projectile.ai[1] > 1;

        public override void AI()
        {
            NPC npc = Main.npc[(int)Projectile.ai[2]];
            if (!npc.active || npc.ModNPC == null || npc.ModNPC is not FoolBoss || npc.ai[0] != 7 || !npc.HasValidTarget)
            {
                Projectile.Kill();
                return;
            }

            Entity attacker = (npc.ModNPC as ModRedeNPC).Attacker();
            
            if (!Projectile.reflected)
                Projectile.ai[0] = npc.ai[1];

            if (Projectile.timeLeft < 590)
                Projectile.tileCollide = true;
            switch (Projectile.ai[1])
            {
                case 0:
                    Projectile.velocity *= .95f;
                    if (Projectile.ai[0] >= 50)
                    {
                        Projectile.ai[1] = 1;
                        Projectile.netUpdate = true;
                    }
                    break;
                case 1:
                    magicOpacity += .05f;
                    Projectile.velocity *= .96f;
                    Projectile.position.Y += (float)Math.Sin(Projectile.localAI[0]++ / 2 / 15) / 3;
                    Projectile.rotation.SlowRotation((attacker.Center + (attacker.velocity * 20) - Projectile.Center).ToRotation() + MathHelper.PiOver2, MathHelper.Pi / 40);
                    if (Projectile.ai[0] >= 90)
                    {
                        Projectile.velocity = RedeHelper.PolarVector(Main.rand.Next(10, 16), Projectile.rotation - MathHelper.PiOver2);
                        Projectile.ai[1] = 2;
                        Projectile.netUpdate = true;
                    }
                    break;
            }
            magicOpacity = MathHelper.Min(magicOpacity, 1);
            for (int k = oldPos.Length - 1; k > 0; k--)
                oldPos[k] = oldPos[k - 1];
            oldPos[0] = Projectile.Center;
        }
        public override void OnKill(int timeLeft)
        {
            for (int i = 0; i < 5; i++)
            {
                int dustIndex = Dust.NewDust(Projectile.position, Projectile.width, Projectile.height, DustType<SlateRubbleDust>(), Scale: 2);
                Main.dust[dustIndex].noGravity = false;
            }
            if (Main.rand.NextBool(3))
                SoundEngine.PlaySound(CustomSounds.RockImpact, Projectile.position);

            SoundEngine.PlaySound(SoundID.DD2_MonkStaffGroundImpact with { Volume = .6f }, Projectile.position);
            for (int i = 0; i < 10; i++)
            {
                int d = Dust.NewDust(Projectile.position, Projectile.width, Projectile.height, DustType<SlateRubbleDust>(),
                    Projectile.velocity.X * .4f, -Projectile.velocity.Y, Scale: 2);
                Main.dust[d].fadeIn = 300;
            }
        }
        float drawTimer;
        float magicOpacity;
        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D texture = TextureAssets.Projectile[Projectile.type].Value;
            Texture2D glow = Request<Texture2D>("Redemption/Textures/WhiteGlow").Value;
            Vector2 drawOrigin = texture.Size() / 2;
            var effects = Projectile.spriteDirection == -1 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;

            Main.EntitySpriteDraw(glow, Projectile.Center - Main.screenPosition, null, Projectile.GetAlpha(Color.LightGreen with { A = 0 }) * .5f * magicOpacity, Projectile.rotation, glow.Size() / 2, Projectile.scale * .3f, effects, 0);

            for (int k = 0; k < Projectile.oldPos.Length; k++)
            {
                Vector2 drawPos = oldPos[k] - Main.screenPosition;
                Color color = Projectile.GetAlpha(Color.LightGreen with { A = 0 }) * ((Projectile.oldPos.Length - k) / (float)Projectile.oldPos.Length);
                Main.EntitySpriteDraw(texture, drawPos, null, color * magicOpacity, Projectile.rotation, drawOrigin, Projectile.scale, effects, 0);
            }

            RedeDraw.DrawTreasureBagEffect(Main.spriteBatch, texture, ref drawTimer, Projectile.Center - Main.screenPosition, null, Color.LightGreen, Projectile.rotation, drawOrigin, Projectile.scale, effects, magicOpacity);

            Main.EntitySpriteDraw(texture, Projectile.Center - Main.screenPosition, null, Projectile.GetAlpha(lightColor), Projectile.rotation, drawOrigin, Projectile.scale, effects, 0);
            return false;
        }
        public override bool OnTileCollide(Vector2 oldVelocity)
        {
            Collision.HitTiles(Projectile.position, oldVelocity, Projectile.width, Projectile.height);
            return true;
        }
    }
}