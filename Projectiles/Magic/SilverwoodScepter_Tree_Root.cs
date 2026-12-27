using Microsoft.Xna.Framework.Graphics;
using Redemption.Buffs.NPCBuffs;
using Redemption.Globals;
using Redemption.Globals.Projectiles;
using ReLogic.Content;
using System;
using System.Collections.Generic;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.Projectiles.Magic
{
    public class SilverwoodScepter_Tree_Root : ModProjectile
    {
        private static Asset<Texture2D> chainTex;
        public override void Load()
        {
            if (Main.dedServ)
                return;
            chainTex = Request<Texture2D>(Texture + "Chain");
        }
        public override void Unload()
        {
            chainTex = null;
        }

        public override void SetStaticDefaults()
        {
            ProjectileID.Sets.CultistIsResistantTo[Type] = true;
            ProjectileID.Sets.DontAttachHideToAlpha[Type] = true;
            ElementID.ProjNature[Type] = true;
        }
        public override void SetDefaults()
        {
            Projectile.width = 30;
            Projectile.height = 30;
            Projectile.penetrate = -1;
            Projectile.hostile = false;
            Projectile.friendly = true;
            Projectile.tileCollide = false;
            Projectile.ignoreWater = true;
            Projectile.DamageType = DamageClass.Magic;
            Projectile.timeLeft = 600 * 2;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = 8;
            Projectile.rotation = Projectile.velocity.ToRotation() + 1.57f;
            Projectile.extraUpdates = 1;
            Projectile.hide = true;
        }
        public override void DrawBehind(int index, List<int> behindNPCsAndTiles, List<int> behindNPCs, List<int> behindProjectiles, List<int> overPlayers, List<int> overWiresUI)
        {
            behindNPCsAndTiles.Add(index);
        }
        public override void AI()
        {
            if (++Projectile.frameCounter >= 5)
            {
                Projectile.frameCounter = 0;
                if (++Projectile.frame >= 3)
                    Projectile.frame = 0;
            }

            Player player = Main.player[Projectile.owner];
            if (player.ownedProjectileCounts[ProjectileType<SilverwoodScepter_Tree>()] == 0)
            {
                Projectile.Kill();
                return;
            }

            if (seg.Count >= 50)
            {
                Projectile.velocity *= 0.7f;
            }
            else
            {
                if (Projectile.OwnedLocally)
                {
                    if (Projectile.ai[1]++ > 10)
                    {
                        Projectile.rotation.SlowRotation(Projectile.DirectionTo(Main.MouseWorld + new Vector2(Projectile.ai[0])).ToRotation() + 1.57f, (float)Math.PI / 50f);
                        Projectile.velocity = RedeHelper.PolarVector(onHitCD > 0 ? -1 : -9, Projectile.rotation + 1.57f);
                        onHitCD--;
                    }
                    else
                    {
                        Projectile.velocity.RotatedBy(.04f);
                        Projectile.rotation = Projectile.velocity.ToRotation() + 1.57f;
                    }
                }
            }

            if (seg != null)
            {
                if (seg.Count == 0)
                {
                    seg.Add(Projectile.Center);
                    segRot.Add(Projectile.rotation);
                }
                else if (seg.Count > 0)
                {
                    segRot[^1] = Projectile.rotation;

                    if (seg[^1].DistanceSQ(Projectile.Center) > 10 * 10)
                    {
                        seg.Add(Projectile.Center);
                        segRot.Add(Projectile.rotation);
                    }
                }
            }

            if (Collision.SolidCollision(Projectile.Center - new Vector2(5, 5), 10, 10))
            {
                if (Projectile.localAI[1]++ % 10 == 0)
                {
                    Collision.HitTiles(Projectile.position, Projectile.velocity, Projectile.width, Projectile.height);
                    SoundEngine.PlaySound(SoundID.Item23.WithVolumeScale(.5f) with { PitchVariance = .4f }, Projectile.position);
                    for (int i = 0; i < 6; i++)
                    {
                        int d = Dust.NewDust(Projectile.position, Projectile.width, Projectile.height, DustID.Smoke,
                            -Projectile.velocity.X * 0.4f, -Projectile.velocity.Y * 0.4f);
                        Main.dust[d].noGravity = true;
                    }
                    for (int i = 0; i < 10; i++)
                    {
                        int d = Dust.NewDust(Projectile.position, Projectile.width, Projectile.height, DustID.MartianSaucerSpark,
                            -Projectile.velocity.X * 2f, -Projectile.velocity.Y * 2f, Scale: 0.5f);
                        Main.dust[d].noGravity = true;
                    }
                }
                Projectile.velocity *= .5f;
            }
            else
            {
                if (Projectile.localAI[1]++ % 30 == 0)
                {
                    SoundEngine.PlaySound(SoundID.Item22.WithVolumeScale(.3f) with { PitchVariance = .4f }, Projectile.position);
                }
            }
        }
        public override void OnKill(int timeLeft)
        {
            for (int i = 0; i < seg.Count; i++)
            {
                for (int b = 0; b < 3; b++)
                    Dust.NewDust(seg[i] - new Vector2(6, 6), 12, 12, DustID.Pearlwood, Scale: 1);
            }

            seg.Clear();
            segRot.Clear();

            Projectile.GetGlobalProjectile<ElementalProjectile>().OverrideElement[ElementID.Explosive] = ElementID.AddElement;
            SoundEngine.PlaySound(SoundID.DD2_ExplosiveTrapExplode, Projectile.position);
            RedeDraw.SpawnExplosion(Projectile.Center, Color.Orange, DustID.Torch, 3, scale: 1f, tex: "Redemption/Textures/BigFlare", rot: RedeHelper.RandomRotation());
            RedeHelper.NPCRadiusDamage(Projectile.Center, 200, Projectile, Projectile.damage * 4, Projectile.knockBack * 2, Projectile.CritChance);

            for (int i = 0; i < 10; i++)
            {
                int d = Dust.NewDust(Projectile.position, Projectile.width, Projectile.height, DustID.MartianSaucerSpark,
                    Projectile.velocity.X, Projectile.velocity.Y, Scale: 2);
                Main.dust[d].noGravity = true;
            }
        }
        int onHitCD;
        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            onHitCD = 10;
            for (int i = 0; i < 20; i++)
            {
                int dust = Dust.NewDust(Projectile.position + Projectile.velocity, Projectile.width, Projectile.height, DustID.MartianSaucerSpark, -Projectile.velocity.X * 0.5f,
                    -Projectile.velocity.Y * 0.5f);
                Main.dust[dust].noGravity = true;
            }
            target.AddBuff(BuffType<BrokenArmorDebuff>(), 120);
            SoundEngine.PlaySound(SoundID.Item23 with { PitchVariance = .4f }, Projectile.position);
        }
        protected readonly List<Vector2> seg = new();
        protected readonly List<float> segRot = new();
        public override bool PreDraw(ref Color lightColor)
        {
            Asset<Texture2D> texture = TextureAssets.Projectile[Type];
            var effects = Projectile.spriteDirection == -1 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;
            Rectangle rect = texture.Frame(1, 3, 0, Projectile.frame);
            Vector2 drawOrigin = rect.Size() / 2;

            if (seg is null || seg.Count <= 0)
                return false;

            if (seg != null)
            {
                for (int i = 0; i < seg.Count; i++)
                {
                    int frame = 4 - i;
                    if (frame <= 0)
                        frame = i % 3;
                    Rectangle rect2 = chainTex.Frame(1, 5, 0, frame);
                    Vector2 drawOrigin2 = new(rect2.Width / 2, rect2.Height / 2 + 9);

                    Color chainColor = Lighting.GetColor((int)seg[i].X / 16, (int)(seg[i].Y / 16));
                    Main.EntitySpriteDraw(chainTex.Value, seg[i] - Main.screenPosition, new Rectangle?(rect2), Projectile.GetAlpha(chainColor), segRot[i], drawOrigin2, Projectile.scale, 0, 0);
                }
            }

            Main.EntitySpriteDraw(texture.Value, Projectile.Center - Main.screenPosition, rect, Projectile.GetAlpha(lightColor), Projectile.rotation, drawOrigin, Projectile.scale, effects, 0);

            return false;
        }
    }
}