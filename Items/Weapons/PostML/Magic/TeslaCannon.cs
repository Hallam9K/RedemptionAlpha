using Microsoft.Xna.Framework.Graphics;
using ParticleLibrary.Core;
using ParticleLibrary.Utilities;
using Redemption.Base;
using Redemption.Globals;
using Redemption.Globals.Players;
using Redemption.Globals.Projectiles;
using Redemption.NPCs.Lab.Volt;
using Redemption.Particles;
using ReLogic.Content;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.Items.Weapons.PostML.Magic
{
    public class TeslaCannon : ModItem
    {
        public override void SetStaticDefaults()
        {
            ItemID.Sets.ItemsThatAllowRepeatedRightClick[Item.type] = true;
            ItemID.Sets.SkipsInitialUseSound[Item.type] = true;
            RedeGlowmask.AddGlowMask(Type, Texture + "_Glow");
        }
        public override void PostDrawInWorld(SpriteBatch spriteBatch, Color lightColor, Color alphaColor, float rotation, float scale, int whoAmI) => GlowmaskPlayer.DrawItemGlowMaskWorld(spriteBatch, Item, Request<Texture2D>(Texture + "_Glow").Value, rotation, scale);

        public override void SetDefaults()
        {
            Item.damage = 300;
            Item.DamageType = DamageClass.Magic;
            Item.mana = 40;
            Item.width = 92;
            Item.height = 42;
            Item.useTime = 120;
            Item.useAnimation = 120;
            Item.useStyle = ItemUseStyleID.Shoot;
            Item.noMelee = true;
            Item.noUseGraphic = true;
            Item.channel = true;
            Item.knockBack = 5;
            Item.value = Item.sellPrice(0, 10, 0, 0);
            Item.rare = ItemRarityID.Purple;
            Item.UseSound = SoundID.Item36;
            Item.autoReuse = true;
            Item.shootSpeed = 10;
            Item.shoot = ProjectileType<Volt_BallLightning_F>();
        }
        public override void ModifyShootStats(Player player, ref Vector2 position, ref Vector2 velocity, ref int type, ref int damage, ref float knockback)
        {
            type = ProjectileType<TeslaCannon_Held>();
        }
    }
    public class TeslaCannon_Held : TrueMeleeProjectile
    {
        public override string Texture => "Redemption/Items/Weapons/PostML/Magic/TeslaCannon";
        private Player Owner => Main.player[Projectile.owner];

        public override bool ShouldUpdatePosition() => false;
        public override void SetStaticDefaults()
        {
            ProjectileID.Sets.NeedsUUID[Projectile.type] = true;
        }
        public override void SetSafeDefaults()
        {
            Projectile.width = 92;
            Projectile.height = 42;
            Projectile.friendly = false;
            Projectile.hostile = false;
            Projectile.penetrate = -1;
            Projectile.DamageType = DamageClass.Magic;
            Projectile.ignoreWater = true;
            Projectile.alpha = 255;
        }

        public override void AI()
        {
            Vector2 rrp = Owner.RotatedRelativePoint(Owner.MountedCenter);

            UpdatePlayerVisuals(Owner, rrp);

            if (Projectile.owner == Main.myPlayer)
            {
                UpdateAim(rrp, Owner.HeldItem.shootSpeed);

                bool stillInUse = !Owner.noItems && !Owner.CCed;

                if (!stillInUse)
                    Projectile.Kill();
            }

            Vector2 gunPos = Projectile.Center + RedeHelper.OffsetWithRotation(Projectile, 40, 20);

            if (Projectile.localAI[1]++ == 0)
            {
                SoundEngine.PlaySound(CustomSounds.EnergyCharge2.WithPitchOffset(1.5f).WithVolumeScale(0.5f), Projectile.position);
                if (Main.myPlayer == Projectile.owner)
                {
                    gunPos = Projectile.Center + RedeHelper.OffsetWithRotation(Projectile, 60, 20);
                    Projectile.NewProjectile(Projectile.GetSource_FromAI(), gunPos, RedeHelper.PolarVector(30, Projectile.rotation), ProjectileType<Volt_BallLightning_F>(), Projectile.damage, Projectile.knockBack, Owner.whoAmI, 0, 0, Projectile.whoAmI);
                }
            }

            if (Projectile.localAI[1] > 0)
                if (Main.rand.NextBool(5))
                {
                    gunPos = Projectile.Center + RedeHelper.OffsetWithRotation(Projectile, 30, 12);
                    var pos = gunPos + RedeHelper.PolarVector(Main.rand.NextFloat(5, 45) * Projectile.spriteDirection, Projectile.rotation);
                    var vel = RedeHelper.PolarVector(20 * Projectile.spriteDirection, Projectile.rotation + 1.57f);
                    ParticleSystem.NewParticle(pos - vel / 2, vel, new ElectricParticle(8, 20, 1f), new Color(193, 255, 219, 0), 1);
                }

            if (Projectile.localAI[1] == 60)
            {
                SoundEngine.PlaySound(CustomSounds.ElectricNoise.WithVolumeScale(0.8f), Projectile.position);
                Owner.velocity -= RedeHelper.PolarVector(8 * Owner.direction, Projectile.rotation);
            }

            if (Projectile.localAI[1] >= 120)
            {
                int mana = Owner.inventory[Owner.selectedItem].mana;
                if (Projectile.OwnedLocally && Owner.channel && BasePlayer.ReduceMana(Owner, mana))
                {
                    Projectile.localAI[1] = 0;
                    Projectile.netUpdate = true;
                    return;
                }
                Projectile.Kill();
            }
            Projectile.alpha = 0;
        }

        private readonly float AimResponsiveness = 0.1f;
        private void UpdatePlayerVisuals(Player player, Vector2 playerHandPos)
        {
            Projectile.Center = playerHandPos;
            Projectile.spriteDirection = Projectile.direction;

            player.ChangeDir(Projectile.direction);
            player.heldProj = Projectile.whoAmI;
            player.itemTime = 2;
            player.itemAnimation = 2;
            player.itemRotation = (Projectile.velocity * Projectile.direction).ToRotation();

            float num = 0;
            if (Projectile.spriteDirection == -1)
                num = MathHelper.Pi;
            Projectile.rotation = Projectile.velocity.ToRotation() + num;

            player.SetCompositeArmBack(true, Player.CompositeArmStretchAmount.Full, Projectile.rotation + MathHelper.Pi + (1.2f * Owner.direction));
        }
        private void UpdateAim(Vector2 source, float speed)
        {
            Vector2 aim = Vector2.Normalize(Main.MouseWorld - source);
            if (aim.HasNaNs())
                aim = -Vector2.UnitY;

            aim = Vector2.Normalize(Vector2.Lerp(Vector2.Normalize(Projectile.velocity), aim, AimResponsiveness));
            aim *= speed;

            if (aim != Projectile.velocity)
                Projectile.netUpdate = true;
            Projectile.velocity = aim;
        }

        Asset<Texture2D> glowTex;
        public override bool PreDraw(ref Color lightColor)
        {
            SpriteEffects spriteEffects = Projectile.spriteDirection == 1 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;
            Asset<Texture2D> texture = TextureAssets.Projectile[Type];
            glowTex ??= Request<Texture2D>(Texture + "_Glow");
            Vector2 drawOrigin = new Vector2(texture.Size().X * (Owner.direction == 1 ? 0.1f : 0.9f), texture.Size().Y * 0.5f);
            Vector2 v = RedeHelper.PolarVector(10, Projectile.velocity.ToRotation()) + RedeHelper.PolarVector(-8 * Owner.direction, Projectile.velocity.ToRotation() + MathHelper.PiOver2);
            Vector2 pos = Projectile.Center - v;

            Main.EntitySpriteDraw(texture.Value, pos - Main.screenPosition, null, Projectile.GetAlpha(lightColor), Projectile.rotation, drawOrigin, Projectile.scale, spriteEffects, 0);
            Main.EntitySpriteDraw(glowTex.Value, pos - Main.screenPosition, null, Projectile.GetAlpha(Color.White), Projectile.rotation, drawOrigin, Projectile.scale, spriteEffects, 0);
            return false;
        }
    }
}