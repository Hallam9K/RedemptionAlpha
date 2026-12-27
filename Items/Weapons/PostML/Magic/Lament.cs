using Microsoft.Xna.Framework.Graphics;
using ParticleLibrary.Utilities;
using Redemption.Base;
using Redemption.BaseExtension;
using Redemption.Buffs.Debuffs;
using Redemption.Buffs.NPCBuffs;
using Redemption.Globals;
using Redemption.Globals.Items;
using Redemption.Globals.Players;
using Redemption.Globals.Projectiles;
using Redemption.Helpers;
using Redemption.Items.Weapons.PostML.Ranged;
using Redemption.Particles;
using Redemption.Rarities;
using System;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.Items.Weapons.PostML.Magic
{
    public class Lament : ModItem
    {
        public override void SetStaticDefaults()
        {
            ItemID.Sets.ShimmerTransformToItem[Type] = ItemType<EchoOfDismay>();
            ElementID.ItemArcane[Type] = true;
            ElementID.ItemShadow[Type] = true;
        }
        public override void SetDefaults()
        {
            Item.damage = 540;
            Item.DamageType = DamageClass.Magic;
            Item.mana = 40;
            Item.width = 30;
            Item.height = 34;
            Item.useTime = 60;
            Item.useAnimation = 60;
            Item.useStyle = ItemUseStyleID.Shoot;
            Item.noMelee = true;
            Item.noUseGraphic = true;
            Item.knockBack = 5;
            Item.value = Item.sellPrice(0, 20, 0, 0);
            Item.channel = true;
            Item.rare = RarityType<SoullessRarity>();
            Item.UseSound = SoundID.Item20;
            Item.autoReuse = true;
            Item.shoot = ProjectileType<Lament_HoldOut>();
            Item.shootSpeed = 3f;
            Item.GetGlobalItem<RedeExtraTooltip>().BuffEffect.Add(BuffType<SmashedDebuff>());
        }
        public override void HoldItem(Player player)
        {
            giantMask = false;
            if (player.ownedProjectileCounts[ProjectileType<Lament_Conditions>()] < 1)
                Projectile.NewProjectile(player.GetSource_FromThis(), player.Center, Vector2.Zero, ProjectileType<Lament_Conditions>(), Item.damage, Item.knockBack, player.whoAmI);
        }
        public override bool AltFunctionUse(Player player) => true;
        public override bool CanUseItem(Player player)
        {
            if (player.altFunctionUse == 2)
            {
                Item.noUseGraphic = false;
                return player.itemAnimation < player.itemAnimationMax;
            }
            else
            {
                Item.noUseGraphic = true;
                return player.ownedProjectileCounts[ProjectileType<Lament_GiantMask>()] < 4;
            }
        }
        public bool giantMask;
        public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            if (player.altFunctionUse == 2)
            {
                giantMask = true;
            }
            else
                Projectile.NewProjectile(source, position, velocity, type, damage / 2, knockback, player.whoAmI);
            return false;
        }
    }
    public class Lament_HoldOut : ModProjectile
    {
        public Player Owner => Main.player[Projectile.owner];
        private ref float Timer => ref Projectile.ai[0];
        public override string Texture => "Redemption/Items/Weapons/PostML/Magic/Lament";
        public override bool ShouldUpdatePosition() => false;
        public override void SetStaticDefaults()
        {
            ElementID.ProjShadow[Type] = true;
            ElementID.ProjArcane[Type] = true;
        }
        public override void SetDefaults()
        {
            Projectile.width = 30;
            Projectile.height = 34;
            Projectile.friendly = false;
            Projectile.hostile = false;
            Projectile.DamageType = DamageClass.Magic;
            Projectile.Redemption().TechnicallyMelee = true;
            Projectile.tileCollide = false;
            Projectile.ignoreWater = true;
            Projectile.penetrate = -1;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = 10;
        }
        private int maxTime;
        public override void AI()
        {
            if (maxTime <= 0)
            {
                maxTime = Owner.TotalUseTime;
            }
            if (Owner.noItems || Owner.CCed || Owner.dead || !Owner.active || !Owner.channel || Owner.ownedProjectileCounts[ProjectileType<Lament_GiantMask>()] >= 4)
                Projectile.Kill();

            Vector2 playerCenter = Owner.RotatedRelativePoint(Owner.MountedCenter);

            Owner.heldProj = Projectile.whoAmI;
            Owner.itemTime = 2;
            Owner.itemAnimation = 2;
            Owner.ChangeDir(Projectile.direction);
            Owner.itemRotation = (Projectile.velocity * Projectile.direction).ToRotation();

            if (Projectile.OwnedLocally)
            {
                Projectile.velocity = playerCenter.DirectionTo(Main.MouseWorld);
            }
            Projectile.Center = playerCenter;
            Projectile.spriteDirection = Projectile.direction;

            if (Timer++ % (maxTime / 3) == 0)
            {
                int mana = Owner.inventory[Owner.selectedItem].mana;
                if (!BasePlayer.ReduceMana(Owner, mana))
                    Owner.channel = false;

                Projectile.friendly = true;
                for (int k = 1; k < 201; k++)
                {
                    Vector2 vector;
                    float angle = MathF.Tau / 200 * k;
                    vector.X = (float)(Math.Sin(angle) * 300);
                    vector.Y = (float)(Math.Cos(angle) * 300);
                    RedeParticleManager.CreateAdditiveGlowParticle(Projectile.Center + vector, vector.RotatedBy(1.57f) / 300f, new Vector2(1f, 0.5f), new Color(255, 255, 255) * 0.5f, 18, 0.1f);
                    RedeParticleManager.CreateShadowParticle(Projectile.Center + vector, vector.RotatedBy(1.57f) / 300f, new Vector2(0.1f, 0.05f), 18, 0.1f);
                }
            }
            else
                Projectile.friendly = false;
        }
        public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox)
        {
            if (MiscHelper.CheckCircularCollision(Projectile.Center, 300, targetHitbox))
                return true;
            return false;
        }
        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            if (Projectile.OwnedLocally)
                Projectile.NewProjectile(Projectile.GetSource_FromAI(), target.Center, Vector2.Zero, ProjectileType<Lament_MaskShard>(), Projectile.damage, Projectile.knockBack, Projectile.owner, Projectile.whoAmI, 0, Owner.ownedProjectileCounts[ProjectileType<Lament_MaskShard>()]);

            Vector2 drawPos = Vector2.Lerp(target.Center, Projectile.Center, 0.05f);
            Vector2 vel = Vector2.One.RotateRandom(6.28f);
            RedeParticleManager.CreateSlashParticle(drawPos, vel * 20, 0.5f, Color.Black, 8, 255);
            RedeParticleManager.CreateSlashParticle(drawPos, vel.RotatedBy(1.57f) * 20, 0.5f, Color.Black, 8, 255);
            RedeParticleManager.CreateSlashParticle(drawPos, vel * 20, 1, Color.White, 8);
            RedeParticleManager.CreateSlashParticle(drawPos, vel.RotatedBy(1.57f) * 20, 1, Color.White, 8);

            for (int i = 0; i < 8; i++)
            {
                vel = Vector2.One.RotateRandom(6.28f) * Main.rand.NextFloat(3, 8);
                Dust d = Dust.NewDustPerfect(drawPos, DustID.AncientLight, vel);
                d.noGravity = true;
            }
        }
        public override bool PreDraw(ref Color lightColor)
        {
            SpriteEffects spriteEffects = Projectile.spriteDirection == 1 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;
            Texture2D texture = TextureAssets.Projectile[Projectile.type].Value;
            int height = texture.Height / 2;
            Vector2 origin = new(texture.Width / 2f, height / 2f);
            Main.EntitySpriteDraw(texture, Projectile.Center + new Vector2(20 * Owner.direction, -10) - Main.screenPosition, null, Projectile.GetAlpha(lightColor), Projectile.rotation, origin, Projectile.scale, spriteEffects, 0);
            return false;
        }
    }
    public class Lament_Conditions : ModProjectile
    {
        public override string Texture => "Redemption/Textures/SoftGlow";
        public override void SetDefaults()
        {
            Projectile.DamageType = DamageClass.Magic;
            Projectile.width = 2;
            Projectile.height = 2;
            Projectile.alpha = 255;
            Projectile.tileCollide = false;
            Projectile.ignoreWater = true;
            Projectile.penetrate = -1;
        }
        public ref float Timer => ref Projectile.localAI[0];
        public override void AI()
        {
            Player player = Main.player[Projectile.owner];
            if (player.HeldItem.type != ItemType<Lament>())
                Projectile.Kill();

            Projectile.Center = player.MountedCenter;
            Projectile.timeLeft = 2;

            if (player.ownedProjectileCounts[ProjectileType<Lament_MaskShard>()] >= 10)
            {
                if (Projectile.OwnedLocally)
                {
                    if (Timer++ == 0)
                        CheckUnite();
                    if (Timer == 37)
                        Projectile.NewProjectile(Projectile.GetSource_FromAI(), player.Top + new Vector2(0, -150), Vector2.Zero, ProjectileType<Lament_GiantMask>(), Projectile.damage * 3, Projectile.knockBack, Projectile.owner, Projectile.whoAmI);
                }
            }
            else
                Timer = 0;

            Projectile.ai[0] = 0;
            if (player.HeldItem.ModItem is Lament item && item.giantMask)
                Projectile.ai[0] = 1;
        }
        public void CheckUnite()
        {
            foreach (Projectile proj in Main.ActiveProjectiles)
            {
                int counter = 0;
                if (proj.ModProjectile is Lament_MaskShard shard && !shard.uniteCheck)
                {
                    shard.uniteCheck = true;
                    counter++;

                    if (counter >= 10)
                        break;
                }
            }
        }
        public override void PostDraw(Color lightColor)
        {
            SpriteEffects effects = Projectile.spriteDirection == 1 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;
            Player player = Main.player[Projectile.owner];
            Texture2D flash = TextureAssets.Projectile[Projectile.type].Value;
            Vector2 origin = new(flash.Width / 2, flash.Height / 2);

            if (Timer < 10)
                Projectile.scale = 0;
            else if (Timer < 35)
                Projectile.scale = (Timer - 10) / 20;
            else if (Timer < 40)
                Projectile.scale *= 0.8f;
            else
                Projectile.scale = 0;

            Main.spriteBatch.End();
            Main.spriteBatch.BeginAdditive();
            Main.EntitySpriteDraw(flash, player.Top + new Vector2(0, -150) - Main.screenPosition, null, Color.AntiqueWhite, 0, origin, Projectile.scale, effects, 0);
            Main.spriteBatch.End();
            Main.spriteBatch.BeginDefault();
        }
    }
    public class Lament_MaskShard : ModProjectile
    {
        public override void SetStaticDefaults()
        {
            ProjectileID.Sets.TrailCacheLength[Projectile.type] = 6;
            ProjectileID.Sets.TrailingMode[Projectile.type] = 0;
        }

        public override void SetDefaults()
        {
            Projectile.width = 30;
            Projectile.height = 34;
            Projectile.scale = 0.1f;
            Projectile.friendly = false;
            Projectile.hostile = false;
            Projectile.DamageType = DamageClass.Magic;
            Projectile.tileCollide = false;
            Projectile.penetrate = 1;
            Projectile.ignoreWater = true;
        }

        public ref float Timer => ref Projectile.localAI[0];
        public bool uniteCheck = false;
        public override void AI()
        {
            Timer++;
            Projectile.timeLeft = 2;
            Player player = Main.player[Projectile.owner];
            Projectile host = Main.projectile[(int)Projectile.ai[0]];

            if (Timer2 is 0 && (player.noItems || player.CCed || player.dead || !player.active || !player.channel))
                Projectile.Kill();

            Projectile.scale = MathHelper.Clamp(Projectile.scale + 0.05f, 0, 1);
            Projectile.rotation += MathHelper.PiOver4 / 10;
            Orbiting(host, player);

            if (uniteCheck)
                Unite(player);
        }

        public Vector2 targetPos;
        public Vector2 launchDir;
        public ref float Timer2 => ref Projectile.localAI[1];
        public ref float RadialOffset => ref Projectile.ai[1];
        private void Orbiting(Projectile host, Player player)
        {
            Vector2 distanceVec = player.Center + new Vector2(60 * player.direction, -20) - Projectile.Center;
            if (!uniteCheck)
            {
                if (distanceVec.Length() > 20f)
                {
                    targetPos = player.Center + new Vector2(60 * player.direction, -20) + Main.rand.NextVector2Square(-15, 15);
                    Projectile.Move(targetPos, 16, 15);
                }
            }
        }
        private void Unite(Player player)
        {
            Projectile.alpha += 5;
            if (Timer2++ == 0)
            {
                SoundEngine.PlaySound(SoundID.Zombie83 with { Pitch = -.3f }, Projectile.position);
                launchDir = Projectile.velocity;
            }
            if (Timer2 < 10)
                Projectile.velocity = RedeHelper.PolarVector(12, launchDir.ToRotation());
            else
            {
                Projectile.Move(player.Top + new Vector2(0, -150), 50, 10);
            }
            if (Timer2 >= 40)
                Projectile.Kill();
        }
        public override void OnKill(int timeLeft)
        {
            for (int i = 0; i < 8; i++)
            {
                int d = Dust.NewDust(Projectile.position, Projectile.width, Projectile.height, DustID.AncientLight, Projectile.velocity.X * 0.5f, Projectile.velocity.Y * 0.5f);
                Main.dust[d].noGravity = true;
                Main.dust[d].velocity *= 3f;
            }
        }
        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D texture = TextureAssets.Projectile[Projectile.type].Value;
            Vector2 drawOrigin = new(texture.Width / 2, texture.Height / 2);
            SpriteEffects effects = Projectile.spriteDirection == 1 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;
            Color colorShift = BaseUtility.MultiLerpColor(Main.LocalPlayer.miscCounter % 100 / 100f, lightColor, Color.GhostWhite, lightColor);
            for (int k = 0; k < Projectile.oldPos.Length; k++)
            {
                Vector2 drawPos = Projectile.oldPos[k] - Main.screenPosition + drawOrigin + new Vector2(0f, Projectile.gfxOffY);
                Color color = colorShift * ((Projectile.oldPos.Length - k) / (float)Projectile.oldPos.Length);
                Main.EntitySpriteDraw(texture, drawPos, null, Projectile.GetAlpha(color) * .2f, Projectile.rotation, drawOrigin, Projectile.scale * 0.5f, effects, 0);
            }
            Main.EntitySpriteDraw(texture, Projectile.Center - Main.screenPosition, null, Projectile.GetAlpha(colorShift), Projectile.rotation, drawOrigin, Projectile.scale, effects, 0);
            return false;
        }
    }
    public class Lament_GiantMask : ModProjectile
    {
        public override string Texture => "Redemption/NPCs/Bosses/Warden/GiantMask";
        public override void SetStaticDefaults()
        {
            // DisplayName.SetDefault("Giant Mask");
            Main.projFrames[Projectile.type] = 4;
            ProjectileID.Sets.TrailCacheLength[Projectile.type] = 5;
            ProjectileID.Sets.TrailingMode[Projectile.type] = 0;
            ElementID.ProjArcane[Type] = true;
            ElementID.ProjShadow[Type] = true;
        }
        public override void SetDefaults()
        {
            Projectile.width = 138;
            Projectile.height = 176;
            Projectile.friendly = true;
            Projectile.hostile = false;
            Projectile.DamageType = DamageClass.Magic;
            Projectile.tileCollide = false;
            Projectile.penetrate = -1;
            Projectile.ignoreWater = true;
            Projectile.timeLeft = 3600;
            Projectile.usesLocalNPCImmunity = true;
        }
        public bool launchCheck;
        public override void AI()
        {
            if(Timer == 0)
            {
                for (int i = 0; i < Main.maxProjectiles; i++)
                {
                    Projectile proj = Main.projectile[i];
                    if (proj.active && proj.type == ProjectileType<Lament_GiantMask>() && proj.ai[2] != 1)
                    {
                        MaskNum++;
                    }
                }

                for (int k = 0; k < 200; k++)
                {
                    Vector2 vector;
                    double angle = Main.rand.NextDouble() * MathHelper.Pi * 2f;
                    vector.X = (float)(Math.Sin(angle) * 50);
                    vector.Y = (float)(Math.Cos(angle) * 50);
                    Dust dust2 = Main.dust[Dust.NewDust(Projectile.Center + vector, 2, 2, DustID.WhiteTorch)];
                    dust2.noGravity = true;
                    dust2.velocity = -Projectile.DirectionTo(dust2.position) * 4f;
                }
            }
            Player player = Main.player[Projectile.owner];
            if (player.noItems || player.CCed || player.dead || !player.active)
                Projectile.Kill();

            Projectile.CritChance = (int)player.GetTotalCritChance(DamageClass.Magic);
            player.heldProj = Projectile.whoAmI;

            Timer++;

            if (player.HeldItem.ModItem is Lament item && item.giantMask)
                launchCheck = true;

            Orbiting(player);

            if (++Projectile.frameCounter >= 10)
            {
                Projectile.frameCounter = 0;
                if (++Projectile.frame >= 2)
                    Projectile.frame = 0;
            }
            if (fakeTimer is 0)
                Projectile.alpha = (int)MathHelper.Clamp(Projectile.alpha, 0, 200);
        }
        public Vector2 targetPos;
        public Vector2 launchDir;
        public ref float Timer => ref Projectile.localAI[0];
        public ref float Timer2 => ref Projectile.localAI[1];
        public ref float RadialOffset => ref Projectile.ai[0];
        public ref float MaskNum => ref Projectile.ai[1];
        private void Orbiting(Player player)
        {
            RadialOffset = MaskNum * 90;
            if (!launchCheck)
            {
                Projectile.alpha += 4;
                if ((player.Center - Projectile.Center).Length() > 500f)
                {
                    Projectile.velocity = Utils.SafeNormalize(player.Center - Projectile.Center, Vector2.UnitX) * 20f;
                }
                else
                {
                    targetPos = player.Center + Vector2.One.RotatedBy(MathHelper.ToRadians((200 * Main.GlobalTimeWrappedHourly) + RadialOffset)) * 120f;
                    Projectile.Move(targetPos, 20, 0);
                }
            }
            else
                Launch();
        }

        NPC target;
        private void Launch()
        {
            Projectile.timeLeft = 2;
            Projectile.ai[2] = 1;

            Projectile.rotation = Projectile.velocity.X / 100;
            Projectile.alpha -= 4;
            if (Timer2++ == 0)
            {
                SoundEngine.PlaySound(SoundID.Zombie83 with { Pitch = -.3f }, Projectile.position);
                launchDir = Projectile.velocity;
            }
            if (Timer2 < 20)
                Projectile.velocity = RedeHelper.PolarVector(12, launchDir.ToRotation());
            if (Timer2 > 20)
            {
                if (Timer >= 0 && RedeHelper.ClosestNPC(ref target, 1000, Projectile.Center, true))
                    Projectile.Move(target.Center, 70, 30);
                Projectile.velocity *= 0.96f;
            }
            if (Timer2 > 600)
                FakeKill();
        }
        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            if (Timer2 > 20)
            {
                SoundEngine.PlaySound(SoundID.DD2_MonkStaffGroundImpact, Projectile.position);
                SoundEngine.PlaySound(SoundID.NPCHit48, Projectile.position);
                Main.LocalPlayer.GetModPlayer<ScreenPlayer>().ScreenShakeOrigin = Projectile.Center;
                Main.LocalPlayer.GetModPlayer<ScreenPlayer>().ScreenShakeIntensity += 8;

                Vector2 pos = Vector2.Lerp(Projectile.Center, target.Center, .75f);
                for (int i = 0; i < 14; i++)
                {
                    if (i % 2 == 0)
                        RedeParticleManager.CreateImpactParticle(pos, Main.rand.NextVector2Circular(25, 25), 1f, Color.White * 0.25f);

                    float angle = Main.rand.NextFloat(MathHelper.TwoPi);
                    RedeParticleManager.CreateAdditiveGlowParticle(pos + new Vector2(Main.rand.NextFloat(40)).RotatedBy(angle), new Vector2(Main.rand.NextFloat(20)).RotatedBy(angle), new Vector2(1, 0.1f), Color.White, 60);
                }

                Timer = -15;
                Projectile.localNPCImmunity[target.whoAmI] = 10;
                target.immune[Projectile.owner] = 0;
                Projectile.velocity = Projectile.DirectionFrom(target.Center) * 30;
                target.AddBuff(BuffType<SmashedDebuff>(), 300);
            }
            else
                Projectile.localNPCImmunity[target.whoAmI] = 30;
        }
        private int fakeTimer;
        private void FakeKill()
        {
            if (fakeTimer++ == 0)
            {
                for (int i = 0; i < 8; i++)
                {
                    int d = Dust.NewDust(Projectile.position, Projectile.width, Projectile.height, DustID.AncientLight, Projectile.velocity.X * 0.5f, Projectile.velocity.Y * 0.5f);
                    Main.dust[d].noGravity = true;
                    Main.dust[d].velocity *= 3f;
                }
            }
            Projectile.alpha += 10;
            Projectile.friendly = false;
            Projectile.hostile = false;
            Projectile.velocity *= .8f;
            Projectile.timeLeft = 2;
            Projectile.scale *= 0.9f;
            Projectile.tileCollide = false;
            if (Projectile.alpha >= 255)
                Projectile.Kill();
        }

        public override Color? GetAlpha(Color lightColor)
        {
            return BaseUtility.MultiLerpColor(Main.LocalPlayer.miscCounter % 100 / 100f, lightColor, Color.GhostWhite, lightColor) * Projectile.Opacity;
        }
        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D texture = TextureAssets.Projectile[Projectile.type].Value;
            int height = texture.Height / 4;
            int y = height * Projectile.frame;
            Vector2 position = Projectile.Center - Main.screenPosition;
            Rectangle rect = new(0, y, texture.Width, height);
            Vector2 origin = new(texture.Width / 2f, height / 2f);

            Main.spriteBatch.End();
            Main.spriteBatch.BeginAdditive();
            for (int k = 0; k < Projectile.oldPos.Length; k++)
            {
                Vector2 drawPos = Projectile.oldPos[k];
                Color color = Projectile.GetAlpha(Color.White) * ((Projectile.oldPos.Length - k) / (float)Projectile.oldPos.Length);
                Main.spriteBatch.Draw(texture, drawPos + Projectile.Size / 2f - Main.screenPosition, new Rectangle?(rect), Projectile.GetAlpha(color), Projectile.rotation, origin, Projectile.scale, SpriteEffects.None, 0f);
            }
            Main.spriteBatch.End();
            Main.spriteBatch.BeginDefault();

            Main.spriteBatch.Draw(texture, position, new Rectangle?(rect), Projectile.GetAlpha(lightColor), Projectile.rotation, origin, Projectile.scale, SpriteEffects.None, 0);
            return false;
        }
    }
}