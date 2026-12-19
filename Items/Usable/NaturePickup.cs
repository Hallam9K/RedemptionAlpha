using Microsoft.Xna.Framework.Graphics;
using Redemption.BaseExtension;
using Redemption.Buffs;
using Redemption.Globals.Players;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.Items.Usable
{
    public class NaturePickup : ModItem
    {
        public override void SetStaticDefaults()
        {
            // DisplayName.SetDefault("");
            ItemID.Sets.ItemNoGravity[Item.type] = true;
            ItemID.Sets.ItemIconPulse[Item.type] = true;
            ItemID.Sets.IsAPickup[Type] = true;
            ItemID.Sets.IgnoresEncumberingStone[Type] = true;
            RedeGlowmask.AddGlowMask(Type, Texture);
        }
        public override void PostDrawInWorld(SpriteBatch spriteBatch, Color lightColor, Color alphaColor, float rotation, float scale, int whoAmI) => GlowmaskPlayer.DrawItemGlowMaskWorld(spriteBatch, Item, TextureAssets.Item[Type].Value, rotation, scale);

        public override void SetDefaults()
        {
            Item.width = 22;
            Item.height = 24;
            Item.maxStack = 1;
            Item.rare = ItemRarityID.White;
        }
        public override void GrabRange(Player player, ref int grabRange)
        {
            grabRange += 100;
            if (player.HasBuff<DruidEssenceBuff>())
                grabRange += 50;
        }
        public override bool OnPickup(Player player)
        {
            SoundEngine.PlaySound(SoundID.Grab, player.position);
            for (int i = 0; i < 14; i++)
            {
                int dust = Dust.NewDust(new Vector2(Item.position.X, Item.position.Y), Item.width, Item.height, DustID.GreenTorch, 0, 0, 20, Scale: 2);
                Main.dust[dust].noGravity = true;
            }
            player.AddBuff(BuffID.DryadsWard, player.RedemptionPlayerBuff().forestCore ? 420 : 300);
            if (player.RedemptionPlayerBuff().cosmicLocket)
                player.AddBuff(BuffType<VigourousBuff>(), 180);
            return false;
        }
        public override void PostUpdate()
        {
            Lighting.AddLight(Item.Center, Color.LightGreen.ToVector3() * 0.6f * Main.essScale);
            if (Item.timeSinceItemSpawned >= 300)
            {
                for (int i = 0; i < 14; i++)
                {
                    int dust = Dust.NewDust(new Vector2(Item.position.X, Item.position.Y), Item.width, Item.height, DustID.GreenTorch, 0, 0, 20, Scale: 2);
                    Main.dust[dust].noGravity = true;
                }
                Item.active = false;
                NetMessage.SendData(MessageID.SyncItem, -1, -1, null, Item.whoAmI);
            }
            if (!Main.rand.NextBool(20))
                return;

            int sparkle = Dust.NewDust(new Vector2(Item.position.X, Item.position.Y), Item.width, Item.height,
                DustID.GreenTorch, 0, 0, 20);
            Main.dust[sparkle].velocity *= 0;
            Main.dust[sparkle].noGravity = true;
        }
    }
}
