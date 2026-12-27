using Microsoft.Xna.Framework.Graphics;
using Redemption.BaseExtension;
using Redemption.Buffs.Minions;
using Redemption.Globals;
using Redemption.Globals.Projectiles;
using Redemption.Projectiles.Minions;
using Redemption.Rarities;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace Redemption.Items.Weapons.PostML.Summon
{
    public class ClockworkSpringbot : ModItem
    {
        public override LocalizedText Tooltip => base.Tooltip.WithFormatArgs(ElementID.SlashS);
        public override void SetStaticDefaults()
        {
            Main.RegisterItemAnimation(Item.type, new DrawAnimationVertical(6, 5));
            ItemID.Sets.AnimatesAsSoul[Item.type] = true;
            ItemID.Sets.SkipsInitialUseSound[Item.type] = true;

            ItemID.Sets.GamepadWholeScreenUseRange[Item.type] = true;
            ItemID.Sets.LockOnIgnoresCollision[Item.type] = true;
        }

        public override void SetDefaults()
        {
            Item.damage = 150;
            Item.DamageType = DamageClass.Summon;
            Item.width = 50;
            Item.height = 48;
            Item.useTime = 20;
            Item.useAnimation = 20;
            Item.useStyle = ItemUseStyleID.Shoot;
            Item.noMelee = true;
            Item.knockBack = 6;
            Item.value = Item.sellPrice(0, 10, 0, 0);
            Item.rare = RarityType<KingdomRarity>();
            Item.UseSound = SoundID.Item44;
            Item.autoReuse = false;
            Item.noUseGraphic = true;
            Item.channel = true;
            Item.shoot = ProjectileType<ClockworkSpringbot_Proj>();
        }
        public override bool CanUseItem(Player player)
        {
            return player.ownedProjectileCounts[Item.shoot] == 0 || player.altFunctionUse == 2;
        }
        public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            var projectile = Projectile.NewProjectileDirect(source, position, velocity, ProjectileType<ClockworkSpringbot_HeldProj>(), damage, knockback, Main.myPlayer);
            projectile.originalDamage = Item.damage;

            return false;
        }
    }
    public class ClockworkSpringbot_HeldProj : ModProjectile
    {
        public override string Texture => "Redemption/Items/Weapons/PostML/Summon/ClockworkSpringbot";
        public override void SetStaticDefaults()
        {
            Main.projFrames[Projectile.type] = 5;
        }
        public override void SetDefaults()
        {
            Projectile.DamageType = DamageClass.Summon;
            Projectile.width = 50;
            Projectile.height = 48;
            Projectile.friendly = false;
            Projectile.hostile = false;
            Projectile.ignoreWater = true;
            Projectile.tileCollide = false;
            Projectile.ownerHitCheck = true;
            Projectile.penetrate = -1;
            Projectile.timeLeft = 300;
            Projectile.Redemption().TechnicallyMelee = true;
        }
        private Player Owner => Main.player[Projectile.owner];
        public override void AI()
        {
            if (Owner.noItems || Owner.CCed || Owner.dead || !Owner.active)
                Projectile.Kill();

            if (Projectile.frameCounter++ % 6 == 0)
            {
                if (++Projectile.frame >= 5)
                    Projectile.frame = 0;
            }

            Owner.heldProj = Projectile.whoAmI;
            Owner.itemTime = 2;
            Owner.itemAnimation = 2;

            Projectile.direction = Owner.direction;
            Projectile.spriteDirection = Projectile.direction;
            Projectile.rotation = -MathHelper.PiOver4 * Projectile.spriteDirection;

            Vector2 playerCenter = Owner.RotatedRelativePoint(Owner.MountedCenter);
            Projectile.Center = playerCenter + new Vector2(10 * Projectile.spriteDirection, -10);
            if (Projectile.ai[0]++ % 30 == 0)
            {
                SoundEngine.PlaySound(CustomSounds.WindUp.WithPitchOffset(Projectile.ai[0] / 300), Projectile.position);
            }
            if (!Owner.channel)
                Projectile.Kill();
        }
        public override void OnKill(int timeLeft)
        {
            SoundEngine.PlaySound(SoundID.Item149, Projectile.position);
            SoundEngine.PlaySound(SoundID.Item44, Projectile.position);
            if (Projectile.OwnedLocally)
            {
                Owner.AddBuff(BuffType<ClockworkSpringbotBuff>(), (int)(120 + (Projectile.ai[0] * 10)));

                for (int i = 0; i < 3; i++)
                {
                    Vector2 pos = Owner.Center;
                    pos.X= (int)(pos.X / 16) * 16;
                    pos.Y = (int)(pos.Y / 16) * 16;
                    var projectile = Projectile.NewProjectileDirect(Projectile.GetSource_FromThis(), pos, Vector2.Zero, ProjectileType<ClockworkSpringbot_Proj>(), Projectile.damage, Projectile.knockBack, Owner.whoAmI, 0, 0, i);
                    projectile.originalDamage = Projectile.originalDamage;
                    projectile.timeLeft = (int)(120 + (Projectile.ai[0] * 10));
                }
            }
        }
        public override bool PreDraw(ref Color lightColor)
        {
            SpriteEffects spriteEffects = Projectile.spriteDirection == 1 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;
            Texture2D texture = TextureAssets.Projectile[Projectile.type].Value;
            Rectangle rect = texture.Frame(1, 5, 0, Projectile.frame);
            Vector2 origin = rect.Size() / 2;
            Vector2 drawPos = Projectile.Center - Main.screenPosition;
            Main.EntitySpriteDraw(texture, drawPos, rect, Projectile.GetAlpha(lightColor), Projectile.rotation, origin, Projectile.scale, spriteEffects, 0);
            return false;
        }
    }
}