using Microsoft.Xna.Framework.Graphics;
using Redemption.BaseExtension;
using Redemption.Buffs.Debuffs;
using Redemption.Globals;
using Redemption.Globals.Projectiles;
using Redemption.Helpers;
using Redemption.NPCs.Bosses.Erhan;
using Redemption.Textures;
using ReLogic.Content;
using System;
using System.Collections.Generic;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.Projectiles.Minions
{
    public class HolyBible_Proj : ModProjectile
    {
        public override void SetStaticDefaults()
        {
            Main.projFrames[Projectile.type] = 2;
        }
        public override void SetDefaults()
        {
            Projectile.width = 42;
            Projectile.height = 32;
            Projectile.DamageType = DamageClass.Summon;
            Projectile.penetrate = -1;
            Projectile.hostile = false;
            Projectile.friendly = false;
            Projectile.tileCollide = true;
            Projectile.timeLeft = 600;
        }
        public override bool OnTileCollide(Vector2 oldVelocity)
        {
            Projectile.velocity *= -1;
            if (Projectile.ai[0] < 30)
                Projectile.ai[0] = 30;
            return false;
        }
        public override bool TileCollideStyle(ref int width, ref int height, ref bool fallThrough, ref Vector2 hitboxCenterFrac)
        {
            width = height = 16;
            return true;
        }
        public float glowRot;
        public override void AI()
        {
            Player player = Main.player[Projectile.owner];
            glowRot += 0.04f;

            if (Projectile.ai[0]++ >= 30 && Projectile.ai[0] <= 240)
            {
                Projectile.velocity *= 0.9f;
                Projectile.rotation.SlowRotation(0, (float)Math.PI / 20);
            }
            else
            {
                if (Projectile.ai[0] < 30)
                {
                    Projectile.timeLeft = 600;
                    Projectile.ai[0] = 0;
                    if (Projectile.OwnedLocally)
                    {
                        Projectile.Move(Main.MouseWorld, 10, 10);
                        Projectile.netUpdate = true;
                        if (Projectile.DistanceSQ(Main.MouseWorld) < 60 * 60)
                        {
                            Projectile.ai[0] = 30;
                            Projectile.netUpdate = true;
                        }
                    }
                }
                Projectile.LookByVelocity();
                Projectile.rotation += Projectile.velocity.Length() / 50 * Projectile.spriteDirection;
            }
            Projectile.frame = 0;
            if (Projectile.ai[0] == 60)
            {
                Projectile.ai[1] = 10;
                SoundEngine.PlaySound(SoundID.Item122, Projectile.position);
                if (Projectile.OwnedLocally)
                {
                    for (int i = 0; i < 4; i++)
                        Projectile.NewProjectile(Projectile.GetSource_FromAI(), Projectile.Center, RedeHelper.PolarVector(2, MathHelper.PiOver2 * i),
                            ProjectileType<HolyBible_Ray>(), Projectile.damage, Projectile.knockBack, Projectile.owner, Projectile.whoAmI);
                }
            }
            if (Projectile.ai[0] >= 240)
            {
                Projectile.tileCollide = false;
                Projectile.Move(player.Center, Projectile.ai[1], 1);
                Projectile.ai[1] *= 1.01f;
                if (Projectile.DistanceSQ(player.Center) < 20 * 20)
                    Projectile.Kill();
            }
        }

        public override void PostDraw(Color lightColor)
        {
            Texture2D glowTex = Request<Texture2D>("Redemption/Textures/Star").Value;
            Rectangle rectGlow = new(0, 0, glowTex.Width, glowTex.Height);
            Vector2 drawOriginGlow = new(glowTex.Width / 2, glowTex.Height / 2);

            Main.spriteBatch.End();
            Main.spriteBatch.BeginAdditive();

            if (Projectile.ai[0] >= 60 && Projectile.ai[0] <= 240)
            {
                Main.EntitySpriteDraw(glowTex, Projectile.Center - Main.screenPosition, new Rectangle?(rectGlow), Projectile.GetAlpha(Color.Yellow) * 0.6f, glowRot, drawOriginGlow, Projectile.scale, SpriteEffects.None, 0);
                Main.EntitySpriteDraw(glowTex, Projectile.Center - Main.screenPosition, new Rectangle?(rectGlow), Projectile.GetAlpha(Color.Yellow) * 0.4f, -glowRot, drawOriginGlow, Projectile.scale, SpriteEffects.None, 0);
            }

            Main.spriteBatch.End();
            Main.spriteBatch.BeginDefault();
        }
    }
    public class HolyBible_Ray : LaserProjectile
    {
        public override string Texture => "Redemption/Projectiles/Magic/SunshardRay";
        private new const float FirstSegmentDrawDist = 7;
        public override void SetSafeStaticDefaults()
        {
            ElementID.ProjHoly[Type] = true;
            ElementID.ProjArcane[Type] = true;
        }
        public override void SetSafeDefaults()
        {
            Projectile.DamageType = DamageClass.Summon;
            Projectile.Redemption().FromMinion = true;
            Projectile.hostile = false;
            Projectile.friendly = true;

            Projectile.tileCollide = false;
            Projectile.timeLeft = 390;
            Projectile.penetrate = -1;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = 10;

            Projectile.hide = true;
            LaserSegmentLength = 16;
            LaserWidth = 20;
            LaserEndSegmentLength = 14;
            MaxLaserLength = 112;
            NewCollision = true;
            StopsOnTiles = false;
        }
        public override void ModifyHitNPC(NPC target, ref NPC.HitModifiers modifiers)
        {
            if (target.type is NPCID.EaterofWorldsBody or NPCID.EaterofWorldsHead or NPCID.EaterofWorldsTail or NPCID.Creeper)
                modifiers.FinalDamage /= 2;
        }
        public override void AI()
        {
            Projectile proj = Main.projectile[(int)Projectile.ai[0]];
            if (!proj.active)
            {
                Projectile.Kill();
                return;
            }
            Projectile.rotation = Projectile.velocity.ToRotation();

            if (proj.type == ProjectileType<Erhan_Bible>())
            {
                MaxLaserLength = 77;
                Projectile.hostile = true;
                Projectile.friendly = true;
                Projectile.Redemption().friendlyHostile = true;
            }
            else if (Projectile.ai[2] == 0)
            {
                Projectile.timeLeft = 180;
            }
            #region Beginning And End Effects
            if (AITimer == 0)
                LaserScale = 0.1f;
            else
                Projectile.Center = proj.Center - Vector2.Normalize(Projectile.velocity) * 10f;

            Projectile.velocity = Projectile.velocity.RotatedBy(-0.08f * proj.spriteDirection);

            if (AITimer <= 10)
                LaserScale += 0.1f;
            else if (Projectile.timeLeft < 10 || !proj.active)
            {
                LaserScale -= 0.1f;
                if (LaserScale <= 0)
                    Projectile.Kill();
            }
            else if ((proj.type == ProjectileType<HolyBible_Spirit_Proj>() && proj.ai[2] > 0) || (proj.type == ProjectileType<HolyBible_Proj>() && proj.ai[0] >= 240))
            {
                LaserScale -= 0.1f;
                if (LaserScale <= 0)
                    Projectile.Kill();
            }
            #endregion

            endPoint = Projectile.Center + Vector2.UnitX.RotatedBy(Projectile.rotation) * (MaxLaserLength + 10);
            LaserLength = LengthSetting(Projectile, endPoint);
            ++AITimer;
        }
        public override void DrawBehind(int index, List<int> behindNPCsAndTiles, List<int> behindNPCs, List<int> behindProjectiles, List<int> overPlayers, List<int> overWiresUI)
        {
            behindProjectiles.Add(index);
        }
        #region Drawcode
        // The core function of drawing a Laser, you shouldn't need to touch this
        public void DrawLaser(Texture2D texture, Vector2 start, Vector2 unit, float rotation = 0f, float scale = 1f, float maxDist = 2000f, Color color = default, int transDist = 1)
        {
            float r = unit.ToRotation() + rotation;
            // Draws the Laser 'body'
            for (float i = transDist; i < maxDist * MathHelper.Clamp(1 / LaserScale, 0.1f, 10); i += LaserSegmentLength)
            {
                //Color c = Color.White;
                var origin = start + unit * (i - transDist * 2);
                Main.EntitySpriteDraw(texture, origin - Main.screenPosition + new Vector2(0, Projectile.gfxOffY),
                    new Rectangle((int)(LaserWidth * Frame), LaserEndSegmentLength, LaserWidth, LaserSegmentLength), color, r,
                    new Vector2(LaserWidth / 2, LaserSegmentLength / 2), scale, 0, 0);
            }
            // Draws the Laser 'base'
            Main.EntitySpriteDraw(texture, start + (transDist - LaserEndSegmentLength) * unit - Main.screenPosition + new Vector2(0, Projectile.gfxOffY),
                new Rectangle((int)(LaserWidth * Frame), 0, LaserWidth, LaserEndSegmentLength), color, r, new Vector2(LaserWidth / 2, LaserSegmentLength / 2), scale, 0, 0);
            // Draws the Laser 'end'
            Main.EntitySpriteDraw(texture, start + (maxDist - LaserSegmentLength) * MathHelper.Clamp(1 / scale, 0.1f, 10) * unit - Main.screenPosition + new Vector2(0, Projectile.gfxOffY),
                new Rectangle((int)(LaserWidth * Frame), LaserSegmentLength + LaserEndSegmentLength, LaserWidth, LaserEndSegmentLength), color, r, new Vector2(LaserWidth / 2, LaserSegmentLength / 2), scale, 0, 0);
        }
        public override bool PreDraw(ref Color lightColor)
        {
            Main.spriteBatch.End();
            Main.spriteBatch.BeginAdditive();

            DrawLaser(TextureAssets.Projectile[Projectile.type].Value, Projectile.Center + (new Vector2(Projectile.width, 0).RotatedBy(Projectile.rotation) * LaserScale), new Vector2(1f, 0).RotatedBy(Projectile.rotation) * LaserScale, -1.57f, LaserScale, LaserLength, Color.White, (int)FirstSegmentDrawDist);

            Main.spriteBatch.End();
            Main.spriteBatch.BeginDefault();
            return false;
        }
        #endregion
    }
    public class HolyBible_Proj2 : HolyBible_Proj
    {
        public override string Texture => "Redemption/Projectiles/Minions/HolyBible_Proj";
        public override void AI()
        {
            Player player = Main.player[Projectile.owner];
            glowRot += 0.04f;

            if (Projectile.ai[0]++ >= 30 && Projectile.ai[0] <= 240)
            {
                Projectile.velocity *= 0.9f;
                Projectile.rotation.SlowRotation(0, (float)Math.PI / 20);
            }
            else
            {
                if (Projectile.ai[0] < 30)
                {
                    Projectile.timeLeft = 600;
                    Projectile.ai[0] = 0;
                    if (Projectile.OwnedLocally)
                    {
                        Projectile.Move(Main.MouseWorld, 10, 10);
                        Projectile.netUpdate = true;
                        if (Projectile.DistanceSQ(Main.MouseWorld) < 60 * 60)
                        {
                            Projectile.ai[0] = 30;
                            Projectile.netUpdate = true;
                        }
                    }
                }
                Projectile.LookByVelocity();
                Projectile.rotation += Projectile.velocity.Length() / 50 * Projectile.spriteDirection;
            }

            Projectile.frame = 1;
            if (Projectile.ai[0] >= 60 && Projectile.ai[0] % 60 == 0 && Projectile.ai[0] < 240)
            {
                Projectile.ai[1] = 10;
                SoundEngine.PlaySound(SoundID.Item122, Projectile.position);
                if (Projectile.OwnedLocally)
                {
                    Projectile.NewProjectile(Projectile.GetSource_FromAI(), Projectile.Center, Vector2.Zero, ProjectileType<HolyBible_Force_Pulse>(), Projectile.damage, Projectile.knockBack, Projectile.owner, Projectile.whoAmI);
                }
            }

            if (Projectile.ai[0] >= 240)
            {
                Projectile.tileCollide = false;
                Projectile.Move(player.Center, Projectile.ai[1], 1);
                Projectile.ai[1] *= 1.01f;
                if (Projectile.DistanceSQ(player.Center) < 20 * 20)
                    Projectile.Kill();
            }
        }
    }
    public class HolyBible_Force_Pulse : ModRedeProjectile
    {
        public override string Texture => "Redemption/Textures/BubbleShield2";
        public override void SetStaticDefaults()
        {
            Main.projFrames[Projectile.type] = 5;
            ElementID.ProjHoly[Type] = true;
            ElementID.ProjArcane[Type] = true;
            ProjectileID.Sets.DontAttachHideToAlpha[Type] = true;
        }
        public override void SetDefaults()
        {
            Projectile.width = 200;
            Projectile.height = 200;
            Projectile.scale = 2;
            Projectile.friendly = true;
            Projectile.hostile = false;
            Projectile.ignoreWater = true;
            Projectile.tileCollide = false;
            Projectile.penetrate = -1;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = -1;
            Projectile.hide = true;
        }
        public override void DrawBehind(int index, List<int> behindNPCsAndTiles, List<int> behindNPCs, List<int> behindProjectiles, List<int> overPlayers, List<int> overWiresUI)
        {
            overPlayers.Add(index);
        }
        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            if (Main.rand.NextBool(10) && damageDone >= 10 && target.knockBackResist > 0)
                target.AddBuff(BuffType<StunnedDebuff>(), 60);
        }
        public override void ModifyHitNPC(NPC target, ref NPC.HitModifiers modifiers)
        {
            modifiers.HitDirectionOverride = target.RightOfDir(Projectile);
        }
        public override void AI()
        {
            if (Projectile.ai[0]++ <= 10)
                flareSize = MathHelper.Lerp(0, 2, EaseFunction.EaseCubicIn.Ease(Projectile.ai[0] / 10f));
            else
                flareSize = MathHelper.Lerp(2, 0, EaseFunction.EaseCubicOut.Ease((Projectile.ai[0] - 10) / 74f));

            if (Projectile.frameCounter++ >= 2)
            {
                Projectile.frameCounter = 0;
                bubbleFrameX++;
                if (bubbleFrameX > 4)
                {
                    bubbleFrameX = 0;
                    if (bubbleFrameY >= 4)
                        Projectile.Kill();
                    else
                        bubbleFrameY++;
                }
            }
        }
        public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox)
        {
            if (Projectile.ai[0] >= 8 && bubbleFrameY < 1 && MiscHelper.CheckCircularCollision(Projectile.Center, 150, targetHitbox))
                return true;
            return false;
        }
        int bubbleFrameX;
        int bubbleFrameY;
        float flareSize;
        public override bool PreDraw(ref Color lightColor)
        {
            Asset<Texture2D> radial = TextureAssets.Projectile[Type];
            Asset<Texture2D> flare = CommonTextures.BigFlare;

            Main.spriteBatch.End();
            Main.spriteBatch.BeginAdditive();
            Rectangle radialRect = radial.Frame(5, 5, bubbleFrameX, bubbleFrameY);
            Main.EntitySpriteDraw(radial.Value, Projectile.Center - Main.screenPosition, radialRect, new Color(250, 205, 160, 200), Projectile.rotation, new Vector2(radialRect.Width, radialRect.Height) / 2, Projectile.scale, 0, 0);

            Main.EntitySpriteDraw(flare.Value, Projectile.Center - Main.screenPosition, null, new Color(250, 205, 160) * flareSize, Projectile.rotation, flare.Size() / 2, (Projectile.scale * .5f) + flareSize, 0, 0);
            Main.EntitySpriteDraw(flare.Value, Projectile.Center - Main.screenPosition, null, new Color(255, 255, 218) * flareSize, Projectile.rotation, flare.Size() / 2, (Projectile.scale * .25f) + flareSize, 0, 0);

            Main.spriteBatch.End();
            Main.spriteBatch.BeginDefault();
            return false;
        }
    }
}