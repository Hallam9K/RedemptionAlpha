using ParticleLibrary.Utilities;
using Redemption.Base;
using Redemption.Globals;
using Redemption.Helpers;
using Redemption.Textures;
using System;
using System.Collections.Generic;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.NPCs.Bosses.Fool.P2
{
    public class FoolBoss_P2_LineTelegraph : ModProjectile
    {
        public override string Texture => Redemption.EMPTY_TEXTURE;
        public override void SetStaticDefaults()
        {
            ProjectileID.Sets.DrawScreenCheckFluff[Type] = 99999999;
        }
        public override void SetDefaults()
        {
            Projectile.width = 2;
            Projectile.height = 2;
            Projectile.alpha = 255;
            Projectile.hide = true;
            Projectile.hostile = false;
            Projectile.friendly = false;
            Projectile.tileCollide = false;
            Projectile.ignoreWater = false;
        }
        public override bool ShouldUpdatePosition() => false;
        private ref float ShouldFollowTarget => ref Projectile.ai[0]; //0 : no, 1: yes
        private ref float FollowHost => ref Projectile.ai[1]; //0 : no, 1: npc, 2: projectile
        private ref float HostIndex => ref Projectile.ai[2];
        private ref float Timer => ref Projectile.localAI[0];
        public Entity hostToFollow;
        public override void AI()
        {
            NPC host = Main.npc[(int)Projectile.ai[2]];
            if (!host.active || host.ModNPC == null || host.ModNPC is not FoolBoss_P2)
            {
                Projectile.Kill();
                return;
            }
            int extraTime = 0;
            if (ShouldFollowTarget != 0)
            {
                extraTime = 10;
                if (Timer <= TeleMaxTime)
                {
                    Player target = Main.player[Projectile.owner];
                    Projectile.velocity = Projectile.Center.DirectionTo(target.Center);
                }
            }
            if (hostToFollow != null)
                Projectile.Center = hostToFollow.Center;

            Projectile.rotation = Projectile.velocity.ToRotation();
            Projectile.Opacity = BaseUtility.MultiLerp(EaseFunction.Linear.Ease(Timer / (TeleMaxTime + extraTime)), 0, 1, 0);

            if (LengthLimit)
            {
                int attempt = 100;
                for (int k = 0; k < attempt; k++)
                {
                    Vector2 posCheck = Projectile.Center + Vector2.UnitX.RotatedBy(Projectile.rotation) * k * 20;

                    if (MiscHelper.PointInTile(posCheck) || k == attempt - 1)
                    {
                        TeleLength = MathF.Max(1, Projectile.Center.Distance(posCheck) / 40f);
                        break;
                    }
                }
            }

            if (++Timer >= TeleMaxTime + extraTime)
                Projectile.Kill();
        }
        public float TeleMaxTime = 10;
        public Color TeleColor = Color.LightGreen;
        public int TeleColorIntensity = 2;
        public float TeleLength = 20;
        public float TeleWidth = 1;
        public bool LengthLimit;
        public override bool PreDraw(ref Color lightColor)
        {
            var fadeTele = CommonTextures.FadeTelegraph;
            var fadeTeleCap = CommonTextures.FadeTelegraphCap;
            Color col = TeleColor * Projectile.Opacity;

            Main.spriteBatch.End();
            Main.spriteBatch.BeginAdditive();
            for(int i = 0; i < TeleColorIntensity; i++)
            {
                Main.spriteBatch.Draw(fadeTele.Value, Projectile.Center - Main.screenPosition, new Rectangle(0, 0, 64, 128), col, Projectile.rotation, new Vector2(0, 64), new Vector2(TeleLength, TeleWidth), 0, 0f);
                Main.spriteBatch.Draw(fadeTeleCap.Value, Projectile.Center - Main.screenPosition, new Rectangle(0, 0, 64, 128), col, Projectile.rotation + MathHelper.Pi, new Vector2(0, 64), new Vector2(TeleWidth, TeleWidth), 0, 0f);
            }
            Main.spriteBatch.End();
            Main.spriteBatch.BeginDefault();
            return false;
        }
        public override void DrawBehind(int index, List<int> behindNPCsAndTiles, List<int> behindNPCs, List<int> behindProjectiles, List<int> overPlayers, List<int> overWiresUI)
        {
            behindNPCsAndTiles.Add(index);
        }
    }
}