using Microsoft.Xna.Framework.Graphics;
using Redemption.Dusts;
using Redemption.Globals;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.ID;
using System.IO;
using Redemption.BaseExtension;
using Redemption.Projectiles;

namespace Redemption.NPCs.Templar.Eymen
{
    public class Eymen_Phalanx_Proj : ModRedeProjectile
    {
        public override void SetStaticDefaults()
        {
            // DisplayName.SetDefault("Holy Phalanx");
            ProjectileID.Sets.TrailCacheLength[Projectile.type] = 16;
            ProjectileID.Sets.TrailingMode[Projectile.type] = 0;
            ElementID.ProjHoly[Type] = true;
            ElementID.ProjArcane[Type] = true;
        }
        public override void SetDefaults()
        {
            Projectile.width = 40;
            Projectile.height = 40;
            Projectile.friendly = true;
            Projectile.hostile = true;
            Projectile.tileCollide = false;
            Projectile.penetrate = -1;
            Projectile.timeLeft = 600;
            Projectile.Redemption().friendlyHostile = true;
        }

        public int HostNPC
        {
            get => (int)Projectile.ai[2];
            set => Projectile.ai[2] = value;
        }

        public ref float AIRotation => ref Projectile.ai[1];

        public int AITimer
        {
            get => (int)Projectile.ai[0];
            set => Projectile.ai[0] = value;
        }

        public int AIState;

        public override void SendExtraAI(BinaryWriter writer)
        {
            writer.Write((byte)AIState);
            writer.Write(speed);
            writer.Write(dist2);
        }

        public override void ReceiveExtraAI(BinaryReader reader)
        {
            AIState = reader.ReadByte();
            speed = reader.ReadSingle();
            dist2 = reader.ReadSingle();
        }

        public float rot;
        public float speed = .7f;
        public float dist;
        public float dist2 = 0.2f;
        public bool s;
        public override void AI()
        {
            NPC host = Main.npc[HostNPC];
            if (!host.active || host.ModNPC is not Eymen || host.ai[0] == (float)Eymen.ActionState.Defeat)
            {
                Projectile.Kill();
                return;
            }

            float initDist = AIState >= 10 ? 120 : 80;
            switch (AIState)
            {
                case 0 or 10:
                    Projectile.rotation = -MathHelper.PiOver4;
                    Projectile.Center = host.Center + Vector2.One.RotatedBy(MathHelper.ToRadians(AIRotation)) * initDist;
                    if (!s)
                    {
                        RedeDraw.SpawnRing(Projectile.Center, new Color(255, 255, 120));
                        RedeDraw.SpawnRing(Projectile.Center, new Color(255, 255, 120), 0.13f, 0.83f, 0.5f);
                        s = true;
                    }
                    if (AITimer++ >= 50)
                    {
                        if (!Main.dedServ)
                            SoundEngine.PlaySound(CustomSounds.Slice2, Projectile.position);
                        rot = host.Center.ToRotation();
                        AITimer = 0;
                        AIState = AIState == 10 ? 11 : 1;
                    }
                    break;
                case 1 or 11:
                    Projectile.Center = host.Center + Vector2.One.RotatedBy(MathHelper.ToRadians(AIRotation + rot)) * (initDist + dist);
                    float rotDir = AIState == 11 ? MathHelper.PiOver4 + MathHelper.PiOver2 : -MathHelper.PiOver4;
                    if (AITimer++ >= 40)
                    {
                        Projectile.rotation = Projectile.DirectionTo(host.Center).ToRotation() + rotDir;
                        rot += AIState == 11 ? -speed : speed;
                        dist += dist2;
                        if (AITimer >= 180)
                            speed *= 0.99f;
                        else if (AITimer < 120)
                            speed *= 1.01f;
                        speed = MathHelper.Min(speed, 3);
                        if (AITimer >= 200)
                            dist2 *= 0.98f;
                        else
                            dist2 *= 1.03f;
                        dist2 = MathHelper.Min(dist2, 10);
                    }
                    else
                        Projectile.rotation.SlowRotation(Projectile.DirectionTo(host.Center).ToRotation() + rotDir, MathHelper.Pi / 10);

                    if (AITimer >= 400)
                    {
                        Projectile.velocity *= 0;
                        AITimer = 0;
                        AIState = 2;
                    }
                    break;
                case 2:
                    Projectile.rotation.SlowRotation(Projectile.DirectionTo(host.Center).ToRotation() + MathHelper.PiOver4, MathHelper.Pi / 10);
                    if (AITimer++ == 40 && !Main.dedServ)
                        SoundEngine.PlaySound(CustomSounds.Slice1, host.Center);
                    if (AITimer >= 40)
                        Projectile.velocity = Projectile.DirectionTo(host.Center) * 30;
                    if (Projectile.DistanceSQ(host.Center) <= 60 * 60)
                        Projectile.Kill();
                    break;
            }
        }

        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D texture = TextureAssets.Projectile[Projectile.type].Value;
            Vector2 drawOrigin = new(texture.Width / 2, Projectile.height / 2);
            Main.spriteBatch.End();
            Main.spriteBatch.BeginAdditive();

            for (int k = 0; k < Projectile.oldPos.Length; k++)
            {
                Vector2 drawPos = Projectile.oldPos[k] - Main.screenPosition + drawOrigin;
                Color color = new Color(255, 255, 120) * ((Projectile.oldPos.Length - k) / (float)Projectile.oldPos.Length);
                Main.EntitySpriteDraw(texture, drawPos, null, color * .5f, Projectile.rotation, drawOrigin, Projectile.scale, SpriteEffects.None, 0);
            }

            Main.EntitySpriteDraw(texture, Projectile.Center - Main.screenPosition, null, Projectile.GetAlpha(Color.White), Projectile.rotation, drawOrigin, Projectile.scale, SpriteEffects.None, 0);

            Main.spriteBatch.End();
            Main.spriteBatch.BeginDefault();
            return false;
        }
        public override void OnKill(int timeLeft)
        {
            Dust dust2 = Dust.NewDustPerfect(Projectile.Center, DustType<GlowDust>(), Vector2.Zero, Scale: 2);
            dust2.noGravity = true;
            Color dustColor = new(255, 255, 120) { A = 0 };
            dust2.color = dustColor;
            for (int i = 0; i < 15; i++)
            {
                int dust = Dust.NewDust(Projectile.position, Projectile.width, Projectile.height, DustID.GoldFlame, Projectile.velocity.X * 0.5f, Projectile.velocity.Y * 0.5f, Scale: 3);
                Main.dust[dust].noGravity = true;
            }
        }
    }
}