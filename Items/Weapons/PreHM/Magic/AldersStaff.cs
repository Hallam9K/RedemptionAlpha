using Microsoft.Xna.Framework.Graphics;
using Redemption.Base;
using Redemption.BaseExtension;
using Redemption.Globals;
using Redemption.Globals.Players;
using Redemption.Globals.Projectiles;
using Redemption.Items.Weapons.PreHM.Melee;
using Redemption.NPCs.Bosses.Thorn;
using ReLogic.Content;
using System;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.Items.Weapons.PreHM.Magic
{
    public class AldersStaff : ModItem
    {
        public override void SetStaticDefaults()
        {
            ItemID.Sets.ShimmerTransformToItem[Type] = ItemType<CursedGrassBlade>();
            Item.staff[Item.type] = true;
            ItemID.Sets.SkipsInitialUseSound[Item.type] = true;
        }

        public override void SetDefaults()
        {
            Item.width = 46;
            Item.height = 44;
            Item.rare = ItemRarityID.Green;
            Item.value = Item.buyPrice(0, 0, 44, 0);

            Item.useStyle = ItemUseStyleID.Shoot;
            Item.useAnimation = 40;
            Item.useTime = 40;
            Item.UseSound = SoundID.Item42;
            Item.autoReuse = true;

            Item.DamageType = DamageClass.Magic;
            Item.damage = 26;
            Item.knockBack = 3;
            Item.mana = 5;
            Item.noMelee = true;
            Item.noUseGraphic = true;
            Item.channel = true;

            Item.shoot = ProjectileType<ArcaneBolt>();
            Item.shootSpeed = 10f;
        }
        public override bool MagicPrefix() => true;
        public override void ModifyShootStats(Player player, ref Vector2 position, ref Vector2 velocity, ref int type, ref int damage, ref float knockback)
        {
            type = ProjectileType<AldersStaff_Proj>();
        }
    }
    public class AldersStaff_Proj : ModProjectile
    {
        public override string Texture => "Redemption/Items/Weapons/PreHM/Magic/AldersStaff";
        public override void SetDefaults()
        {
            Projectile.width = 46;
            Projectile.height = 44;
            Projectile.friendly = false;
            Projectile.hostile = false;
            Projectile.penetrate = -1;
            Projectile.tileCollide = false;
            Projectile.DamageType = DamageClass.Magic;
            Projectile.ownerHitCheck = true;
            Projectile.ignoreWater = true;
            Projectile.Redemption().TechnicallyMelee = true;
        }
        private Vector2 vector;
        private int maxTime;
        public override void AI()
        {
            Player player = Main.player[Projectile.owner];
            if (maxTime <= 0)
            {
                maxTime = player.TotalUseTime;
            }
            if (player.noItems || player.CCed || player.dead || !player.active)
                Projectile.Kill();

            player.heldProj = Projectile.whoAmI;
            player.itemTime = 2;
            player.itemAnimation = 2;

            vector = new Vector2(6 * player.direction, -20 + Projectile.ai[0]);

            Vector2 playerCenter = player.MountedCenter;
            Projectile.Center = playerCenter + vector;

            Projectile.spriteDirection = player.direction;
            player.SetCompositeArmFront(true, Player.CompositeArmStretchAmount.Full, (playerCenter - Projectile.Center).ToRotation() + MathHelper.PiOver2);

            int dustIndex = Dust.NewDust(new Vector2(player.position.X, player.Bottom.Y - 2), player.width, 2, DustID.MagicMirror);
            Main.dust[dustIndex].velocity.Y = -Main.rand.Next(3, 7);
            Main.dust[dustIndex].velocity.X = 0;
            Main.dust[dustIndex].noGravity = true;

            Projectile.rotation = ((float)Math.Sin(Projectile.localAI[0]++ / 20) / 6) + (player.direction == -1 ? .5f : -.5f);

            if (Projectile.ai[1]++ > 0 && Projectile.OwnedLocally)
            {
                if (!player.channel && Projectile.ai[1] >= maxTime * 2)
                    Projectile.Kill();
                else
                {
                    if (Projectile.ai[1] % (maxTime / 4) == 0 && Projectile.ai[1] <= maxTime)
                    {
                        if (!Main.dedServ)
                            SoundEngine.PlaySound(CustomSounds.Saint9 with { Volume = .1f, Pitch = -.1f }, Projectile.position);
                        Projectile.NewProjectile(Projectile.GetSource_FromAI(), Projectile.Center + RedeHelper.OffsetWithRotation(Projectile, 17, -14), RedeHelper.PolarVector(Main.rand.Next(6, 11), -MathHelper.PiOver2 + Main.rand.NextFloat(-0.3f, .3f)), ProjectileType<ArcaneBolt>(), Projectile.damage, Projectile.knockBack, Projectile.owner);
                    }
                    if (Projectile.ai[1] >= maxTime * 2)
                        Projectile.ai[1] = 0;
                }
            }
        }
        public override bool PreDraw(ref Color lightColor)
        {
            Player player = Main.player[Projectile.owner];
            SpriteEffects spriteEffects = Projectile.spriteDirection == 1 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;
            Asset<Texture2D> texture = TextureAssets.Projectile[Type];
            Vector2 origin = new(texture.Width() / 2f - (7 * player.direction), texture.Height() / 2f + 8);

            Main.EntitySpriteDraw(texture.Value, Projectile.Center - Main.screenPosition + Vector2.UnitY * Projectile.gfxOffY, null, Projectile.GetAlpha(lightColor), Projectile.rotation, origin, Projectile.scale, spriteEffects, 0);
            return false;
        }
    }
}