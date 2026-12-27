using Microsoft.Xna.Framework.Graphics;
using Redemption.BaseExtension;
using Redemption.Buffs.Debuffs;
using Redemption.Globals;
using Redemption.Globals.Items;
using Redemption.Globals.Projectiles;
using Redemption.Items.Materials.HM;
using Redemption.Projectiles.Minions;
using System.Collections.Generic;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.Items.Weapons.HM.Summon
{
    public class InfectedTentacle : ModItem
    {
        public override void SetStaticDefaults()
        {
            /* Tooltip.SetDefault("Your summons will focus struck enemies\n" +
                "Strike enemies to summon a friendly hive cyst\n" +
                "Inflicts Infection"); */
            Item.ResearchUnlockCount = 1;
        }
        public override void SetDefaults()
        {
            Item.width = 16;
            Item.height = 40;
            Item.DefaultToWhip(ProjectileType<InfectedTentacle_Proj>(), 55, 2, 14, 24);
            Item.rare = ItemRarityID.LightRed;
            Item.channel = true;
            Item.value = Item.buyPrice(0, 0, 95, 0);
            Item.GetGlobalItem<RedeExtraTooltip>().BuffEffect.Add(BuffType<GreenRashesDebuff>());
            Item.GetGlobalItem<RedeExtraTooltip>().BuffEffect.Add(BuffType<GlowingPustulesDebuff>());
        }
        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ItemType<ToxicBile>(), 6)
                .AddTile(TileID.MythrilAnvil)
                .Register();
        }
        public override bool MeleePrefix() => true;
        public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            var projectile = Projectile.NewProjectileDirect(source, position, velocity, type, damage, knockback, Main.myPlayer);
            projectile.originalDamage = Item.damage;

            return false;
        }
    }
    public class InfectedTentacle_Proj : ModProjectile
    {
        public override void SetStaticDefaults()
        {
            // DisplayName.SetDefault("Infected Tentacle");
            ProjectileID.Sets.IsAWhip[Type] = true;
            ElementID.ProjPoison[Type] = true;
        }
        public override void SetDefaults()
        {
            Projectile.DefaultToWhip();

            Projectile.WhipSettings.Segments = 26;
            Projectile.WhipSettings.RangeMultiplier = .6f;
            Projectile.Redemption().TechnicallyMelee = true;
        }
        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            target.AddBuff(BuffType<GreenRashesDebuff>(), 150);
            target.AddBuff(BuffType<GlowingPustulesDebuff>(), 150);
            Main.player[Projectile.owner].MinionAttackTargetNPC = target.whoAmI;
            if (Projectile.OwnedLocally && Main.player[Projectile.owner].ownedProjectileCounts[ProjectileType<HiveCyst_Proj>()] == 0)
            {
                SoundEngine.PlaySound(SoundID.NPCHit13 with { Volume = .5f }, Projectile.position);
                Projectile.NewProjectile(Projectile.GetSource_FromAI(), target.Center, Vector2.Zero, ProjectileType<HiveCyst_Proj>(), Projectile.originalDamage / 2, Projectile.knockBack, Projectile.owner);
            }
        }
        private int timer;
        public override bool PreDraw(ref Color lightColor)
        {
            List<Vector2> list = new();
            Projectile.FillWhipControlPoints(Projectile, list);

            //DrawLine(list);

            SpriteEffects flip = Projectile.spriteDirection < 0 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;

            Main.instance.LoadProjectile(Type);
            Texture2D texture = TextureAssets.Projectile[Type].Value;

            Vector2 pos = list[0] + Projectile.velocity.SafeNormalize(default) * 4f;

            for (int i = 0; i < list.Count - 1; i++)
            {
                Rectangle frame = new(0, 0, 14, 26);
                Vector2 origin = new(7, 8);
                float scale = 1;

                if (i == list.Count - 2)
                {
                    frame.Y = 120;
                    frame.Height = 18;

                }
                else if (i > 2)
                {
                    frame.Y = 92;
                    frame.Height = 16;
                }
                else if (i > 1)
                {
                    frame.Y = 64;
                    frame.Height = 16;
                }
                else if (i > 0)
                {
                    frame.Y = 36;
                    frame.Height = 16;
                }
                else if (i == 0)
                {
                    frame.Y = 0;
                    frame.Height = 26;
                }

                Vector2 element = list[i];
                Vector2 diff = list[i + 1] - element;

                float rotation = diff.ToRotation() - MathHelper.PiOver2; // This projectile's sprite faces down, so PiOver2 is used to correct rotation.
                Color color = Lighting.GetColor(element.ToTileCoordinates());

                Main.EntitySpriteDraw(texture, pos - Main.screenPosition, frame, color, rotation, origin, scale, flip, 0);

                #region Dusts
                Projectile.GetWhipSettings(Projectile, out float timeToFlyOut, out int _, out float _);
                float t = timer / timeToFlyOut;
                if (t > 0.45f && t < 0.8f && i % 8 == 0 && i > 4 && Main.rand.NextBool(4 - i / 8))
                {
                    Vector2 outwardsVector = list[i].DirectionTo(list[i + 1]).SafeNormalize(Vector2.Zero).RotatedBy(1.57f * Projectile.spriteDirection);
                    Dust dust = Dust.NewDustDirect(list[i + 1] - texture.Size() / 2, texture.Width, texture.Height, DustID.GreenBlood, 0f, 0f, 0, default, Main.rand.NextFloat(1f, 1.5f));
                    dust.noGravity = true;
                    dust.velocity += outwardsVector * 5;
                }
                #endregion
                pos += diff;
            }
            timer++;
            return false;
        }
    }
}
