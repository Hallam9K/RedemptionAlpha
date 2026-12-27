using Microsoft.Xna.Framework.Graphics;
using Redemption.BaseExtension;
using Redemption.Dusts;
using Redemption.Globals;
using Redemption.Globals.Players;
using Redemption.Globals.Projectiles;
using Redemption.Items.Materials.PostML;
using Redemption.Rarities;
using Redemption.Tiles.Furniture.Kingdom;
using ReLogic.Content;
using System;
using System.Collections.Generic;
using System.IO;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.Items.Weapons.PostML.Melee
{
    public class ClockworkWhirligig : ModItem
    {
        private int swing;

        public override void SetStaticDefaults()
        {
            ItemID.Sets.SkipsInitialUseSound[Item.type] = true;
        }
        public override void SetDefaults()
        {
            // Common Properties
            Item.width = 50;
            Item.height = 62;
            Item.rare = RarityType<KingdomRarity>();
            Item.value = Item.sellPrice(0, 30);

            // Use Properties
            Item.useStyle = ItemUseStyleID.Shoot;
            Item.useAnimation = 40;
            Item.useTime = 40;
            Item.UseSound = SoundID.Item1;
            Item.autoReuse = true;

            // Weapon Properties
            Item.damage = 1000;
            Item.knockBack = 11f;
            Item.noUseGraphic = true;
            Item.DamageType = DamageClass.Melee;
            Item.noMelee = true;

            // Projectile Properties
            Item.shootSpeed = 20f;
            Item.shoot = ProjectileType<ClockworkWhirligig_Proj>();

            Item.Redemption().TechnicallySlash = true;
        }
        public override bool AltFunctionUse(Player player) => player.ownedProjectileCounts[ProjectileType<ClockworkWhirligig_Buzzsaw>()] <= 0;
        public override bool MeleePrefix() => true;
        public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            if (player.altFunctionUse == 2)
            {
                Projectile.NewProjectile(source, position, velocity, ProjectileType<ClockworkWhirligig_Proj>(), damage, knockback, player.whoAmI, 2);
            }
            else
            {
                if (swing++ % 2 == 0)
                    Projectile.NewProjectile(source, position, velocity, ProjectileType<ClockworkWhirligig_Proj>(), damage, knockback, player.whoAmI, -1);
                else
                    Projectile.NewProjectile(source, position, velocity, ProjectileType<ClockworkWhirligig_Proj>(), damage, knockback, player.whoAmI, 1);

            }
            return false;
        }
        public override bool CanUseItem(Player player)
        {
            return player.ownedProjectileCounts[Item.shoot] < 1;
        }
        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient<EvergoldBar>(7)
                .AddIngredient<AncientAlloy>(10)
                .AddTile<KeepAnvilTile>()
                .Register();
        }
    }
    public class ClockworkWhirligig_Proj : TrueMeleeProjectile
    {
        public ref float SwingType => ref Projectile.ai[0];
        public ref float Timer => ref Projectile.ai[1];
        public Player Owner => Main.player[Projectile.owner];
        private Vector2 positionVector;
        private float startRotation;
        private float progress;
        private float pauseTimer;
        private int baseUseTime;
        private float length;
        private bool noBlade;
        public override string Texture => "Redemption/Items/Weapons/PostML/Melee/ClockworkWhirligig_NoSaw";
        public override void SetStaticDefaults()
        {
            Main.projFrames[Projectile.type] = 2;
            ElementID.ProjEarth[Type] = true;
        }
        public override bool ShouldUpdatePosition() => false;
        public override void SetSafeDefaults()
        {
            Projectile.width = 106;
            Projectile.height = 106;
            Projectile.friendly = false;
            Projectile.penetrate = -1;
            Projectile.tileCollide = false;
            Projectile.ignoreWater = true;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = 15;
            Projectile.ownerHitCheck = true;
            Projectile.ownerHitCheckDistance = 300f;

            Projectile.hide = true;
            Projectile.MaxUpdates = 5;
        }
        public override void SendExtraAI(BinaryWriter writer)
        {
            Utils.WriteVector2(writer, positionVector);
            writer.Write(startRotation);
        }
        public override void ReceiveExtraAI(BinaryReader reader)
        {
            positionVector = Utils.ReadVector2(reader);
            startRotation = reader.ReadSingle();
        }
        public int maxTime;
        public override void AI()
        {
            if(maxTime<= 0)
            {
                if (Owner.ownedProjectileCounts[ProjectileType<ClockworkWhirligig_Buzzsaw>()] > 0)
                {
                    Projectile.damage /= 4;
                    noBlade = true;
                }
                Projectile.scale *= Owner.GetAdjustedItemScale(Owner.HeldItem);
                length = 40 * Projectile.scale;
                baseUseTime = noBlade ? Owner.TotalUseTime : Owner.TotalUseTime * 2;
                Projectile.spriteDirection = Owner.direction;
            }
            if (Owner.noItems || Owner.CCed || Owner.dead || !Owner.active)
                Projectile.Kill();

            Owner.heldProj = Projectile.whoAmI;
            Owner.itemTime = 2;
            Owner.itemAnimation = 2;

            if (noBlade)
                Projectile.frame = 1;

            maxTime = SetUseTime(baseUseTime);
            Vector2 armCenter = Owner.RotatedRelativePoint(Owner.MountedCenter);

            if (--pauseTimer <= 0)
            {
                switch (SwingType)
                {
                    case -1:
                        progress = Timer / (maxTime * Projectile.MaxUpdates);
                        if (Timer == 0)
                        {
                            if (!noBlade)
                                Projectile.NewProjectile(Projectile.GetSource_FromAI(), Projectile.Center, Vector2.Zero, ProjectileType<ClockworkWhirligig_Buzzsaw>(), Projectile.damage, Projectile.knockBack, Owner.whoAmI, Projectile.whoAmI, Owner.GetAdjustedItemScale(Owner.HeldItem));

                            startRotation = Owner.direction == 1 ? Projectile.velocity.ToRotation() : -Projectile.velocity.ToRotation() + MathHelper.Pi;
                        }
                        if (Timer == (int)(maxTime / 2 * Projectile.MaxUpdates))
                        {
                            float pitch = noBlade ? 0.3f : -0.3f;
                            if (!Main.dedServ)
                                SoundEngine.PlaySound(CustomSounds.Swing1 with { Pitch = pitch }, Owner.position);
                        }
                        if (progress < 1)
                        {
                            float swingProgress = EaseFunction.EaseQuinticInOut.Ease(progress);
                            float initialRotation = -0.4f;
                            float angle = (swingProgress * 0.8f + initialRotation) * MathHelper.TwoPi;

                            Vector2 v = new(MathF.Cos(angle), MathF.Sin(angle));
                            v = v.RotatedBy(startRotation);
                            v.X *= Owner.direction;
                            positionVector = v * length;
                        }
                        else
                            Projectile.Kill();
                        break;
                    case 1:
                        progress = Timer / (maxTime * Projectile.MaxUpdates);
                        if (Timer == 0)
                        {
                            if (!noBlade)
                                Projectile.NewProjectile(Projectile.GetSource_FromAI(), Projectile.Center, Vector2.Zero, ProjectileType<ClockworkWhirligig_Buzzsaw>(), Projectile.damage, Projectile.knockBack, Owner.whoAmI, Projectile.whoAmI, Owner.GetAdjustedItemScale(Owner.HeldItem));

                            startRotation = Owner.direction == 1 ? Projectile.velocity.ToRotation() : -Projectile.velocity.ToRotation() + MathHelper.Pi;
                        }
                        if (Timer == (int)(maxTime / 2 * Projectile.MaxUpdates))
                        {
                            float pitch = noBlade ? 0.3f : -0.3f;
                            if (!Main.dedServ)
                                SoundEngine.PlaySound(CustomSounds.Swing1 with { Pitch = pitch }, Owner.position);
                        }
                        if (progress < 1)
                        {
                            float swingProgress = EaseFunction.EaseQuinticInOut.Ease(progress);
                            float initialRotation = 0.4f;
                            float angle = (swingProgress * -0.8f + initialRotation) * MathHelper.TwoPi;

                            Vector2 v = new(MathF.Cos(angle), MathF.Sin(angle));
                            v = v.RotatedBy(startRotation);
                            v.X *= Owner.direction;
                            positionVector = v * length;
                        }
                        else
                            Projectile.Kill();
                        break;
                    case 2:
                        progress = Timer / (maxTime * Projectile.MaxUpdates);
                        Owner.ChangeDir(Owner.Center.X < Main.MouseWorld.X ? 1 : -1);
                        Projectile.spriteDirection = Owner.direction;
                        Projectile.velocity = Owner.Center.DirectionTo(Main.MouseWorld);

                        if (Timer == 0)
                        {
                            Projectile.NewProjectile(Projectile.GetSource_FromAI(), Projectile.Center, Vector2.Zero, ProjectileType<ClockworkWhirligig_Buzzsaw>(), Projectile.damage / 2, Projectile.knockBack, Owner.whoAmI, Projectile.whoAmI, Owner.GetAdjustedItemScale(Owner.HeldItem));
                        }
                        if (Timer == (int)(maxTime * 1.5f * Projectile.MaxUpdates))
                        {
                            if (!Main.dedServ)
                                SoundEngine.PlaySound(CustomSounds.Swoosh1, Owner.position);
                        }
                        if (progress < 1)
                        {
                            Vector2 v = Projectile.velocity;
                            positionVector = v * length;
                        }
                        else
                            Projectile.Kill();
                        break;
                }
                Timer++;
            }
            if (!noBlade)
            {
                if (progress > 0.2f && progress < 0.8f)
                    MakeDust();
            }
            Owner.SetCompositeArmFront(true, Player.CompositeArmStretchAmount.Full, (armCenter - Projectile.Center).ToRotation() + MathHelper.PiOver2);

            Projectile.rotation = positionVector.ToRotation();
            Projectile.Center = armCenter + positionVector;

            if (SwingType != 2)
            {
                Projectile.friendly = progress >= 0.2f && progress <= 0.8f;
            }
            else
                Projectile.friendly = false;
        }
        float damageReduction = 1;
        public override void ModifyHitNPC(NPC target, ref NPC.HitModifiers modifiers)
        {
            modifiers.FinalDamage *= damageReduction;
            damageReduction *= 0.98f;
        }
        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            Owner.RedemptionScreen().ScreenShakeIntensity += 2;
            pauseTimer = 5 * Projectile.MaxUpdates;

            if (noBlade)
                pauseTimer = 5;
            else
            {
                SoundEngine.PlaySound(CustomSounds.Slice4 with { Volume = .5f, Pitch = -.2f }, Projectile.position);
                SoundEngine.PlaySound(SoundID.Item23 with { Volume = 1f, Pitch = 1f }, Projectile.position);
                Vector2 directionTo = target.DirectionTo(Projectile.Center);
                Vector2 drawPos = Vector2.Lerp(target.Center, Projectile.Center, 0.3f);
                for (int i = 0; i < 5; i++)
                    Dust.NewDustPerfect(drawPos, DustType<DustSpark>(), directionTo.RotatedBy(Main.rand.NextFloat(-0.6f, 0.6f) + 3.14f) * -Main.rand.NextFloat(0.5f, 5f), 0, new Color(255, 230, 60) * 0.8f, 2f);
            }

            if (damageDone < 50)
                pauseTimer = 0;
        }
        public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox)
        {
            float coneLength = length * 2.8f;
            float angle = MathHelper.Pi / 10f;
            float rotation = positionVector.ToRotation() + angle * Projectile.spriteDirection * SwingType;
            if (targetHitbox.IntersectsConeSlowMoreAccurate(Owner.Center, coneLength, rotation, angle))
                return true;
            return false;
        }
        public override void DrawBehind(int index, List<int> behindNPCsAndTiles, List<int> behindNPCs, List<int> behindProjectiles, List<int> overPlayers, List<int> overWiresUI)
        {
            behindNPCsAndTiles.Add(index);
        }
        public override bool PreDraw(ref Color lightColor)
        {
            var effects = Projectile.spriteDirection * SwingType == -1 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;
            Texture2D texture = TextureAssets.Projectile[Projectile.type].Value;
            Rectangle rect = texture.Frame(1, 2, 0, Projectile.frame);
            Vector2 drawOrigin = rect.Size() * 0.5f + new Vector2(0, (rect.Size().Y - rect.Size().X) * 0.5f);
            Vector2 drawPos = Owner.RotatedRelativePoint(Owner.MountedCenter) + positionVector;

            float rotation = Projectile.spriteDirection * SwingType == 1 ? Projectile.rotation + 3 * MathHelper.PiOver4 : Projectile.rotation + 1 * MathHelper.PiOver4;
            if (SwingType != 2)
            {
                Main.EntitySpriteDraw(texture, drawPos - Main.screenPosition, new Rectangle?(rect), Projectile.GetAlpha(lightColor), rotation, drawOrigin, Projectile.scale, effects, 0);
            }
            else
            {
                effects = Projectile.spriteDirection == 1 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;
                rotation = Projectile.spriteDirection == -1 ? Projectile.rotation + 3 * MathHelper.PiOver4 : Projectile.rotation + 1 * MathHelper.PiOver4;
                Main.EntitySpriteDraw(texture, drawPos - Main.screenPosition, new Rectangle?(rect), Projectile.GetAlpha(lightColor), rotation, drawOrigin, Projectile.scale, effects, 0);
            }
            return false;
        }
        public void MakeDust()
        {
            Vector2 dirVec = positionVector.SafeNormalize(Vector2.Zero);
            float swingDir = SwingType != 2 ? SwingType : -1;
            Vector2 drawPos = Projectile.Center + dirVec * 55 * Projectile.scale;
            Vector2 rand = Main.rand.NextVector2CircularEdge(30, 30) * (Projectile.scale / 1.5f);

            Dust dust = Dust.NewDustPerfect(drawPos + rand, DustType<DustSpark2>(), rand.SafeNormalize(Vector2.Zero).RotatedBy(1.57 * Projectile.spriteDirection), 0, Color.LightGoldenrodYellow);
            dust.velocity *= Main.rand.NextFloat(0.75f, 1.25f) * 2;
            dust.noGravity = true;
        }
    }
    public class ClockworkWhirligig_Buzzsaw : TrueMeleeProjectile
    {
        public ref float Status => ref Projectile.ai[2];
        private Vector2 locked;
        private bool attached;
        private NPC nommed;
        public override void SetStaticDefaults()
        {
            ElementID.ProjEarth[Type] = true;
        }
        public override void SetDefaults()
        {
            Projectile.DamageType = DamageClass.Melee;
            Projectile.width = 52;
            Projectile.height = 52;
            Projectile.penetrate = -1;
            Projectile.timeLeft = 300;
            Projectile.hostile = false;
            Projectile.friendly = false;
            Projectile.tileCollide = false;
            Projectile.ignoreWater = true;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = 6;
            Projectile.MaxUpdates = 2;
        }
        public Player Owner => Main.player[Projectile.owner];
        public override void OnSpawn(IEntitySource source)
        {
        }
        public override void DrawBehind(int index, List<int> behindNPCsAndTiles, List<int> behindNPCs, List<int> behindProjectiles, List<int> overPlayers, List<int> overWiresUI)
        {
            if (Status != 0)
            {
                behindNPCsAndTiles.Add(index);
            }
            else
            {
                behindProjectiles.Add(index);
            }
        }
        public int maxTime;
        public override void AI()
        {
            if (maxTime <= 0)
            {
                maxTime = SetUseTime(Owner.TotalUseTime);
                Projectile.scale *= Owner.GetAdjustedItemScale(Owner.HeldItem);
            }
            Projectile.hide = true;

            Projectile host = Main.projectile[(int)Projectile.ai[0]];

            Vector2 dirVec = Owner.Center.DirectionTo(host.Center);
            maxTime = SetUseTime(Owner.TotalUseTime);
            float progress = Projectile.localAI[0]++ / (maxTime * 3);

            Projectile.rotation += MathF.Min(MathHelper.Lerp(0.1f, 0.5f, progress), 0.5f);

            if (Projectile.OwnedLocally)
            {
                switch (Status)
                {
                    case 0:
                        if (host.ai[0] != 2 && !host.active)
                            Projectile.Kill();
                        else
                            Projectile.timeLeft = 300;

                        float swingDir = host.ai[0] != 2 ? host.ai[0] : -1;
                        Projectile.Center = host.Center + dirVec * 55 * Projectile.scale;

                        if (Projectile.localAI[0] % 20 == 0)
                            SoundEngine.PlaySound(SoundID.Item22 with { Pitch = progress }, Projectile.position);

                        if (progress >= 1 && host.ai[0] is 2)
                        {
                            Projectile.friendly = true;
                            Status = 1;
                        }
                        break;
                    case 1:
                        Projectile.tileCollide = true;
                        if (Projectile.localAI[1]++ == 0)
                        {
                            Projectile.velocity = Owner.Center.DirectionTo(Main.MouseWorld) * 20;
                        }
                        if (attached)
                        {
                            Projectile.timeLeft = 2;
                            if (Projectile.localAI[1] >= 600)
                                Projectile.Kill();
                        }
                        break;
                    case 2:
                        Projectile.timeLeft = 2;
                        Projectile.tileCollide = false;
                        Projectile.Center = nommed.Center + locked;
                        if (Projectile.localAI[2]++ >= 600 || !nommed.active)
                            Projectile.Kill();
                        break;
                }
            }
        }
        float damageReduction = 1;
        public override void ModifyHitNPC(NPC target, ref NPC.HitModifiers modifiers)
        {
            modifiers.FinalDamage *= damageReduction;
            damageReduction *= 0.98f;
        }
        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            Projectile.tileCollide = false;
            if (Status != 2)
            {
                nommed = target;
                locked = Projectile.Center - target.Center - Projectile.velocity;
                Status = 2;
            }
            SoundEngine.PlaySound(SoundID.Item23 with { Pitch = 1f, Volume = 1f }, Projectile.position);
            Vector2 directionTo = target.DirectionTo(Projectile.Center);
            Vector2 drawPos = Vector2.Lerp(target.Center, Projectile.Center, 0.3f);
            for (int i = 0; i < 5; i++)
                Dust.NewDustPerfect(drawPos, DustType<DustSpark>(), directionTo.RotatedBy(Main.rand.NextFloat(0, 0.6f) + 3.14f) * -Main.rand.NextFloat(0.5f, 5f), 0, new Color(255, 230, 60) * 0.8f, 2f);
        }
        public override bool OnTileCollide(Vector2 oldVelocity)
        {
            if (Status == 1)
            {
                Projectile.velocity *= 0;
                attached = true;
            }
            return false;
        }
        public override bool TileCollideStyle(ref int width, ref int height, ref bool fallThrough, ref Vector2 hitboxCenterFrac)
        {
            width = height = 10;
            return true;
        }
        public override bool PreDraw(ref Color lightColor)
        {
            SpriteEffects spriteEffects = Projectile.spriteDirection == 1 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;
            Asset<Texture2D> texture = TextureAssets.Projectile[Projectile.type];
            Vector2 drawOrigin = texture.Size() / 2;
            Vector2 drawPos = Projectile.Center - Main.screenPosition + Vector2.UnitY * Projectile.gfxOffY;
            Main.EntitySpriteDraw(texture.Value, drawPos, null, Projectile.GetAlpha(Color.White), Projectile.rotation + MathHelper.PiOver2, drawOrigin, Projectile.scale, spriteEffects, 0);
            return false;
        }
    }
}
