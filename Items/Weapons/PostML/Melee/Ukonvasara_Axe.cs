using System.IO;
using Microsoft.Xna.Framework.Graphics;
using Redemption.BaseExtension;
using Redemption.Buffs;
using Redemption.Buffs.NPCBuffs;
using Redemption.Effects.PrimitiveTrails;
using Redemption.Globals;
using Redemption.Globals.Players;
using Redemption.Helpers;
using Redemption.Projectiles.Melee;
using Redemption.Projectiles.Ranged;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.Items.Weapons.PostML.Melee
{
    public class Ukonvasara_Axe : TrueMeleeProjectile, ITrailProjectile
    {
        public override void SetStaticDefaults()
        {
            ProjectileID.Sets.TrailCacheLength[Projectile.type] = 6;
            ProjectileID.Sets.TrailingMode[Projectile.type] = 0;
            ElementID.ProjEarth[Type] = true;
            ElementID.ProjThunder[Type] = true;
        }
        public override bool ShouldUpdatePosition() => false;
        public override void SetSafeDefaults()
        {
            Projectile.aiStyle = -1;
            Projectile.width = 32;
            Projectile.height = 32;
            Projectile.hostile = false;
            Projectile.friendly = true;
            Projectile.ignoreWater = false;
            Projectile.tileCollide = false;
            Projectile.DamageType = DamageClass.Melee;
            Projectile.penetrate = -1;
            Projectile.timeLeft = 360;
            Projectile.extraUpdates = 1;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.Redemption().IsAxe = true;
        }
        public void DoTrailCreation(TrailManager tManager)
        {
            tManager.CreateTrail(Projectile, new GradientTrail(new Color(117, 249, 253), new Color(180, 251, 253)), new RoundCap(), new DefaultTrailPosition(), 100f, 100f, new ImageShader(Request<Texture2D>("Redemption/Textures/Trails/Trail_1").Value, 0.1f, 1f, 1f));
        }

        private Player Owner => Main.player[Projectile.owner];
        private Vector2 startVector;
        private Vector2 positionVector;
        public float[] oldrot = new float[8];
        public Vector2[] oldPos = new Vector2[8];
        public ref float Length => ref Projectile.ai[0];
        public ref float Rot => ref Projectile.ai[1];
        public float spinTimer;
        public float stopTimer;
        public float rollingTimer = 60f;
        public float OpacityTimer;

        public float acc;
        public float progress;
        public bool charged = false;
        public bool rotRight;
        public int maxTime;

        public override void SendExtraAI(BinaryWriter writer)
        {
            base.SendExtraAI(writer);
            writer.Write(rotRight);
            writer.Write(charged);
        }

        public override void ReceiveExtraAI(BinaryReader reader)
        {
            base.ReceiveExtraAI(reader);
            rotRight = reader.ReadBoolean();
            charged = reader.ReadBoolean();
        }

        public override void AI()
        {
            if (Owner.noItems || Owner.CCed || Owner.dead || !Owner.active)
            {
                Projectile.Kill();
                return;
            }
            if (!charged && !Owner.channel)
            {
                Projectile.Kill();
                return;
            }

            Owner.heldProj = Projectile.whoAmI;
            Owner.itemTime = 2;
            Owner.itemAnimation = 2;
            maxTime = SetUseTime(Owner.HeldItem.useTime);

            if (Projectile.owner == Main.myPlayer)
            {
                Owner.ChangeDir(Main.MouseWorld.X < Owner.Center.X ? -1 : 1);
                if (Main.MouseWorld.X < Owner.Center.X && !rotRight)
                {
                    rotRight = true;
                    Projectile.netUpdate = true;
                }

                Owner.SyncControls();
            }

            progress = spinTimer / (maxTime * 6 * Projectile.MaxUpdates);

            Projectile.spriteDirection = Owner.direction;
            Projectile.timeLeft = 360;

            Owner.SetCompositeArmFront(true, Player.CompositeArmStretchAmount.Full, (Owner.Center - Projectile.Center).ToRotation() + MathHelper.PiOver2);

            if (spinTimer++ == 0)
            {
                Projectile.scale *= Projectile.ai[2];
                Length = 50 * Projectile.scale;
                startVector = RedeHelper.PolarVector(1, MathHelper.PiOver2 * Projectile.spriteDirection);
            }

            acc += MathHelper.Clamp(spinTimer * 0.1f, 0, 10);
            Rot = MathHelper.ToRadians(acc) * Projectile.spriteDirection;
            positionVector = startVector.RotatedBy(Rot) * Length;
            Projectile.rotation = positionVector.ToRotation() + MathHelper.PiOver2;
            Projectile.Center = Owner.MountedCenter + positionVector;

            if (progress > 1f && !charged)
            {
                DustHelper.DrawCircle(Owner.Center, DustID.Electric, 2, 2, 2, 1, 2, nogravity: true);
                SoundEngine.PlaySound(SoundID.Item88, Projectile.position);
                charged = true;

                Projectile.netUpdate = true;
            }
            if (charged && !Owner.channel && rollingTimer > 0)
            {
                OpacityTimer++;
                if (rollingTimer == 60)
                    SoundEngine.PlaySound(CustomSounds.ElectricSlash2, Owner.position);

                if (rollingTimer % 4 == 0 && Projectile.owner == Main.myPlayer)
                {
                    Projectile.NewProjectile(Projectile.GetSource_FromAI(), Owner.Center, Vector2.Zero, ProjectileType<UkonSpark_Proj_Axe>(), Projectile.damage / 3, 0, Main.myPlayer);
                }

                Owner.Redemption().contactImmune = true;
                Owner.fullRotation -= rotRight ? 0.25f : -0.25f;
                Owner.fullRotationOrigin = new Vector2(10, 20);

                rollingTimer--;
                Owner.AddBuff(BuffType<HammerBuff2>(), 10);

                if (Projectile.owner == Main.myPlayer)
                    Owner.Move(Main.MouseWorld, 50, 10);
                
                Chop();

                Owner.SyncControls();

                Vector2 position = Owner.Center + (Vector2.Normalize(Owner.velocity) * 30f);
                Dust dust = Main.dust[Dust.NewDust(Owner.position, Owner.width, Owner.height, DustID.Electric)];
                dust.position = position;
                dust.velocity = (Owner.velocity.RotatedBy(1.57) * 0.2f) + (Owner.velocity / 8f);
                dust.position += Owner.velocity.RotatedBy(1.57) * 0.5f;
                dust.fadeIn = 0.5f;
                dust.noGravity = true;
                dust = Main.dust[Dust.NewDust(Owner.position, Owner.width, Owner.height, DustID.Electric)];
                dust.position = position;
                dust.velocity = (Owner.velocity.RotatedBy(-1.57) * 0.2f) + (Owner.velocity / 8f);
                dust.position += Owner.velocity.RotatedBy(-1.57) * 0.5f;
                dust.fadeIn = 0.5f;
                dust.noGravity = true;
            }

            if (rollingTimer <= 1)
                Owner.velocity *= 0.1f;
            if (rollingTimer <= 0)
                Projectile.Kill();

            for (int k = Projectile.oldPos.Length - 1; k > 0; k--)
            {
                oldPos[k] = oldPos[k - 1];
                oldrot[k] = oldrot[k - 1];
            }
            oldrot[0] = Projectile.rotation;
            oldPos[0] = positionVector;
        }

        public bool chop;
        public void Chop()
        {
            if (Owner.controlDown && !chop)
            {
                rollingTimer += 60;
                chop = true;
            }

            if (chop)
            {
                Owner.velocity = new Vector2(0, 50);
                Tile tile = Main.tile[(int)Owner.Bottom.X / 16, (int)Owner.Bottom.Y / 16];
                if (tile.HasTile && Main.tileSolid[tile.TileType] || TileID.Sets.Platforms[tile.TileType] && Owner.velocity.Y > 70)
                {
                    if (Main.myPlayer == Projectile.owner)
                    {
                        for (int k = -1; k < 2; k++)
                        {
                            Projectile.NewProjectile(Projectile.GetSource_FromAI(), Owner.Center + new Vector2(k * 50, -540), Vector2.Zero, ProjectileType<UkonArrowStrike_Melee>(), Projectile.damage, Projectile.knockBack, Main.myPlayer, 0, 1);
                        }
                    }
                    if (!Main.dedServ)
                        SoundEngine.PlaySound(CustomSounds.EarthBoom with { Volume = 0.6f }, Projectile.position);
                    Main.NewLightning();
                    rollingTimer = 0;
                }
            }
        }
        public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox)
        {
            if (MiscHelper.CheckCircularCollision(Owner.Center, 40, targetHitbox) || projHitbox.Intersects(targetHitbox))
                return true;
            return false;
        }
        public override bool? CanHitNPC(NPC target)
        {
            if (progress > 0.1f)
                return null;
            return false;
        }
        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            Projectile.localNPCImmunity[target.whoAmI] = 30;
            target.immune[Projectile.owner] = 0;
            target.AddBuff(BuffType<ElectrifiedDebuff>(), 180);

            if (Main.myPlayer == Projectile.owner)
            {
                Projectile.NewProjectile(Projectile.GetSource_FromAI(), target.Center + new Vector2(Main.rand.NextFloat(-2, 2)) - new Vector2(0, 540), Vector2.Zero, ProjectileType<UkonArrowStrike_Melee>(), Projectile.damage, Projectile.knockBack, Main.myPlayer, 0, 1);
            }
        }
        public override void OnKill(int timeLeft)
        {
            Owner.fullRotation = 0f;
        }
        public override bool PreDraw(ref Color lightColor)
        {
            SpriteEffects spriteEffects = Projectile.spriteDirection == 1 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;
            Texture2D texture = TextureAssets.Projectile[Projectile.type].Value;
            Vector2 origin = new(texture.Width / 2f, texture.Height / 2f);
            Vector2 armCenter = Owner.RotatedRelativePoint(Owner.MountedCenter) + new Vector2(Owner.direction * -4, -4);
            Vector2 drawPos = armCenter + positionVector * 0.8f;

            for (int k = 0; k < Projectile.oldPos.Length; k++)
            {
                Vector2 drawPos2 = armCenter + oldPos[k] * 0.8f;
                Color color = Projectile.GetAlpha(lightColor with { A = 0 }) * ((Projectile.oldPos.Length - k) / (float)Projectile.oldPos.Length);
                if (spinTimer > 4)
                    Main.EntitySpriteDraw(texture, drawPos2 - Main.screenPosition, null, color * 0.5f, oldrot[k], origin, Projectile.scale, spriteEffects, 0);
            }

            Main.EntitySpriteDraw(texture, drawPos - Main.screenPosition + Vector2.UnitY * Projectile.gfxOffY, null, Projectile.GetAlpha(lightColor), Projectile.rotation, origin, Projectile.scale, spriteEffects, 0);
            return false;
        }
    }
}