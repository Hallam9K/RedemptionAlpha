using Microsoft.Xna.Framework.Graphics;
using Redemption.Globals;
using Redemption.Particles;
using Redemption.Rarities;
using Redemption.Tiles.Tiles;
using Redemption.WorldGeneration.Soulless;
using SubworldLibrary;
using System.Collections.Generic;
using System.Security.Cryptography.Xml;
using Terraria;
using Terraria.GameContent;
using Terraria.Localization;
using Terraria.ModLoader;

namespace Redemption.Items.Materials.PostML
{
    public class ScorchingCoal : ModItem
    {
        public override void SetStaticDefaults()
        {
            Item.ResearchUnlockCount = 100;
        }

        public override void SetDefaults()
        {
            Item.DefaultToPlaceableTile(TileType<ScorchedCoalTile>(), 0);
            Item.width = 22;
            Item.height = 20;
            Item.maxStack = Item.CommonMaxStack;
            Item.value = 0;
            Item.rare = RarityType<KingdomRarity>();
        }
        public override void PostUpdate()
        {
            if (!Main.rand.NextBool(30))
                return;

            RedeParticleManager.CreateEmberParticle(Item.Center, RedeHelper.SpreadUp(1), 1, Main.rand.Next(90, 121));
        }
        public override void ModifyTooltips(List<TooltipLine> tooltips)
        {
            if (KingdomArea.smelteryLit || !SubworldSystem.IsActive<SoullessSub>())
                return;
            Player player = Main.LocalPlayer;
            int tooltipLocation = tooltips.FindIndex(TooltipLine => TooltipLine.Name.Equals("Tooltip0"));
            if (tooltipLocation != -1)
            {
                int count = player.CountItem(Type) + KingdomArea.smelteryFuel;
                TooltipLine line = new(Mod, "CountLine", Language.GetTextValue("Mods.Redemption.Items.ScorchingCoal.CountLine", count + "/120")) { OverrideColor = Color.Orange };
                tooltips.Insert(tooltipLocation + 1, line);
            }
        }
        private float drawTimer;
        public override bool PreDrawInInventory(SpriteBatch spriteBatch, Vector2 position, Rectangle frame, Color drawColor, Color itemColor, Vector2 origin, float scale)
        {
            Texture2D texture = TextureAssets.Item[Item.type].Value;
            Texture2D glow = Request<Texture2D>(Texture + "_Glow").Value;
            Texture2D glow2 = Request<Texture2D>(Texture + "_Glow2").Value;

            RedeDraw.DrawTreasureBagEffect(spriteBatch, glow2, ref drawTimer, position, new Rectangle(0, 0, texture.Width, texture.Height), RedeColor.HeatColour, 0, origin, scale);

            spriteBatch.Draw(texture, position, new Rectangle(0, 0, texture.Width, texture.Height), drawColor, 0, origin, scale, 0, 0f);
            spriteBatch.Draw(glow, position, new Rectangle(0, 0, texture.Width, texture.Height), RedeColor.HeatColour, 0, origin, scale, 0, 0f);
            return false;
        }
        public override bool PreDrawInWorld(SpriteBatch spriteBatch, Color lightColor, Color alphaColor, ref float rotation, ref float scale, int whoAmI)
        {
            Texture2D texture = TextureAssets.Item[Item.type].Value;
            Texture2D glow = Request<Texture2D>(Texture + "_Glow").Value;
            Texture2D glow2 = Request<Texture2D>(Texture + "_Glow2").Value;
            Rectangle frame;
            if (Main.itemAnimations[Item.type] != null)
                frame = Main.itemAnimations[Item.type].GetFrame(texture, Main.itemFrameCounter[whoAmI]);
            else
                frame = texture.Frame();
            Vector2 origin = frame.Size() / 2f;

            RedeDraw.DrawTreasureBagEffect(spriteBatch, glow2, ref drawTimer, Item.Center - Main.screenPosition, frame, RedeColor.HeatColour, rotation, origin, scale);

            spriteBatch.Draw(texture, Item.Center - Main.screenPosition, frame, lightColor, rotation, origin, scale, SpriteEffects.None, 0f);
            spriteBatch.Draw(glow, Item.Center - Main.screenPosition, frame, RedeColor.HeatColour, rotation, origin, scale, SpriteEffects.None, 0f);

            return false;
        }
    }
}
