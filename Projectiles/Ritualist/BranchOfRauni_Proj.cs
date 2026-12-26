using Microsoft.Xna.Framework.Graphics;
using Redemption.DamageClasses;
using Redemption.Globals;
using Redemption.Globals.NPCs;
using Redemption.Globals.Players;
using System;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.Projectiles.Ritualist
{
    public class BranchOfRauni_Branch : ModProjectile
    {
        public Player Owner => Main.player[Projectile.owner];
        public ref float Rand => ref Projectile.localAI[0];
        public ref float AttackState => ref Projectile.localAI[1];
        public ref float Acorn => ref Projectile.ai[0]; //0 = branch, 1 = acorn
        public ref float Timer => ref Projectile.ai[1];
        public ref float Level => ref Projectile.ai[2];

        public Vector2 positionVector;

        public Vector2 velocityVector = new(0, -5);

        public bool shoot;

        public bool floating;

        public override void SetStaticDefaults()
        {
            Main.projFrames[Projectile.type] = 3;

            ProjectileID.Sets.DontCancelChannelOnKill[Type] = true;
            ProjectileID.Sets.TrailCacheLength[Projectile.type] = 6;
            ProjectileID.Sets.TrailingMode[Projectile.type] = 0;
            ElementID.ProjNature[Type] = true;
        }
        public override void SetDefaults()
        {
            Projectile.DamageType = GetInstance<RitualistClass>();
            Projectile.width = 32;
            Projectile.height = 32;
            Projectile.penetrate = 1;
            Projectile.hostile = false;
            Projectile.friendly = true;
            Projectile.tileCollide = false;
            Projectile.ignoreWater = true;
            Projectile.timeLeft = 60;
            Projectile.rotation = RedeHelper.RandomRotation();
            Projectile.alpha = 255;
            Rand = Main.rand.Next(25, 75);
            Projectile.spriteDirection = Main.rand.NextBool() ? 1 : -1;
            Projectile.extraUpdates = 1;
            float angle = Main.rand.NextFloat() * MathF.PI * 2;
            positionVector.X = MathF.Sin(angle) * Rand * 2;
            positionVector.Y = MathF.Cos(angle) * Rand;

            Projectile.frame = Main.rand.Next(3);
        }
        public override bool? CanCutTiles() => AttackState != 0;
        public override bool? CanHitNPC(NPC target) => !target.friendly && AttackState != 0 ? null : false;
        public override void AI()
        {
            Projectile.rotation += (AttackState == 0 ? 0.01f : 0.2f) * Projectile.spriteDirection;

            if (Projectile.alpha > 0)
            {
                Projectile.alpha -= 5;
            }
            if (Timer++ < 40)
            {
                velocityVector *= 0.96f;
            }
            else
            {
                if (floating)
                {
                    velocityVector.Y += 0.01f;
                    if (velocityVector.Y > .7f)
                        floating = false;
                }
                else
                {
                    velocityVector.Y -= 0.01f;
                    if (velocityVector.Y < -.7f)
                        floating = true;
                }
            }

            if (!Owner.channel)
            {
                Level = Owner.GetModPlayer<RitualistPlayer>().SpiritLevel;
                shoot = true;
            }
            if (AttackState == 0)
            {
                Projectile.timeLeft = 200;
                Projectile.Center = Owner.Center + positionVector;
                positionVector += velocityVector;
                if (shoot && Main.rand.NextBool(10) && Projectile.alpha <= 0)
                {
                    Projectile.tileCollide = true;
                    AttackState = 1;
                    Projectile.netUpdate = true;
                }
            }
            if (AttackState == 1)
            {
                if (Projectile.timeLeft == 200)
                {
                    SoundEngine.PlaySound(SoundID.Item70, Projectile.position);
                    Projectile.velocity = Projectile.DirectionTo(Main.MouseWorld) * 20;
                }
            }
        }
        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            if (Level >= 4 && Acorn is 0)
            {
                Projectile.NewProjectile(Projectile.GetSource_FromAI(), Projectile.Center, RedeHelper.Spread(6), ProjectileType<BranchOfRauni_BranchPiece>(), Projectile.damage / 4, Projectile.knockBack, Projectile.owner, target.whoAmI, 0, Level);
            }
        }
        public override void OnKill(int timeLeft)
        {
            SoundEngine.PlaySound(SoundID.DD2_MonkStaffGroundImpact, Projectile.position);
            for (int i = 0; i < 10; i++)
            {
                Vector2 v = Projectile.velocity;
                Dust.NewDust(Projectile.position, Projectile.width, Projectile.height, DustID.WoodFurniture, -v.X * 0.3f, -v.Y * 0.3f, Scale: 1);
            }
            if (Level >= 5 && Acorn is 1)
            {
                Projectile.NewProjectile(Projectile.GetSource_FromAI(), Projectile.Center, Projectile.velocity, ProjectileType<BranchOfRauni_BranchBurst>(), Projectile.damage, Projectile.knockBack, Projectile.owner);
            }
        }
        public override bool OnTileCollide(Vector2 oldVelocity)
        {
            Collision.HitTiles(Projectile.position, oldVelocity, Projectile.width, Projectile.height);
            SoundEngine.PlaySound(SoundID.Dig, Projectile.position);
            return true;
        }
        private float drawTimer;
        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D texture = TextureAssets.Projectile[Projectile.type].Value;

            Rectangle rect = texture.Frame(1, 3, 0, Projectile.frame);
            Vector2 origin = rect.Size() * 0.5f;

            if (Acorn is 1)
            {
                texture = Request<Texture2D>("Redemption/Projectiles/Ritualist/BranchOfRauni_Acorn").Value;
                rect = texture.Frame();
                origin = rect.Size() * 0.5f;
            }

            if (AttackState == 1)
            {
                for (int k = 0; k < Projectile.oldPos.Length; k++)
                {
                    Vector2 drawPos = Projectile.oldPos[k] - Main.screenPosition + origin + new Vector2(0f, Projectile.gfxOffY);
                    Color color = Projectile.GetAlpha(Color.Pink) * ((Projectile.oldPos.Length - k) / (float)Projectile.oldPos.Length);
                    Main.EntitySpriteDraw(texture, drawPos, new Rectangle?(rect), color, Projectile.rotation, origin, Projectile.scale, 0, 0);
                }
            }

            RedeDraw.DrawTreasureBagEffect(Main.spriteBatch, texture, ref drawTimer, Projectile.Center - Main.screenPosition, new Rectangle?(rect), Color.Pink, Projectile.rotation, origin, Projectile.scale);
            Main.EntitySpriteDraw(texture, Projectile.Center - Main.screenPosition, new Rectangle?(rect), Projectile.GetAlpha(lightColor), Projectile.rotation, origin, Projectile.scale, 0, 0);
            return false;
        }
    }
    public class BranchOfRauni_BranchBurst : ModProjectile
    {
        public ref float BranchSplit => ref Projectile.ai[0];
        public ref float BranchIndex => ref Projectile.ai[1];
        public ref float BranchMaximum => ref Projectile.ai[2];
        public override bool ShouldUpdatePosition() => false;
        public override void SetStaticDefaults()
        {
            ProjectileID.Sets.DontCancelChannelOnKill[Type] = true;
            ElementID.ProjNature[Type] = true;
        }
        public override void SetDefaults()
        {
            Projectile.DamageType = GetInstance<RitualistClass>();
            Projectile.width = 24;
            Projectile.height = 24;
            Projectile.penetrate = -1;
            Projectile.hostile = false;
            Projectile.friendly = true;
            Projectile.tileCollide = false;
            Projectile.ignoreWater = true;
            Projectile.timeLeft = 30;

            Projectile.frame = Main.rand.Next(4);
        }
        public override void AI()
        {
            Projectile.rotation = Projectile.velocity.ToRotation();
            if (BranchIndex == 0)
            {
                BranchMaximum = Main.rand.Next(14, 32);
            }
            if (Projectile.timeLeft == 29 && BranchIndex <= BranchMaximum)
            {
                BranchIndex++;
                Vector2 dir = Projectile.velocity.SafeNormalize(default);
                Vector2 pos = Projectile.Center;
                if (BranchIndex == 6)
                {
                    BranchMaximum = Main.rand.Next(14, 32);
                    float splitFactor = Main.rand.NextBool() ? 1 : -1;
                    float curveDirection = Main.rand.NextBool() ? 1 : -1;
                    Vector2 vel = dir.RotatedBy(Main.rand.NextFloat(0.2f, 0.3f) * curveDirection);
                    Projectile.NewProjectile(Projectile.GetSource_FromAI(), pos + vel * 18, vel, ProjectileType<BranchOfRauni_BranchBurst>(), Projectile.damage, Projectile.knockBack, Projectile.owner, splitFactor, BranchIndex, BranchMaximum);
                    vel = dir.RotatedBy(Main.rand.NextFloat(0.3f, 0.5f) * -curveDirection);
                    Projectile.NewProjectile(Projectile.GetSource_FromAI(), pos + vel * 18, vel, ProjectileType<BranchOfRauni_BranchBurst>(), Projectile.damage, Projectile.knockBack, Projectile.owner, -splitFactor, BranchIndex, BranchMaximum);
                }
                else if (BranchIndex == 14)
                {
                    BranchMaximum = Main.rand.Next(14, 32);
                    if (BranchSplit == 1)
                    {
                        float curveDirection = Main.rand.NextBool() ? 1 : -1;
                        Vector2 vel = dir.RotatedBy(Main.rand.NextFloat(0.3f, 0.5f) * curveDirection);
                        Projectile.NewProjectile(Projectile.GetSource_FromAI(), pos + vel * 18, vel, ProjectileType<BranchOfRauni_BranchBurst>(), Projectile.damage, Projectile.knockBack, Projectile.owner, 0, BranchIndex, BranchMaximum);
                        vel = dir;
                        Projectile.NewProjectile(Projectile.GetSource_FromAI(), pos + vel * 18, vel, ProjectileType<BranchOfRauni_BranchBurst>(), Projectile.damage, Projectile.knockBack, Projectile.owner, 0, BranchIndex, BranchMaximum);
                    }
                    else
                    {
                        float curveDirection = Main.rand.NextBool() ? 1 : -1;
                        Vector2 vel = dir.RotatedBy(Main.rand.NextFloat(0.3f, 0.5f) * curveDirection);
                        Projectile.NewProjectile(Projectile.GetSource_FromAI(), pos + vel * 18, vel, ProjectileType<BranchOfRauni_BranchBurst>(), Projectile.damage, Projectile.knockBack, Projectile.owner, 0, BranchIndex, BranchMaximum);
                        vel = dir.RotatedBy(Main.rand.NextFloat(0.3f, 0.5f) * -curveDirection);
                        Projectile.NewProjectile(Projectile.GetSource_FromAI(), pos + vel * 18, vel, ProjectileType<BranchOfRauni_BranchBurst>(), Projectile.damage, Projectile.knockBack, Projectile.owner, 0, BranchIndex, BranchMaximum);
                    }
                }
                else
                {
                    Vector2 vel = dir.RotatedBy(Main.rand.NextFloat(-0.3f, 0.3f));
                    Projectile.NewProjectile(Projectile.GetSource_FromAI(), pos + vel * 12, vel, ProjectileType<BranchOfRauni_BranchBurst>(), Projectile.damage, Projectile.knockBack, Projectile.owner, 0, BranchIndex, BranchMaximum);
                }
            }
        }
        public override void OnKill(int timeLeft)
        {
            for (int i = 0; i < 5; i++)
            {
                Vector2 v = Projectile.velocity;
                Dust d = Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, DustID.Grass, -v.X * 0.3f, -v.Y * 0.3f, Scale: 1);
                d.noGravity = true;
                d = Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, DustID.WoodFurniture, -v.X * 0.3f, -v.Y * 0.3f, Scale: 1);
                d.noGravity = true;
            }
        }
        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D texture = TextureAssets.Projectile[Projectile.type].Value;
            Rectangle rect = texture.Frame(4, 1, Projectile.frame, 0);
            Vector2 origin = rect.Size() * 0.5f;
            float rotation = Projectile.rotation;
            Main.EntitySpriteDraw(texture, Projectile.Center - Main.screenPosition, new Rectangle?(rect), Projectile.GetAlpha(lightColor), rotation, origin, Projectile.scale, 0, 0);
            return false;
        }
    }
    public class BranchOfRauni_BranchPiece : ModProjectile
    {
        public NPC Target => Main.npc[(int)Projectile.ai[0]];
        public ref float Level => ref Projectile.ai[2];
        public override void SetStaticDefaults()
        {
            Main.projFrames[Projectile.type] = 4;
            ProjectileID.Sets.CultistIsResistantTo[Projectile.type] = true;
            ProjectileID.Sets.DontCancelChannelOnKill[Type] = true;
            ProjectileID.Sets.TrailCacheLength[Projectile.type] = 3;
            ProjectileID.Sets.TrailingMode[Projectile.type] = 0;
            ElementID.ProjNature[Type] = true;
        }
        public override void SetDefaults()
        {
            Projectile.DamageType = GetInstance<RitualistClass>();
            Projectile.width = 16;
            Projectile.height = 16;
            Projectile.penetrate = 1;
            Projectile.hostile = false;
            Projectile.friendly = false;
            Projectile.tileCollide = true;
            Projectile.ignoreWater = true;
            Projectile.timeLeft = 200;
            Projectile.extraUpdates = 1;
            Projectile.rotation = RedeHelper.RandomRotation();
            Projectile.frame = Main.rand.Next(4);
        }
        public override void AI()
        {
            Projectile.velocity *= 0.98f;

            if (Projectile.timeLeft > 180)
            {
            }
            else if (Projectile.timeLeft > 160)
            {
                Projectile.rotation += Projectile.velocity.X / 40 * Projectile.direction;
                Projectile.velocity *= 0.93f;
            }
            else
            {
                Projectile.friendly = true;

                if (Level >= 6)
                {
                    if (Target.dontTakeDamage || !Target.active || Target.friendly || Target.immortal || Target.lifeMax <= 5 || Target.GetGlobalNPC<RedeNPC>().invisible)
                        Projectile.Kill();

                    Projectile.Move(Target.Center, 16, 0);
                }
            }
        }
        public override void OnKill(int timeLeft)
        {
            for (int i = 0; i < 3; i++)
            {
                Vector2 v = Projectile.velocity;
                Dust d = Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, DustID.WoodFurniture, 0, 0, Scale: 1);
                d.noGravity = true;
            }
        }
        public override bool OnTileCollide(Vector2 oldVelocity)
        {
            Collision.HitTiles(Projectile.position, oldVelocity, Projectile.width, Projectile.height);
            return true;
        }
        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D texture = TextureAssets.Projectile[Projectile.type].Value;
            Rectangle rect = texture.Frame(1, 4, 0, Projectile.frame);
            Vector2 origin = rect.Size() * 0.5f;
            Main.EntitySpriteDraw(texture, Projectile.Center - Main.screenPosition, rect, Projectile.GetAlpha(lightColor), Projectile.rotation, origin, Projectile.scale, 0, 0);
            return false;
        }
    }
}