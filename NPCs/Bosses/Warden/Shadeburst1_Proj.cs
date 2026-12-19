using Microsoft.Xna.Framework.Graphics;
using Redemption.Base;
using Redemption.BaseExtension;
using Redemption.Globals;
using Redemption.Projectiles;
using ReLogic.Content;
using System;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.ID;

namespace Redemption.NPCs.Bosses.Warden
{
    public class Shadeburst1_Proj : ModRedeProjectile
    {
        public override void SetStaticDefaults()
        {
            Main.projFrames[Projectile.type] = 4;
            ProjectileID.Sets.TrailCacheLength[Projectile.type] = 5;
            ProjectileID.Sets.TrailingMode[Projectile.type] = 0;
            ElementID.ProjShadow[Type] = true;
            ElementID.ProjFire[Type] = true;
            ElementID.ProjArcane[Type] = true;
        }

        public override void SetDefaults()
        {
            Projectile.width = 30;
            Projectile.height = 30;
            Projectile.aiStyle = -1;
            Projectile.friendly = true;
            Projectile.hostile = true;
            Projectile.penetrate = 1;
            Projectile.tileCollide = false;
            Projectile.timeLeft = 200;
            Projectile.extraUpdates = 1;
            Projectile.Redemption().friendlyHostile = true;
        }
        Vector2 vector;
        public float speed = 1f;
        public float turnResist = 20;
        public float vectorOffset = 0f;
        public Vector2 originalVelocity = Vector2.Zero;
        private float teleOpacity;
        private bool spawned;

        private bool IsShadeFlameVariant => this is Shadeburst3_Proj;
        public override void AI()
        {
            if (!spawned && Projectile.timeLeft < 200) 
            {
                if (!IsShadeFlameVariant && (Projectile.ai[0] is 1 or 7 ? true : Main.rand.NextBool(5))) 
                {    
                    if (Projectile.ai[0] is 1 or 7 or 0 or 2)
                        RedeDraw.SpawnExplosion(Projectile.Center, Color.White, shakeAmount: 0f, scale: 0.5f, noDust: true, tex: "Redemption/Textures/BigFlare", rot: MathHelper.PiOver2);
                    RedeDraw.SpawnExplosion(Projectile.Center, Color.White, shakeAmount: 0f, scale: 0.5f, noDust: true, tex: "Redemption/Textures/BigFlare");
                }
                
                for (int m = 0; m < 16; m++)
                {
                    int dustID = Dust.NewDust(Projectile.Center - Vector2.One, 2, 2, DustID.AncientLight, 0f, 0f, 100, Color.White, 1);
                    Main.dust[dustID].velocity = BaseUtility.RotateVector(default, new Vector2(4f, 0f), m / (float)16 * 6.28f) * Main.rand.NextFloat();
                    Main.dust[dustID].noLight = false;
                    Main.dust[dustID].noGravity = true;
                }
                SoundEngine.PlaySound(SoundID.NPCHit54.WithPitchOffset(.1f).WithVolumeScale(.2f), Projectile.Center);
                spawned = true;
            }
            
            int nearestPlayer = RedeHelper.GetNearestAlivePlayer(Projectile);
            if (nearestPlayer is -1)
                return;
            Player target = Main.player[nearestPlayer];
            if (++Projectile.frameCounter >= 3)
            {
                Projectile.frameCounter = 0;
                if (++Projectile.frame >= FrameCount)
                    Projectile.frame = 0;
            }
            switch (Projectile.ai[0])
            {
                case 0:
                    Projectile.rotation = Projectile.velocity.ToRotation() - 1.57f;
                    Projectile.velocity.Y *= .98f;
                    if (Projectile.velocity.X < 15)
                        Projectile.velocity.X++;
                    break;
                case 1:
                    NPC host = Main.npc[(int)Projectile.ai[2]];
                    if (!host.active || (host.ModNPC is not Warden and not Warden_Echo))
                    {
                        Projectile.Kill();
                        break;
                    }

                    if (host.ai[0] is 4)
                    {
                        Projectile.Kill();
                        break;
                    }

                    Projectile.localAI[1] += Projectile.localAI[0] / 2;
                    Projectile.Center = host.Center + Vector2.One.RotatedBy(MathHelper.ToRadians(Projectile.localAI[1])) * Projectile.ai[1];
                    Projectile.timeLeft = 200;
                    if (host.ai[2] is 4 && Main.rand.NextBool())
                    {
                        RedeDraw.SpawnRing(Projectile.Center, Color.GhostWhite);
                        SoundEngine.PlaySound(SoundID.DD2_DarkMageSummonSkeleton, Projectile.position);
                        Projectile.ai[0] = 6;
                        Projectile.ai[1] = 0;
                        Projectile.netUpdate = true;
                    }
                    break;
                case 2:
                    Projectile.rotation = Projectile.velocity.ToRotation() - 1.57f;
                    Projectile.velocity.Y *= 0.98f;
                    if (Projectile.velocity.X > -15)
                        Projectile.velocity.X--;
                    break;
                case 3:
                    Projectile.velocity.X *= 0.96f;
                    Projectile.velocity.Y *= 1.01f;
                    if (Projectile.timeLeft < 198)
                        Projectile.tileCollide = true;
                    break;
                case 4:
                    if (originalVelocity == Vector2.Zero)
                        originalVelocity = Projectile.velocity;
                    if (Projectile.localAI[0] == 0)
                    {
                        vectorOffset -= 0.2f;
                        if (vectorOffset <= -0.8f)
                        {
                            vectorOffset = -0.8f;
                            Projectile.localAI[0] = 1;
                        }
                    }
                    else
                    {
                        vectorOffset += 0.2f;
                        if (vectorOffset >= 0.8f)
                        {
                            vectorOffset = 0.8f;
                            Projectile.localAI[0] = 0;
                        }
                    }
                    Projectile.hostile = false;
                    if (Projectile.timeLeft < 80)
                    {
                        Projectile.tileCollide = true;
                    }
                    float velRot = BaseUtility.RotationTo(Projectile.Center, Projectile.Center + originalVelocity);
                    Projectile.velocity = BaseUtility.RotateVector(default, new Vector2(Projectile.velocity.Length(), 0f), velRot + (vectorOffset * 0.5f));
                    break;
                case 5:
                    Projectile.rotation = Projectile.velocity.ToRotation() - 1.57f;
                    Projectile.velocity.X *= 0.98f;
                    break;
                case 6:
                    if (Projectile.ai[1] >= 400)
                        break;
                    Projectile.tileCollide = true;

                    if (Projectile.ai[1]++ < 20)
                        teleOpacity += .1f;
                    else
                        teleOpacity -= .05f;
                    if (Projectile.ai[1] >= 60)
                    {
                        SoundEngine.PlaySound(SoundID.NPCDeath52 with { Volume = .4f }, Projectile.position);
                        Projectile.velocity = RedeHelper.PolarVector(24, (target.Center - Projectile.Center).ToRotation());
                        Projectile.ai[1] = 400;
                    }
                    break;
                case 7:
                    Projectile.tileCollide = true;
                    if (Projectile.reflected)
                        break;
                    if (speed < 15)
                    {
                        speed *= 1.025f;
                    }
                    turnResist *= 1.015f;
                    Projectile.Move(target.Center, speed, turnResist);
                    break;
            }
        }
        public override void OnKill(int timeLeft)
        {
            SoundEngine.PlaySound(SoundID.NPCHit54 with { Volume = .2f }, Projectile.position);
            for (int k = 0; k < 6; k++)
            {
                double angle = Main.rand.NextDouble() * 2d * Math.PI;
                vector.X = (float)(Math.Sin(angle) * 30);
                vector.Y = (float)(Math.Cos(angle) * 30);
                Dust dust2 = Main.dust[Dust.NewDust(Projectile.Center + vector, 2, 2, DustID.AncientLight, 0f, 0f, 100, default, 1)];
                dust2.noGravity = true;
                dust2.velocity = Projectile.DirectionTo(dust2.position) * 4f;
            }
        }
        public int FrameCount = 4;
        public override bool PreDraw(ref Color lightColor)
        {
            Asset<Texture2D> texture = TextureAssets.Projectile[Type];
            int height = texture.Height() / FrameCount;
            int y = height * Projectile.frame;
            Vector2 position = Projectile.Center - Main.screenPosition;
            Rectangle rect = new(0, y, texture.Width(), height);
            Vector2 origin = new(texture.Width() / 2f, height / 2f);

            float alpha = IsShadeFlameVariant ? 0.4f : 1;
            Main.EntitySpriteDraw(texture.Value, position, new Rectangle?(rect), Projectile.GetAlpha(Color.White with { A = 0 }) * MathF.Pow(alpha, 2), Projectile.rotation, origin, Projectile.scale, 0, 0);
            for (int k = 0; k < Projectile.oldPos.Length; k++)
            {
                Vector2 drawPos = Projectile.oldPos[k];
                Color color = Projectile.GetAlpha(Color.White with { A = 0 }) * alpha * ((Projectile.oldPos.Length - k) / (float)Projectile.oldPos.Length);
                Main.EntitySpriteDraw(texture.Value, drawPos + Projectile.Size / 2f - Main.screenPosition, new Rectangle?(rect), color, Projectile.rotation, origin, Projectile.scale, 0, 0f);
            }
            return false;
        }
        public override void PostDraw(Color lightColor)
        {
            if (teleOpacity > 0)
            {
                int nearestPlayer = RedeHelper.GetNearestAlivePlayer(Projectile);
                if (nearestPlayer is -1)
                    return;
                Player target = Main.player[nearestPlayer];
                Color c = BaseUtility.MultiLerpColor(Main.LocalPlayer.miscCounter % 100 / 100f, Color.GhostWhite * 0.75f, Color.GhostWhite * 0.25f, Color.GhostWhite * 0.75f);
                Main.EntitySpriteDraw(Request<Texture2D>("Redemption/Textures/FadeTelegraph").Value, Projectile.Center - Main.screenPosition, new Rectangle(0, 0, 64, 128), c * 0.25f * teleOpacity, (target.Center - Projectile.Center).ToRotation(), new Vector2(0, 64), new Vector2(4, Projectile.width / 128f), 0, 0f);
                Main.EntitySpriteDraw(Request<Texture2D>("Redemption/Textures/FadeTelegraphCap").Value, Projectile.Center - Main.screenPosition, new Rectangle(0, 0, 64, 128), c * 0.25f * teleOpacity, (Projectile.Center - target.Center).ToRotation(), new Vector2(0, 64), new Vector2(Projectile.width / 128f, Projectile.width / 128f), 0, 0f);
            }
        }
    }
    public class Shadeburst2_Proj : Shadeburst1_Proj
    {
        public override void SetStaticDefaults()
        {
            Main.projFrames[Projectile.type] = 3;
            ProjectileID.Sets.TrailCacheLength[Projectile.type] = 5;
            ProjectileID.Sets.TrailingMode[Projectile.type] = 0;
            ElementID.ProjShadow[Type] = true;
        }
        public override void SetDefaults()
        {
            base.SetDefaults();
            FrameCount = 3;
            Projectile.width = 22;
            Projectile.height = 22;
        }
    }
    public class Shadeburst3_Proj : Shadeburst1_Proj
    {
        public override void SetDefaults()
        {
            base.SetDefaults();
            Projectile.width = 22;
            Projectile.height = 30;
        }
    }
}