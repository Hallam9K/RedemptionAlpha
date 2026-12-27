using Microsoft.Xna.Framework.Graphics;
using ParticleLibrary.Utilities;
using Redemption.Buffs.NPCBuffs;
using Redemption.Globals;
using Redemption.Globals.Projectiles;
using Redemption.Particles;
using Redemption.Textures;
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
    public class ArchpriestFeather_Proj : ModProjectile
    {
        public Vector2[] oldPos = new Vector2[30];
        public override void SetStaticDefaults()
        {
            Main.projFrames[Projectile.type] = 6;
            ProjectileID.Sets.TrailCacheLength[Projectile.type] = 30;
            ProjectileID.Sets.TrailingMode[Projectile.type] = 0;
            ProjectileID.Sets.DontCancelChannelOnKill[Type] = true;

            ElementID.ProjArcane[Type] = true;
            ElementID.ProjHoly[Type] = true;
            ElementID.ProjWind[Type] = true;
        }
        public override void SetDefaults()
        {
            Projectile.width = 26;
            Projectile.height = 26;
            Projectile.DamageType = DamageClass.Magic;
            Projectile.penetrate = -1;
            Projectile.hostile = false;
            Projectile.friendly = true;
            Projectile.tileCollide = false;
            Projectile.timeLeft = 120;
            Projectile.extraUpdates = 2;
            Projectile.scale = Main.rand.NextFloat(.9f, 1f);
            Projectile.usesLocalNPCImmunity = true;
            Projectile.hide = true;
        }

        float scaleX;
        float flareScaleY;
        float flareOpacity;
        bool showShockwave;
        public float progress;
        Vector2 shockwavePos;
        public override bool PreDraw(ref Color lightColor)
        {
            SpriteEffects spriteEffects = Projectile.spriteDirection == 1 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;
            Asset<Texture2D> texture = TextureAssets.Projectile[Type];
            Rectangle rect = texture.Frame(1, 6, 0, Projectile.frame);
            Vector2 origin = rect.Size() / 2;
            Vector2 scale = new(Projectile.scale * scaleX, Projectile.scale);

            if (!IsStickingToTarget)
            {
                for (int i = 0; i < oldPos.Length; i++)
                {
                    Vector2 drawPos = oldPos[i] - Main.screenPosition;
                    Color color = Color.White * ((oldPos.Length - i) / (float)oldPos.Length);
                    Main.EntitySpriteDraw(texture.Value, drawPos, new Rectangle?(rect), Projectile.GetAlpha(color.WithAlpha(0)), Projectile.rotation, origin, scale, spriteEffects, 0);
                }
            }
            Main.EntitySpriteDraw(texture.Value, Projectile.Center - Main.screenPosition, new Rectangle?(rect), Projectile.GetAlpha(Color.White), Projectile.rotation, origin, scale, spriteEffects, 0);

            if (!IsStickingToTarget)
            {
                texture = CommonTextures.BigFlare;
                scale = new(Projectile.scale + scaleX, Projectile.scale * flareScaleY);

                Main.EntitySpriteDraw(texture.Value, Projectile.Center - Main.screenPosition, null, Projectile.GetAlpha(Color.White.WithAlpha(0)) * flareOpacity, Projectile.rotation + MathHelper.PiOver2, texture.Size() / 2, scale * .4f, spriteEffects, 0);
            }

            return false;
        }
        public override void DrawBehind(int index, List<int> behindNPCsAndTiles, List<int> behindNPCs, List<int> behindProjectiles, List<int> overPlayers, List<int> overWiresUI)
        {
            if (IsStickingToTarget)
            {
                int npcIndex = (int)Projectile.ai[1];
                if (npcIndex >= 0 && npcIndex < 200 && Main.npc[npcIndex].active)
                {
                    if (Main.npc[npcIndex].behindTiles)
                        behindNPCsAndTiles.Add(index);
                    else
                        behindNPCs.Add(index);
                    return;
                }
            }
            behindProjectiles.Add(index);
        }
        public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox)
        {
            if (targetHitbox.Width > 8 && targetHitbox.Height > 8)
            {
                targetHitbox.Inflate(-targetHitbox.Width / 8, -targetHitbox.Height / 8);
            }
            return projHitbox.Intersects(targetHitbox);
        }


        public ref float AIState => ref Projectile.ai[0];
        public ref float Timer => ref Projectile.ai[2];

        public bool IsStickingToTarget
        {
            get { return Projectile.ai[0] == 3f; }
            set { Projectile.ai[0] = value ? 3f : 0f; }
        }

        public float TargetWhoAmI
        {
            get { return Projectile.ai[1]; }
            set { Projectile.ai[1] = value; }
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            Projectile.localNPCImmunity[target.whoAmI] = 20;
            target.immune[Projectile.owner] = 0;

            Projectile.extraUpdates = 0;
            Projectile.timeLeft = 900;
            Projectile.damage = 0;
        }
        public override void ModifyHitNPC(NPC target, ref NPC.HitModifiers modifiers)
        {
            AIState = 3;
            IsStickingToTarget = true;
            TargetWhoAmI = target.whoAmI;
            Projectile.velocity = (target.Center - Projectile.Center) * 0.75f;
            Projectile.netUpdate = true;
            target.AddBuff(BuffType<ArchpriestFeatherDebuff>(), 900);

            int maxStickingFeathers = 5;
            Point[] stickingFeathers = new Point[maxStickingFeathers];
            int featherIndex = 0;
            for (int i = 0; i < Main.maxProjectiles; i++)
            {
                Projectile currentProjectile = Main.projectile[i];
                if (i != Projectile.whoAmI && currentProjectile.active && currentProjectile.OwnedLocally && currentProjectile.type == Projectile.type &&
                    currentProjectile.ai[0] == 3f && currentProjectile.ai[1] == target.whoAmI
                )
                {
                    stickingFeathers[featherIndex++] = new Point(i, currentProjectile.timeLeft);
                    if (featherIndex >= stickingFeathers.Length)
                    {
                        break;
                    }
                }
            }

            if (featherIndex >= stickingFeathers.Length)
            {
                if (Projectile.OwnedLocally)
                {
                    for (int i = 0; i < 6; i++)
                    {
                        var hand = Projectile.NewProjectileDirect(Projectile.GetSource_FromThis(), target.Center, Vector2.Zero, ProjectileType<ArchpriestHand_Proj>(), Projectile.damage * 2, Projectile.knockBack, Projectile.owner, 0, i);
                        (hand.ModProjectile as ArchpriestHand_Proj).TargetWhoAmI = target.whoAmI;
                    }
                }
                for (int i = 0; i < Main.maxProjectiles; i++)
                {
                    Projectile p = Main.projectile[i];
                    if (p.active && p.type == ProjectileType<ArchpriestFeather_Proj>() && p.ai[0] == 3f && p.ai[1] == target.whoAmI)
                        p.Kill();
                }
            }
        }

        public override void AI()
        {
            Lighting.AddLight(Projectile.Center, .5f * Projectile.Opacity, .5f * Projectile.Opacity, .5f * Projectile.Opacity);
            if (!IsStickingToTarget && ++Projectile.frameCounter >= 5)
            {
                Projectile.frameCounter = 0;
                if (++Projectile.frame >= 6)
                    Projectile.frame = 0;
            }

            switch (AIState)
            {
                case 0:
                    Projectile.rotation = (Main.MouseWorld - Projectile.Center).ToRotation() + MathHelper.PiOver2 + (Projectile.spriteDirection == -1 ? (float)Math.PI : 0);
                    Projectile.velocity *= .96f;

                    Timer += 1 / 20f;
                    scaleX = MathHelper.Lerp(0f, 2f, EaseFunction.EaseCubicOut.Ease(Timer));
                    flareOpacity = MathHelper.Lerp(1f, 0f, EaseFunction.EaseCubicOut.Ease(Timer));
                    flareScaleY = MathHelper.Lerp(1f, 0f, EaseFunction.EaseCubicOut.Ease(Timer));
                    if (Timer >= 1f)
                    {
                        flareScaleY = 1;
                        Timer = 0;
                        AIState = 1;
                    }
                    break;
                case 1:
                    Projectile.velocity *= .96f;
                    Projectile.rotation = (Main.MouseWorld - Projectile.Center).ToRotation() + MathHelper.PiOver2 + (Projectile.spriteDirection == -1 ? (float)Math.PI : 0);

                    if (Timer++ < 40)
                        scaleX = MathHelper.Lerp(1.2f, 1f, EaseFunction.EaseCubicOut.Ease(Timer / 40f));

                    if (Timer >= 70)
                    {
                        Projectile.timeLeft = 60;
                        Projectile.velocity = RedeHelper.PolarVector(Main.rand.Next(18, 21), (Main.MouseWorld - Projectile.Center).ToRotation());

                        float scale = 0.1f;
                        RedeParticleManager.CreatePulseParticle(Projectile.Center + RedeHelper.OffsetWithRotation(Projectile, 0, 20), Vector2.Zero, Projectile.velocity.ToRotation(), new Vector2(1, 3) * scale, Color.White, 1, 0.25f, 30);
                        RedeParticleManager.CreatePulseParticle(Projectile.Center + RedeHelper.OffsetWithRotation(Projectile, 0, 20), Vector2.Zero, Projectile.velocity.ToRotation(), new Vector2(2, 6) * scale, Color.White, 1, 0.25f, 30);
                        for (int i = 0; i < 10; i++)
                        {
                            int dust = Dust.NewDust(Projectile.position - Projectile.velocity, Projectile.width, Projectile.height, DustID.AncientLight);
                            Main.dust[dust].velocity = Projectile.velocity.RotateRandom(.25f);
                            Main.dust[dust].noGravity = true;
                        }

                        if (!Main.dedServ)
                            SoundEngine.PlaySound(CustomSounds.Saint1.WithVolumeScale(.7f), Projectile.position);

                        Timer = 0;
                        AIState = 2;
                    }
                    break;
                case 2:
                    progress = Timer++ / 60;

                    scaleX *= .97f;
                    flareOpacity = 1;
                    flareScaleY *= .95f;
                    break;
                case 3:
                    progress = Timer++ / 60;

                    Projectile.ignoreWater = true;
                    Projectile.tileCollide = false;
                    int aiFactor = 15;
                    bool killProj = false;
                    Projectile.localAI[0] += 1f;
                    bool hitEffect = Projectile.localAI[0] % 30f == 0f;
                    int projTargetIndex = (int)TargetWhoAmI;
                    if (Projectile.localAI[0] >= 60 * aiFactor || projTargetIndex < 0 || projTargetIndex >= 200)
                        killProj = true;
                    else if (Main.npc[projTargetIndex].active && !Main.npc[projTargetIndex].dontTakeDamage)
                    {
                        Projectile.Center = Main.npc[projTargetIndex].Center - Projectile.velocity * 2f;
                        Projectile.gfxOffY = Main.npc[projTargetIndex].gfxOffY;
                        if (hitEffect)
                            Main.npc[projTargetIndex].HitEffect(0, 1.0);
                    }
                    else
                        killProj = true;

                    if (killProj)
                        Projectile.Kill();
                    break;
            }


            if (Timer % 2 == 0)
            {
                for (int k = oldPos.Length - 1; k > 0; k--)
                    oldPos[k] = oldPos[k - 1];
                oldPos[0] = Projectile.Center;
            }
        }
        public override bool? CanHitNPC(NPC target)
        {
            return AIState >= 2 ? null : false;
        }
        public override void OnKill(int timeLeft)
        {

        }
    }
}