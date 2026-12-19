using Microsoft.Build.Execution;
using Microsoft.Xna.Framework.Graphics;
using Redemption.Base;
using Redemption.BaseExtension;
using Redemption.Dusts;
using Redemption.Globals;
using Redemption.Items.Weapons.PostML.Magic;
using Redemption.Particles;
using System;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.ID;

namespace Redemption.NPCs.Bosses.OmegaSlayer
{
    public class OS_BigGun_Beam : LaserProjectile
    {
        private new const float FirstSegmentDrawDist = 5;
        public override void SetSafeStaticDefaults()
        {
            ElementID.ProjThunder[Type] = true;
        }

        public override void SetSafeDefaults()
        {
            Projectile.width = 22;
            Projectile.height = 22;
            Projectile.friendly = true;
            Projectile.hostile = true;
            Projectile.penetrate = -1;
            Projectile.tileCollide = false;
            Projectile.timeLeft = 100;
            Projectile.extraUpdates = 1;
            LaserLength = 0;
            LaserScale = 0;
            LaserSegmentLength = 46;
            LaserWidth = 22;
            LaserEndSegmentLength = 10;
            MaxLaserLength = 3000;
            StopsOnTiles = false;
            Projectile.Redemption().friendlyHostile = true;
        }

        public override void AI()
        {
            Projectile.rotation = Projectile.velocity.ToRotation();
            #region Beginning And End Effects
            NPC npc = Main.npc[(int)Projectile.ai[2]];
            if (!npc.active || npc.ModNPC is not OS)
            {
                Projectile.Kill();
                return;
            }

            if (AITimer == 0)
            {

                LaserScale = 0.1f;
            }

            Vector2 RailGunPos = OS.GetBigGunPos(npc);
            Projectile.Center = RailGunPos;
            Projectile.velocity = RedeHelper.PolarVector(10, (npc.ModNPC as OS).armRotFront);

            for (int i = 0; i < MaxLaserLength; i += 10)
            {
                if (Main.rand.NextBool(80))
                {
                    Vector2 drawPos = Projectile.Center + Vector2.UnitX.RotatedBy(Projectile.rotation) * i;
                    RedeParticleManager.CreateAdditiveGlowParticle(drawPos, Projectile.velocity * Main.rand.NextFloat(3, 5), new Vector2(4, .2f), new Color(193, 255, 219) * .9f, 20, .8f);
                }
                if (Main.rand.NextBool(80))
                {
                    Vector2 drawPos = Projectile.Center + Vector2.UnitX.RotatedBy(Projectile.rotation) * i;
                    RedeParticleManager.CreateAdditiveGlowParticle(drawPos, Projectile.velocity * Main.rand.NextFloat(3, 5), new Vector2(4, .2f), new Color(255, 209, 184) * .9f, 20, .8f);
                }
            }

            if (AITimer <= 10)
            {
                LaserScale += 0.09f;
            }
            else if (Projectile.timeLeft < 5 || !npc.active || npc.ai[0] != (float)OS.ActionState.BigGunAttacks)
            {
                Projectile.friendly = false;
                Projectile.hostile = false;
                if (Projectile.timeLeft > 5)
                {
                    Projectile.timeLeft = 5;
                }
                LaserScale -= 0.2f;
            }
            #endregion

            LaserLength = MaxLaserLength;

            ++AITimer;
        }
        #region Drawcode
        public void DrawLaser(Texture2D texture, Vector2 start, Vector2 unit, float rotation = 0f, float scale = 1f, float maxDist = 2000f, Color color = default, int transDist = 1)
        {
            float r = unit.ToRotation() + rotation;
            // Draws the Laser 'body'
            for (float i = transDist; i <= (maxDist * (1 / LaserScale)); i += LaserSegmentLength)
            {
                //Color c = Color.White;


                var origin = start + i * unit;
                Main.EntitySpriteDraw(texture, origin - Main.screenPosition + new Vector2(0, Projectile.gfxOffY),
                    new Rectangle((int)(LaserWidth * Frame), LaserEndSegmentLength, LaserWidth, LaserSegmentLength), color, r,
                    new Vector2(LaserWidth / 2, LaserSegmentLength / 2), scale, 0, 0);
            }
            // Draws the Laser 'base'
            Main.EntitySpriteDraw(texture, start + unit * (transDist - LaserEndSegmentLength) - Main.screenPosition + new Vector2(0, Projectile.gfxOffY),
                new Rectangle((int)(LaserWidth * Frame), 0, LaserWidth, LaserEndSegmentLength), color, r, new Vector2(LaserWidth / 2, LaserSegmentLength / 2), scale, 0, 0);
            // Draws the Laser 'end'
            Main.EntitySpriteDraw(texture, start + maxDist * (1 / scale) * unit - Main.screenPosition + new Vector2(0, Projectile.gfxOffY),
                new Rectangle((int)(LaserWidth * Frame), LaserSegmentLength + LaserEndSegmentLength, LaserWidth, LaserEndSegmentLength), color, r, new Vector2(LaserWidth / 2, LaserSegmentLength / 2), scale, 0, 0);
        }
        public override bool PreDraw(ref Color lightColor)
        {
            Main.spriteBatch.End();
            Main.spriteBatch.BeginAdditive();

            DrawLaser(TextureAssets.Projectile[Projectile.type].Value, Projectile.Center + (new Vector2(Projectile.width, 0).RotatedBy(Projectile.rotation) * LaserScale), new Vector2(1f, 0).RotatedBy(Projectile.rotation) * LaserScale, -1.57f, LaserScale, LaserLength, Color.White, (int)FirstSegmentDrawDist);
            DrawLaser(TextureAssets.Projectile[Projectile.type].Value, Projectile.Center + (new Vector2(Projectile.width, 0).RotatedBy(Projectile.rotation) * LaserScale), new Vector2(1f, 0).RotatedBy(Projectile.rotation) * LaserScale, -1.57f, LaserScale + .2f, LaserLength, Color.White * .5f, (int)FirstSegmentDrawDist);
            DrawLaser(TextureAssets.Projectile[Projectile.type].Value, Projectile.Center + (new Vector2(Projectile.width, 0).RotatedBy(Projectile.rotation) * LaserScale), new Vector2(1f, 0).RotatedBy(Projectile.rotation) * LaserScale, -1.57f, LaserScale + .4f, LaserLength, Color.White * .2f, (int)FirstSegmentDrawDist);

            Main.spriteBatch.End();
            Main.spriteBatch.BeginDefault();
            return false;
        }
        #endregion
    }
    public class OS_BigGun_Beam_F : OS_BigGun_Beam
    {
        public override string Texture => "Redemption/NPCs/Bosses/OmegaSlayer/OS_BigGun_Beam";
        public override void SetSafeStaticDefaults()
        {
            base.SetSafeStaticDefaults();
            ProjectileID.Sets.DontCancelChannelOnKill[Type] = true;
        }
        public override void SetSafeDefaults()
        {
            base.SetSafeDefaults();
            Projectile.friendly = true;
            Projectile.hostile = false;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = 8;
            Projectile.Redemption().friendlyHostile = false;
        }
        public override void AI()
        {
            Projectile.rotation = Projectile.velocity.ToRotation();
            #region Beginning And End Effects
            Projectile proj = Main.projectile[(int)Projectile.ai[2]];
            if (!proj.active || proj.type != ProjectileType<ObliteratorCannon_Held>())
            {
                Projectile.Kill();
                return;
            }

            if (AITimer == 0)
            {
                LaserScale = 0.1f;
            }

            if (Projectile.soundDelay <= 0)
            {
                SoundEngine.PlaySound(SoundID.Item15.WithVolumeScale(0.5f) with { MaxInstances = 10 }, Projectile.position);
                Projectile.soundDelay = 40;
            }

            Vector2 RailGunPos = proj.Center + RedeHelper.OffsetWithRotation(proj, 40, 12);
            Projectile.Center = RailGunPos;
            var spread = ((float)Math.Cos(proj.localAI[1] / 10f) / 4f);
            Projectile.velocity = RedeHelper.PolarVector(10 * proj.spriteDirection, proj.rotation + (Projectile.ai[0] == 1 ? -spread : spread));

            for (int i = 0; i < MaxLaserLength; i += 10)
            {
                if (Main.rand.NextBool(80))
                {
                    Vector2 drawPos = Projectile.Center + Vector2.UnitX.RotatedBy(Projectile.rotation) * i;
                    RedeParticleManager.CreateAdditiveGlowParticle(drawPos, Projectile.velocity * Main.rand.NextFloat(3, 5), new Vector2(4, .2f), new Color(193, 255, 219) * .9f, 20, .8f);
                }
                if (Main.rand.NextBool(80))
                {
                    Vector2 drawPos = Projectile.Center + Vector2.UnitX.RotatedBy(Projectile.rotation) * i;
                    RedeParticleManager.CreateAdditiveGlowParticle(drawPos, Projectile.velocity * Main.rand.NextFloat(3, 5), new Vector2(4, .2f), new Color(255, 209, 184) * .9f, 20, .8f);
                }
            }

            if (Main.player[Projectile.owner].channel)
                Projectile.timeLeft = 12;

            if (AITimer <= 10)
            {
                LaserScale += 0.09f;
            }
            else if (Projectile.timeLeft < 10 || !proj.active)
            {
                Projectile.friendly = false;
                Projectile.hostile = false;
                if (Projectile.timeLeft > 10)
                {
                    Projectile.timeLeft = 10;
                }
                LaserScale -= 0.1f;
            }
            #endregion

            LaserLength = MaxLaserLength;

            ++AITimer;
        }
    }
}