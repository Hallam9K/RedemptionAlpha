using Microsoft.Xna.Framework.Graphics;
using ParticleLibrary.UI.Elements.Base;
using Redemption.BaseExtension;
using Redemption.Buffs.NPCBuffs;
using Redemption.Dusts;
using Redemption.Globals;
using Redemption.Rarities;
using System.Collections.Generic;
using Terraria;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace Redemption.Items.Weapons.PostML.Summon
{
    public class SlumberEel : ModItem
    {
        public override LocalizedText Tooltip => base.Tooltip.WithFormatArgs(ElementID.IceS);
        public override void SetStaticDefaults()
        {
            Item.ResearchUnlockCount = 1;
            ElementID.ItemShadow[Type] = true;
            ElementID.ItemWater[Type] = true;
        }
        public override void SetDefaults()
        {
            Item.width = 30;
            Item.height = 34;
            Item.DefaultToWhip(ProjectileType<SlumberEel_Proj>(), 200, 6, 12, 30);
            Item.rare = RarityType<SoullessRarity>();
            Item.channel = true;
            Item.value = Item.sellPrice(0, 1, 26, 0);
        }
        public override bool MeleePrefix() => true;
    }
    public class SlumberEel_Proj : ModProjectile
    {
        public override void SetStaticDefaults()
        {
            // DisplayName.SetDefault("Slumber Eel");
            ProjectileID.Sets.IsAWhip[Type] = true;
            ElementID.ProjShadow[Type] = true;
            ElementID.ProjWater[Type] = true;
        }
        public override void SetDefaults()
        {
            Projectile.DefaultToWhip();

            Projectile.WhipSettings.Segments = 54;
            Projectile.WhipSettings.RangeMultiplier = .7f;
            Projectile.Redemption().TechnicallyMelee = true;
            Projectile.extraUpdates = 2;
        }
        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            Player player = Main.player[Projectile.owner];
            player.MinionAttackTargetNPC = target.whoAmI;
            target.AddBuff(BuffType<SlumberEelDebuff>(), 180);
            target.AddBuff(BuffType<SoakedDebuff>(), 600);
        }
        public override bool PreAI()
        {
            return true;
        }
        private float timer;
        List<Vector2> copyList = new();
        public override void PostAI()
        {
            Projectile.GetWhipSettings(Projectile, out float timeToFlyOut, out int _, out float _);
            Projectile.FillWhipControlPoints(Projectile, copyList);
            float t = timer++ / timeToFlyOut;

            float chance = Utils.GetLerpValue(0.4f, 0.5f, t, clamped: true) * Utils.GetLerpValue(0.9f, 0.85f, t, clamped: true);
            if (chance > 0.6f && Main.rand.NextFloat() < chance)
            {
                Vector2 outwardsVector = copyList[^2].DirectionTo(copyList[^1]).SafeNormalize(Vector2.Zero);
                Dust.NewDust(copyList[^1] - new Vector2(34, 36) / 2, Projectile.width + 4, Projectile.height + 4, DustType<SoullessWaterSplash>(), outwardsVector.X * Main.rand.NextFloat(6, 8), outwardsVector.Y * Main.rand.NextFloat(6, 8), Alpha: 0);
                Dust.NewDust(copyList[^1] - new Vector2(34, 36) / 2, Projectile.width + 4, Projectile.height + 4, DustType<SoullessWaterSplash>(), outwardsVector.X * Main.rand.NextFloat(6, 8), outwardsVector.Y * Main.rand.NextFloat(6, 8), Alpha: 0);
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
                Color color = Lighting.GetColor(element.ToTileCoordinates(), Color.White);
                Vector2 scale = new(1, (diff.Length() + 2) / frame.Height);

                Main.EntitySpriteDraw(texture, pos - Main.screenPosition, frame, color, rotation, origin, scale, SpriteEffects.None, 0);

                pos += diff;
            }
        }
        public override bool PreDraw(ref Color lightColor)
        {
            List<Vector2> list = new();
            Projectile.FillWhipControlPoints(Projectile, list);

            DrawLine(list);

            SpriteEffects flip = Projectile.spriteDirection < 0 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;

            Main.instance.LoadProjectile(Type);
            Texture2D texture = TextureAssets.Projectile[Type].Value;

            Vector2 pos = list[0];

            for (int i = 0; i < list.Count - 1; i++)
            {
                Rectangle frame = new(0, 0, 40, 14);
                Vector2 origin = new(20, 8);
                float scale = 1.1f;

                if (i == list.Count - 2)
                {
                    frame.Y = 64;
                    frame.Height = 34;
                }
                else if (i > 6)
                {
                    frame.Y = 52;
                    frame.Height = 10;
                }
                else if (i > 5)
                {
                    frame.Y = 40;
                    frame.Height = 10;
                }
                else if (i > 1)
                {
                    frame.Y = 28;
                    frame.Height = 10;
                }
                else if (i > 0)
                {
                    frame.Y = 16;
                    frame.Height = 10;
                }

                Vector2 element = list[i];
                Vector2 diff = list[i + 1] - element;

                float rotation = diff.ToRotation() - MathHelper.PiOver2;
                Color color = Lighting.GetColor(element.ToTileCoordinates());

                Main.EntitySpriteDraw(texture, pos - Main.screenPosition, frame, color, rotation, origin, scale, flip, 0);

                pos += diff;
            }
            return false;
        }
    }
}