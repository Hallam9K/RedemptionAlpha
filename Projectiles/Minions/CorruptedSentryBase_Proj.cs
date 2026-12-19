using Microsoft.Xna.Framework.Graphics;
using Redemption.Base;
using Redemption.Buffs.Minions;
using Redemption.Globals;
using ReLogic.Content;
using System.Collections.Generic;
using Terraria;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.Projectiles.Minions
{
    public class CorruptedSentryBase_Proj : ModProjectile
    {
        public override void SetStaticDefaults()
        {
            ProjectileID.Sets.MinionSacrificable[Projectile.type] = true;
            ProjectileID.Sets.CultistIsResistantTo[Projectile.type] = true;
            ProjectileID.Sets.MinionTargettingFeature[Projectile.type] = true;
        }
        public override void SetDefaults()
        {
            Projectile.width = 52;
            Projectile.height = 20;
            Projectile.hide = true;
            Projectile.tileCollide = false;
            Projectile.ignoreWater = true;
            Projectile.timeLeft = Projectile.SentryLifeTime;

            Projectile.DamageType = DamageClass.Summon;
            Projectile.friendly = true;
            Projectile.sentry = true;
            Projectile.penetrate = -1;
        }
        public override bool? CanCutTiles() => false;
        public override bool MinionContactDamage() => false;
        private int projBuffed;
        public override void AI()
        {
            Player owner = Main.player[Projectile.owner];

            if (!CheckActive(owner))
                return;

            Lighting.AddLight(Projectile.Center, Projectile.Opacity * 0.2f, Projectile.Opacity * 0, Projectile.Opacity * 0);

            Projectile.AI_GetMyGroupIndexAndFillBlackList(null, out int index, out int total);
            Vector2 pos = owner.RotatedRelativePoint(owner.MountedCenter) + RedeHelper.PolarVector(200, 6.28f / total * index - 1.57f * total);
            Projectile.Move(pos, 40, 0);
            if (Projectile.Distance(owner.Center) > 2000)
                Projectile.Center = owner.MountedCenter;

            Projectile.localAI[1]++;

            if (Projectile.localAI[0] == 0)
            {
                foreach (Projectile proj in Main.ActiveProjectiles)
                {
                    if (!proj.active || !proj.sentry || proj.type == Type || proj.GetGlobalProjectile<CorruptedSentryBase_Proj_Global>().SentryBaseBuffed > 0)
                        continue;

                    projBuffed = proj.whoAmI;
                    Projectile.localAI[0] = 1;
                }
            }
            if (Projectile.localAI[0] == 1 && projBuffed >= 0)
            {
                Projectile p = Main.projectile[projBuffed];
                if (!p.active || !p.sentry || p.type == Type || p.type == ProjectileType<CorruptedSentryBase_Proj>())
                {
                    Projectile.localAI[0] = 0;
                }
                else
                {
                    p.velocity *= 0;
                    p.tileCollide = false;
                    p.Bottom = Projectile.Center;
                    p.position += Projectile.velocity;
                    p.timeLeft = Projectile.SentryLifeTime;
                    p.GetGlobalProjectile<CorruptedSentryBase_Proj_Global>().SentryBaseBuffed = 1;
                    Projectile.timeLeft = Projectile.SentryLifeTime;
                }
            }
        }
        private bool CheckActive(Player owner)
        {
            if (owner.dead || !owner.active)
            {
                owner.ClearBuff(BuffType<CorruptedSentryBaseBuff>());
                return false;
            }

            if (!owner.HasBuff(BuffType<CorruptedSentryBaseBuff>()))
                Projectile.Kill();
            return true;
        }
        public override void OnKill(int timeLeft)
        {
            if (Projectile.localAI[0] == 1)
            {
                Projectile p = Main.projectile[projBuffed];
                p.Kill();
            }
        }
        public override void DrawBehind(int index, List<int> behindNPCsAndTiles, List<int> behindNPCs, List<int> behindProjectiles, List<int> overPlayers, List<int> overWiresUI)
        {
            overPlayers.Add(index);
        }
        public override bool PreDraw(ref Color lightColor)
        {
            Asset<Texture2D> texture = TextureAssets.Projectile[Type];
            Rectangle leftRect = new(0, 0, 12, 14);
            Rectangle rightRect = new(14, 0, 12, 14);
            Rectangle midRect = new(12, 0, 2, 14);

            int width = 50;
            if (Projectile.localAI[0] == 1 && projBuffed >= 0)
            {
                Projectile p = Main.projectile[projBuffed];
                if (p.active && p.type != ProjectileType<CorruptedSentryBase_Proj>())
                {
                    width = p.width;
                }
                DrawGlow(width);
            }

            Vector2 drawOrigin = new(midRect.Width / 2, 0);
            Main.EntitySpriteDraw(texture.Value, Projectile.Center - Main.screenPosition, midRect, Projectile.GetAlpha(Color.White), Projectile.rotation, drawOrigin, new Vector2(width / 2, Projectile.scale), 0, 0);
            drawOrigin = new(leftRect.Width / 2, 0);
            Main.EntitySpriteDraw(texture.Value, Projectile.Center - new Vector2(width / 2, 0) - Main.screenPosition, leftRect, Projectile.GetAlpha(Color.White), Projectile.rotation, drawOrigin, Projectile.scale, 0, 0);
            drawOrigin = new(rightRect.Width / 2, 0);
            Main.EntitySpriteDraw(texture.Value, Projectile.Center + new Vector2(width / 2, 0) - Main.screenPosition, rightRect, Projectile.GetAlpha(Color.White), Projectile.rotation, drawOrigin, Projectile.scale, 0, 0);
            return false;
        }
        private void DrawGlow(float width)
        {
            Texture2D texture = Request<Texture2D>("Redemption/Textures/TileGlow1").Value;
            Rectangle rect = texture.Frame();
            Vector2 origin = rect.Size() / 2;
            Vector2 scale = new Vector2(width * 0.068f, 2) * Projectile.scale;
            Vector2 pos = Projectile.Center - Vector2.UnitY * 8;
            Color col = new Color(255, 20, 20) * BaseUtility.MultiLerp(Main.LocalPlayer.miscCounter % 300 / 300f, 0.5f, 1, 0.5f);

            Main.spriteBatch.End();
            Main.spriteBatch.BeginAdditive();
            Main.EntitySpriteDraw(texture, pos - Main.screenPosition, rect, col, Projectile.rotation, origin, scale, 0, 0);
            Main.EntitySpriteDraw(texture, pos - Main.screenPosition, rect, col, Projectile.rotation, origin, scale, 0, 0);
            Main.spriteBatch.End();
            Main.spriteBatch.BeginDefault();
        }
    }
    public class CorruptedSentryBase_Proj_Global : GlobalProjectile
    {
        public override bool InstancePerEntity => true;
        public byte SentryBaseBuffed;
        public override bool PreAI(Projectile projectile)
        {
            if (SentryBaseBuffed <= 0)
                return base.PreAI(projectile);

            return base.PreAI(projectile);
        }
    }
}