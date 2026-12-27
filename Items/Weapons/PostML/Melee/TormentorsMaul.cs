using Microsoft.Xna.Framework.Graphics;
using ParticleLibrary.Utilities;
using Redemption.BaseExtension;
using Redemption.Buffs.Debuffs;
using Redemption.Globals;
using Redemption.Globals.Projectiles;
using Redemption.Particles;
using Redemption.Rarities;
using System;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.Items.Weapons.PostML.Melee
{
    public class TormentorsMaul : ModItem
    {
        public override void SetStaticDefaults()
        {
            Item.ResearchUnlockCount = 1;
        }
        public override void SetDefaults()
        {
            Item.damage = 900;
            Item.DamageType = DamageClass.Melee;
            Item.width = 92;
            Item.height = 84;
            Item.useTime = 60;
            Item.useAnimation = 60;
            Item.useStyle = ItemUseStyleID.Shoot;
            Item.knockBack = 6;
            Item.value = Item.sellPrice(0, 55, 0, 0);
            Item.UseSound = null;
            Item.autoReuse = true;
            Item.channel = true;
            Item.noMelee = true;
            Item.noUseGraphic = true;

            Item.shoot = ProjectileType<TormentorsMaul_Proj>();
            Item.shootSpeed = 10;
            Item.rare = RarityType<TurquoiseRarity>();
            Item.Redemption().TechnicallyHammer = true;
        }
        public int rebound;
        public override bool MeleePrefix() => true;
        public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            float adjustedItemScale2 = player.GetAdjustedItemScale(Item);
            Projectile.NewProjectile(source, position, velocity, ProjectileType<TormentorsMaul_Proj>(), damage, knockback, player.whoAmI, 0, rebound, adjustedItemScale2);
            return false;
        }
        public override bool CanUseItem(Player player)
        {
            return player.ownedProjectileCounts[Item.shoot] < 1;
        }
        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient<Materials.PostML.Shinkite>(16)
                .AddCondition(RedeConditions.ForgedByHollowfire)
                .Register();
        }
    }
    public class TormentorsMaul_Proj : ModProjectile
    {
        private Player Player => Main.player[Projectile.owner];
        public ref float Timer => ref Projectile.localAI[0];

        public Vector2 vector;

        public Vector2 startVector;

        public Vector2 originalVec;

        public Vector2 point1;

        public Vector2 point2;

        public Vector2 point3;

        public Vector2 catchAngle;

        private float maxTime;

        private float SwingSpeedAlt;

        private float Rot;

        private float Length;

        private float progress;

        private bool thrown;

        private bool bonk;

        private bool epicCatch;

        private float rebound;

        private float dirOffset;

        private int dirLock;
        public override string Texture => "Redemption/Items/Weapons/PostML/Melee/TormentorsMaul";
        public override void SetStaticDefaults()
        {
            ElementID.ProjFire[Type] = true;
        }
        public override void SetDefaults()
        {
            Projectile.DamageType = DamageClass.Melee;
            Projectile.width = 100;
            Projectile.height = 100;
            Projectile.friendly = false;
            Projectile.penetrate = -1;
            Projectile.tileCollide = false;
            Projectile.ignoreWater = true;
            Projectile.alpha = 255;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = -1;
            Projectile.extraUpdates = 2;
            Projectile.Redemption().IsHammer = true;
            Projectile.Redemption().TechnicallyMelee = true;
        }
        public override void OnSpawn(IEntitySource source)
        {
            Projectile.scale *= Projectile.ai[2];
            Projectile.width = (int)(100 * Projectile.scale);
            Projectile.height = (int)(100 * Projectile.scale);
            Length = 60 * Projectile.ai[2];
            rebound = Projectile.ai[1];
            maxTime = Player.HeldItem.useTime / Player.GetTotalAttackSpeed(DamageClass.Melee);
        }
        public override void AI()
        {
            Player.heldProj = Projectile.whoAmI;
            Player.itemTime = 2;
            Player.itemAnimation = 2;

            if (Player.noItems || Player.CCed || Player.dead || !Player.active)
                Projectile.Kill();

            Vector2 armCenter = Player.RotatedRelativePoint(Player.MountedCenter) + new Vector2(Player.direction * -4, -4);

            if (Timer > 2)
                Projectile.alpha = 0;

            if (!thrown && !bonk)
            {
                Player.SetCompositeArmFront(true, Player.CompositeArmStretchAmount.Quarter, (armCenter - Projectile.Center).ToRotation() + MathHelper.PiOver2);

                Projectile.spriteDirection = Player.direction;
                if (Projectile.spriteDirection == 1)
                {
                    dirOffset = 3 * MathHelper.PiOver4;
                    Projectile.rotation = (Projectile.Center - armCenter).ToRotation() + MathHelper.PiOver4;
                }
                else
                {
                    dirOffset = -MathHelper.PiOver4;
                    Projectile.rotation = (Projectile.Center - armCenter).ToRotation() + 3 * MathHelper.PiOver4;
                }
                Projectile.Center = armCenter + vector + startVector * 10 * dirLock; //position offset when player changes direction
                progress = Timer / (maxTime * 2 * Projectile.MaxUpdates);
                if (rebound == 0)
                {
                    if (Timer++ == 0)
                    {
                        dirLock = Player.direction;
                        startVector = RedeHelper.PolarVector(1, Projectile.velocity.ToRotation() - (dirOffset + 0.6f) * Projectile.spriteDirection);
                    }
                    if (progress < 0.35f)
                    {
                        Rot = -MathHelper.ToRadians(120 + 100f * MathF.Atan(5 * MathHelper.Pi * (progress - 0.5f))) * Projectile.spriteDirection;
                        vector = startVector.RotatedBy(Rot) * Length * Projectile.spriteDirection;
                    }
                    else if (progress < 0.45f)
                    {
                        Rot = MathHelper.ToRadians(120 + 100f * MathF.Atan(5 * MathHelper.Pi * (progress - 0.5f))) * Projectile.spriteDirection;
                        vector = startVector.RotatedBy(Rot) * Length * Projectile.spriteDirection;
                    }
                    else
                    {
                        Timer = 0;
                        thrown = true;
                        Projectile.friendly = true;
                        Projectile.extraUpdates = 0;
                    }
                }
                else
                {
                    if (Timer++ == 0)
                    {
                        startVector = RedeHelper.PolarVector(1, Projectile.velocity.ToRotation() - (dirOffset + 0.6f) * Projectile.spriteDirection);
                    }
                    if (progress < 0.2f)
                    {
                        Rot = MathHelper.ToRadians(120 + 100f * MathF.Atan(5 * MathHelper.Pi * (progress - 0.15f))) * Projectile.spriteDirection;
                        vector = startVector.RotatedBy(Rot) * Length * Projectile.spriteDirection;
                    }
                    else
                    {
                        Timer = 0;
                        thrown = true;
                        Projectile.friendly = true;
                        Projectile.extraUpdates = 0;
                    }
                }
                if (Projectile.spriteDirection == 1)
                {
                    Projectile.rotation = (Projectile.Center - armCenter).ToRotation() + MathHelper.PiOver4;
                }
                else
                {
                    Projectile.rotation = (Projectile.Center - armCenter).ToRotation() + 3 * MathHelper.PiOver4;
                }
            }
            if (thrown && !bonk)
            {
                DrawParticle();
                Projectile.rotation += 0.4f * Player.direction;
                if (Timer++ == 0)
                {
                    if (!Main.dedServ)
                        SoundEngine.PlaySound(CustomSounds.Swoosh1 with { Pitch = -.6f }, Player.position);

                    float speed = MathHelper.Lerp(0.6f, 0.4f, maxTime / 60f);

                    Projectile.velocity = Projectile.Center.DirectionTo(Main.MouseWorld).SafeNormalize(Vector2.Zero) * speed * 60;
                    originalVec = Projectile.velocity;
                }
                if (Timer > 50)
                {
                    Projectile.tileCollide = true;
                    Projectile.velocity.Y += 1;
                    Projectile.velocity.X *= 0.95f;
                }
                else if (Timer > 60)
                    Projectile.Kill();
            }
            if (thrown && bonk && !epicCatch)
            {
                float adjustedMaxTime = MathHelper.Lerp(maxTime, 60, .5f);
                progress = Timer / adjustedMaxTime;
                Projectile.velocity.Y += 0.4f;
                Projectile.rotation -= 0.4f * Player.direction;

                if (Timer++ == 0)
                {
                    Projectile.tileCollide = false;
                    point1 = Projectile.Center;
                    point2 = Vector2.Lerp(point1, Player.Center, 1.1f);
                    point3 = (point1 + point2) * 0.5f - Vector2.UnitY * 600f;
                }

                Projectile.Center = BezierCurve(point1, point3, point2, progress);

                Rectangle extendedHitbox = Projectile.Hitbox;
                extendedHitbox.Inflate(32, 32);
                if (Player.Hitbox.Intersects(extendedHitbox))
                {
                    epicCatch = true;
                    if (Timer == 1)
                    {
                        thrown = false;
                    }
                    Timer = 0;
                    dirLock = point3.X < point1.X ? 1 : -1;
                    if (Player.HeldItem.ModItem is TormentorsMaul weapon)
                        weapon.rebound++;
                }

                if (Timer > adjustedMaxTime)
                    Projectile.tileCollide = true;

                if (Timer > adjustedMaxTime * 1.5f)
                    Projectile.Kill();
            }
            if (epicCatch)
            {
                Projectile.friendly = false;
                Player.direction = dirLock;
                Player.SetCompositeArmFront(true, Player.CompositeArmStretchAmount.Quarter, (armCenter - Projectile.Center).ToRotation() + MathHelper.PiOver2);
                if (Timer++ == 0)
                {
                    catchAngle = armCenter.DirectionTo(Projectile.Center);
                    if (!Main.dedServ)
                        SoundEngine.PlaySound(CustomSounds.ShootChange with { Pitch = 0f }, Player.position);
                }
                Vector2 angle = catchAngle.RotatedBy(Timer * 0.4f * Player.direction);
                Projectile.Center = armCenter + angle * Length * 1;
                float angleOffset = Player.direction == 1 ? -MathHelper.PiOver4 * 3 : -MathHelper.PiOver4 * 1;
                Projectile.rotation = (armCenter - Projectile.Center).ToRotation() + angleOffset;
                if (Timer > (thrown ? 9 : 7))
                    Projectile.Kill();
            }
            else
            {
                if (Main.myPlayer == Player.whoAmI)
                {
                    if (!thrown)
                        Player.ChangeDir(Main.MouseWorld.X < Player.Center.X ? -1 : 1);
                    else
                        Player.ChangeDir(Projectile.Center.X < Player.Center.X ? -1 : 1);
                }
            }
        }
        public override bool ShouldUpdatePosition() => thrown && !epicCatch;
        public override void OnKill(int timeLeft)
        {
            if (!epicCatch && Player.HeldItem.ModItem is TormentorsMaul weapon)
                weapon.rebound = 0;
        }
        public static Vector2 BezierCurve(Vector2 p1, Vector2 p2, Vector2 p3, float progress)
        {
            Vector2 a = Vector2.Lerp(p1, p2, progress);
            Vector2 b = Vector2.Lerp(p2, p3, progress);
            Vector2 c = Vector2.Lerp(a, b, progress);
            return c;
        }
        public override bool? CanCutTiles() => true;
        public override bool OnTileCollide(Vector2 oldVelocity)
        {
            Collision.HitTiles(Projectile.position, Projectile.velocity, Projectile.width, Projectile.height);
            SoundEngine.PlaySound(SoundID.Dig, Projectile.position);
            return true;
        }
        public override bool TileCollideStyle(ref int width, ref int height, ref bool fallThrough, ref Vector2 hitboxCenterFrac)
        {
            width = height = 10;
            return true;
        }
        public override void ModifyHitNPC(NPC target, ref NPC.HitModifiers modifiers)
        {
            if (rebound != 0)
            {
                float increase = 2f * (1 + (rebound / 10f));
                increase = MathHelper.Min(increase, 4);
                modifiers.FinalDamage *= increase;
            }
        }
        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            bonk = true;
            Timer = 0;
            Vector2 angle = Projectile.velocity;
            if (target.knockBackResist > 0)
                target.AddBuff(BuffType<StunnedDebuff>(), (int)(target.knockBackResist * 120));
            if (!Main.dedServ)
                SoundEngine.PlaySound(CustomSounds.EarthBoom, target.position);
            if (Projectile.OwnedLocally)
                Projectile.NewProjectile(Main.player[Projectile.owner].GetSource_FromThis(), target.Center - angle * 0.2f, angle, ProjectileType<TormentorsMaul_Explosion>(), Projectile.damage, Projectile.knockBack, Projectile.owner);
        }
        public float drawTimer;
        public override bool PreDraw(ref Color lightColor)
        {
            SpriteEffects spriteEffects = Projectile.spriteDirection == 1 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;
            Texture2D texture = TextureAssets.Projectile[Projectile.type].Value;
            Rectangle rect = new(0, 0, texture.Width, texture.Height);
            Vector2 drawOrigin = new(texture.Width / 2, texture.Height / 2);
            Vector2 armCenter = Player.RotatedRelativePoint(Player.MountedCenter, true) + new Vector2(-Player.direction * 4, -4);
            Vector2 drawPos = Projectile.Center + RedeHelper.PolarVector(10, (Projectile.Center - armCenter).ToRotation());

            if (rebound != 0)
                RedeDraw.DrawTreasureBagEffect(Main.spriteBatch, texture, ref drawTimer, drawPos - Main.screenPosition, new Rectangle?(rect), Projectile.GetAlpha(Color.LightYellow), Projectile.rotation, drawOrigin, Projectile.scale * 1.5f, spriteEffects);
            Main.EntitySpriteDraw(texture, drawPos - Main.screenPosition, new Rectangle?(rect), Projectile.GetAlpha(lightColor), Projectile.rotation, drawOrigin, Projectile.scale * 1.5f, spriteEffects, 0);
            return false;
        }
        public void DrawParticle()
        {
            if (Timer % 3 == 0 && Timer > 4 && Timer < 50)
                RedeParticleManager.CreateSpeedParticle(Projectile.Center + Main.rand.NextVector2Square(-30, 30), -Projectile.velocity * 2, 1, Color.Salmon.WithAlpha(0));
        }
    }
    public class TormentorsMaul_Explosion : ModProjectile
    {
        public override void SetStaticDefaults()
        {
            Main.projFrames[Projectile.type] = 5;
            ElementID.ProjExplosive[Type] = true;
        }
        public override bool ShouldUpdatePosition() => false;
        public override void SetDefaults()
        {
            Projectile.width = 100;
            Projectile.height = 100;
            Projectile.friendly = true;
            Projectile.hostile = false;
            Projectile.tileCollide = false;
            Projectile.penetrate = -1;
            Projectile.timeLeft = 30;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = -1;
            Projectile.DamageType = DamageClass.Melee;
        }
        public Vector2 direction;
        public ref float Timer => ref Projectile.ai[0];
        public float progress;
        public Color color = Color.OrangeRed;
        public bool drawExplosion = true;
        public override void OnSpawn(IEntitySource source)
        {
            Player Player = Main.player[Projectile.owner];
            direction = Projectile.velocity.SafeNormalize(Vector2.Zero);
            Projectile.rotation = direction.ToRotation() - MathHelper.PiOver2;
            Player.RedemptionScreen().ScreenShakeIntensity += 2;
        }
        public override void AI()
        {
            progress = Timer / 30;

            if (drawExplosion)
            {
                if (Projectile.frameCounter++ > 3)
                {
                    Projectile.frameCounter = 0;
                    Projectile.frame++;
                    if (Projectile.frame > 4)
                        drawExplosion = false;
                }
            }

            if (Timer++ == 0)
            {
                for (int i = 0; i < 15; i++)
                    RedeParticleManager.CreateAdditiveGlowParticle(Projectile.Center, -direction.RotatedByRandom(2) * Main.rand.NextFloat(3, 8), new Vector2(2, 0.25f) * 0.5f, color, 30, 0.91f);
            }
        }
        public override bool PreDraw(ref Color lightColor)
        {
            Main.spriteBatch.End();
            Main.spriteBatch.BeginAdditive();

            SpriteEffects spriteEffects = Projectile.spriteDirection == 1 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;
            Texture2D texture = Request<Texture2D>("Redemption/Textures/Shockwave").Value;
            Rectangle rect = new(0, 0, texture.Width, texture.Height);
            Vector2 drawOrigin = new(texture.Width / 2, texture.Height / 2);
            Vector2 v = Projectile.Center;
            Vector2 scale = new(1, 0.3f);
            scale *= MathF.Pow(progress, 0.3f);
            float opacity = 1 - progress;
            Color color = Color.OrangeRed;

            for (int i = 0; i < 3; i++)
            {
                Main.EntitySpriteDraw(texture, v - Main.screenPosition + Vector2.UnitY * Projectile.gfxOffY, new Rectangle?(rect), Projectile.GetAlpha(color) * opacity, Projectile.rotation, drawOrigin, scale, spriteEffects, 0);
                Main.EntitySpriteDraw(texture, v - Main.screenPosition + Vector2.UnitY * Projectile.gfxOffY, new Rectangle?(rect), Projectile.GetAlpha(color) * opacity, Projectile.rotation, drawOrigin, scale * 0.6f, spriteEffects, 0);
            }

            Texture2D explosion = TextureAssets.Projectile[Projectile.type].Value;
            Rectangle rectangle = explosion.Frame(1, 5);
            Vector2 origin = rectangle.Size() / 2f;
            Vector2 v2 = Projectile.Center - RedeHelper.PolarVector(30, Projectile.rotation + 1.57f);
            color = Color.LightSalmon;
            if (drawExplosion)
            {
                for (int i = 0; i < 3; i++)
                {
                    Main.EntitySpriteDraw(explosion, v2 - Main.screenPosition + Vector2.UnitY * Projectile.gfxOffY, explosion.Frame(1, 5, 0, Projectile.frame), Projectile.GetAlpha(color) * opacity, Projectile.rotation, origin, .75f, spriteEffects, 0);
                }
            }
            Main.spriteBatch.End();
            Main.spriteBatch.BeginDefault();

            return false;
        }
    }
}
