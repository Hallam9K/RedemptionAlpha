using Microsoft.Xna.Framework.Graphics;
using Redemption.Base;
using Redemption.BaseExtension;
using Redemption.Buffs.Debuffs;
using Redemption.Buffs.Minions;
using Redemption.Globals;
using Redemption.Globals.Projectiles;
using Redemption.Textures;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.Projectiles.Minions.BloodBeckoner
{
    public class HostileBloodBeckoner : ModProjectile
    {
        public override void SetStaticDefaults()
        {
            Main.projPet[Type] = true;

            ProjectileID.Sets.MinionSacrificable[Type] = true;
            ProjectileID.Sets.CultistIsResistantTo[Type] = true;
            ProjectileID.Sets.MinionTargettingFeature[Type] = true;

            ElementID.ProjEarth[Type] = true;
            ElementID.ProjBlood[Type] = true;
        }
        public override void SetDefaults()
        {
            Projectile.width = 16;
            Projectile.height = 16;

            Projectile.friendly = false;
            Projectile.ignoreWater = true;
            Projectile.penetrate = -1;
            Projectile.tileCollide = false;
            Projectile.alpha = 255;
        }
        public override bool? CanDamage()
        {
            return false;
        }

        public override void AI()
        {
            Player owner = Main.player[Projectile.owner];
            if (!CheckActive(owner))
                return;

            Projectile.Center = owner.Center;

            if (Projectile.ai[0]++ == 1200 - 130)
            {
                SoundEngine.PlaySound(CustomSounds.CrumblingQuake.WithPitchOffset(-1).WithVolumeScale(2) with { MaxInstances = 2 });
            }
            if (Projectile.ai[0] == 1200)
            {
                if (Main.LocalPlayer.DistanceSQ(Projectile.Center) < 2000 * 2000)
                    Main.LocalPlayer.RedemptionScreen().Rumble(120, 2);
                SoundEngine.PlaySound(CustomSounds.CrumblingQuake.WithVolumeScale(2) with { MaxInstances = 2 });
            }
            if (Projectile.ai[0] >= 1200)
            {
                Projectile.ai[1] = Main.rand.Next(8, 17);
                Projectile.ai[0] = 0;
            }
            if (Projectile.ai[1] > 0 && Main.rand.NextBool(10))
            {
                Vector2 randPos = owner.Center - RedeHelper.Spread(300);
                Vector2 closestTile = BaseTile.GetClosestTile((int)randPos.X / 16, (int)randPos.Y / 16, 25, false, true).ToWorldCoordinates();

                if (false /*Main.rand.NextBool(3)*/) //the fist is behaving weird with the telegraph, sorry!
                {
                    //SoundEngine.PlaySound(CustomSounds.VoidGate, closestTile);

                    if (Projectile.ShouldHandleNet())
                    {
                        Projectile.NewProjectile(Projectile.GetSource_FromAI(), closestTile, RedeHelper.PolarVector(30, (owner.Center - closestTile).ToRotation()), ProjectileType<HostileBloodBeckonerTelegraph>(), Projectile.damage, Projectile.knockBack, owner.whoAmI, 0f, 0f);
                    }
                }
                else
                {
                    //SoundEngine.PlaySound(CustomSounds.StoneBloodPierce, closestTile);

                    if (Projectile.ShouldHandleNet())
                    {
                        Projectile.NewProjectile(Projectile.GetSource_FromAI(), closestTile, RedeHelper.PolarVector(30, (owner.Center - closestTile).ToRotation()), ProjectileType<HostileBloodBeckonerTelegraph>(), Projectile.damage, Projectile.knockBack, owner.whoAmI, 0f, 1f);
                    }
                }
                Projectile.ai[1]--;
            }

            if (Projectile.ai[0] >= 1000 || Projectile.ai[1] > 0)
            {
                eyeStrength += 0.05f;
            }
            else
            {
                eyeStrength -= 0.1f;
            }

            eyeStrength = MathHelper.Clamp(eyeStrength, 0f, 1f);
        }
        private bool CheckActive(Player owner)
        {
            if (owner.dead || !owner.active)
            {
                owner.ClearBuff(BuffType<ScarletSkullDebuff>());

                return false;
            }

            if (owner.HasBuff(BuffType<ScarletSkullDebuff>()))
                Projectile.timeLeft = 2;

            return true;
        }

        float eyeStrength = 0f;

        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D flare = CommonTextures.WhiteFlare.Value;
            Texture2D texture = TextureAssets.Projectile[Projectile.type].Value;

            if (eyeStrength > 0f)
            {
                Vector2 drawPos = Projectile.Center + new Vector2(0f, -100f) - Main.screenPosition;

                float shineScale = .5f * eyeStrength * Main.rand.NextFloat(.8f, 1.2f);

                Main.EntitySpriteDraw(flare, drawPos, null, new Color(255, 146, 135) * eyeStrength, 0, flare.Size() / 2f, Projectile.scale * shineScale * 3f, SpriteEffects.None, 0);
                Main.EntitySpriteDraw(texture, drawPos, null, Color.White * eyeStrength, 0, texture.Size() / 2f, Projectile.scale, SpriteEffects.None, 0);
                
            }

            return false;
        }
    }
}