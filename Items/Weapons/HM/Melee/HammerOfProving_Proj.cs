using Microsoft.Xna.Framework.Graphics;
using Redemption.BaseExtension;
using Redemption.Buffs.Debuffs;
using Redemption.Dusts;
using Redemption.Globals;
using Redemption.Globals.Players;
using Redemption.Globals.Projectiles;
using Redemption.Particles;
using Redemption.Projectiles.Melee;
using System;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.Items.Weapons.HM.Melee
{
    public class HammerOfProving_Proj : TrueMeleeProjectile
    {
        public override string Texture => "Redemption/Items/Weapons/HM/Melee/HammerOfProving";

        public float[] oldrot = new float[4];
        public override void SetStaticDefaults()
        {
            // DisplayName.SetDefault("Hammer of Proving");
            ProjectileID.Sets.TrailCacheLength[Projectile.type] = 4;
            ProjectileID.Sets.TrailingMode[Projectile.type] = 0;
        }
        public override bool ShouldUpdatePosition() => false;

        public override void SetSafeDefaults()
        {
            Projectile.width = 40;
            Projectile.height = 40;
            Projectile.friendly = false;
            Projectile.penetrate = -1;
            Projectile.alpha = 255;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = 10;
            Projectile.Redemption().IsHammer = true;
        }

        int directionLock = 0;
        public Vector2 originPos;
        public Player Owner => Main.player[Projectile.owner];
        public int pogoCount;
        public override void OnKill(int timeLeft)
        {
            HammerOfProving_Player host = Owner.GetModPlayer<HammerOfProving_Player>();
            host.onUse = false;
            pogoCount = 0;
        }
        public override void AI()
        {
            HammerOfProving_Player host = Owner.GetModPlayer<HammerOfProving_Player>();
            host.onUse = true;

            if (directionLock == 0)
            {
                directionLock = Owner.direction;
            }
            if (Owner.noItems || Owner.CCed || Owner.dead || !Owner.active)
                Projectile.Kill();

            Vector2 playerCenter = Owner.RotatedRelativePoint(Owner.MountedCenter);
            float offset = Owner.Bottom.Y - playerCenter.Y;

            Projectile.ai[0] = MathHelper.Clamp(Projectile.ai[0] + 1, -2, 2);

            if (Projectile.ai[0] > 1 && Projectile.ai[1] == 0)
            {
                Projectile.alpha = 0;
                Owner.direction = directionLock;
            }
            if (Projectile.ai[2] == 0)
            {
                if (Owner.velocity.Y > 3)
                    Projectile.ResetLocalNPCHitImmunity();
                Owner.velocity.Y += MathHelper.Lerp(0, 3f, Projectile.ai[0] / 2);
                if (Owner.channel)
                {
                    if (Projectile.velocity.Y >= 3)
                    {
                        Projectile.friendly = true;

                        Point tileBelow = new Vector2(Owner.Bottom.X, Owner.Bottom.Y).ToTileCoordinates();
                        Tile tile = Framing.GetTileSafely(tileBelow.X, tileBelow.Y);
                        if (Collision.SolidCollision(Owner.position, Owner.width, Owner.height) || ((Main.tileSolidTop[tile.TileType] || Main.tileSolid[tile.TileType]) && tile is { HasUnactuatedTile: true }))
                        {
                            float volume = MathHelper.Lerp(0.5f, 1f, Projectile.velocity.Y / 40);
                            SoundEngine.PlaySound(CustomSounds.EarthBoom with { Volume = volume }, playerCenter);
                            for (int i = 0; i < 10; i++)
                                Dust.NewDust(Projectile.position, Projectile.width, 2, DustID.Stone, -Projectile.velocity.X * 0.6f, -Projectile.velocity.Y * 0.6f, Scale: 2);

                            Owner.RedemptionScreen().ScreenShakeIntensity += 2 * Projectile.velocity.Y;
                            originPos = Owner.Center;
                            Projectile.ai[2] = 1;
                            Projectile.friendly = false;
                            Projectile.netUpdate = true;
                        }
                    }
                    else
                        Projectile.friendly = false;
                }
                else
                    Projectile.Kill();
            }
            else
            {
                if (Projectile.ai[1] is 5 or 10 or 15 or 20 or 25 && Projectile.ai[1] <= pogoCount * 5)
                {
                    for (int i = -1; i <= 1; i += 2)
                    {
                        Vector2 origin = originPos;
                        origin.X += Projectile.ai[1] * 16 * i;
                        int numtries = 0;
                        int x = (int)(origin.X / 16);
                        int y = (int)(origin.Y / 16);
                        while (y < Main.maxTilesY - 10 && Main.tile[x, y] != null && !WorldGen.SolidTile2(x, y) && Main.tile[x - 1, y] != null && !WorldGen.SolidTile2(x - 1, y) && Main.tile[x + 1, y] != null && !WorldGen.SolidTile2(x + 1, y))
                        {
                            y++;
                            origin.Y = y * 16;
                        }
                        while ((WorldGen.SolidOrSlopedTile(x, y) || WorldGen.SolidTile2(x, y)) && numtries < 20)
                        {
                            numtries++;
                            y--;
                            origin.Y = y * 16;
                        }
                        if (numtries >= 20)
                            break;

                        if (Projectile.OwnedLocally)
                            Projectile.NewProjectile(Projectile.GetSource_FromThis(), origin + new Vector2(0, -20), new Vector2(0, -30), ProjectileType<HolyHammer>(), (int)(Projectile.damage * 0.75f), 2, Owner.whoAmI);
                    }
                }
                if (Projectile.ai[1]++ >= 30)
                    Projectile.Kill();
            }

            Projectile.spriteDirection = Owner.direction;
            if (Projectile.spriteDirection == 1)
                Projectile.rotation = Vector2.UnitY.ToRotation() + MathHelper.PiOver4;
            else
                Projectile.rotation = Vector2.UnitY.ToRotation() + MathHelper.ToRadians(135f);

            Projectile.Center = playerCenter + Vector2.UnitY * 50f;
            Projectile.velocity = Owner.velocity;

            Owner.SetCompositeArmFront(true, Player.CompositeArmStretchAmount.Full, (Owner.Center - Projectile.Center).ToRotation() + MathHelper.PiOver2 - 0.4f);
            Owner.heldProj = Projectile.whoAmI;
            Owner.itemTime = 2;
            Owner.itemAnimation = 2;
            if (Projectile.ai[0] == 0)
                Owner.itemRotation = MathHelper.ToRadians(-90f * Owner.direction);
          
            for (int k = Projectile.oldPos.Length - 1; k > 0; k--)
                oldrot[k] = oldrot[k - 1];
            oldrot[0] = Projectile.rotation;
        }

        public override void ModifyHitNPC(NPC target, ref NPC.HitModifiers modifiers)
        {
            if (Owner.velocity.Y > 0)
                modifiers.FinalDamage *= 1 + (Owner.velocity.Y / 8);
        }
        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            if (pogoCount < 5)
                pogoCount++;
            Projectile.ai[0] = -2;

            float volume = MathHelper.Lerp(0.4f, 0.8f, MathF.Max(Owner.velocity.Y / 40, 0));
            SoundEngine.PlaySound(CustomSounds.GuardBreak with { Volume = volume, Pitch = -.5f }, Owner.position);
           
            Vector2 directionTo = Owner.Center.DirectionTo(target.Center);
            for (int i = 0; i < 8; i++)
            {
                Vector2 vel = directionTo.RotateRandom(6.28f) * Main.rand.NextFloat(10);
                RedeParticleManager.CreateImpactParticle(Projectile.Center, vel, 0.5f, Color.LightGoldenrodYellow, 8);
            }
            for (int i = 0; i < 10; i++)
                Dust.NewDustPerfect(Projectile.Center, DustType<DustSpark2>(), directionTo.RotateRandom(6.28f) * Main.rand.NextFloat(4f, 8f), 0, Color.White, 1.5f);

            if (Owner.velocity.Y >= 20 && target.knockBackResist > 0)
                target.AddBuff(BuffType<StunnedDebuff>(), (int)(260 * target.knockBackResist));

            Owner.velocity.Y = -25;
            Owner.SyncControls();
            Projectile.netUpdate = true;
        }
        public override bool PreDraw(ref Color lightColor)
        {
            SpriteEffects spriteEffects = Projectile.spriteDirection == 1 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;
            Texture2D texture = TextureAssets.Projectile[Projectile.type].Value;
            Vector2 origin = new(texture.Width / 2f, texture.Height / 2f);
            Main.EntitySpriteDraw(texture, Projectile.Center - Vector2.UnitY * 30f - Main.screenPosition, null, Projectile.GetAlpha(lightColor), Projectile.rotation, origin, Projectile.scale, spriteEffects, 0);
            return false;
        }
    }
    public class HammerOfProving_Player : ModPlayer
    {
        public bool onUse;
        public override void PostUpdateRunSpeeds()
        {
            if (onUse)
            {
                Player.accRunSpeed *= 1.5f;
                Player.maxFallSpeed += 10f;
            }
        }
    }
}
