using Microsoft.Xna.Framework.Graphics;
using Redemption.BaseExtension;
using Redemption.Buffs.NPCBuffs;
using Redemption.Dusts;
using Redemption.Globals;
using Redemption.Globals.Items;
using Redemption.Globals.Players;
using Redemption.Globals.Projectiles;
using Redemption.Projectiles;
using Redemption.Projectiles.Melee;
using Redemption.Rarities;
using ReLogic.Content;
using System;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace Redemption.Items.Weapons.PostML.Melee
{
    public class ClockworkDrillSpear : ModItem
    {
        public override LocalizedText Tooltip => base.Tooltip.WithFormatArgs(ElementID.FireS, ElementID.EarthS);
        public override void SetStaticDefaults()
        {
            ItemID.Sets.Spears[Type] = true;
            ElementID.ItemFire[Type] = true;
            ElementID.ItemEarth[Type] = true;
        }
        public override void SetDefaults()
        {
            // Common Properties
            Item.width = 110;
            Item.height = 110;
            Item.rare = RarityType<KingdomRarity>();
            Item.value = Item.sellPrice(0, 17, 50);

            // Use Properties
            Item.useStyle = ItemUseStyleID.Shoot;
            Item.useAnimation = 10;
            Item.useTime = 10;
            Item.UseSound = SoundID.Item23;
            Item.autoReuse = false;

            // Weapon Properties
            Item.damage = 800;
            Item.knockBack = 4;
            Item.noUseGraphic = true;
            Item.DamageType = DamageClass.Melee;
            Item.noMelee = true;
            Item.channel = true;

            // Projectile Properties
            Item.shootSpeed = 10f;
            Item.shoot = ProjectileType<ClockworkDrillSpearProj>();

            Item.Redemption().HideElementTooltip[ElementID.Fire] = true;
            Item.Redemption().HideElementTooltip[ElementID.Earth] = true;

            Item.GetGlobalItem<RedeExtraTooltip>().BuffEffect.Add(BuffType<BrokenArmorDebuff>());
        }
        public override bool MeleePrefix() => true;
    }

    public class ClockworkDrillSpearProj : TrueMeleeProjectile
    {
        public override bool ShouldUpdatePosition() => false;
        public override void SetSafeDefaults()
        {
            Projectile.width = 50;
            Projectile.height = 50;
            Projectile.friendly = true;
            Projectile.penetrate = -1;
            Projectile.alpha = 255;
            Projectile.usesIDStaticNPCImmunity = true;
            Projectile.idStaticNPCHitCooldown = 6;
        }
        private ref float Timer => ref Projectile.ai[0];
        private ref float Pressure => ref Projectile.ai[1];
        private float speedBonus;
        private Vector2 playerCenter;
        private Player Owner => Main.player[Projectile.owner];
        public override void AI()
        {
            if (speedBonus <= 0)
            {
                speedBonus = SetSpeedBonus(10, Owner.HeldItem.useTime);
            }
            if (Owner.noItems || Owner.CCed || Owner.dead || !Owner.active)
                Projectile.Kill();

            Owner.heldProj = Projectile.whoAmI;
            Owner.itemTime = 2;
            Owner.itemAnimation = 2;
            Owner.itemRotation = (float)Math.Atan2(Projectile.velocity.Y * Projectile.direction, Projectile.velocity.X * Projectile.direction);

            playerCenter = Owner.RotatedRelativePoint(Owner.MountedCenter);
            if (Projectile.OwnedLocally)
            {
                Projectile.velocity = playerCenter.DirectionTo(Main.MouseWorld);
                Owner.ChangeDir(Projectile.velocity.X >= 0 ? 1 : -1);
                Owner.SyncControls();
                Projectile.netUpdate = true;
            }
            Projectile.Center = playerCenter + Projectile.velocity * 100 * Owner.GetAdjustedItemScale(Owner.HeldItem);

            Vector2 rand = Projectile.Center + new Vector2(Main.rand.Next(-1, 2), Main.rand.Next(-1, 2));
            Projectile.Center = rand;

            float progress = MathHelper.Clamp(Pressure / (30 / speedBonus), 0, 1);
            Projectile.spriteDirection = Owner.direction;
            if (Projectile.spriteDirection == 1)
                Projectile.rotation = (Projectile.Center - playerCenter).ToRotation() + 3 * MathHelper.PiOver4;
            else
                Projectile.rotation = (Projectile.Center - playerCenter).ToRotation() + MathHelper.PiOver4;

            if (Collision.SolidCollision(Projectile.position, Projectile.width, Projectile.height))
            {
                if (Projectile.localAI[1]++ % 6 == 0)
                {
                    Pressure++;
                    Collision.HitTiles(Projectile.position, Projectile.velocity, Projectile.width, Projectile.height);
                    SoundEngine.PlaySound(SoundID.Dig with { Volume = 2f }, Projectile.position);
                    Vector2 directionTo = Projectile.DirectionTo(Owner.Center);
                    for (int i = 0; i < 5; i++)
                        Dust.NewDustPerfect(Projectile.Center - directionTo * 10, DustType<DustSpark>(), directionTo.RotatedBy(Main.rand.NextFloat(-0.6f, 0.6f) + 3.14f) * -Main.rand.NextFloat(0.5f, 5f), 0, new Color(255, 230, 60) * 0.8f, 1.6f);

                    Main.LocalPlayer.RedemptionScreen().ScreenShakeIntensity = MathHelper.Max(Main.LocalPlayer.RedemptionScreen().ScreenShakeIntensity, 1);

                    SoundEngine.PlaySound(CustomSounds.Quake.WithVolumeScale(.6f) with { SoundLimitBehavior = SoundLimitBehavior.IgnoreNew }, Projectile.position);
                    Projectile.NewProjectile(Projectile.GetSource_FromAI(), Projectile.Center, Vector2.Zero, ProjectileType<ClockworkDrillHead_ShockwaveSpawner>(), Projectile.damage / 3, Projectile.knockBack, Projectile.owner);
                }
                if (Projectile.localAI[1] % 20 == 0)
                {
                    SoundEngine.PlaySound(SoundID.Item23 with { Pitch = -.4f }, Projectile.position);
                }
            }

            if (Main.myPlayer == Projectile.owner)
            {
                Owner.ChangeDir(Projectile.direction);

                if (progress >= 1)
                {
                    if (Projectile.localAI[0]++ == 0)
                    {
                        RedeDraw.SpawnRing(Projectile.Center, Color.Orange, 0.3f, 0.8f, 1);
                        RedeDraw.SpawnRing(Projectile.Center, Color.Orange, 0.3f, 0.85f, 0.5f);
                        SoundEngine.PlaySound(SoundID.Item88, Projectile.position);
                    }

                    int d1 = Dust.NewDust(Projectile.position, Projectile.width, Projectile.height, DustID.Smoke, 0, 0);
                    Main.dust[d1].position -= Projectile.velocity * 7;
                    Main.dust[d1].velocity = Projectile.velocity * 3;
                    Main.dust[d1].noGravity = true;
                }
                if (!Owner.channel && progress < 1)
                    Projectile.Kill();
                if (!Owner.channel && progress >= 1)
                {
                    RedeDraw.SpawnExplosion(Projectile.Center, Color.Orange, scale: 1, noDust: true);
                    RedeDraw.SpawnExplosion(Projectile.Center, Color.Orange * .5f, scale: 2, noDust: true);
                    RedeDraw.SpawnExplosion(Projectile.Center, Color.Orange * .2f, scale: 3, noDust: true);
                    Projectile.NewProjectile(Projectile.GetSource_FromAI(), Projectile.Center, Projectile.velocity * 25, ProjectileType<ClockworkDrillHead>(), Projectile.damage * 2, Projectile.knockBack, Projectile.owner);
                    Projectile.Kill();
                }
            }
            if (Timer++ > 1)
                Projectile.alpha = 0;
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            Pressure++;
            SoundEngine.PlaySound(SoundID.Item23, Projectile.position);
            Owner.RedemptionScreen().ScreenShakeIntensity += 1;
            Vector2 directionTo = target.DirectionTo(Owner.Center);
            float X = MathHelper.Lerp(Projectile.Center.X, target.Center.X, 0.8f);
            float Y = MathHelper.Lerp(Projectile.Center.Y, target.Center.Y, 0.1f);
            Vector2 drawPos = new Vector2(X, Y);
            for (int i = 0; i < 5; i++)
                Dust.NewDustPerfect(drawPos, DustType<DustSpark>(), directionTo.RotatedBy(Main.rand.NextFloat(-0.6f, 0.6f) + 3.14f) * -Main.rand.NextFloat(0.5f, 5f), 0, new Color(255, 230, 60) * 0.8f, 1.6f);
        }

        private float drawTimer;
        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D texture = TextureAssets.Projectile[Projectile.type].Value;
            Texture2D glow = Request<Texture2D>(Texture + "_Glow").Value;
            Rectangle rect = new(0, 0, texture.Width, texture.Height);
            Vector2 drawOrigin = new(texture.Width / 2, texture.Height / 2);
            var effects = Projectile.spriteDirection == -1 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;
            Vector2 v = Projectile.Center - RedeHelper.PolarVector(50, (Projectile.Center - playerCenter).ToRotation());
            Main.EntitySpriteDraw(texture, v - Main.screenPosition, new Rectangle?(rect), Projectile.GetAlpha(lightColor), Projectile.rotation, drawOrigin, Projectile.scale, effects, 0);

            float progress = MathHelper.Clamp(Pressure / 30 / speedBonus, 0, 1);
            Main.spriteBatch.End();
            Main.spriteBatch.BeginAdditive();

            Main.EntitySpriteDraw(glow, v - Main.screenPosition, new Rectangle?(rect), Projectile.GetAlpha(Color.Orange) * progress, Projectile.rotation, drawOrigin, Projectile.scale, effects, 0);
            RedeDraw.DrawTreasureBagEffect(Main.spriteBatch, glow, ref drawTimer, v - Main.screenPosition, new Rectangle?(rect), Projectile.GetAlpha(Color.OrangeRed), Projectile.rotation, drawOrigin, Projectile.scale, effects, progress);

            Main.spriteBatch.End();
            Main.spriteBatch.BeginDefault(true);
            return false;
        }
    }
    public class ClockworkDrillHead : ModProjectile
    {
        public Vector2[] oldPos = new Vector2[24];

        public override string Texture => "Redemption/Projectiles/Ranged/DrillRevolver_Bullet";
        public override void SetStaticDefaults()
        {
            Main.projFrames[Projectile.type] = 4;
            ProjectileID.Sets.TrailCacheLength[Projectile.type] = 24;
            ProjectileID.Sets.TrailingMode[Projectile.type] = 0;
            ElementID.ProjFire[Type] = true;
        }
        public override void SetDefaults()
        {
            Projectile.width = 50;
            Projectile.height = 50;
            Projectile.friendly = true;
            Projectile.hostile = false;
            Projectile.DamageType = DamageClass.Ranged;
            Projectile.penetrate = 40;
            Projectile.timeLeft = 900;
            Projectile.tileCollide = false;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = 8;
            Projectile.extraUpdates = 1;
            Projectile.scale = 1f;
        }
        private Vector2 origVelocity;
        public override void OnSpawn(IEntitySource source)
        {
        }
        private int frame2;
        bool onSpawn;
        public override void AI()
        {
            Player player = Main.player[Projectile.owner];
            if (!onSpawn)
            {
                for (int i = 0; i < 20; i++)
                {
                    int d1 = Dust.NewDust(Projectile.position, Projectile.width, Projectile.height, DustID.Smoke, 0, 0);
                    Main.dust[d1].position = Projectile.position + new Vector2(-20 + 2 * i, -20 + 2 * i);
                    Main.dust[d1].velocity = -Projectile.velocity * Main.rand.NextFloat(0.3f, 0.8f);
                    Main.dust[d1].noGravity = true;
                }

                player.RedemptionScreen().ScreenShakeIntensity += 30;
                SoundEngine.PlaySound(CustomSounds.EarthBoom with { Pitch = -.1f }, Projectile.position);
                origVelocity = Projectile.velocity;
                onSpawn = true;
            }
            if (origVelocity == Vector2.Zero)
                Projectile.Kill();

            Projectile.scale = 2f;
            Projectile.localAI[0] = 0;
            if (++Projectile.frameCounter >= 5)
            {
                Projectile.frameCounter = 0;
                if (++Projectile.frame >= 4)
                    Projectile.frame = 0;
                if (++frame2 >= 3)
                    frame2 = 0;
            }
            Projectile.rotation = Projectile.velocity.ToRotation() + 1.57f;

            if (Collision.SolidCollision(Projectile.position, Projectile.width, Projectile.height))
            {
                if (Projectile.localAI[1] % 10 == 0)
                {
                    Collision.HitTiles(Projectile.position, Projectile.velocity, Projectile.width, Projectile.height);
                    SoundEngine.PlaySound(SoundID.Dig with { Volume = .2f }, Projectile.position);
                }
                Projectile.localAI[0] = 1;
            }
            for (int i = 0; i < Main.maxNPCs; i++)
            {
                NPC npc = Main.npc[i];
                if (!npc.active || npc.friendly || npc.dontTakeDamage)
                    continue;
                if (!Projectile.Hitbox.Intersects(npc.Hitbox))
                    continue;
                Projectile.localAI[0] = 2;
            }

            if (Projectile.localAI[0] == 1)
            {
                Projectile.velocity = origVelocity / 6;
                if (Projectile.localAI[1]++ % 10 == 0)
                {
                    for (int i = 0; i < 10; i++)
                    {
                        int d = Dust.NewDust(Projectile.Center + (Projectile.velocity * 10), 2, 2, DustType<DustSpark>(),
                            -Projectile.velocity.X * 2f, -Projectile.velocity.Y * 2f, 0, new Color(255, 230, 60) * 0.8f, Scale: 1);
                        Main.dust[d].noGravity = true;
                    }
                }
                if (Projectile.localAI[1] % 20 == 0)
                {
                    SoundEngine.PlaySound(SoundID.Item23 with { Volume = .4f, Pitch = .2f }, Projectile.position);
                }
            }
            else if (Projectile.localAI[0] == 2)
            {
                Projectile.velocity = origVelocity / 20;
                if (Projectile.localAI[1]++ % 10 == 0)
                {
                    for (int i = 0; i < 10; i++)
                    {
                        int d = Dust.NewDust(Projectile.Center + (Projectile.velocity * 10), 2, 2, DustType<DustSpark>(),
                            -Projectile.velocity.X * 2f, -Projectile.velocity.Y * 2f, 0, new Color(255, 230, 60) * 0.8f, Scale: 1);
                        Main.dust[d].noGravity = true;
                    }
                }
                if (Projectile.localAI[1] % 20 == 0)
                {
                    SoundEngine.PlaySound(SoundID.Item23 with { Volume = .4f, Pitch = .2f }, Projectile.position);
                }
            }
            else
                Projectile.velocity = origVelocity;

            for (int k = oldPos.Length - 1; k > 0; k--)
                oldPos[k] = oldPos[k - 1];
            oldPos[0] = Projectile.Center;
        }
        public override void ModifyHitNPC(NPC target, ref NPC.HitModifiers modifiers)
        {
            modifiers.Knockback *= 0;
            modifiers.FinalDamage *= Projectile.penetrate / 50f;

            if (Projectile.penetrate <= 2)
                Projectile.Kill();
        }
        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            target.AddBuff(BuffType<BrokenArmorDebuff>(), 40);
        }
        public override bool TileCollideStyle(ref int width, ref int height, ref bool fallThrough, ref Vector2 hitboxCenterFrac)
        {
            width = height = 10;
            return true;
        }
        public override void OnKill(int timeLeft)
        {
            for (int i = 0; i < 6; i++)
            {
                int d = Dust.NewDust(Projectile.position + Projectile.velocity, Projectile.width, Projectile.height, DustType<DustSpark>(),
                    -Projectile.velocity.X * 0.7f, -Projectile.velocity.Y * 0.7f, 0, new Color(255, 230, 60) * 0.8f);
                Main.dust[d].noGravity = true;
            }
        }
        public override bool PreDraw(ref Color lightColor)
        {
            return false;
        }

        public override void PostDraw(Color lightColor)
        {
            Asset<Texture2D> texture2 = TextureAssets.Projectile[ProjectileType<Hacksaw_Heat_Proj>()];
            Rectangle rect2 = texture2.Frame(1, 3, 0, frame2);
            Vector2 drawOrigin2 = rect2.Size() / 2;
            SpriteEffects effects = Projectile.spriteDirection == 1 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;
            Main.spriteBatch.End();
            Main.spriteBatch.BeginAdditive();

            for (int i = 0; i < oldPos.Length; i++)
            {
                Vector2 drawPos = oldPos[i] - Main.screenPosition;
                Color color = Color.White * ((oldPos.Length - i) / (float)oldPos.Length);
                Main.EntitySpriteDraw(texture2.Value, drawPos, new Rectangle?(rect2), Projectile.GetAlpha(color), Projectile.rotation - MathHelper.PiOver2, drawOrigin2, 0.3f * Projectile.scale, effects, 0);
            }

            Main.EntitySpriteDraw(texture2.Value, Projectile.Center - Main.screenPosition, new Rectangle?(rect2), Projectile.GetAlpha(Color.White), Projectile.rotation - MathHelper.PiOver2, drawOrigin2, 0.3f * Projectile.scale, effects, 0);
            Main.EntitySpriteDraw(texture2.Value, Projectile.Center - Main.screenPosition, new Rectangle?(rect2), Projectile.GetAlpha(Color.White) * 0.5f, Projectile.rotation - MathHelper.PiOver2, drawOrigin2, 0.3f * Projectile.scale, effects, 0);

            Main.spriteBatch.End();
            Main.spriteBatch.BeginDefault();
        }
    }
    public class ClockworkDrillHead_ShockwaveSpawner : ModRedeProjectile
    {
        public override string Texture => Redemption.EMPTY_TEXTURE;
        public override void SetDefaults()
        {
            Projectile.width = 16;
            Projectile.height = 16;
            Projectile.hostile = false;
            Projectile.timeLeft = 40;
        }
        public override void AI()
        {
            if (Projectile.localAI[0]++ % 2 == 0)
            {
                for (int i = -1; i <= 1; i += 2)
                {
                    Vector2 origin = Projectile.Center;
                    origin.X += Projectile.localAI[0] * 8 * i;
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

                    if (Main.netMode != NetmodeID.MultiplayerClient)
                    {
                        int proj = Projectile.NewProjectile(Projectile.GetSource_FromAI(), origin + new Vector2(0, 2), Vector2.Zero, ProjectileType<ClockworkDrillSpear_GroundShock>(), Projectile.damage / 2, 3, Projectile.owner);
                    }
                }
            }
        }
    }
    public class ClockworkDrillSpear_GroundShock : ModRedeProjectile
    {
        public override string Texture => Redemption.EMPTY_TEXTURE;
        public override void SetStaticDefaults()
        {
            ElementID.ProjEarth[Type] = true;
        }
        public override void SetDefaults()
        {
            Projectile.width = 16;
            Projectile.height = 16;
            Projectile.penetrate = -1;
            Projectile.friendly = true;
            Projectile.hostile = false;
            Projectile.tileCollide = false;
            Projectile.ignoreWater = true;
            Projectile.timeLeft = 6;
            Projectile.usesIDStaticNPCImmunity = true;
            Projectile.idStaticNPCHitCooldown = 10;
        }
        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            if (target.knockBackResist > 0)
                target.velocity.Y -= 7 * target.knockBackResist;
        }
        public override void OnSpawn(IEntitySource source)
        {
            Collision.HitTiles(Projectile.position, Vector2.Zero, Projectile.width, Projectile.height + 8);
            for (int i = 0; i < 2; i++)
            {
                int dust = Dust.NewDust(Projectile.Bottom, Projectile.width, 4, DustID.MartianSaucerSpark, Projectile.velocity.X * 0.5f,
                    Projectile.velocity.Y * 0.5f, Scale: Main.rand.NextFloat(.4f, 1f));
                Main.dust[dust].noGravity = true;
                Main.dust[dust].velocity.Y = -Main.rand.NextFloat(3, 6);
            }
        }
    }
}