using Microsoft.Xna.Framework.Graphics;
using ParticleLibrary.Utilities;
using Redemption.Globals;
using Redemption.Globals.Projectiles;
using Redemption.Textures;
using ReLogic.Content;
using System;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.Projectiles.Magic
{
    public class ArchpriestHand_Proj : ModProjectile
    {
        public Vector2[] oldPos = new Vector2[30];
        public float[] oldRot = new float[30];
        public override void SetStaticDefaults()
        {
            Main.projFrames[Projectile.type] = 3;
            ProjectileID.Sets.TrailCacheLength[Projectile.type] = 30;
            ProjectileID.Sets.TrailingMode[Projectile.type] = 0;
            ProjectileID.Sets.DontCancelChannelOnKill[Type] = true;

            ElementID.ProjArcane[Type] = true;
            ElementID.ProjHoly[Type] = true;
        }
        public override void SetDefaults()
        {
            Projectile.width = 36;
            Projectile.height = 30;
            Projectile.DamageType = DamageClass.Magic;
            Projectile.penetrate = -1;
            Projectile.hostile = false;
            Projectile.friendly = false;
            Projectile.tileCollide = false;
            Projectile.extraUpdates = 1;
            Projectile.timeLeft = 600;
        }

        float flareScale;
        float flareRotation;
        public override bool PreDraw(ref Color lightColor)
        {
            SpriteEffects spriteEffects = Projectile.spriteDirection == 1 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;
            Asset<Texture2D> texture = TextureAssets.Projectile[Type];
            Rectangle rect = texture.Frame(1, 3, 0, Projectile.frame);
            Vector2 origin = rect.Size() / 2;

            for (int i = 0; i < oldPos.Length; i++)
            {
                Vector2 drawPos = oldPos[i] - Main.screenPosition;
                Color color = Color.White * ((oldPos.Length - i) / (float)oldPos.Length);
                Main.EntitySpriteDraw(texture.Value, drawPos, new Rectangle?(rect), Projectile.GetAlpha(color.WithAlpha(0)) * .1f, oldRot[i], origin, Projectile.scale, spriteEffects, 0);
            }

            Main.EntitySpriteDraw(texture.Value, Projectile.Center - Main.screenPosition, new Rectangle?(rect), Projectile.GetAlpha(Color.White), Projectile.rotation, origin, Projectile.scale, spriteEffects, 0);

            if (TargetWhoAmI < 0)
                return false;
            texture = CommonTextures.WhiteFlare;
            var posOffset = Projectile.frame switch
            {
                0 => RedeHelper.OffsetWithRotation(Projectile, 0, 10),
                2 => RedeHelper.OffsetWithRotation(Projectile, 8, -14),
                _ => RedeHelper.OffsetWithRotation(Projectile, 18, 0),
            };
            Main.EntitySpriteDraw(texture.Value, Projectile.Center + posOffset - Main.screenPosition, null, Projectile.GetAlpha(Color.White.WithAlpha(0)) * flareScale, flareRotation, texture.Size() / 2, flareScale, spriteEffects, 0);
            Main.EntitySpriteDraw(texture.Value, Projectile.Center + posOffset - Main.screenPosition, null, Projectile.GetAlpha(Color.White.WithAlpha(0)) * flareScale, -flareRotation, texture.Size() / 2, flareScale, spriteEffects, 0);
            return false;
        }

        public ref float AIState => ref Projectile.ai[0];
        public ref float HandType => ref Projectile.ai[1];
        public ref float Timer => ref Projectile.ai[2];
        public int TargetWhoAmI;

        public override void AI()
        {
            flareRotation += .2f;
            Projectile.frame = (int)HandType % 3;
            Lighting.AddLight(Projectile.Center, .5f * Projectile.Opacity, .5f * Projectile.Opacity, .5f * Projectile.Opacity);

            if (TargetWhoAmI < 0 || !Main.npc[TargetWhoAmI].CanBeChasedBy())
            {
                NPC target = null;
                if (RedeHelper.ClosestNPC(ref target, 1600, Projectile.Center, true))
                    TargetWhoAmI = target.whoAmI;
                else
                {
                    Projectile.Kill();
                    return;
                }
            }

            Projectile.LookAtEntity(Main.npc[TargetWhoAmI]);
            float rotOffset = Projectile.velocity.X * 0.05f;
            switch (Projectile.frame)
            {
                default:
                    rotOffset += MathHelper.Pi + (Projectile.spriteDirection == 1 ? (float)Math.PI : 0);
                    break;
                case 0:
                    rotOffset += MathHelper.PiOver2 * Projectile.spriteDirection + (Projectile.spriteDirection == 1 ? (float)Math.PI : 0);
                    break;
                case 2:
                    rotOffset -= MathHelper.PiOver2 * Projectile.spriteDirection + (Projectile.spriteDirection == 1 ? (float)Math.PI : 0);
                    break;
            }
            Projectile.rotation = (Main.npc[TargetWhoAmI].Center - Projectile.Center).ToRotation() + rotOffset;

            switch (AIState)
            {
                case 0:
                    if (Timer++ == 0 && HandType == 0)
                    {
                        SoundEngine.PlaySound(CustomSounds.Saint4, Projectile.position);
                        RedeDraw.SpawnExplosion(Projectile.Center, Color.White, DustID.AncientLight, 0, scale: 1, noDust: true, tex: "Redemption/Textures/BigFlare");
                    }
                    int dir = HandType < 3 ? 1 : -1;
                    Vector2 offset = Projectile.frame switch
                    {
                        1 => new(190 * dir, 0),
                        2 => new(90 * dir, 160),
                        _ => new(90 * dir, -160),
                    };
                    Projectile.Move(Main.npc[TargetWhoAmI].Center + offset, 10, 30);
                    if (Timer >= 40 * 2)
                    {
                        flareScale = 1.5f;
                        Timer = 0;
                        AIState = 1;
                    }
                    break;
                case 1:
                    Projectile.velocity *= .9f;
                    flareScale *= .98f;

                    if (Timer++ >= 40 * 2)
                    {
                        if (Projectile.OwnedLocally)
                        {
                            Projectile.NewProjectile(Projectile.GetSource_FromAI(), Projectile.Center, RedeHelper.PolarVector(2, (Main.npc[TargetWhoAmI].Center - Projectile.Center).ToRotation()), ProjectileType<ArchpriestBeam_Proj>(), Projectile.damage, Projectile.knockBack, Projectile.owner);
                        }
                        Timer = 0;
                        AIState = 2;
                        Projectile.velocity -= Projectile.DirectionTo(Main.npc[TargetWhoAmI].Center) * 5;
                    }
                    break;
                case 2:
                    Projectile.velocity *= .96f;

                    Projectile.alpha += 3;
                    if (Projectile.alpha >= 255)
                        Projectile.Kill();
                    break;
            }

            for (int k = oldPos.Length - 1; k > 0; k--)
                oldPos[k] = oldPos[k - 1];
            oldPos[0] = Projectile.Center;
            for (int k = oldRot.Length - 1; k > 0; k--)
                oldRot[k] = oldRot[k - 1];
            oldRot[0] = Projectile.rotation;
        }
    }
}