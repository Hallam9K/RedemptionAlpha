using Microsoft.Xna.Framework.Graphics;
using ParticleLibrary.Utilities;
using Redemption.BaseExtension;
using Redemption.Globals;
using Redemption.Particles;
using Redemption.Textures;
using ReLogic.Content;
using Terraria;
using Terraria.GameContent;
using Terraria.GameContent.Bestiary;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.Projectiles.Magic
{
    public class SuperZapLaser_Proj : ModProjectile
    {
        public override void SetStaticDefaults()
        {
            ElementID.ProjArcane[Type] = true;
        }
        public override void SetDefaults()
        {
            Projectile.width = 12;
            Projectile.height = 12;
            Projectile.penetrate = 8;
            Projectile.hostile = false;
            Projectile.friendly = true;
            Projectile.tileCollide = true;
            Projectile.ignoreWater = true;
            Projectile.DamageType = DamageClass.Magic;
            Projectile.timeLeft = 3600;
            Projectile.extraUpdates = 2;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = 60;
        }
        public override bool? CanCutTiles() => false;

        public ref float Element => ref Projectile.ai[1];
        private Color elemColor;
        bool onSpawn;

        public override void AI()
        {
            if (!onSpawn)
            {
                if (Element > 0)
                {
                    elemColor = Element switch
                    {
                        2 => Color.Orange,
                        3 => Color.SkyBlue,
                        4 => Color.LightCyan,
                        5 => Color.SandyBrown,
                        6 => Color.LightGray,
                        7 => Color.LightYellow,
                        8 => Color.LightGoldenrodYellow,
                        9 => Color.MediumSlateBlue,
                        10 => Color.LawnGreen,
                        11 => Color.MediumPurple,
                        12 => Color.IndianRed,
                        13 => Color.LightPink,
                        14 => Color.Pink,
                        15 => Color.OrangeRed,
                        _ => Color.LightBlue,
                    };
                    Projectile.GetGlobalProjectile<ElementalProjectile>().OverrideElement[(int)Element] = 1;
                }

                if (Main.rand.NextBool())
                    Projectile.tileCollide = false;

                onSpawn = true;

                Projectile.netUpdate = true;
            }
            Projectile.rotation = Projectile.velocity.ToRotation() + 1.57f;
        }
        public override void ModifyHitNPC(NPC target, ref NPC.HitModifiers modifiers)
        {
            if (Main.rand.NextBool(20))
                modifiers.ScalingArmorPenetration += 1f;
        }
        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            ProjHelper.Decapitation(target, ref damageDone, ref hit.Crit, 400);

            if (Main.rand.NextBool(100))
                target.RedemptionGuard().GuardPoints = 0;

            if (Main.netMode != NetmodeID.MultiplayerClient)
            {
                if (Main.rand.NextBool(5 * (1 + (int)Projectile.ai[0])))
                {
                    int element = 0;
                    if (Main.rand.NextBool(2))
                        element = Main.rand.Next(ElementID.Arcane, ElementID.Explosive + 1);

                    Projectile.NewProjectile(Projectile.GetSource_FromAI(), Projectile.Center, Projectile.velocity.RotatedByRandom(3.14f) * Main.rand.NextFloat(0.25f, 1.25f), Type, Projectile.damage, Projectile.knockBack, Projectile.owner, Projectile.ai[0] + 1, element);
                }
                if (Main.rand.NextBool(5 * (1 + (int)Projectile.ai[0])))
                {
                    int element = 0;
                    if (Main.rand.NextBool(2))
                        element = Main.rand.Next(ElementID.Arcane, ElementID.Explosive + 1);

                    Projectile.NewProjectile(Projectile.GetSource_FromAI(), Projectile.Center, Projectile.velocity.RotatedByRandom(3.14f) * Main.rand.NextFloat(0.25f, 1.25f), Type, Projectile.damage, Projectile.knockBack, Projectile.owner, Projectile.ai[0] + 1, element);
                }
                if (Main.rand.NextBool(5 * (1 + (int)Projectile.ai[0])))
                {
                    int element = 0;
                    if (Main.rand.NextBool(2))
                        element = Main.rand.Next(ElementID.Arcane, ElementID.Explosive + 1);

                    Projectile.NewProjectile(Projectile.GetSource_FromAI(), Projectile.Center, Projectile.velocity.RotatedByRandom(3.14f) * Main.rand.NextFloat(0.25f, 1.25f), Type, Projectile.damage, Projectile.knockBack, Projectile.owner, Projectile.ai[0] + 1, element);
                }
            }

            RedeParticleManager.CreateSlashParticle(Projectile.Center + Projectile.velocity, Projectile.velocity, 2f, elemColor, 10);
            for (int i = 0; i < 3; i++)
            {
                float randomRotation = Main.rand.NextFloat(-0.5f, 0.5f);
                float randomVel = Main.rand.NextFloat(2f, 3f);
                Vector2 direction = target.Center.DirectionFrom(Main.player[Projectile.owner].Center);
                Vector2 position = target.Center - direction * 10;
                RedeParticleManager.CreateSpeedParticle(position, direction.RotatedBy(randomRotation) * randomVel * 12, 1f, elemColor.WithAlpha(0));
            }
        }
        public override void OnKill(int timeLeft)
        {
            RedeParticleManager.CreateSimpleStarParticle(Projectile.Center + Projectile.velocity, Vector2.Zero, .8f, Color.IndianRed, .99f, .98f, 20);
            RedeParticleManager.CreateSimpleStarParticle(Projectile.Center + Projectile.velocity, Vector2.Zero, .4f, Color.White, .99f, .98f, 20);
        }
        public override bool PreDraw(ref Color lightColor)
        {
            Asset<Texture2D> texture = TextureAssets.Projectile[Type];
            Vector2 position = Projectile.Center - Main.screenPosition;
            Vector2 origin = texture.Size() / 2;

            Main.EntitySpriteDraw(texture.Value, position, null, Color.White.WithAlpha(0), Projectile.rotation, origin, Projectile.scale, 0, 0);

            Asset<Texture2D> flare = CommonTextures.WhiteFlare;
            origin = flare.Size() / 2;
            Main.EntitySpriteDraw(flare.Value, position + RedeHelper.OffsetWithRotation(Projectile, 0, -40), null, Color.IndianRed.WithAlpha(0f), 0, origin, 1f, 0, 0);
            Main.EntitySpriteDraw(flare.Value, position + RedeHelper.OffsetWithRotation(Projectile, 0, -40), null, Color.White.WithAlpha(0f), 0, origin, .2f, 0, 0);
            return false;
        }
    }
}
