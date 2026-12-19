using Microsoft.Xna.Framework.Graphics;
using ParticleLibrary.Utilities;
using Redemption.Base;
using Redemption.BaseExtension;
using Redemption.Dusts.Tiles;
using Redemption.Globals;
using Redemption.Particles;
using Redemption.Projectiles;
using ReLogic.Content;
using System.Collections.Generic;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.ID;

namespace Redemption.NPCs.Bosses.Fool.P2
{
    public class FoolBoss_P2_SlateSpike : ModRedeProjectile
    {
        public override void SetStaticDefaults()
        {
            ElementID.ProjEarth[Type] = true;
            ProjectileID.Sets.DontAttachHideToAlpha[Type] = true;
        }
        int maxTime;
        float origScale;
        public override void SetDefaults()
        {
            Projectile.width = 34;
            Projectile.height = 34;
            Projectile.scale = 1;
            origScale = Main.rand.NextFloat(0.8f, 1.2f);
            Projectile.frame = Main.rand.Next(2);
            Projectile.alpha = 255;
            Projectile.rotation = 3.14f;
            Projectile.hide = true;

            Projectile.hostile = false;
            Projectile.friendly = false;
            Projectile.tileCollide = false;

            Projectile.timeLeft = 600;
            maxTime = Projectile.timeLeft;
            Projectile.penetrate = 1;
            Projectile.extraUpdates = 1;
            positionVector = Vector2.UnitY;
        }
        Vector2 positionVector;
        public override void AI()
        {
            NPC host = Main.npc[(int)Projectile.ai[2]];
            if (!host.active || host.ModNPC == null || host.ModNPC is not FoolBoss_P2 )
            {
                Projectile.Kill();
                return;
            }
            Projectile.scale = origScale * Utils.GetLerpValue(maxTime, maxTime - 40, Projectile.timeLeft, true);
            Projectile.Opacity = Utils.GetLerpValue(maxTime, maxTime - 40, Projectile.timeLeft, true);
            Projectile.rotation.SlowRotation(positionVector.ToRotation() + 1.57f, 0.05f);

            if (Projectile.timeLeft == maxTime)
            {
                float top = BaseWorldGen.GetFirstTileCeiling((int)Projectile.Center.X / 16, (int)Projectile.Center.Y / 16) * 16;
                Projectile.Center = new Vector2(Projectile.Center.X, top);
                Projectile.spriteDirection = Main.rand.NextBool() ? 1 : -1;
            }
            if (Projectile.timeLeft == maxTime - 20)
            {
                if (Main.netMode != NetmodeID.MultiplayerClient)
                {
                    int proj = Projectile.NewProjectile(null, Projectile.Center, Projectile.velocity, ProjectileType<FoolBoss_P2_LineTelegraph>(), 0, 0, -1, ai2: Host().whoAmI);
                    FoolBoss_P2_LineTelegraph telegraph = (FoolBoss_P2_LineTelegraph)Main.projectile[proj].ModProjectile;
                    telegraph.TeleMaxTime = 40;
                    telegraph.TeleColor = Color.LightGreen;
                    telegraph.TeleLength = 60;
                    telegraph.TeleWidth = 0.2f;
                }
            }
            if (Projectile.ai[0] <= 1)
            {
                if (!Projectile.reflected)
                    Projectile.hostile = Projectile.timeLeft < maxTime - 40;
                Projectile.tileCollide = Projectile.timeLeft < maxTime - 40;

                if (Projectile.tileCollide && Projectile.Center.Distance(host.Center) < 100)
                {
                    Vector2 pos = Vector2.Lerp(Projectile.Left, Projectile.Right, Main.rand.NextFloat());
                    RedeParticleManager.CreateAdditiveGlowParticle(pos, Vector2.Zero, Vector2.One * 0.25f, Color.LightGreen, 12);
                    Projectile.timeLeft = 60;
                    Projectile.velocity *= 0.75f;
                    Projectile.ai[0] = 1;
                    Projectile.hostile = false;
                    Projectile.tileCollide = false;
                }
            }
            if (Projectile.ai[0] == 2)
            {
                Projectile.timeLeft = 180;
                float rotation = ((int)(Projectile.localAI[0] + 1) / 2) * (Projectile.localAI[0] % 2 * 2 - 1);
                positionVector = host.Center.DirectionTo(HostAttacker().Center).RotatedBy(rotation * 0.3f) * 15;
                Projectile.Move(host.Center + positionVector * 10 + RedeHelper.Spread(5), 20, 2);
            }
            if (Projectile.ai[0] == 3)
            {
                Projectile.reflected = false;
                Projectile.velocity = positionVector * 1.25f;
                Projectile.ai[0] = 4;
                SoundEngine.PlaySound(SoundID.Item70, Projectile.position);
                if (!Main.dedServ)
                    SoundEngine.PlaySound(CustomSounds.Swoosh1, Projectile.position);
            }
            if (Projectile.ai[0] == 4)
            {
                if (!Projectile.reflected)
                    Projectile.hostile = true;
                Projectile.tileCollide = true;
                Projectile.rotation += Projectile.velocity.Length() * 0.009f;
            }
            if (Projectile.velocity.Length() < 15)
                Projectile.velocity *= 1.03f;

            for (int k = oldPos.Length - 1; k > 0; k--)
                oldPos[k] = oldPos[k - 1];
            oldPos[0] = Projectile.Center;
        }
        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            if (target.Redemption().spiritSummon)
                target.Redemption().spiritSummonHitCD = 0;
        }
        public override bool OnTileCollide(Vector2 oldVelocity)
        {
            return true;
        }
        public override void OnKill(int timeLeft)
        {
            if (Main.rand.NextBool(4))
                SoundEngine.PlaySound(CustomSounds.RockImpact, Projectile.position);

            SoundEngine.PlaySound(SoundID.DD2_MonkStaffGroundImpact with { Volume = .6f }, Projectile.position);

            for (int i = 0; i < 5; i++)
            {
                int dustIndex = Dust.NewDust(Projectile.position, Projectile.width, Projectile.height, DustID.GemEmerald, Main.rand.NextFloat(-5, 5), Projectile.velocity.Y * 0.5f * -Main.rand.NextFloat(.5f, 1f), Scale: origScale * 2);
                Main.dust[dustIndex].noGravity = false;
                dustIndex = Dust.NewDust(Projectile.position, Projectile.width, Projectile.height, DustType<SlateRubbleDust>(), Main.rand.NextFloat(-5, 5), Projectile.velocity.Y * 0.5f * -Main.rand.NextFloat(.5f, 1f), Scale: origScale * 2);
                Main.dust[dustIndex].noGravity = false;
                int d = Dust.NewDust(Projectile.position, Projectile.width, Projectile.height, DustType<SlateRubbleDust>(), Main.rand.NextFloat(-5, 5), Projectile.velocity.Y * 0.5f * -Main.rand.NextFloat(.5f, 1f), Scale: origScale * 2);
                Main.dust[d].fadeIn = 300;
            }
        }
        public override void DrawBehind(int index, List<int> behindNPCsAndTiles, List<int> behindNPCs, List<int> behindProjectiles, List<int> overPlayers, List<int> overWiresUI)
        {
            behindNPCs.Add(index);
        }
        Vector2[] oldPos = new Vector2[12];
        public override bool PreDraw(ref Color lightColor)
        {
            SpriteEffects spriteEffects = Projectile.spriteDirection == 1 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;
            Asset<Texture2D> texture = TextureAssets.Projectile[Type];
            Rectangle rect = texture.Frame(1, 2, 0, Projectile.frame);
            Vector2 origin = Vector2.UnitX * rect.Size().X / 2;
            if (Projectile.ai[0] == 4)
                origin = rect.Size() / 2;

            if (Projectile.ai[0] is 0 or 4)
            {
                for (int i = oldPos.Length - 1; i >= 0; i--)
                {
                    Color col = Projectile.GetAlpha(lightColor) * (1 - i / (float)oldPos.Length);
                    Main.EntitySpriteDraw(texture.Value, oldPos[i] - Main.screenPosition, rect, col, Projectile.rotation, origin, Projectile.scale, spriteEffects, 0);
                }
            }
            Main.EntitySpriteDraw(texture.Value, Projectile.Center - Main.screenPosition, rect, Projectile.GetAlpha(lightColor), Projectile.rotation, origin, Projectile.scale, spriteEffects, 0);
            return false;
        }
    }
}