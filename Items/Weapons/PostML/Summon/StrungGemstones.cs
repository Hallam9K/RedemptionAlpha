using Microsoft.Xna.Framework.Graphics;
using Redemption.BaseExtension;
using Redemption.Buffs.Minions;
using Redemption.Items.Weapons.PostML.Magic;
using Redemption.Particles;
using Redemption.Projectiles.Minions;
using System;
using System.Collections.Generic;
using Terraria;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.Items.Weapons.PostML.Summon
{
    public class StrungGemstones : ModItem
    {
        public override void SetStaticDefaults()
        {
            ItemID.Sets.ShimmerTransformToItem[Type] = ItemType<EmeraldOpus>();
        }
        public override void SetDefaults()
        {
            Item.width = 40;
            Item.height = 40;
            Item.DefaultToWhip(ProjectileType<StrungGemstones_Proj>(), 1000, 1, 30, 60);
            Item.shootSpeed = 10;
            Item.rare = ItemRarityID.Green;
            Item.channel = true;
            Item.value = Item.buyPrice(0, 3, 45, 0);
        }
        public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            var projectile = Projectile.NewProjectileDirect(source, position, velocity, type, damage, knockback, Main.myPlayer);
            projectile.originalDamage = Item.damage;

            return false;
        }
        public override bool MeleePrefix() => true;
        public override bool CanUseItem(Player player) => player.ownedProjectileCounts[ProjectileType<StrungGemstonesMinion>()] == 0;
    }
    public class StrungGemstones_Proj : ModProjectile
    {
        public override void SetStaticDefaults()
        {
            // DisplayName.SetDefault("Root Tendril");
            ProjectileID.Sets.IsAWhip[Type] = true;
        }
        public override void SetDefaults()
        {
            Projectile.DefaultToWhip();
            Projectile.penetrate = 1;
            Projectile.WhipSettings.Segments = 10;
            Projectile.WhipSettings.RangeMultiplier = 0.2f;
            Projectile.Redemption().TechnicallyMelee = true;
        }
        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            Player player = Main.player[Projectile.owner];

            List<Vector2> list = new();
            Projectile.FillWhipControlPoints(Projectile, list);

            if (player.ownedProjectileCounts[ProjectileType<StrungGemstonesMinion>()] < 4)
            {
                player.AddBuff(BuffType<GemstonesMinionBuff>(), 2);
                Color[] c = [Color.Orange, Color.White, Color.Orange, Color.Red, Color.Orange, Color.Green, Color.Orange, Color.Blue];
                for (int i = 0; i < 8; i++)
                {
                    Vector2 pos = list[i + 1];
                    Vector2 vel = Vector2.One * 10;
                    RedeParticleManager.CreateSlashParticle(pos, vel, .25f, c[i], 8);
                    RedeParticleManager.CreateSlashParticle(pos, vel.RotatedBy(MathF.Tau / 3f), .35f, c[i], 8);
                    RedeParticleManager.CreateSlashParticle(pos, vel.RotatedBy(MathF.Tau / 3f * 2), .35f, c[i], 8);
                }
                for (int i = 0; i < 4; i++)
                {
                    Vector2 pos = list[i * 2 + 1];
                    int proj = Projectile.NewProjectile(Projectile.GetSource_FromAI(), pos, Projectile.DirectionTo(target.Center).RotatedByRandom(0.8f) * 40, ProjectileType<StrungGemstonesMinion>(), Projectile.damage, Projectile.knockBack, player.whoAmI, 0, 0, i);
                    Main.projectile[proj].originalDamage = Projectile.originalDamage;
                }
                player.MinionAttackTargetNPC = target.whoAmI;
                Projectile.friendly = false;
                Projectile.alpha = 255;
            }
        }
        private static void DrawLine(List<Vector2> list)
        {
            Texture2D texture = TextureAssets.FishingLine.Value;
            Rectangle frame = texture.Frame();
            Vector2 origin = new(frame.Width / 2, 2);

            Vector2 pos = list[0];
            for (int i = 0; i < list.Count - 1; i++)
            {
                Vector2 element = list[i];
                Vector2 diff = list[i + 1] - element;

                float rotation = diff.ToRotation() - MathHelper.PiOver2;
                Vector2 scale = new(1, (diff.Length() + 2) / frame.Height);

                Main.EntitySpriteDraw(texture, pos - Main.screenPosition, frame, Main.DiscoColor, rotation, origin, scale, SpriteEffects.None, 0);

                pos += diff;
            }
        }
        public override bool PreDraw(ref Color lightColor)
        {
            List<Vector2> list = new();
            Projectile.FillWhipControlPoints(Projectile, list);

            //DrawLine(list);

            SpriteEffects flip = Projectile.spriteDirection < 0 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;

            Main.instance.LoadProjectile(Type);
            Texture2D texture = TextureAssets.Projectile[Type].Value;

            Vector2 pos = list[0];

            for (int i = 0; i < list.Count - 1; i++)
            {
                Rectangle frame = new(0, 0, 14, 26);
                Vector2 origin = new(7, 14);
                float scale = 1;

                if (i == list.Count - 2)
                    frame.Y = 234;
                else if (i > 0)
                    frame.Y = 26 * i;

                Vector2 element = list[i];
                Vector2 diff = list[i + 1] - element;

                float rotation = diff.ToRotation() - MathHelper.PiOver2; // This projectile's sprite faces down, so PiOver2 is used to correct rotation.
                Color color = Lighting.GetColor(element.ToTileCoordinates());

                Main.EntitySpriteDraw(texture, pos - Main.screenPosition, frame, color, rotation, origin, scale, flip, 0);

                pos += diff;
            }
            return false;
        }
    }
}
